using System;
using System.Collections.Generic;

namespace Abysmal.Security.Core
{
    /// <summary>
    /// Whether a switch node is a module or a function inside a module.
    /// </summary>
    public enum SwitchNodeKind
    {
        Module,
        Function
    }

    /// <summary>
    /// Result of enabling a switch node.
    /// </summary>
    public readonly struct EnableResult
    {
        private EnableResult(bool succeeded, string? blockingDependencyId)
        {
            Succeeded = succeeded;
            BlockingDependencyId = blockingDependencyId;
        }

        /// <summary>
        /// Gets a value indicating whether the node was enabled.
        /// </summary>
        public bool Succeeded { get; }

        /// <summary>
        /// Gets the first declared dependency that blocked the enable, or null on success.
        /// </summary>
        public string? BlockingDependencyId { get; }

        internal static EnableResult Success()
        {
            return new EnableResult(true, null);
        }

        internal static EnableResult Blocked(string dependencyId)
        {
            return new EnableResult(false, dependencyId);
        }
    }

    /// <summary>
    /// Pure switch graph for modules and functions. Nodes are enabled by default;
    /// disabling a node cascades to its dependents first and enabling a node requires
    /// all of its dependencies to be enabled.
    /// </summary>
    public sealed class ModuleSwitchGraph
    {
        private readonly Dictionary<string, Node> nodesById = new Dictionary<string, Node>(StringComparer.Ordinal);
        private readonly List<Node> registrationOrder = new List<Node>();
        private readonly Dictionary<string, List<Node>> dependentsById = new Dictionary<string, List<Node>>(StringComparer.Ordinal);
        private bool validated;

        /// <summary>
        /// Registers a module or function node. Dependencies may refer to nodes registered later;
        /// the graph is validated before use or when <see cref="Validate"/> is called.
        /// </summary>
        public void Register(SwitchNodeKind kind, string id, params string[] dependencies)
        {
            ArgumentNullException.ThrowIfNull(dependencies);
            if (kind != SwitchNodeKind.Module && kind != SwitchNodeKind.Function)
            {
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown switch node kind.");
            }
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Node id must not be empty.", nameof(id));
            }
            if (nodesById.ContainsKey(id))
            {
                throw new InvalidOperationException("A node with id '" + id + "' is already registered.");
            }

            List<string> uniqueDependencies = new List<string>(dependencies.Length);
            HashSet<string> seenDependencies = new HashSet<string>(StringComparer.Ordinal);
            foreach (string dependency in dependencies)
            {
                if (string.IsNullOrWhiteSpace(dependency))
                {
                    throw new ArgumentException("Dependency id must not be empty.", nameof(dependencies));
                }
                if (seenDependencies.Add(dependency))
                {
                    uniqueDependencies.Add(dependency);
                }
            }

            Node node = new Node(kind, id, uniqueDependencies.ToArray());
            nodesById.Add(id, node);
            registrationOrder.Add(node);
            validated = false;
        }

        /// <summary>
        /// Validates that all dependencies exist and that the graph has no cycles.
        /// </summary>
        public void Validate()
        {
            EnsureValidated();
        }

        /// <summary>
        /// Returns whether the node's own switch is enabled. Throws for an unknown id.
        /// </summary>
        public bool IsEnabled(string id)
        {
            EnsureValidated();
            return GetNode(id).Enabled;
        }

        /// <summary>
        /// Returns whether the node and every dependency it transitively depends on are enabled.
        /// </summary>
        public bool EffectiveEnabled(string id)
        {
            EnsureValidated();
            return IsEffectivelyEnabled(GetNode(id));
        }

        /// <summary>
        /// Disables the node and all of its transitive dependents. The returned ids are listed
        /// with dependents before their dependencies (reverse topological order), breaking ties
        /// by registration order (earliest registered first). Disabling an already-disabled node
        /// is a no-op returning an empty list.
        /// </summary>
        public IReadOnlyList<string> Disable(string id)
        {
            EnsureValidated();
            Node root = GetNode(id);
            if (!root.Enabled)
            {
                return Array.Empty<string>();
            }

            HashSet<string> affectedIds = new HashSet<string>(StringComparer.Ordinal) { root.Id };
            Queue<Node> pending = new Queue<Node>();
            pending.Enqueue(root);
            while (pending.Count > 0)
            {
                Node current = pending.Dequeue();
                foreach (Node dependent in dependentsById[current.Id])
                {
                    if (affectedIds.Add(dependent.Id))
                    {
                        pending.Enqueue(dependent);
                    }
                }
            }

            List<Node> toDisable = new List<Node>();
            HashSet<string> toDisableIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (Node node in registrationOrder)
            {
                if (node.Enabled && affectedIds.Contains(node.Id))
                {
                    toDisable.Add(node);
                    toDisableIds.Add(node.Id);
                }
            }

            Dictionary<string, int> remainingDependents = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (Node node in toDisable)
            {
                int count = 0;
                foreach (Node dependent in dependentsById[node.Id])
                {
                    if (toDisableIds.Contains(dependent.Id))
                    {
                        count++;
                    }
                }
                remainingDependents[node.Id] = count;
            }

            List<string> shutdownOrder = new List<string>(toDisable.Count);
            HashSet<string> emitted = new HashSet<string>(StringComparer.Ordinal);
            while (shutdownOrder.Count < toDisable.Count)
            {
                Node? next = null;
                foreach (Node candidate in toDisable)
                {
                    if (!emitted.Contains(candidate.Id) && remainingDependents[candidate.Id] == 0)
                    {
                        next = candidate;
                        break;
                    }
                }
                if (next == null)
                {
                    throw new InvalidOperationException("Dependency cycle detected while disabling node '" + id + "'.");
                }

                emitted.Add(next.Id);
                next.Enabled = false;
                shutdownOrder.Add(next.Id);
                foreach (string dependencyId in next.Dependencies)
                {
                    if (remainingDependents.TryGetValue(dependencyId, out int remaining))
                    {
                        remainingDependents[dependencyId] = remaining - 1;
                    }
                }
            }

            return shutdownOrder;
        }

        /// <summary>
        /// Enables a single node when all of its dependencies are enabled. Dependents are not
        /// enabled automatically. On refusal, reports the first declared disabled dependency.
        /// </summary>
        public EnableResult Enable(string id)
        {
            EnsureValidated();
            Node node = GetNode(id);
            foreach (string dependencyId in node.Dependencies)
            {
                Node dependency = nodesById[dependencyId];
                if (!dependency.Enabled)
                {
                    return EnableResult.Blocked(dependencyId);
                }
            }
            node.Enabled = true;
            return EnableResult.Success();
        }

        /// <summary>
        /// Convenience wrapper: true maps to <see cref="Enable"/> and false maps to <see cref="Disable"/>.
        /// </summary>
        public EnableResult SetEnabled(string id, bool enabled)
        {
            if (enabled)
            {
                return Enable(id);
            }
            Disable(id);
            return EnableResult.Success();
        }

        private void EnsureValidated()
        {
            if (!validated)
            {
                ValidateGraph();
            }
        }

        private void ValidateGraph()
        {
            foreach (Node node in registrationOrder)
            {
                foreach (string dependencyId in node.Dependencies)
                {
                    if (!nodesById.ContainsKey(dependencyId))
                    {
                        throw new InvalidOperationException(
                            "Node '" + node.Id + "' depends on unknown node '" + dependencyId + "'.");
                    }
                }
            }

            HashSet<string> visited = new HashSet<string>(StringComparer.Ordinal);
            List<string> path = new List<string>();
            Dictionary<string, int> pathIndex = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (Node node in registrationOrder)
            {
                VisitForCycles(node, visited, path, pathIndex);
            }

            dependentsById.Clear();
            foreach (Node node in registrationOrder)
            {
                dependentsById[node.Id] = new List<Node>();
            }
            foreach (Node node in registrationOrder)
            {
                foreach (string dependencyId in node.Dependencies)
                {
                    dependentsById[dependencyId].Add(node);
                }
            }
            validated = true;
        }

        private void VisitForCycles(
            Node node,
            HashSet<string> visited,
            List<string> path,
            Dictionary<string, int> pathIndex)
        {
            if (visited.Contains(node.Id))
            {
                return;
            }
            if (pathIndex.TryGetValue(node.Id, out int cycleStart))
            {
                List<string> cycle = path.GetRange(cycleStart, path.Count - cycleStart);
                cycle.Add(node.Id);
                throw new InvalidOperationException("Dependency cycle detected: " + string.Join(" -> ", cycle) + ".");
            }

            pathIndex[node.Id] = path.Count;
            path.Add(node.Id);
            foreach (string dependencyId in node.Dependencies)
            {
                VisitForCycles(nodesById[dependencyId], visited, path, pathIndex);
            }
            path.RemoveAt(path.Count - 1);
            pathIndex.Remove(node.Id);
            visited.Add(node.Id);
        }

        private bool IsEffectivelyEnabled(Node node)
        {
            if (!node.Enabled)
            {
                return false;
            }
            foreach (string dependencyId in node.Dependencies)
            {
                if (!IsEffectivelyEnabled(nodesById[dependencyId]))
                {
                    return false;
                }
            }
            return true;
        }

        private Node GetNode(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Node id must not be empty.", nameof(id));
            }
            if (!nodesById.TryGetValue(id, out Node? node) || node is null)
            {
                throw new ArgumentException("Unknown node '" + id + "'.", nameof(id));
            }
            return node;
        }

        private sealed class Node
        {
            public Node(SwitchNodeKind kind, string id, string[] dependencies)
            {
                Kind = kind;
                Id = id;
                Dependencies = dependencies;
                Enabled = true;
            }

            public SwitchNodeKind Kind { get; }

            public string Id { get; }

            public string[] Dependencies { get; }

            public bool Enabled { get; set; }
        }
    }
}
