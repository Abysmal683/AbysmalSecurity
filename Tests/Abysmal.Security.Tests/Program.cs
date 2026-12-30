using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Abysmal.Security.Core;

namespace Abysmal.Security.Tests
{
    internal static class Program
    {
        private static int failures;
        private static string repoRoot;

        private static int Main()
        {
            Run("Contract: About.xml identity and dependency", TestContractAboutIdentityAndDependency);
            Run("Contract: Abysmal.Security.Core stays RimWorld-free", TestContractCorePurity);
            Run("Contract: localization parity for EN/ES/ESLat", TestContractLocalizationParity);
            Run("Contract: Assemblies does not bundle Abysmal.Framework.dll", TestContractFrameworkNotBundled);
            Run("Contract: Abysmal.Security.csproj references Framework with Private=false", TestContractFrameworkReference);
            Run("Switches: nodes default enabled", TestSwitchesDefaultEnabled);
            Run("Switches: disable cascades dependents first", TestSwitchesDisableCascadesDependentsFirst);
            Run("Switches: disabling already-disabled node is a no-op", TestSwitchesDisableAlreadyDisabledIsNoOp);
            Run("Switches: enable refused while dependency disabled", TestSwitchesEnableRefusedWhileDependencyDisabled);
            Run("Switches: enable succeeds after dependency enabled", TestSwitchesEnableSucceedsAfterDependencyEnabled);
            Run("Switches: SetEnabled convenience", TestSwitchesSetEnabledConvenience);
            Run("Switches: unknown id errors", TestSwitchesUnknownIdErrors);
            Run("Switches: rejects empty ids", TestSwitchesRejectsEmptyIds);
            Run("Switches: rejects duplicate ids", TestSwitchesRejectsDuplicateId);
            Run("Switches: rejects unknown dependency", TestSwitchesRejectsUnknownDependency);
            Run("Switches: rejects cycle", TestSwitchesRejectsCycle);
            Run("Switches: diamond deterministic order", TestSwitchesDiamondDeterministicOrder);
            Run("Switches: transitive chain", TestSwitchesTransitiveChain);
            Run("Zone binding upsert replaces one map and preserves others", TestZoneBindingUpsert);
            Run("Zone binding normal-zone logic treats map 0 as a valid unique id", TestZoneBindingMapZero);
            Run("Safe zone weights default and clamp to the configured range", TestSafeZoneWeights);
            Run("Safe zone weighted score normalizes components and weights", TestSafeZoneWeightedScore);
            Run("Safe zone comfort weight and richness score value bigger richer areas", TestSafeZoneComfortScore);
            Run("Safe zone selection prefers richer and food-rich areas on a distance tie", TestSafeZoneComfortTieBreak);
            Run("Safe zone enemy inside disqualifies and strongly penalizes an area", TestSafeZoneEnemyInsideRules);
            Run("Safe zone calm restore remembers previous area and clears on calm", TestSafeZoneCalmRestoreRules);
            Run("Safe zone master switch gates evaluation and draft restore", TestSafeZoneMasterSwitch);
            Run("Safe zone global default and per-pawn override resolve effective enabled", TestSafeZoneEnabledOverrideRules);
            Run("Safe zone per-pawn override persists when the global default toggles", TestSafeZoneOverridePersistence);
            Run("Safe zone draft restore keeps memory and undraft reactivates", TestSafeZoneDraftRestoreRules);
            Run("Safe zone score helpers normalize danger temperature environment and distance", TestSafeZoneScoreHelpers);
            Run("Safe zone selection keeps a safe current zone", TestSafeZoneSelectionKeepsSafeCurrent);
            Run("Safe zone selection picks the best candidate with list-order tie break", TestSafeZoneSelectionBestAndTieBreak);
            Run("Safe zone selection falls back to the safest candidate and honors keep-current", TestSafeZoneSelectionFallback);
            Run("Safe zone guards skip drafted prisoners unspawned and world pawns but allow mental downed incapable", TestSafeZoneGuards);
            Run("Safe zone entry state reports ok missing zone and no space", TestSafeZoneEntryState);
            Run("Safe zone assignment runs only when unsafe or a need requires it", TestSafeZoneAssignmentDecision);
            Run("Safe zone selection is stable after restoring a safe zone", TestSafeZoneSelectionStableAfterSwitch);
            Run("Safe zone active threat gating rejects downed sleeping inactive and hidden threats", TestSafeZoneActiveThreatRules);
            Run("Safe zone threat cell predicate requires an inside standable resolved safe zone", TestSafeZoneThreatCellRules);
            Run("Safe zone per-pawn selection remains driven by distance and temperature", TestSafeZonePerPawnSelectionPreserved);
            Run("Safe zone threat need requires real hostile or manhunter pawns with fresh cache", TestSafeZoneThreatRules);
            Run("Safe zone feature gates default on and stay beneath the safe-zone default", TestSafeZoneFeatureGateRules);
            Run("Safe zone feature UI visibility and release rules", TestSafeZoneFeatureUiAndReleaseRules);
            Run("Safe zone switches: module and functions default enabled", TestSafeZoneSwitchesDefaultEnabled);
            Run("Safe zone switches: disabling module cascades dependents first", TestSafeZoneSwitchesDisableModuleCascades);
            Run("Safe zone switches: enable refused while dependency disabled", TestSafeZoneSwitchesEnableGuard);
            Run("Safe zone scope control resolves linked and override states and labels", TestSafeZoneScopeControlRules);
            Run("Safe zone scope picker omits source heirs and keeps reset actions", TestSafeZoneScopeMenuEntries);
            Run("Safe zone scope reset options cover all pawns and maps layers", TestSafeZoneScopeResetOptionSet);
            Run("Safe zone edit scope edits shared config while linked and isolates unlinked maps", TestSafeZoneEditScope);
            Run("Safe zone follow map view moves only when enabled and panel map differs", TestSafeZoneFollowMapView);
            Run("Safe zone enabled switch follows the same uniform inheritance scope", TestSafeZoneSwitchScopeRules);
            Run("Pawn zone switches mirror per-map overrides and toggle modes", TestPawnZoneSwitchRules);
            Run("Safe zone candidate names aggregate deduped across maps with map details", TestSafeZoneAggregatedCandidates);
            Run("Safe zone names normalize trims dedupes caps and canonicalizes Home", TestSafeZoneKeyNormalization);
            Run("Safe zone name resolution matches area labels trimmed case-insensitively", TestSafeZoneNameResolution);
            Run("Safe zone rename follows a renamed area name", TestSafeZoneRenameName);
            Run("Safe zone toggle removes present names and adds missing names up to five", TestSafeZoneToggle);

            if (failures > 0)
            {
                Console.WriteLine(failures + " test(s) failed.");
                return 1;
            }
            Console.WriteLine("All Abysmal Security tests passed.");
            return 0;
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
            }
            catch (Exception exception)
            {
                failures++;
                Console.WriteLine("FAIL " + name + ": " + exception.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception(message);
            }
        }

        private static void AssertEqual(string expected, string actual)
        {
            AssertEqual(expected, actual, false);
        }

        private static void AssertEqual(string expected, string actual, bool ignoreCase)
        {
            StringComparison comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            if (!string.Equals(expected, actual, comparison))
            {
                throw new Exception("Expected '" + expected + "' but got '" + actual + "'");
            }
        }

        private static void AssertEqual(int expected, int actual)
        {
            if (expected != actual)
            {
                throw new Exception("Expected " + expected + " but got " + actual + ".");
            }
        }

        private static void AssertEqualFloat(float expected, float actual)
        {
            if (Math.Abs(expected - actual) > 0.001f)
            {
                throw new Exception("Expected " + expected + " but got " + actual + ".");
            }
        }

        private static void AssertSequence(IEnumerable<string> expected, IEnumerable<string> actual)
        {
            string[] expectedArray = expected.ToArray();
            string[] actualArray = actual.ToArray();
            if (!expectedArray.SequenceEqual(actualArray, StringComparer.Ordinal))
            {
                throw new Exception("Expected [" + string.Join(", ", expectedArray) + "] but got [" + string.Join(", ", actualArray) + "].");
            }
        }

        private static string RepoRoot()
        {
            if (repoRoot != null)
            {
                return repoRoot;
            }
            string[] markers =
            {
                Path.Combine("About", "About.xml"),
                Path.Combine("odd", "tasks", "workspace-scaffold.md"),
                ".git"
            };
            foreach (string start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                DirectoryInfo dir = new DirectoryInfo(start);
                while (dir != null)
                {
                    foreach (string marker in markers)
                    {
                        string candidate = Path.Combine(dir.FullName, marker);
                        if (File.Exists(candidate) || Directory.Exists(candidate))
                        {
                            repoRoot = dir.FullName;
                            return repoRoot;
                        }
                    }
                    dir = dir.Parent;
                }
            }
            throw new Exception("Could not find workspace root from " + AppContext.BaseDirectory
                + " or " + Directory.GetCurrentDirectory());
        }

        private static string ElementValue(XElement parent, string localName)
        {
            XElement element = parent.Elements().FirstOrDefault(e => e.Name.LocalName == localName);
            return element == null ? null : element.Value.Trim();
        }

        private static string ChildValue(XElement parent, string localName)
        {
            return ElementValue(parent, localName);
        }

        private static string FirstDescendantValue(XDocument doc, string localName)
        {
            XElement element = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == localName);
            return element == null ? null : element.Value.Trim();
        }

        private static void CollectFiles(string directory, string pattern, List<string> results)
        {
            results.AddRange(Directory.GetFiles(directory, pattern));
            foreach (string child in Directory.GetDirectories(directory))
            {
                string name = Path.GetFileName(child);
                if (string.Equals(name, "obj", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, "bin", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                CollectFiles(child, pattern, results);
            }
        }

        private static string StripXmlComments(string source)
        {
            return Regex.Replace(source, "<!--.*?-->", "", RegexOptions.Singleline);
        }

        private static string StripComments(string source)
        {
            StringBuilder builder = new StringBuilder(source.Length);
            int i = 0;
            while (i < source.Length)
            {
                char c = source[i];
                char next = i + 1 < source.Length ? source[i + 1] : '\0';
                if (c == '/' && next == '/')
                {
                    while (i < source.Length && source[i] != '\n')
                    {
                        i++;
                    }
                    continue;
                }
                if (c == '/' && next == '*')
                {
                    i += 2;
                    while (i < source.Length && !(source[i] == '*' && i + 1 < source.Length && source[i + 1] == '/'))
                    {
                        i++;
                    }
                    if (i < source.Length)
                    {
                        i += 2;
                    }
                    builder.Append(' ');
                    continue;
                }
                if (c == '"')
                {
                    builder.Append(c);
                    i++;
                    while (i < source.Length)
                    {
                        builder.Append(source[i]);
                        if (source[i] == '\\' && i + 1 < source.Length)
                        {
                            i++;
                            builder.Append(source[i]);
                            i++;
                            continue;
                        }
                        if (source[i] == '"')
                        {
                            i++;
                            break;
                        }
                        i++;
                    }
                    continue;
                }
                builder.Append(c);
                i++;
            }
            return builder.ToString();
        }

        private static string FindForbiddenToken(string source)
        {
            string stripped = StripComments(source);
            Match match = Regex.Match(stripped, @"\b(Verse|RimWorld|UnityEngine)\b");
            return match.Success ? match.Value : null;
        }

        private static void TestContractAboutIdentityAndDependency()
        {
            string rootDir = RepoRoot();
            string path = Path.Combine(rootDir, "About", "About.xml");
            Assert(File.Exists(path), "About/About.xml missing: " + path);
            XDocument doc = XDocument.Parse(File.ReadAllText(path));
            XElement root = doc.Root;
            Assert(root != null, "About.xml has no root element");

            AssertEqual("Abysmal Security", ElementValue(root, "name"));
            AssertEqual("Abysmal683", ElementValue(root, "author"));
            AssertEqual("Abysmal683.AbysmalSecurity", ElementValue(root, "packageId"));
            AssertEqual("0.1.0", ElementValue(root, "modVersion"));
            Assert(ElementValue(root, "url") == null,
                "About.xml must not declare a repository <url> yet (no Workshop page is published)");

            XElement versions = root.Elements().FirstOrDefault(e => e.Name.LocalName == "supportedVersions");
            Assert(versions != null, "supportedVersions missing");
            List<string> supported = versions.Elements()
                .Where(e => e.Name.LocalName == "li")
                .Select(e => e.Value.Trim())
                .ToList();
            Assert(supported.Contains("1.7"), "supportedVersions must include 1.7");

            Assert(!File.Exists(Path.Combine(rootDir, "PublishedFileId.txt")),
                "PublishedFileId.txt must not exist (mod is not published)");
            Assert(!File.Exists(Path.Combine(rootDir, "About", "PublishedFileId.txt")),
                "About/PublishedFileId.txt must not exist (mod is not published)");

            XElement dependencies = root.Elements().FirstOrDefault(e => e.Name.LocalName == "modDependencies");
            Assert(dependencies != null, "modDependencies missing");
            List<XElement> dependencyEntries = dependencies.Elements()
                .Where(e => e.Name.LocalName == "li")
                .ToList();
            XElement framework = dependencyEntries.FirstOrDefault(
                e => ElementValue(e, "packageId") == "Abysmal683.AbysmalFramework");
            Assert(framework != null, "modDependencies must include Abysmal683.AbysmalFramework");
            AssertEqual("Abysmal Framework", ElementValue(framework, "displayName"));
            AssertEqual("steam://url/CommunityFilePage/3865877972",
                ElementValue(framework, "steamWorkshopUrl"));
            AssertEqual("https://github.com/Abysmal683/AbysmalFramework",
                ElementValue(framework, "downloadUrl"));
            Assert(dependencyEntries.All(e => ElementValue(e, "packageId") != "brrainz.harmony"),
                "modDependencies must not include Harmony until Harmony is used");

            XElement loadAfter = root.Elements().FirstOrDefault(e => e.Name.LocalName == "loadAfter");
            Assert(loadAfter != null, "loadAfter missing");
            List<string> after = loadAfter.Elements()
                .Where(e => e.Name.LocalName == "li")
                .Select(e => e.Value.Trim())
                .ToList();
            Assert(after.Contains("Abysmal683.AbysmalFramework"),
                "loadAfter must include Abysmal683.AbysmalFramework");
            Assert(after.Contains("Ludeon.RimWorld"), "loadAfter must include Ludeon.RimWorld");
            Assert(!after.Contains("brrainz.harmony"),
                "loadAfter must not include Harmony until Harmony is used");
        }

        private static void TestContractCorePurity()
        {
            string coreDir = Path.Combine(RepoRoot(), "Source", "Abysmal.Security.Core");
            Assert(Directory.Exists(coreDir), "Source/Abysmal.Security.Core missing: " + coreDir);
            string csprojPath = Path.Combine(coreDir, "Abysmal.Security.Core.csproj");
            Assert(File.Exists(csprojPath), "Core csproj missing: " + csprojPath);

            string csprojText = File.ReadAllText(csprojPath);
            XDocument csproj = XDocument.Parse(csprojText);
            AssertEqual("net10.0", FirstDescendantValue(csproj, "TargetFramework"));
            List<XElement> references = csproj.Descendants()
                .Where(e => e.Name.LocalName == "Reference" || e.Name.LocalName == "PackageReference")
                .ToList();
            Assert(references.Count == 0,
                "Core csproj must not declare Reference or PackageReference entries");
            string csprojToken = FindForbiddenToken(StripXmlComments(csprojText));
            Assert(csprojToken == null,
                "Core csproj references forbidden token '" + csprojToken + "'");

            List<string> sourceFiles = new List<string>();
            CollectFiles(coreDir, "*.cs", sourceFiles);
            foreach (string file in sourceFiles)
            {
                string token = FindForbiddenToken(File.ReadAllText(file));
                Assert(token == null, Path.GetFileName(file) + " references forbidden token '" + token + "'");
            }

            AssertEqual("Verse", FindForbiddenToken("using Verse;\ninternal sealed class X { }"));
            AssertEqual("RimWorld", FindForbiddenToken("using RimWorld;\ninternal sealed class X { }"));
            AssertEqual("UnityEngine", FindForbiddenToken("internal sealed class X { UnityEngine.Vector2 v; }"));
            Assert(FindForbiddenToken("/// <summary>stays independent from UnityEngine.</summary>\ninternal sealed class X { }")
                == null, "XML doc comments are tolerated");
            Assert(FindForbiddenToken("// Verse.RimWorld note\n/* UnityEngine.Vector2 */\ninternal sealed class X { }")
                == null, "line and block comments are tolerated");
        }

        private static List<string> CollectLocalizationErrors(string file, out List<string> keys)
        {
            List<string> errors = new List<string>();
            keys = new List<string>();
            byte[] bytes = File.ReadAllBytes(file);
            bool hasUtf16Bom = bytes.Length >= 2
                && ((bytes[0] == 0xFF && bytes[1] == 0xFE) || (bytes[0] == 0xFE && bytes[1] == 0xFF));
            if (hasUtf16Bom)
            {
                errors.Add("file has a UTF-16 BOM despite UTF-8 declaration");
            }

            string text;
            try
            {
                text = new UTF8Encoding(false, true).GetString(bytes);
            }
            catch (Exception)
            {
                errors.Add("file is not valid UTF-8");
                return errors;
            }
            if (text.Length > 0 && text[0] == '\uFEFF')
            {
                text = text.Substring(1);
            }

            string head = text.Substring(0, Math.Min(200, text.Length));
            Match declaration = Regex.Match(head, @"encoding\s*=\s*[""']([^""']+)[""']");
            if (!declaration.Success)
            {
                errors.Add("missing XML encoding declaration");
            }
            else if (!string.Equals(declaration.Groups[1].Value.Trim(), "utf-8", StringComparison.OrdinalIgnoreCase))
            {
                errors.Add("encoding declaration must be utf-8 but was '"
                    + declaration.Groups[1].Value + "'");
            }

            XDocument doc;
            try
            {
                doc = XDocument.Parse(text);
            }
            catch (Exception exception)
            {
                errors.Add("invalid XML: " + exception.Message);
                return errors;
            }
            XElement root = doc.Root;
            if (root == null || root.Name.LocalName != "LanguageData")
            {
                errors.Add("missing LanguageData root");
                return errors;
            }
            foreach (XElement entry in root.Elements())
            {
                string key = entry.Name.LocalName;
                keys.Add(key);
                if (string.IsNullOrWhiteSpace(entry.Value))
                {
                    errors.Add("empty value for " + key);
                }
                if (!key.StartsWith("Abysmal.Security.", StringComparison.Ordinal))
                {
                    errors.Add("key outside Abysmal.Security.* prefix: " + key);
                }
            }
            foreach (IGrouping<string, string> group in keys.GroupBy(k => k))
            {
                if (group.Count() > 1)
                {
                    errors.Add("duplicate key " + group.Key + " x" + group.Count());
                }
            }
            return errors;
        }

        private static void TestContractLocalizationParity()
        {
            string[] languages = { "English", "Spanish", "SpanishLatin" };
            Dictionary<string, List<string>> keysByLanguage = new Dictionary<string, List<string>>();
            foreach (string language in languages)
            {
                string path = Path.Combine(RepoRoot(), "Languages", language, "Keyed", "Abysmal.Security.xml");
                Assert(File.Exists(path), "localization file missing: " + path);
                List<string> keys;
                List<string> errors = CollectLocalizationErrors(path, out keys);
                Assert(errors.Count == 0, language + ": " + string.Join("; ", errors));
                Assert(keys.Count > 0, language + " keyed file has no keys");
                keysByLanguage[language] = keys.OrderBy(k => k, StringComparer.Ordinal).ToList();
            }

            List<string> englishKeys = keysByLanguage["English"];
            foreach (string language in languages)
            {
                if (string.Equals(language, "English", StringComparison.Ordinal))
                {
                    continue;
                }
                List<string> languageKeys = keysByLanguage[language];
                Assert(englishKeys.SequenceEqual(languageKeys),
                    language + " keys do not match English key set");
            }
        }

        private static void TestContractFrameworkNotBundled()
        {
            string bundled = Path.Combine(RepoRoot(), "Assemblies", "Abysmal.Framework.dll");
            Assert(!File.Exists(bundled),
                "Assemblies/Abysmal.Framework.dll must not be bundled in this workspace: " + bundled);
        }

        private static void TestContractFrameworkReference()
        {
            string rootDir = RepoRoot();
            string mainPath = Path.Combine(rootDir, "Source", "Abysmal.Security", "Abysmal.Security.csproj");
            Assert(File.Exists(mainPath), "Abysmal.Security.csproj missing: " + mainPath);
            string mainText = File.ReadAllText(mainPath);
            XDocument main = XDocument.Parse(mainText);
            AssertEqual("net10.0", FirstDescendantValue(main, "TargetFramework"));

            List<XElement> references = main.Descendants()
                .Where(e => e.Name.LocalName == "Reference")
                .ToList();
            XElement frameworkReference = references.FirstOrDefault(
                e => e.Attribute("Include") != null && e.Attribute("Include").Value == "Abysmal.Framework");
            Assert(frameworkReference != null,
                "Abysmal.Security.csproj must reference Abysmal.Framework");
            AssertEqual(@"..\..\..\AbysmalFramework\Assemblies\Abysmal.Framework.dll",
                ChildValue(frameworkReference, "HintPath"));
            AssertEqual("false", ChildValue(frameworkReference, "Private"), true);

            foreach (XElement reference in references)
            {
                string label = reference.Attribute("Include") == null
                    ? "<unnamed>"
                    : reference.Attribute("Include").Value;
                AssertEqual("false", ChildValue(reference, "Private"), true);
                Assert(ChildValue(reference, "Private") != null,
                    "reference " + label + " must declare <Private>false</Private>");
            }

            foreach (string required in new[] { "Assembly-CSharp", "RimWorld", "UnityStubs" })
            {
                XElement reference = references.FirstOrDefault(
                    e => e.Attribute("Include") != null && e.Attribute("Include").Value == required);
                Assert(reference != null, "Abysmal.Security.csproj must reference " + required);
                AssertEqual(@"$(RimWorldDir)\" + required + ".dll", ChildValue(reference, "HintPath"));
            }

            XElement coreReference = main.Descendants()
                .Where(e => e.Name.LocalName == "ProjectReference")
                .FirstOrDefault(e => e.Attribute("Include") != null
                    && e.Attribute("Include").Value.Replace('/', '\\')
                        .EndsWith(@"Abysmal.Security.Core\Abysmal.Security.Core.csproj", StringComparison.Ordinal));
            Assert(coreReference != null,
                "Abysmal.Security.csproj must reference the Core project via ProjectReference");

            foreach (XDocument project in new[] { main, XDocument.Parse(File.ReadAllText(
                Path.Combine(rootDir, "Source", "Abysmal.Security.Core", "Abysmal.Security.Core.csproj"))) })
            {
                AssertEqual(@"..\..\Assemblies", FirstDescendantValue(project, "OutputPath"));
                AssertEqual("false", FirstDescendantValue(project, "AppendTargetFrameworkToOutputPath"), true);
                AssertEqual("false", FirstDescendantValue(project, "GenerateDependencyFile"), true);
            }
        }

        private static void AssertThrows<T>(Action action, string expectedMessagePart) where T : Exception
        {
            try
            {
                action();
            }
            catch (T exception)
            {
                Assert(exception.Message.Contains(expectedMessagePart, StringComparison.Ordinal),
                    "Expected message containing '" + expectedMessagePart + "' but got '" + exception.Message + "'");
                return;
            }
            catch (Exception exception)
            {
                throw new Exception("Expected " + typeof(T).Name + " but got " + exception.GetType().Name
                    + ": " + exception.Message);
            }
            throw new Exception("Expected " + typeof(T).Name + " but no exception was thrown");
        }

        private static void TestSwitchesDefaultEnabled()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Module, "safe-zones");
            graph.Register(SwitchNodeKind.Function, "safe-zone-assign", "safe-zones");
            graph.Validate();
            Assert(graph.IsEnabled("safe-zones"), "module must default to enabled");
            Assert(graph.IsEnabled("safe-zone-assign"), "function must default to enabled");
            Assert(graph.EffectiveEnabled("safe-zones"), "module must be effectively enabled");
            Assert(graph.EffectiveEnabled("safe-zone-assign"), "function must be effectively enabled");
        }

        private static void TestSwitchesDisableCascadesDependentsFirst()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Function, "a", "b");
            graph.Register(SwitchNodeKind.Function, "b", "c");
            graph.Register(SwitchNodeKind.Module, "c");
            IReadOnlyList<string> disabled = graph.Disable("c");
            AssertEqual("a, b, c", string.Join(", ", disabled));
            Assert(!graph.IsEnabled("a"), "dependent a must be disabled");
            Assert(!graph.IsEnabled("b"), "dependent b must be disabled");
            Assert(!graph.IsEnabled("c"), "dependency c must be disabled");
            Assert(!graph.EffectiveEnabled("a"), "dependent a must not be effectively enabled");
        }

        private static void TestSwitchesDisableAlreadyDisabledIsNoOp()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Function, "a", "b");
            graph.Register(SwitchNodeKind.Module, "b");
            IReadOnlyList<string> first = graph.Disable("b");
            AssertEqual("a, b", string.Join(", ", first));
            IReadOnlyList<string> second = graph.Disable("b");
            Assert(second.Count == 0, "disabling an already-disabled node must return an empty list");
            IReadOnlyList<string> third = graph.Disable("a");
            Assert(third.Count == 0, "disabling an already-disabled dependent must return an empty list");
            Assert(!graph.IsEnabled("a") && !graph.IsEnabled("b"), "state must stay disabled");
        }

        private static void TestSwitchesEnableRefusedWhileDependencyDisabled()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Module, "base");
            graph.Register(SwitchNodeKind.Function, "feature", "base");
            IReadOnlyList<string> disabled = graph.Disable("base");
            AssertEqual("feature, base", string.Join(", ", disabled));
            EnableResult refused = graph.Enable("feature");
            Assert(!refused.Succeeded, "enable must be refused while dependency is disabled");
            AssertEqual("base", refused.BlockingDependencyId);
            Assert(!graph.IsEnabled("feature"), "refused enable must not change state");

            ModuleSwitchGraph multi = new ModuleSwitchGraph();
            multi.Register(SwitchNodeKind.Module, "first");
            multi.Register(SwitchNodeKind.Module, "second");
            multi.Register(SwitchNodeKind.Function, "dependent", "first", "second");
            multi.Disable("second");
            multi.Disable("first");
            EnableResult multiRefused = multi.Enable("dependent");
            Assert(!multiRefused.Succeeded, "enable must be refused while any dependency is disabled");
            AssertEqual("first", multiRefused.BlockingDependencyId);
            Assert(!multi.IsEnabled("dependent"), "refused enable must leave dependent disabled");
        }

        private static void TestSwitchesEnableSucceedsAfterDependencyEnabled()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Module, "base");
            graph.Register(SwitchNodeKind.Function, "feature", "base");
            graph.Register(SwitchNodeKind.Function, "detail", "feature");
            AssertEqual("detail, feature, base", string.Join(", ", graph.Disable("base")));
            EnableResult baseEnabled = graph.Enable("base");
            Assert(baseEnabled.Succeeded, "enabling the dependency must succeed");
            Assert(baseEnabled.BlockingDependencyId == null, "successful enable must not report a blocking dependency");
            Assert(graph.IsEnabled("base"), "base must be enabled");
            Assert(!graph.IsEnabled("feature"), "feature must stay disabled until enabled explicitly");
            Assert(!graph.IsEnabled("detail"), "detail must stay disabled");
            EnableResult featureEnabled = graph.Enable("feature");
            Assert(featureEnabled.Succeeded, "feature must be enabled once base is enabled");
            Assert(graph.IsEnabled("feature"), "feature must be enabled");
            Assert(!graph.IsEnabled("detail"), "dependent detail must stay disabled");
            EnableResult detailEnabled = graph.Enable("detail");
            Assert(detailEnabled.Succeeded, "detail must be enabled once feature is enabled");
            Assert(graph.IsEnabled("detail"), "detail must be enabled");
            Assert(graph.EffectiveEnabled("detail"), "detail must be effectively enabled");
        }

        private static void TestSwitchesSetEnabledConvenience()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Module, "b");
            graph.Register(SwitchNodeKind.Function, "a", "b");
            EnableResult disabledB = graph.SetEnabled("b", false);
            Assert(disabledB.Succeeded, "SetEnabled(false) must succeed");
            Assert(!graph.IsEnabled("a") && !graph.IsEnabled("b"), "SetEnabled(false) must cascade");
            EnableResult enabledA = graph.SetEnabled("a", true);
            Assert(!enabledA.Succeeded, "SetEnabled(true) must refuse while dependency is disabled");
            AssertEqual("b", enabledA.BlockingDependencyId);
            Assert(graph.SetEnabled("b", true).Succeeded, "SetEnabled(true) must enable the dependency");
            Assert(!graph.IsEnabled("a"), "SetEnabled(true) must not auto-enable dependents");
            Assert(graph.SetEnabled("a", true).Succeeded, "SetEnabled(true) must enable a node with enabled dependency");
            Assert(graph.IsEnabled("a"), "a must be enabled");
        }

        private static void TestSwitchesUnknownIdErrors()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Module, "known");
            AssertThrows<ArgumentException>(() => graph.IsEnabled("missing"), "Unknown node 'missing'");
            AssertThrows<ArgumentException>(() => graph.EffectiveEnabled("missing"), "Unknown node 'missing'");
            AssertThrows<ArgumentException>(() => { graph.Disable("missing"); }, "Unknown node 'missing'");
            AssertThrows<ArgumentException>(() => { graph.Enable("missing"); }, "Unknown node 'missing'");
            AssertThrows<ArgumentException>(() => { graph.SetEnabled("missing", false); }, "Unknown node 'missing'");
        }

        private static void TestSwitchesRejectsEmptyIds()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            AssertThrows<ArgumentException>(() => graph.Register(SwitchNodeKind.Module, ""), "Node id must not be empty");
            AssertThrows<ArgumentException>(() => graph.Register(SwitchNodeKind.Module, "   "), "Node id must not be empty");
            AssertThrows<ArgumentException>(() => graph.Register(SwitchNodeKind.Module, null), "Node id must not be empty");
            AssertThrows<ArgumentException>(
                () => graph.Register(SwitchNodeKind.Module, "a", new[] { "ok", "" }),
                "Dependency id must not be empty");
        }

        private static void TestSwitchesRejectsDuplicateId()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Module, "safe-zones");
            AssertThrows<InvalidOperationException>(
                () => graph.Register(SwitchNodeKind.Module, "safe-zones"),
                "already registered");
            AssertThrows<InvalidOperationException>(
                () => graph.Register(SwitchNodeKind.Function, "safe-zones"),
                "already registered");
            Assert(graph.IsEnabled("safe-zones"), "duplicate registration must not alter existing state");
        }

        private static void TestSwitchesRejectsUnknownDependency()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Function, "a", "missing");
            AssertThrows<InvalidOperationException>(() => graph.Validate(), "unknown node 'missing'");
            AssertThrows<InvalidOperationException>(() => graph.IsEnabled("a"), "unknown node 'missing'");

            ModuleSwitchGraph forward = new ModuleSwitchGraph();
            forward.Register(SwitchNodeKind.Function, "a", "b");
            forward.Register(SwitchNodeKind.Module, "b");
            forward.Validate();
            Assert(forward.IsEnabled("a") && forward.IsEnabled("b"),
                "forward dependency must validate once registered");
        }

        private static void TestSwitchesRejectsCycle()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Module, "a", "b");
            graph.Register(SwitchNodeKind.Function, "b", "a");
            AssertThrows<InvalidOperationException>(() => graph.Validate(), "a -> b -> a");
            AssertThrows<InvalidOperationException>(() => { graph.Disable("a"); }, "a -> b -> a");

            ModuleSwitchGraph self = new ModuleSwitchGraph();
            self.Register(SwitchNodeKind.Module, "loop", "loop");
            AssertThrows<InvalidOperationException>(() => self.Validate(), "loop -> loop");
        }

        private static void TestSwitchesDiamondDeterministicOrder()
        {
            ModuleSwitchGraph first = new ModuleSwitchGraph();
            first.Register(SwitchNodeKind.Function, "a", "b", "c");
            first.Register(SwitchNodeKind.Function, "b", "d");
            first.Register(SwitchNodeKind.Function, "c", "d");
            first.Register(SwitchNodeKind.Module, "d");
            AssertEqual("a, b, c, d", string.Join(", ", first.Disable("d")));

            ModuleSwitchGraph second = new ModuleSwitchGraph();
            second.Register(SwitchNodeKind.Function, "a", "b", "c");
            second.Register(SwitchNodeKind.Function, "c", "d");
            second.Register(SwitchNodeKind.Function, "b", "d");
            second.Register(SwitchNodeKind.Module, "d");
            AssertEqual("a, c, b, d", string.Join(", ", second.Disable("d")));
        }

        private static void TestSwitchesTransitiveChain()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            graph.Register(SwitchNodeKind.Module, "c");
            graph.Register(SwitchNodeKind.Module, "b", "c");
            graph.Register(SwitchNodeKind.Function, "a", "b");
            AssertEqual("a, b", string.Join(", ", graph.Disable("b")));
            Assert(graph.IsEnabled("c"), "dependency of a disabled node must stay enabled");
            Assert(graph.EffectiveEnabled("c"), "c must remain effectively enabled");
            Assert(!graph.IsEnabled("a") && !graph.IsEnabled("b"), "a and b must be disabled");
            EnableResult refused = graph.Enable("a");
            Assert(!refused.Succeeded, "a must not be enabled while b is disabled");
            AssertEqual("b", refused.BlockingDependencyId);
            Assert(graph.Enable("b").Succeeded, "b must be enabled while c is enabled");
            Assert(!graph.IsEnabled("a"), "enabling b must not auto-enable a");
            Assert(graph.Enable("a").Succeeded, "a must be enabled after b is enabled");
            AssertEqual("a, b, c", string.Join(", ", graph.Disable("c")));
        }

        private static void TestSafeZoneFeatureGateRules()
        {
            Assert(SafeZoneFeatureRules.DefaultZoneSystemEnabled,
                "The zones system defaults on");
            Assert(SafeZoneFeatureRules.DefaultSafeZoneModuleEnabled,
                "The safe-zone root switch defaults on");
            Assert(SafeZoneFeatureRules.ResolveZoneSystemEnabled(null),
                "Absent zoneSystemEnabled resolves on for backwards compatibility");
            Assert(SafeZoneFeatureRules.ResolveZoneSystemEnabled(true),
                "Stored zoneSystemEnabled true stays on");
            Assert(!SafeZoneFeatureRules.ResolveZoneSystemEnabled(false),
                "Stored zoneSystemEnabled false turns the system off");
            Assert(SafeZoneFeatureRules.ResolveSafeZoneModuleEnabled(null),
                "Absent safeZoneModuleEnabled resolves on for backwards compatibility");
            Assert(SafeZoneFeatureRules.ResolveSafeZoneModuleEnabled(true),
                "Stored safeZoneModuleEnabled true stays on");
            Assert(!SafeZoneFeatureRules.ResolveSafeZoneModuleEnabled(false),
                "Stored safeZoneModuleEnabled false turns the submodule off");
            Assert(SafeZoneFeatureRules.ResolveSafeZoneFeatureEnabled(null, null),
                "Absent root switches resolve the safe-zone feature on");
            Assert(SafeZoneFeatureRules.IsSafeZoneFeatureEnabled(true, true),
                "Safe-zone feature requires both roots on and is on when both are");
            Assert(!SafeZoneFeatureRules.IsSafeZoneFeatureEnabled(true, false),
                "Safe-zone root off disables the feature while zones stay on");
            Assert(!SafeZoneFeatureRules.IsSafeZoneFeatureEnabled(false, true),
                "Zones system off disables the safe-zone feature");
            Assert(!SafeZoneFeatureRules.ResolveSafeZoneFeatureEnabled(false, true),
                "Stored zones off beats safe-zone module on");
            bool explicitOn = SafeZoneRules.IsEnabled(false,
                SafeZoneEnabledOverride.On);
            Assert(explicitOn,
                "The existing safe-zone default/override chain can enable on its own");
            Assert(SafeZoneFeatureRules.IsSafeZoneEnabled(true, true, explicitOn),
                "Both root gates on keep the existing safe-zone chain effective");
            Assert(!SafeZoneFeatureRules.IsSafeZoneEnabled(false, true, explicitOn),
                "Zones system off beats a per-pawn explicit On");
            Assert(!SafeZoneFeatureRules.IsSafeZoneEnabled(true, false, explicitOn),
                "Safe-zone root off beats a per-pawn explicit On");
            Assert(!SafeZoneFeatureRules.IsSafeZoneEnabled(true, true,
                    SafeZoneRules.IsEnabled(false, SafeZoneEnabledOverride.Inherit)),
                "The inheriting default stays beneath the root gates");
        }

        private static void TestSafeZoneFeatureUiAndReleaseRules()
        {
            Assert(SafeZoneFeatureRules.ShowSafeZoneUi(true, true),
                "Safe-zone UI shows only while both roots are on");
            Assert(!SafeZoneFeatureRules.ShowSafeZoneUi(true, false),
                "Safe-zone root off hides safe-zone UI while normal zones stay");
            Assert(!SafeZoneFeatureRules.ShowSafeZoneUi(false, true),
                "Zones off hides safe-zone UI");
            Assert(SafeZoneFeatureRules.ShouldApplySafeZone(true, true),
                "Safe zones apply only while both roots are on");
            Assert(!SafeZoneFeatureRules.ShouldApplySafeZone(true, false),
                "Safe-zone root off suspends safe-zone application");
            Assert(!SafeZoneFeatureRules.ShouldApplySafeZone(false, true),
                "Zones off suspends safe-zone application");
            Assert(SafeZoneFeatureRules.ShouldReleaseSafeZone(true, false),
                "Safe-zone root off releases active safe assignments");
            Assert(!SafeZoneFeatureRules.ShouldReleaseSafeZone(true, true),
                "Safe zones stay active while both roots are on");
            Assert(SafeZoneFeatureRules.ShouldReleaseSafeZoneRestriction(false, true,
                false), "An active safe memory is released when the feature is off");
            Assert(SafeZoneFeatureRules.ShouldReleaseSafeZoneRestriction(false, false,
                true), "A live safe-zone area is released when the feature is off");
            Assert(!SafeZoneFeatureRules.ShouldReleaseSafeZoneRestriction(false, false,
                false), "Unrelated live restrictions are not released");
            Assert(!SafeZoneFeatureRules.ShouldReleaseSafeZoneRestriction(true, true,
                true), "Nothing is released while the feature is on");
        }

        private static void TestSafeZoneSwitchesDefaultEnabled()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            SafeZoneSwitches.Register(graph);
            graph.Validate();
            Assert(graph.IsEnabled(SafeZoneSwitches.ModuleId),
                "safe-zone module defaults to enabled");
            Assert(graph.IsEnabled(SafeZoneSwitches.ThreatDetectionId),
                "threat detection defaults to enabled");
            Assert(graph.IsEnabled(SafeZoneSwitches.ThreatCacheId),
                "threat cache defaults to enabled");
            Assert(graph.IsEnabled(SafeZoneSwitches.TriggersId),
                "triggers default to enabled");
            Assert(graph.IsEnabled(SafeZoneSwitches.ResponseId),
                "response defaults to enabled");
            Assert(graph.IsEnabled(SafeZoneSwitches.RestoreId),
                "restore defaults to enabled");
            Assert(graph.EffectiveEnabled(SafeZoneSwitches.ResponseId),
                "response is effectively enabled");
        }

        private static void TestSafeZoneSwitchesDisableModuleCascades()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            SafeZoneSwitches.Register(graph);
            IReadOnlyList<string> disabled = graph.Disable(SafeZoneSwitches.ModuleId);
            AssertEqual(
                "safe-zones.threat-cache, safe-zones.response, safe-zones.threat-detection, safe-zones.triggers, safe-zones.restore, safe-zones",
                string.Join(", ", disabled));
            Assert(!graph.IsEnabled(SafeZoneSwitches.ModuleId),
                "module must be disabled");
            Assert(!graph.EffectiveEnabled(SafeZoneSwitches.ThreatDetectionId),
                "threat detection must not be effectively enabled");
            Assert(!graph.EffectiveEnabled(SafeZoneSwitches.ThreatCacheId),
                "threat cache must not be effectively enabled");
            Assert(!graph.EffectiveEnabled(SafeZoneSwitches.TriggersId),
                "triggers must not be effectively enabled");
            Assert(!graph.EffectiveEnabled(SafeZoneSwitches.ResponseId),
                "response must not be effectively enabled");
            Assert(!graph.EffectiveEnabled(SafeZoneSwitches.RestoreId),
                "restore must not be effectively enabled");

            ModuleSwitchGraph detection = new ModuleSwitchGraph();
            SafeZoneSwitches.Register(detection);
            IReadOnlyList<string> detectionDisabled = detection.Disable(
                SafeZoneSwitches.ThreatDetectionId);
            AssertEqual(
                "safe-zones.threat-cache, safe-zones.response, safe-zones.threat-detection",
                string.Join(", ", detectionDisabled));
            Assert(detection.IsEnabled(SafeZoneSwitches.ModuleId),
                "disabling threat detection keeps the module switch enabled");
            Assert(detection.IsEnabled(SafeZoneSwitches.TriggersId),
                "disabling threat detection keeps triggers enabled");
            Assert(!detection.IsEnabled(SafeZoneSwitches.ThreatCacheId),
                "threat cache depends on threat detection");
            Assert(!detection.IsEnabled(SafeZoneSwitches.ResponseId),
                "response depends on threat detection");
            Assert(detection.IsEnabled(SafeZoneSwitches.RestoreId),
                "restore stays independent of threat detection");
        }

        private static void TestSafeZoneSwitchesEnableGuard()
        {
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            SafeZoneSwitches.Register(graph);
            graph.Disable(SafeZoneSwitches.ModuleId);
            EnableResult refused = graph.Enable(SafeZoneSwitches.ThreatDetectionId);
            Assert(!refused.Succeeded,
                "enable must be refused while the module is disabled");
            AssertEqual(SafeZoneSwitches.ModuleId, refused.BlockingDependencyId);
            Assert(!graph.IsEnabled(SafeZoneSwitches.ThreatDetectionId),
                "refused enable must leave threat detection disabled");
            Assert(graph.Enable(SafeZoneSwitches.ModuleId).Succeeded,
                "enabling the module succeeds");
            Assert(!graph.IsEnabled(SafeZoneSwitches.ThreatDetectionId),
                "enabling the module must not auto-enable functions");
            Assert(graph.Enable(SafeZoneSwitches.ThreatDetectionId).Succeeded,
                "threat detection enables once the module is enabled");
            Assert(!graph.IsEnabled(SafeZoneSwitches.ThreatCacheId),
                "threat cache stays disabled until explicitly enabled");
            Assert(graph.Enable(SafeZoneSwitches.ThreatCacheId).Succeeded,
                "threat cache enables once threat detection is enabled");
            EnableResult responseRefused = graph.Enable(SafeZoneSwitches.ResponseId);
            Assert(!responseRefused.Succeeded,
                "response enable must be refused while triggers are disabled");
            AssertEqual(SafeZoneSwitches.TriggersId, responseRefused.BlockingDependencyId);
            Assert(graph.Enable(SafeZoneSwitches.TriggersId).Succeeded,
                "triggers enable once the module is enabled");
            Assert(graph.Enable(SafeZoneSwitches.ResponseId).Succeeded,
                "response enables once triggers and threat detection are enabled");
        }

        private static void TestZoneBindingUpsert()
        {
            List<ZoneBinding> bindings = new List<ZoneBinding>
            {
                new ZoneBinding { MapUniqueId = 1, AreaId = 10, AreaUniqueId = "A10", AreaLabel = "Old" },
                new ZoneBinding { MapUniqueId = 1, AreaId = 11, AreaUniqueId = "A11", AreaLabel = "Duplicate" },
                new ZoneBinding { MapUniqueId = 2, AreaId = 20, AreaUniqueId = "A20", AreaLabel = "Keep" }
            };
            List<ZoneBinding> updated = SafeZoneBindings.UpsertBinding(
                bindings, 1, ZoneTarget.ForArea(12, "A12", "New"));
            AssertEqual(2, updated.Count);
            ZoneBinding map1 = SafeZoneBindings.FindBinding(updated, 1);
            Assert(map1 != null && map1.AreaId == 12 && map1.AreaUniqueId == "A12"
                && map1.AreaLabel == "New" && !map1.Unrestricted, "Map 1 binding is replaced with the target");
            ZoneBinding map2 = SafeZoneBindings.FindBinding(updated, 2);
            Assert(map2 != null && map2.AreaId == 20 && map2.AreaUniqueId == "A20",
                "Other map binding is preserved");
            ZoneBinding original = SafeZoneBindings.FindBinding(bindings, 1);
            Assert(original != null && original.AreaId == 10, "Input bindings are not mutated");

            List<ZoneBinding> cleared = SafeZoneBindings.UpsertBinding(updated, 1, ZoneTarget.UnrestrictedTarget);
            ZoneBinding clearedMap = SafeZoneBindings.FindBinding(cleared, 1);
            Assert(clearedMap != null && clearedMap.Unrestricted && clearedMap.AreaId == 0
                && clearedMap.AreaUniqueId == "" && clearedMap.AreaLabel == "",
                "Unrestricted target clears area fields");
            Assert(SafeZoneBindings.FindBinding(cleared, 2) != null, "Other map survives unrestricted");

            List<ZoneBinding> single = SafeZoneBindings.UpsertBinding(null, 5, ZoneTarget.UnrestrictedTarget);
            AssertEqual(1, single.Count);
            Assert(SafeZoneBindings.FindBinding(single, 5) != null, "Null list is treated as empty");
        }

        private static void TestZoneBindingMapZero()
        {
            List<ZoneBinding> bindings = new List<ZoneBinding>
            {
                new ZoneBinding
                {
                    MapUniqueId = 0,
                    AreaId = 10,
                    AreaUniqueId = "A10",
                    AreaLabel = "Barn",
                    ZoneKey = "Barn"
                },
                new ZoneBinding
                {
                    MapUniqueId = 1,
                    AreaId = 20,
                    AreaUniqueId = "A20",
                    AreaLabel = "Docs",
                    ZoneKey = "Docs"
                }
            };
            List<ZoneBinding> updated = SafeZoneBindings.UpsertBinding(
                bindings, 0, ZoneTarget.ForArea(12, "A12", "New"));
            AssertEqual(2, updated.Count);
            ZoneBinding map0 = SafeZoneBindings.FindBinding(updated, 0);
            Assert(map0 != null && map0.MapUniqueId == 0 && map0.AreaId == 12
                    && map0.AreaUniqueId == "A12" && map0.AreaLabel == "New"
                    && !map0.Unrestricted,
                "Map 0 binding is replaced with the target");
            ZoneBinding map1 = SafeZoneBindings.FindBinding(updated, 1);
            Assert(map1 != null && map1.MapUniqueId == 1 && map1.AreaId == 20,
                "Other map binding is preserved when upserting map 0");
            Assert(SafeZoneBindings.FindBinding(bindings, 0)!.AreaId == 10,
                "Input map 0 binding is not mutated");

            List<ZoneBinding> cleared = SafeZoneBindings.UpsertBinding(
                updated, 0, ZoneTarget.UnrestrictedTarget);
            ZoneBinding clearedMap0 = SafeZoneBindings.FindBinding(cleared, 0);
            Assert(clearedMap0 != null && clearedMap0.Unrestricted
                    && clearedMap0.AreaId == 0 && clearedMap0.AreaLabel == "",
                "Map 0 binding can be cleared to Unrestricted");
            Assert(SafeZoneBindings.FindBinding(cleared, 1) != null,
                "Map 1 survives clearing map 0");

            List<ZoneBinding> none = SafeZoneBindings.UpsertBinding(
                updated, SafeZoneRules.UnsetMapUniqueId,
                ZoneTarget.ForArea(99, "A99", "Ignored"));
            AssertEqual(2, none.Count);
            Assert(SafeZoneBindings.FindBinding(none, SafeZoneRules.UnsetMapUniqueId) == null,
                "Unset map sentinel never stores a binding");

        }

        private static void TestSafeZoneWeights()
        {
            SafeZoneWeights defaults = SafeZoneWeights.Default;
            AssertEqual(40, defaults.Danger);
            AssertEqual(25, defaults.Temperature);
            AssertEqual(15, defaults.Environment);
            AssertEqual(20, defaults.Distance);
            AssertEqual(15, defaults.Comfort);
            AssertEqual(115, defaults.Total);
            SafeZoneWeights clamped = SafeZoneWeights.Clamped(-10, 140, 25, 99);
            AssertEqual(0, clamped.Danger);
            AssertEqual(100, clamped.Temperature);
            AssertEqual(25, clamped.Environment);
            AssertEqual(99, clamped.Distance);
            AssertEqual(15, clamped.Comfort);
            SafeZoneWeights clampedComfort = SafeZoneWeights.Clamped(10, 20, 30, 40, 150);
            AssertEqual(100, clampedComfort.Comfort);
            AssertEqual(0, SafeZoneWeights.Clamped(10, 20, 30, 40, -5).Comfort);
            AssertEqual(100, SafeZoneWeights.Clamp(100));
            AssertEqual(0, SafeZoneWeights.Clamp(-1));
        }

        private static void TestSafeZoneWeightedScore()
        {
            SafeZoneWeights weights = SafeZoneWeights.Default;
            AssertEqualFloat(1f, SafeZoneRules.WeightedScore(1f, 1f, 1f, 1f, weights));
            AssertEqualFloat(0.4f, SafeZoneRules.WeightedScore(1f, 0f, 0f, 0f, weights));
            AssertEqualFloat(0.6f, SafeZoneRules.WeightedScore(0f, 1f, 1f, 1f, weights));
            AssertEqualFloat(1f, SafeZoneRules.WeightedScore(2f, 2f, 2f, 2f, weights));
            AssertEqualFloat(0f, SafeZoneRules.WeightedScore(-1f, -1f, -1f, -1f, weights));
            SafeZoneWeights zero = new SafeZoneWeights { Danger = 0, Temperature = 0, Environment = 0, Distance = 0 };
            AssertEqualFloat(0f, SafeZoneRules.WeightedScore(1f, 1f, 1f, 1f, zero));
            SafeZoneCandidate candidate = new SafeZoneCandidate
            {
                Key = "docs",
                Danger = 1f,
                Temperature = 0f,
                Environment = 0f,
                Distance = 0f,
                Comfort = 1f,
                ExternalBonus = 0.2f
            };
            AssertEqualFloat(55f / 115f + 0.2f, SafeZoneRules.WeightedScore(candidate, weights));
            candidate.Comfort = 0f;
            AssertEqualFloat(40f / 115f + 0.2f, SafeZoneRules.WeightedScore(candidate, weights));
        }

        private static void TestSafeZoneComfortScore()
        {
            AssertEqualFloat(1f, SafeZoneRules.ComfortScore(120, 12, 24, 24, 6));
            AssertEqualFloat(0.5f, SafeZoneRules.ComfortScore(60, 6, 12, 12, 3));
            AssertEqualFloat(0.3f, SafeZoneRules.ComfortScore(120, 0, 0, 0, 0));
            AssertEqualFloat(0.15f, SafeZoneRules.ComfortScore(60, 0, 0, 0, 0));
            AssertEqualFloat(0f, SafeZoneRules.ComfortScore(-1, -1, -1, -1, -1));
            Assert(SafeZoneRules.ComfortScore(240, 0, 0, 0, 0)
                    >= SafeZoneRules.ComfortScore(60, 0, 0, 0, 0),
                "A bigger area never scores lower than a smaller one");
            Assert(SafeZoneRules.ComfortScore(60, 6, 12, 12, 3)
                    > SafeZoneRules.ComfortScore(60, 0, 0, 0, 0),
                "More contents raise the comfort score of an equal area");
            AssertEqualFloat(0f, SafeZoneRules.FoodScore(0));
            AssertEqualFloat(0.5f, SafeZoneRules.FoodScore(12));
            AssertEqualFloat(1f, SafeZoneRules.FoodScore(24));
            AssertEqualFloat(1f, SafeZoneRules.FoodScore(99));
            AssertEqualFloat(0f, SafeZoneRules.FoodScore(-1));
            AssertEqualFloat(0f, SafeZoneRules.FoodScore(12, 0f));

            SafeZoneWeights defaults = SafeZoneWeights.Default;
            AssertEqualFloat(1f, SafeZoneRules.WeightedScore(1f, 1f, 1f, 1f, 1f, defaults));
            AssertEqualFloat(40f / 115f,
                SafeZoneRules.WeightedScore(1f, 0f, 0f, 0f, 0f, defaults));
            AssertEqualFloat(15f / 115f,
                SafeZoneRules.WeightedScore(0f, 0f, 0f, 0f, 1f, defaults));
            SafeZoneWeights comfortOnly = new SafeZoneWeights
            {
                Danger = 0, Temperature = 0, Environment = 0, Distance = 0, Comfort = 100
            };
            AssertEqualFloat(0.5f,
                SafeZoneRules.WeightedScore(0f, 0f, 0f, 0f, 0.5f, comfortOnly));
            SafeZoneWeights zero = new SafeZoneWeights
            {
                Danger = 0, Temperature = 0, Environment = 0, Distance = 0, Comfort = 0
            };
            AssertEqualFloat(0f, SafeZoneRules.WeightedScore(1f, 1f, 1f, 1f, 1f, zero));
        }

        private static void TestSafeZoneComfortTieBreak()
        {
            SafeZoneWeights scoreOnly = new SafeZoneWeights
            {
                Danger = 100, Temperature = 0, Environment = 0, Distance = 0, Comfort = 0
            };
            SafeZoneCandidate less = SafeCandidate("less", 1f, 1f, 1f, 1f);
            less.Comfort = 0.2f;
            less.Food = 0f;
            SafeZoneCandidate richer = SafeCandidate("richer", 1f, 1f, 1f, 1f);
            richer.Comfort = 0.8f;
            richer.Food = 0.1f;
            SafeZoneDecision decision = SafeZoneRules.Select(null,
                new[] { less, richer }, scoreOnly);
            AssertEqual("richer", decision.Key);
            Assert(decision.HasSelection, "Richer area breaks an equal-distance tie");

            SafeZoneCandidate lean = SafeCandidate("lean", 1f, 1f, 1f, 1f);
            lean.Comfort = 0.5f;
            lean.Food = 0.2f;
            SafeZoneCandidate foodie = SafeCandidate("foodie", 1f, 1f, 1f, 1f);
            foodie.Comfort = 0.5f;
            foodie.Food = 0.9f;
            SafeZoneDecision food = SafeZoneRules.Select(null,
                new[] { lean, foodie }, scoreOnly);
            AssertEqual("foodie", food.Key);
            Assert(food.HasSelection, "Food breaks a richness tie");

            // S43: food outranks comfort on an equal-score tie.
            SafeZoneCandidate comfortHeavy = SafeCandidate("comfortHeavy", 1f, 1f, 1f, 1f);
            comfortHeavy.Comfort = 0.9f;
            comfortHeavy.Food = 0.1f;
            SafeZoneCandidate foodHeavy = SafeCandidate("foodHeavy", 1f, 1f, 1f, 1f);
            foodHeavy.Comfort = 0.1f;
            foodHeavy.Food = 0.9f;
            SafeZoneDecision foodFirst = SafeZoneRules.Select(null,
                new[] { comfortHeavy, foodHeavy }, scoreOnly);
            AssertEqual("foodHeavy", foodFirst.Key);
            Assert(foodFirst.HasSelection,
                "Food breaks an equal-score tie before comfort");

            SafeZoneCandidate comfortA = SafeCandidate("comfortA", 1f, 1f, 1f, 1f);
            comfortA.Comfort = 0.8f;
            comfortA.Food = 0.5f;
            SafeZoneCandidate comfortB = SafeCandidate("comfortB", 1f, 1f, 1f, 1f);
            comfortB.Comfort = 0.2f;
            comfortB.Food = 0.5f;
            SafeZoneDecision comfortSecond = SafeZoneRules.Select(null,
                new[] { comfortB, comfortA }, scoreOnly);
            AssertEqual("comfortA", comfortSecond.Key);
            Assert(comfortSecond.HasSelection,
                "Comfort breaks a food tie before list order");

            SafeZoneCandidate first = SafeCandidate("first", 1f, 1f, 1f, 1f);
            first.Comfort = 0.5f;
            first.Food = 0.5f;
            SafeZoneCandidate second = SafeCandidate("second", 1f, 1f, 1f, 1f);
            second.Comfort = 0.5f;
            second.Food = 0.5f;
            SafeZoneDecision order = SafeZoneRules.Select(null,
                new[] { first, second }, scoreOnly);
            AssertEqual("first", order.Key);
            Assert(order.HasSelection, "Fully equal candidates keep list order");
        }

        private static void TestSafeZoneEnemyInsideRules()
        {
            SafeZoneCandidate enemy = SafeCandidate("enemy", 1f, 1f, 1f, 1f);
            enemy.Comfort = 1f;
            enemy.EnemyInside = true;
            SafeZoneCandidate safe = SafeCandidate("safe", 0.8f, 0.8f, 0.8f, 0.8f);
            safe.Comfort = 0.8f;
            AssertEqualFloat(0.25f,
                SafeZoneRules.WeightedScore(enemy, SafeZoneWeights.Default));
            Assert(!SafeZoneRules.IsSafe(enemy, SafeZoneWeights.Default),
                "An enemy inside disqualifies the area");
            Assert(SafeZoneRules.IsSafe(safe, SafeZoneWeights.Default),
                "A clear area with good components stays safe");
            SafeZoneDecision decision = SafeZoneRules.Select(null,
                new[] { enemy, safe }, SafeZoneWeights.Default);
            AssertEqual("safe", decision.Key);
            Assert(decision.Safe && !decision.Fallback,
                "Selection avoids an area with enemies inside");
            AssertEqualFloat(0.25f,
                SafeZoneRules.WeightedScore(1f, 1f, 1f, 1f, 1f,
                    SafeZoneWeights.Default, 0f, true));
        }

        private static void TestSafeZoneCalmRestoreRules()
        {
            Assert(!SafeZoneRules.IsCalmTransition(false, true, false),
                "An uninitialized map is not a calm transition");
            Assert(SafeZoneRules.IsCalmTransition(true, true, false),
                "Threat present dropping to zero is a calm transition");
            Assert(!SafeZoneRules.IsCalmTransition(true, true, true),
                "Ongoing threat is not a calm transition");
            Assert(!SafeZoneRules.IsCalmTransition(true, false, false),
                "Already calm is not a calm transition");
            Assert(!SafeZoneRules.IsCalmTransition(true, false, true),
                "Threat starting is not a calm transition");

            Assert(SafeZoneRules.ShouldRememberPreviousArea(false),
                "First safe assignment remembers the previous area");
            Assert(!SafeZoneRules.ShouldRememberPreviousArea(true),
                "Later safe assignments keep the original remembered area");
            Assert(SafeZoneRules.ShouldRestoreRememberedArea(true, false),
                "A remembered pawn restores on a calm map");
            Assert(!SafeZoneRules.ShouldRestoreRememberedArea(true, true),
                "A remembered pawn waits while a threat is present");
            Assert(!SafeZoneRules.ShouldRestoreRememberedArea(false, false),
                "A pawn without memory is not restored");

            Assert(SafeZoneRules.ResolveRestoreTarget(true, true)
                    == SafeZoneRestoreTarget.Area,
                "A live remembered area restores that area");
            Assert(SafeZoneRules.ResolveRestoreTarget(false, false)
                    == SafeZoneRestoreTarget.Unrestricted,
                "No previous area restores unrestricted");
            Assert(SafeZoneRules.ResolveRestoreTarget(true, false)
                    == SafeZoneRestoreTarget.MissingArea,
                "A deleted remembered area behaves like vanilla deletion");
        }

        private static void TestSafeZoneMasterSwitch()
        {
            Assert(!SafeZoneRules.IsEnabled(false),
                "Master switch off disables safe zones by default");
            Assert(SafeZoneRules.IsEnabled(true),
                "Master switch on enables safe zones");
            Assert(!SafeZoneRules.IsEnabled(true, false),
                "A future per-pawn off toggle disables the pawn");
            Assert(SafeZoneRules.IsEnabled(true, true),
                "Master and pawn enabled allow safe zones");
            Assert(!SafeZoneRules.IsEnabled(false, true),
                "Master off overrides an enabled pawn toggle");
            Assert(!SafeZoneRules.ShouldRestoreForDraft(false, true, true),
                "Master switch off blocks draft restore");
        }

        private static void TestSafeZoneEnabledOverrideRules()
        {
            Assert(SafeZoneRules.IsEnabled(true, SafeZoneEnabledOverride.Inherit),
                "Inherit defaults on when the global default is on");
            Assert(!SafeZoneRules.IsEnabled(false, SafeZoneEnabledOverride.Inherit),
                "Inherit follows the global default when it is off");
            Assert(SafeZoneRules.IsEnabled(false, SafeZoneEnabledOverride.On),
                "Explicit On enables even when the global default is off");
            Assert(!SafeZoneRules.IsEnabled(true, SafeZoneEnabledOverride.Off),
                "Explicit Off disables even when the global default is on");
            Assert(SafeZoneRules.IsEnabled(true, SafeZoneEnabledOverride.On),
                "Explicit On stays enabled when the global default is on");
            Assert(!SafeZoneRules.IsEnabled(false, SafeZoneEnabledOverride.Off),
                "Explicit Off stays disabled when the global default is off");
            Assert(SafeZoneRules.NormalizeEnabledOverride((SafeZoneEnabledOverride)99)
                    == SafeZoneEnabledOverride.Inherit,
                "Invalid override values normalize to Inherit");
            Assert(SafeZoneRules.NormalizeEnabledOverride(SafeZoneEnabledOverride.On)
                    == SafeZoneEnabledOverride.On,
                "Normalization keeps On");
            Assert(SafeZoneRules.NormalizeEnabledOverride(SafeZoneEnabledOverride.Off)
                    == SafeZoneEnabledOverride.Off,
                "Normalization keeps Off");
        }

        private static void TestSafeZoneOverridePersistence()
        {
            SafeZoneEnabledOverride on = SafeZoneEnabledOverride.On;
            SafeZoneEnabledOverride off = SafeZoneEnabledOverride.Off;
            Assert(SafeZoneRules.IsEnabled(true, on) && SafeZoneRules.IsEnabled(false, on),
                "Explicit On keeps its effective value when the global default toggles");
            Assert(!SafeZoneRules.IsEnabled(true, off) && !SafeZoneRules.IsEnabled(false, off),
                "Explicit Off keeps its effective value when the global default toggles");
            Assert(SafeZoneRules.IsEnabled(true, SafeZoneEnabledOverride.Inherit)
                    && !SafeZoneRules.IsEnabled(false, SafeZoneEnabledOverride.Inherit),
                "Inherit follows the global default across toggles");
            Assert(SafeZoneRules.NormalizeEnabledOverride(on) == on
                    && SafeZoneRules.NormalizeEnabledOverride(off) == off,
                "Explicit overrides are never rewritten by a global toggle");
        }

        private static void TestSafeZoneDraftRestoreRules()
        {
            Assert(SafeZoneRules.ShouldRestoreForDraft(true, true, true),
                "Drafted remembered pawn restores its pre-safe zone immediately");
            Assert(!SafeZoneRules.ShouldRestoreForDraft(true, false, true),
                "Undrafted pawn is not draft-restored");
            Assert(!SafeZoneRules.ShouldRestoreForDraft(true, true, false),
                "Pawn without remembered safe mode is not draft-restored");
            Assert(!SafeZoneRules.ShouldRestoreForDraft(false, true, true),
                "Master off blocks draft restore");
            Assert(SafeZoneRules.ShouldClearMemoryAfterRestore(false),
                "Calm restore clears the memory");
            Assert(!SafeZoneRules.ShouldClearMemoryAfterRestore(true),
                "Draft restore keeps the memory for undraft");            Assert(SafeZoneRules.ShouldReactivateAfterDraft(true, false, true, true),
                "Undraft re-evaluates safe mode when a threat is present");
            Assert(!SafeZoneRules.ShouldReactivateAfterDraft(false, false, true, true),
                "Master off blocks undraft reactivation");
            Assert(!SafeZoneRules.ShouldReactivateAfterDraft(true, true, true, true),
                "Drafted pawn does not reactivate");
            Assert(!SafeZoneRules.ShouldReactivateAfterDraft(true, false, false, true),
                "Pawn without memory does not reactivate");
            Assert(!SafeZoneRules.ShouldReactivateAfterDraft(true, false, true, false),
                "Calm map does not reactivate safe mode");
        }

        private static void TestSafeZoneScoreHelpers()
        {
            AssertEqualFloat(1f, SafeZoneRules.DangerScore(0f));
            AssertEqualFloat(0.5f, SafeZoneRules.DangerScore(SafeZoneRules.DefaultDangerCapacity * 0.5f));
            AssertEqualFloat(0f, SafeZoneRules.DangerScore(SafeZoneRules.DefaultDangerCapacity));
            AssertEqualFloat(0f, SafeZoneRules.DangerScore(float.NaN));
            AssertEqualFloat(1f, SafeZoneRules.TemperatureScore(20f, 16f, 26f));
            AssertEqualFloat(0.5f, SafeZoneRules.TemperatureScore(33.5f, 16f, 26f));
            AssertEqualFloat(0f, SafeZoneRules.TemperatureScore(41f, 16f, 26f));
            AssertEqualFloat(1f, SafeZoneRules.DistanceScore(0f));
            AssertEqualFloat(0.5f, SafeZoneRules.DistanceScore(30f));
            AssertEqualFloat(0f, SafeZoneRules.DistanceScore(60f));
            AssertEqualFloat(0f, SafeZoneRules.DistanceScore(60.1f));
            AssertEqualFloat(1f, SafeZoneRules.DistanceScore(0f, 10f));
            AssertEqualFloat(0f, SafeZoneRules.DistanceScore(10f, 10f));
            AssertEqualFloat(1f, SafeZoneRules.EnvironmentScore(1f, 1f, 1f));
            AssertEqualFloat(0.4f, SafeZoneRules.EnvironmentScore(1f, 0f, 0f));
        }

        private static SafeZoneCandidate SafeCandidate(string key, float danger, float temperature,
            float environment, float distance)
        {
            return new SafeZoneCandidate
            {
                Key = key,
                Danger = danger,
                Temperature = temperature,
                Environment = environment,
                Distance = distance
            };
        }

        private static void TestSafeZoneSelectionKeepsSafeCurrent()
        {
            List<SafeZoneCandidate> candidates = new List<SafeZoneCandidate>
            {
                SafeCandidate("home", 1f, 1f, 1f, 1f),
                SafeCandidate("other", 1f, 1f, 1f, 1f)
            };
            SafeZoneDecision decision = SafeZoneRules.Select("HOME", candidates, SafeZoneWeights.Default);
            Assert(decision.HasSelection, "Current safe zone is selected");
            AssertEqual("home", decision.Key);
            Assert(!decision.Changed, "Keeping the current zone is not a change");
            Assert(decision.Safe, "Current zone reports safe");
            Assert(!decision.Fallback, "Safe current zone is not a fallback");
        }

        private static void TestSafeZoneSelectionBestAndTieBreak()
        {
            List<SafeZoneCandidate> candidates = new List<SafeZoneCandidate>
            {
                SafeCandidate("first", 1f, 0f, 0f, 1f),
                SafeCandidate("second", 1f, 0f, 0f, 1f),
                SafeCandidate("weak", 0f, 0f, 0f, 0f)
            };
            SafeZoneDecision tie = SafeZoneRules.Select(null, candidates, SafeZoneWeights.Default);
            Assert(tie.HasSelection && tie.Key == "first",
                "Equal scores keep the earlier list entry");
            Assert(tie.Changed && tie.Safe && !tie.Fallback,
                "First safe candidate is chosen without fallback");

            List<SafeZoneCandidate> unsafeCurrent = new List<SafeZoneCandidate>
            {
                SafeCandidate("home", 0f, 0f, 0f, 0f),
                SafeCandidate("better", 1f, 1f, 1f, 1f),
                SafeCandidate("second", 1f, 1f, 1f, 1f)
            };
            SafeZoneDecision changed = SafeZoneRules.Select("home", unsafeCurrent,
                SafeZoneWeights.Default);
            AssertEqual("better", changed.Key);
            Assert(changed.Changed && changed.Safe && !changed.Fallback,
                "Unsafe current zone is replaced by the best safe candidate");
        }

        private static void TestSafeZoneSelectionFallback()
        {
            List<SafeZoneCandidate> allUnsafe = new List<SafeZoneCandidate>
            {
                SafeCandidate("low", 0f, 0f, 0f, 0f),
                SafeCandidate("medium", 0f, 1f, 1f, 0f),
                SafeCandidate("same", 0f, 1f, 1f, 0f)
            };
            SafeZoneDecision best = SafeZoneRules.Select(null, allUnsafe, SafeZoneWeights.Default);
            AssertEqual("medium", best.Key);
            Assert(best.HasSelection && best.Fallback && !best.Safe,
                "No safe candidate falls back to the highest score");

            SafeZoneDecision keep = SafeZoneRules.Select("low", allUnsafe, SafeZoneWeights.Default,
                SafeZoneRules.DefaultSafeThreshold, SafeZoneFallbackPolicy.KeepCurrent);
            AssertEqual("low", keep.Key);
            Assert(keep.Fallback && !keep.Safe && !keep.Changed,
                "Keep-current fallback keeps the current zone when none is safe");

            SafeZoneDecision empty = SafeZoneRules.Select("home", new List<SafeZoneCandidate>(),
                SafeZoneWeights.Default);
            Assert(!empty.HasSelection, "An empty candidate list selects nothing");
        }

        private static void TestSafeZoneGuards()
        {
            Assert(SafeZoneRules.CanAutoAssign(true, false, false, false, true, true, false),
                "Undrafted free colonist spawned on a map is eligible");
            Assert(!SafeZoneRules.CanAutoAssign(true, false, true, false, true, true, false),
                "Drafted pawn is not eligible");
            Assert(!SafeZoneRules.CanAutoAssign(false, true, false, false, true, true, false),
                "Prisoner is not eligible");
            Assert(SafeZoneRules.CanAutoAssign(true, false, false, true, true, true, false),
                "Mental state still gets the safe-zone area assigned");
            Assert(SafeZoneRules.CanAutoAssign(true, false, false, false, true, true, false, true, false),
                "Downed pawn still gets the safe-zone area assigned");
            Assert(SafeZoneRules.CanAutoAssign(true, false, false, false, true, true, false, false, true),
                "Incapable pawn still gets the safe-zone area assigned");
            Assert(!SafeZoneRules.CanAutoAssign(true, false, false, false, false, true, false),
                "Unspawned pawn is not eligible");
            Assert(!SafeZoneRules.CanAutoAssign(true, false, false, false, true, false, false),
                "Pawn without a map is not eligible");
            Assert(!SafeZoneRules.CanAutoAssign(true, false, false, false, true, true, true),
                "World or caravan pawn is not eligible");
            Assert(!SafeZoneRules.CanAutoAssign(false, false, false, false, true, true, false),
                "Non-colonist is not eligible");
        }

        private static void TestSafeZoneEntryState()
        {
            Assert(SafeZoneRules.ResolveEntryState(true, 4) == SafeZoneEntryState.Ok,
                "Resolved zone with cells is OK");
            Assert(SafeZoneRules.ResolveEntryState(false, 0)
                    == SafeZoneEntryState.MissingZone,
                "Missing area on this map reports the zone missing");
            Assert(SafeZoneRules.ResolveEntryState(true, 0)
                    == SafeZoneEntryState.NoSpace,
                "Empty area reports no space");
        }

        private static void TestSafeZoneAssignmentDecision()
        {
            Assert(!SafeZoneRules.ShouldAssign(false, false, false, true),
                "No selected candidate never assigns");
            Assert(!SafeZoneRules.ShouldAssign(true, true, true, false),
                "A safe current zone is a no-op without a threat");
            Assert(!SafeZoneRules.ShouldAssign(true, true, true, true),
                "A still-safe current zone is kept even during a threat");
            Assert(!SafeZoneRules.ShouldAssign(true, true, false, false),
                "An unsafe current safe zone does not move without a real threat need");
            Assert(SafeZoneRules.ShouldAssign(true, true, false, true),
                "An unsafe current safe zone falls back when a real threat need exists");
            Assert(!SafeZoneRules.ShouldAssign(true, false, false, false),
                "No current safe zone is not assigned without a threat need");
            Assert(SafeZoneRules.ShouldAssign(true, false, false, true),
                "No current safe zone is assigned when a threat need exists");
        }

        private static void TestSafeZoneSelectionStableAfterSwitch()
        {
            List<SafeZoneCandidate> candidates = new List<SafeZoneCandidate>
            {
                SafeCandidate("home", 0f, 0f, 0f, 0f),
                SafeCandidate("barn", 1f, 1f, 1f, 1f)
            };
            SafeZoneDecision moved = SafeZoneRules.Select("home", candidates,
                SafeZoneWeights.Default);
            AssertEqual("barn", moved.Key);
            Assert(moved.Changed && moved.Safe && !moved.Fallback,
                "Unsafe current zone moves to the safe candidate");
            Assert(moved.CurrentMatched && !moved.CurrentSafe,
                "Decision reports the unsafe current zone");
            SafeZoneDecision restored = SafeZoneRules.Select("barn", candidates,
                SafeZoneWeights.Default);
            AssertEqual("barn", restored.Key);
            Assert(!restored.Changed && restored.Safe && restored.CurrentMatched
                && restored.CurrentSafe,
                "A safe current zone stays stable on the next evaluation");
            Assert(!SafeZoneRules.ShouldAssign(restored.HasSelection, restored.CurrentMatched,
                    restored.CurrentSafe, false),
                "Stable safe selection is a no-op");
        }

        private static void TestSafeZoneActiveThreatRules()
        {
            Assert(SafeZoneRules.IsActiveThreat(true, true, false, false, true,
                    false, false, false, false, false, false),
                "Visible awake hostile pawns are active threats");
            Assert(SafeZoneRules.IsActiveThreat(true, false, true, false, true,
                    false, false, false, false, false, false),
                "Visible awake manhunter pawns are active threats");
            Assert(!SafeZoneRules.IsActiveThreat(true, false, false, false, true,
                    false, false, false, false, false, false),
                "Neutral pawns are never active threats");
            Assert(!SafeZoneRules.IsActiveThreat(true, true, false, true, true,
                    false, false, false, false, false, false),
                "Dead hostile pawns are not active threats");
            Assert(!SafeZoneRules.IsActiveThreat(true, true, false, false, false,
                    false, false, false, false, false, false),
                "Unspawned hostile pawns are not active threats");
            Assert(!SafeZoneRules.IsActiveThreat(true, true, false, false, true,
                    true, false, false, false, false, false),
                "Downed hostile pawns are not active threats");
            Assert(!SafeZoneRules.IsActiveThreat(true, true, false, false, true,
                    false, true, false, false, false, false),
                "Sleeping hostile pawns are not active threats");
            Assert(!SafeZoneRules.IsActiveThreat(true, true, false, false, true,
                    false, false, true, false, false, false),
                "Unconscious hostile pawns are not active threats");
            Assert(!SafeZoneRules.IsActiveThreat(true, true, false, false, true,
                    false, false, false, true, false, false),
                "Dormant or inactive hostile pawns are not active threats");

            Assert(!SafeZoneRules.IsActiveThreat(true, true, false, false, true,
                    false, false, false, false, true, false),
                "Invisible undetected hostile pawns are ignored");
            Assert(SafeZoneRules.IsActiveThreat(true, true, false, false, true,
                    false, false, false, false, true, true),
                "Invisible detected hostile pawns are active threats");
            Assert(SafeZoneRules.IsActiveThreat(true, true, false, false, true,
                    false, false, false, false, false, false),
                "Visible hostile pawns are active threats even without detection");
            Assert(SafeZoneRules.IsActiveThreat(true, true, false, false, true,
                    false, false, false, false, false, true),
                "Visible detected hostile pawns are active threats");

            Assert(SafeZoneRules.IsThreatVisible(false, false),
                "Visible threats stay visible without detection");
            Assert(SafeZoneRules.IsThreatVisible(false, true),
                "Visible detected threats stay visible");
            Assert(SafeZoneRules.IsThreatVisible(true, true),
                "Detected invisible threats become visible");
            Assert(!SafeZoneRules.IsThreatVisible(true, false),
                "Invisible undetected threats stay hidden");
        }

        private static void TestSafeZoneThreatCellRules()
        {
            Assert(SafeZoneRules.IsThreatCellInSafeZone(true, true),
                "Inside an area on a standable cell is a valid threat cell");
            Assert(!SafeZoneRules.IsThreatCellInSafeZone(false, true),
                "Outside the area is not a valid threat cell");
            Assert(!SafeZoneRules.IsThreatCellInSafeZone(true, false),
                "Inside a wall or non-standable cell is not a valid threat cell");
            Assert(!SafeZoneRules.IsThreatCellInSafeZone(false, false),
                "Outside on a non-standable cell is not a valid threat cell");

            Assert(SafeZoneRules.HasThreatNeed(1, true),
                "Resolved safe-zone areas with an active in-area threat create a threat need");
            Assert(!SafeZoneRules.HasThreatNeed(0, true),
                "No active in-area threat means no threat need");
            Assert(!SafeZoneRules.HasThreatNeed(3, false),
                "No resolved safe-zone candidate areas never create a false alarm");
            Assert(!SafeZoneRules.HasThreatNeed(-1, true),
                "Negative in-area counts do not create a threat need");
        }

        private static void TestSafeZonePerPawnSelectionPreserved()
        {
            SafeZoneWeights weights = SafeZoneWeights.Default;
            SafeZoneCandidate coldArea = SafeCandidate("cold", 1f,
                SafeZoneRules.TemperatureScore(5f, 0f, 10f), 1f,
                SafeZoneRules.DistanceScore(4f));
            coldArea.Comfort = 0.5f;
            SafeZoneCandidate warmArea = SafeCandidate("warm", 1f,
                SafeZoneRules.TemperatureScore(24f, 0f, 10f), 1f,
                SafeZoneRules.DistanceScore(4f));
            warmArea.Comfort = 0.5f;
            SafeZoneDecision coldPawn = SafeZoneRules.Select("",
                new[] { coldArea, warmArea }, weights);
            AssertEqual("cold", coldPawn.Key);

            SafeZoneCandidate coldForWarmPawn = SafeCandidate("cold", 1f,
                SafeZoneRules.TemperatureScore(5f, 20f, 30f), 1f,
                SafeZoneRules.DistanceScore(20f));
            coldForWarmPawn.Comfort = 0.5f;
            SafeZoneCandidate warmForWarmPawn = SafeCandidate("warm", 1f,
                SafeZoneRules.TemperatureScore(24f, 20f, 30f), 1f,
                SafeZoneRules.DistanceScore(2f));
            warmForWarmPawn.Comfort = 0.5f;
            SafeZoneDecision warmPawn = SafeZoneRules.Select("",
                new[] { coldForWarmPawn, warmForWarmPawn }, weights);
            AssertEqual("warm", warmPawn.Key);
            Assert(coldPawn.Safe && warmPawn.Safe,
                "Per-pawn distance and temperature still drive safe selection");
        }

        private static void TestSafeZoneThreatRules()
        {
            Assert(!SafeZoneRules.IsRealThreat(true, false, false, false, true),
                "Neutral or ambient animals are not threats");
            Assert(!SafeZoneRules.IsRealThreat(false, true, false, false, true),
                "Non-pawn attack targets and fires are not threats");
            Assert(SafeZoneRules.IsRealThreat(true, true, false, false, true),
                "Hostile enemy pawns are threats");
            Assert(SafeZoneRules.IsRealThreat(true, false, true, false, true),
                "Manhunter pawns are threats");
            Assert(!SafeZoneRules.IsRealThreat(true, true, false, true, true),
                "Dead threats are ignored");
            Assert(!SafeZoneRules.IsRealThreat(true, true, false, false, false),
                "Unspawned threats are ignored");

            Assert(!SafeZoneRules.HasThreatNeed(0),
                "Calm maps have no threat need");
            Assert(!SafeZoneRules.HasThreatNeed(-1),
                "Negative threat counts have no threat need");
            Assert(SafeZoneRules.HasThreatNeed(1),
                "At least one real hostile or manhunter creates a threat need");

            Assert(SafeZoneRules.IsThreatSnapshotFresh(100, 100),
                "Snapshot built this tick is fresh");
            Assert(SafeZoneRules.IsThreatSnapshotFresh(100,
                    SafeZoneRules.ThreatSnapshotMaxAgeTicks + 99),
                "Snapshot just under the TTL is fresh");
            Assert(!SafeZoneRules.IsThreatSnapshotFresh(100,
                    SafeZoneRules.ThreatSnapshotMaxAgeTicks + 100),
                "Snapshot at the TTL expires");
            Assert(!SafeZoneRules.IsThreatSnapshotFresh(-1, 100),
                "Unbuilt snapshot is stale");
            Assert(!SafeZoneRules.IsThreatSnapshotFresh(200, 100),
                "Ticks moving backwards invalidate the snapshot");
            Assert(!SafeZoneRules.IsThreatSnapshotFresh(100, 101, 0),
                "Zero TTL never keeps a snapshot fresh");
        }

        private static void TestSafeZoneScopeControlRules()
        {
            Assert(SafeZoneRules.ResolveScopeControlState(false, false)
                    == SafeZoneScopeControlState.Unavailable,
                "No map has an unavailable scope control");
            Assert(SafeZoneRules.ResolveScopeControlState(true, false)
                    == SafeZoneScopeControlState.Inherits,
                "Linked map shows the shared state");
            Assert(SafeZoneRules.ResolveScopeControlState(true, true)
                    == SafeZoneScopeControlState.Override,
                "Unlinked map override shows the unique state");
            AssertEqual("Shared", SafeZoneRules.ScopeControlLabel(
                SafeZoneScopeControlState.Inherits, " Shared ", "Unique", "No map"));
            AssertEqual("Unique", SafeZoneRules.ScopeControlLabel(
                SafeZoneScopeControlState.Override, "Shared", "Unique", "No map"));
            Assert(SafeZoneRules.ScopeControlLabel(SafeZoneScopeControlState.Override,
                    "Shared", "Unique", "No map") != "Shared",
                "Override control label never displays the shared label");
            AssertEqual("No map", SafeZoneRules.ScopeControlLabel(
                SafeZoneScopeControlState.Unavailable, "Shared", "Unique", "No map"));
        }

        private static void TestSafeZoneScopeMenuEntries()
        {
            string[] expectedKinds =
            {
                SafeZoneScopeMenuEntryKind.ToggleOverride.ToString(),
                SafeZoneScopeMenuEntryKind.ResetAllOverrides.ToString(),
                SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides.ToString(),
                SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap.ToString(),
                SafeZoneScopeMenuEntryKind.ResetAllMapOverrides.ToString()
            };
            List<SafeZoneScopeMenuEntry> linked = SafeZoneRules.BuildScopeMenuEntries(
                SafeZoneScopeControlState.Inherits, true, true, true, true);
            AssertEqual(5, linked.Count);
            AssertSequence(expectedKinds, linked.Select(entry => entry.Kind.ToString()));
            Assert(linked[0].Kind == SafeZoneScopeMenuEntryKind.ToggleOverride
                    && linked[0].Enabled && !linked[0].Selected,
                "Linked picker first offers unlinking the map (unique override)");
            Assert(linked[1].Kind == SafeZoneScopeMenuEntryKind.ResetAllOverrides
                    && linked[1].Enabled,
                "Combined reset follows the map and pawn override layers");
            Assert(linked[2].Kind == SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides
                    && linked[2].Enabled,
                "Pawn reset is enabled by pawn overrides");
            Assert(linked[3].Kind == SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap
                    && linked[3].Enabled,
                "Map-scoped pawn reset is enabled by overrides on this map");
            Assert(linked[4].Kind == SafeZoneScopeMenuEntryKind.ResetAllMapOverrides
                    && linked[4].Enabled,
                "Map reset is enabled when any map override exists");

            List<SafeZoneScopeMenuEntry> over = SafeZoneRules.BuildScopeMenuEntries(
                SafeZoneScopeControlState.Override, true, true, false, false);
            AssertEqual(5, over.Count);
            AssertSequence(expectedKinds, over.Select(entry => entry.Kind.ToString()));
            Assert(over[0].Kind == SafeZoneScopeMenuEntryKind.ToggleOverride
                    && over[0].Enabled && over[0].Selected,
                "Override picker first offers linking back to the shared config");
            Assert(over[1].Kind == SafeZoneScopeMenuEntryKind.ResetAllOverrides
                    && over[1].Enabled,
                "Override picker still offers resetting all overrides");
            Assert(over[2].Kind == SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides
                    && !over[2].Enabled,
                "Pawn reset stays disabled without pawn overrides");
            Assert(over[3].Kind == SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap
                    && !over[3].Enabled,
                "Map-scoped pawn reset stays disabled without overrides on this map");
            Assert(over[4].Kind == SafeZoneScopeMenuEntryKind.ResetAllMapOverrides
                    && over[4].Enabled,
                "Map reset stays enabled by the active map override");

            List<SafeZoneScopeMenuEntry> noMap = SafeZoneRules.BuildScopeMenuEntries(
                SafeZoneScopeControlState.Unavailable, false, false, false, false);
            AssertEqual(5, noMap.Count);
            AssertSequence(expectedKinds, noMap.Select(entry => entry.Kind.ToString()));
            Assert(!noMap[0].Enabled,
                "Unavailable map override toggle is disabled");
            Assert(!noMap[1].Enabled && !noMap[2].Enabled && !noMap[3].Enabled
                    && !noMap[4].Enabled,
                "All reset actions are disabled without overrides");
        }

        private static void TestSafeZoneScopeResetOptionSet()
        {
            List<SafeZoneScopeMenuEntry> none = SafeZoneRules.BuildScopeMenuEntries(
                SafeZoneScopeControlState.Inherits, true, false, false, false);
            AssertEqual(5, none.Count);
            Assert(none[1].Kind == SafeZoneScopeMenuEntryKind.ResetAllOverrides
                    && !none[1].Enabled,
                "Reset all overrides is disabled with no overrides");
            Assert(none[2].Kind == SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides
                    && !none[2].Enabled,
                "Reset pawns is disabled with no pawn overrides");
            Assert(none[3].Kind == SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap
                    && !none[3].Enabled,
                "Reset pawns on this map is disabled with no map pawn overrides");
            Assert(none[4].Kind == SafeZoneScopeMenuEntryKind.ResetAllMapOverrides
                    && !none[4].Enabled,
                "Reset maps is disabled with no map overrides");

            List<SafeZoneScopeMenuEntry> pawnOnly = SafeZoneRules.BuildScopeMenuEntries(
                SafeZoneScopeControlState.Inherits, true, false, true, false);
            AssertEqual(5, pawnOnly.Count);
            Assert(pawnOnly[1].Kind == SafeZoneScopeMenuEntryKind.ResetAllOverrides
                    && pawnOnly[1].Enabled,
                "Reset all overrides follows a pawn override");
            Assert(pawnOnly[2].Kind == SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides
                    && pawnOnly[2].Enabled,
                "Reset pawns follows a pawn override");
            Assert(pawnOnly[3].Kind == SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap
                    && !pawnOnly[3].Enabled,
                "Reset pawns on this map ignores overrides on other maps");
            Assert(pawnOnly[4].Kind == SafeZoneScopeMenuEntryKind.ResetAllMapOverrides
                    && !pawnOnly[4].Enabled,
                "Reset maps ignores pawn-only overrides");

            List<SafeZoneScopeMenuEntry> mapOnly = SafeZoneRules.BuildScopeMenuEntries(
                SafeZoneScopeControlState.Inherits, true, true, false, true);
            AssertEqual(5, mapOnly.Count);
            Assert(mapOnly[1].Kind == SafeZoneScopeMenuEntryKind.ResetAllOverrides
                    && mapOnly[1].Enabled,
                "Reset all overrides follows a map override");
            Assert(mapOnly[2].Kind == SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides
                    && !mapOnly[2].Enabled,
                "Reset pawns ignores map-only overrides");
            Assert(mapOnly[3].Kind == SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap
                    && mapOnly[3].Enabled,
                "Map-scoped pawn reset follows overrides on this map");
            Assert(mapOnly[4].Kind == SafeZoneScopeMenuEntryKind.ResetAllMapOverrides
                    && mapOnly[4].Enabled,
                "Reset maps follows a map override");

            List<SafeZoneScopeMenuEntry> both = SafeZoneRules.BuildScopeMenuEntries(
                SafeZoneScopeControlState.Override, true, true, true, true);
            AssertEqual(5, both.Count);
            Assert(both[1].Enabled && both[2].Enabled && both[3].Enabled && both[4].Enabled,
                "All reset options are enabled with map and pawn overrides");
            Assert(both[1].Kind == SafeZoneScopeMenuEntryKind.ResetAllOverrides
                    && both[2].Kind == SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides
                    && both[3].Kind == SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap
                    && both[4].Kind == SafeZoneScopeMenuEntryKind.ResetAllMapOverrides,
                "Reset option set never includes reset current map override");
        }

        private static void TestSafeZoneEditScope()
        {
            Assert(SafeZoneRules.ResolveEditScope(true) == SafeZoneEditScope.MapOverride,
                "Unlinked map edits its isolated override");
            Assert(SafeZoneRules.ResolveEditScope(false) == SafeZoneEditScope.GlobalDefault,
                "R47 S73: a linked map edits the shared global config, no auto-isolation");
        }

        private static void TestSafeZoneFollowMapView()
        {
            Assert(!SafeZoneRules.ShouldFollowMapView(false, 1, 2, true),
                "OFF never moves the map view");
            Assert(SafeZoneRules.ShouldFollowMapView(true, 1, 2, true),
                "ON moves when the panel map differs from the current map");
            Assert(!SafeZoneRules.ShouldFollowMapView(true, 2, 2, true),
                "ON does not move when already viewing the panel map");
            Assert(!SafeZoneRules.ShouldFollowMapView(true, 1, 2, false),
                "No panel map selected never moves");
            Assert(!SafeZoneRules.ShouldFollowMapView(true, 1,
                    SafeZoneRules.UnsetMapUniqueId, true),
                "Unset panel map never moves");
            Assert(SafeZoneRules.ShouldFollowMapView(true,
                    SafeZoneRules.UnsetMapUniqueId, 2, true),
                "No current map still allows jumping to the panel map");
            Assert(SafeZoneRules.CanToggleMapOverride(true),
                "A concrete map can toggle its override");
            Assert(!SafeZoneRules.CanToggleMapOverride(false),
                "No map selected cannot toggle an override");
        }

        private static void TestSafeZoneSwitchScopeRules()
        {
            Assert(SafeZoneRules.ResolveEnabledSwitchScope(true)
                    == SafeZoneEditScope.MapOverride,
                "Unlinked map edits its override enabled default");
            Assert(SafeZoneRules.ResolveEnabledSwitchScope(false)
                    == SafeZoneEditScope.GlobalDefault,
                "R47 S73: a linked map edits the shared global default on switch edit");
        }

        private static void TestPawnZoneSwitchRules()
        {
            Assert(!SafeZoneRules.ResolvePawnSafeZoneOwnSwitch(false, false)
                    && !SafeZoneRules.ResolvePawnSafeZoneOwnSwitch(false, true),
                "No map never turns the safe-zone own switch on");
            Assert(!SafeZoneRules.ResolvePawnSafeZoneOwnSwitch(true, false)
                    && SafeZoneRules.ResolvePawnSafeZoneOwnSwitch(true, true),
                "Safe-zone own switch mirrors the per-map pawn override");
            Assert(SafeZoneRules.TogglePawnSafeZoneMode(false) == SafeZoneMode.Own
                    && SafeZoneRules.TogglePawnSafeZoneMode(true) == SafeZoneMode.Inherit,
                "Toggling the safe-zone own switch flips between inherit and own");
            Assert(!SafeZoneRules.ResolveNormalZoneOverrideSwitch(false, true)
                    && !SafeZoneRules.ResolveNormalZoneOverrideSwitch(false, false),
                "No map never turns the normal-zone override switch on");
            Assert(!SafeZoneRules.ResolveNormalZoneOverrideSwitch(true, true)
                    && SafeZoneRules.ResolveNormalZoneOverrideSwitch(true, false),
                "Normal-zone override switch is on only while the map is unlinked");
            AssertEqual("Own override: On", SafeZoneRules.FormatSwitchLabel(
                "Own override: {0}", true, "On", "Off"));
            AssertEqual("Own override: Off", SafeZoneRules.FormatSwitchLabel(
                "Own override: {0}", false, "On", "Off"));
            AssertEqual("On", SafeZoneRules.FormatSwitchLabel("", true, "On", "Off"));
        }

        private static void TestSafeZoneAggregatedCandidates()
        {
            List<SafeZoneZoneSource> sources = new List<SafeZoneZoneSource>
            {
                new SafeZoneZoneSource
                {
                    Name = "home",
                    Label = "Hogar",
                    MapLabel = "Colony"
                },
                new SafeZoneZoneSource
                {
                    Name = "Barn",
                    Label = "Barn",
                    MapLabel = "Colony"
                },
                new SafeZoneZoneSource
                {
                    Name = "Docs",
                    Label = "Docs",
                    MapLabel = "Colony"
                },
                new SafeZoneZoneSource
                {
                    Name = "Home",
                    Label = "Home",
                    MapLabel = "Outpost"
                },
                new SafeZoneZoneSource
                {
                    Name = "barn",
                    Label = "barn",
                    MapLabel = "Outpost"
                },
                new SafeZoneZoneSource
                {
                    Name = "Farm",
                    Label = "Farm",
                    MapLabel = "Outpost"
                },
                new SafeZoneZoneSource
                {
                    Name = " barn ",
                    Label = "Barn",
                    MapLabel = "Colony"
                },
                new SafeZoneZoneSource
                {
                    Name = "",
                    Label = "Blank",
                    MapLabel = "Ignored"
                },
                new SafeZoneZoneSource
                {
                    Name = "Docs",
                    Label = "Docs",
                    MapLabel = "Outpost"
                },
                null
            };
            List<SafeZoneZoneName> names = SafeZoneRules.AggregateZoneNames(
                sources, new[] { "docs" });
            AssertEqual(3, names.Count);
            AssertSequence(new[] { "Home", "Barn", "Farm" },
                names.Select(entry => entry.Name));
            AssertEqual("Hogar", names[0].Label);
            AssertSequence(new[] { "Colony", "Outpost" }, names[0].MapLabels);
            AssertEqual("Barn", names[1].Label);
            AssertSequence(new[] { "Colony", "Outpost" }, names[1].MapLabels);
            AssertEqual("Farm", names[2].Label);
            AssertSequence(new[] { "Outpost" }, names[2].MapLabels);
            AssertEqual(0, SafeZoneRules.AggregateZoneNames(null).Count);
            AssertEqual(0, SafeZoneRules.AggregateZoneNames(sources,
                new[] { "Home", "Barn", "Farm", "Docs" }).Count);
        }

        private static void TestSafeZoneKeyNormalization()
        {
            List<string> names = SafeZoneRules.NormalizeNames(new[]
            {
                " a ", "A", "", null, "home", "b", "c", "d", "e", "f"
            });
            AssertSequence(new[] { "a", "Home", "b", "c", "d" }, names);
            AssertEqual(SafeZoneRules.MaxZones, names.Count);
        }

        private static void TestSafeZoneNameResolution()
        {
            Assert(SafeZoneRules.MatchesAreaName("Barn", " barn ", false),
                "Allowed area label matches trimmed case-insensitively");
            Assert(SafeZoneRules.MatchesAreaName("Home", "Home", true),
                "Home name matches the Home area");
            Assert(SafeZoneRules.MatchesAreaName("home", "Hogar", true),
                "Reserved Home name matches the Home area regardless of its label");
            Assert(!SafeZoneRules.MatchesAreaName("Barn", "Farm", false),
                "Different area labels do not match");
            Assert(!SafeZoneRules.MatchesAreaName("Home", "Barn", false),
                "Home name does not match an allowed area");
            Assert(!SafeZoneRules.MatchesAreaName("", "Barn", false),
                "Empty names never match");
            Assert(!SafeZoneRules.MatchesAreaName(null, "Barn", false),
                "Null names never match");
        }

        private static void TestSafeZoneRenameName()
        {
            AssertSequence(new[] { "Home", "Barn" },
                SafeZoneRules.RenameName(new[] { "Home", "Docs" }, "docs", "Barn"));
            AssertSequence(new[] { "Home", "Barn" },
                SafeZoneRules.RenameName(new[] { "Home", "Barn", "Yard" }, "Yard", "Barn"));
            AssertSequence(new[] { "Home" },
                SafeZoneRules.RenameName(new[] { "Home" }, "missing", "Barn"));
            AssertSequence(Array.Empty<string>(),
                SafeZoneRules.RenameName(null, "Docs", "Barn"));
        }

        private static void TestSafeZoneToggle()
        {
            List<string> names = new List<string>
            {
                SafeZoneRules.HomeName,
                "Docs"
            };
            Assert(SafeZoneRules.ContainsName(names, "docs"),
                "Contains name ignores case and trims");
            Assert(!SafeZoneRules.ContainsName(names, "Farm"),
                "Unknown name is not in the list");
            List<string> removed = SafeZoneRules.ToggleName(names, "docs");
            AssertSequence(new[] { "Home" }, removed);
            List<string> added = SafeZoneRules.ToggleName(removed, "Farm");
            AssertSequence(new[] { "Home", "Farm" }, added);
            List<string> full = new List<string>();
            for (int i = 0; i < SafeZoneRules.MaxZones; i++)
            {
                full.Add("z" + i);
            }
            List<string> capped = SafeZoneRules.ToggleName(full, "overflow");
            AssertEqual(SafeZoneRules.MaxZones, capped.Count);
            Assert(!SafeZoneRules.ContainsName(capped, "overflow"),
                "Toggle does not exceed the five-zone cap");
        }
    }
}
