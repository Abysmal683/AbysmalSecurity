using System;
using System.Collections.Generic;
using Verse;

namespace Abysmal.Security.Services
{
    /// <summary>Context passed to an external safe-zone rule hook.</summary>
    public sealed class SafeZoneRuleContext
    {
        public string Key { get; internal set; } = "";
        public string AreaLabel { get; internal set; } = "";
        public float Danger { get; internal set; }
        public float Temperature { get; internal set; }
        public float Environment { get; internal set; }
        public float Distance { get; internal set; }
        public float Comfort { get; internal set; }
        public float Food { get; internal set; }
        public bool EnemyInside { get; internal set; }
        public int AreaSize { get; internal set; }
        public int BuildingCount { get; internal set; }
        public int ItemCount { get; internal set; }
        public int FoodCount { get; internal set; }
        public int BedCount { get; internal set; }
        public float BaseScore { get; internal set; }
    }

    /// <summary>Extra rule hook returning a score bonus in -1..1.</summary>
    public delegate float SafeZoneRule(Pawn pawn, SafeZoneRuleContext context);

    /// <summary>Event payload raised when the safe-zone assigner changes a pawn's area.</summary>
    public sealed class SafeZoneChangedEventArgs : EventArgs
    {
        public Pawn? Pawn { get; internal set; }
        public Map? Map { get; internal set; }
        public string OldKey { get; internal set; } = "";
        public string NewKey { get; internal set; } = "";
        public float Score { get; internal set; }
        public bool Fallback { get; internal set; }
        public bool Restored { get; internal set; }
    }

    /// <summary>
    /// Public safe-zone hook surface. Other modules and patches subscribe to
    /// SafeZoneChanged or register an extra scoring rule without touching service
    /// internals.
    /// </summary>
    public static class SafeZoneApi
    {
        private static readonly List<SafeZoneRule> rules = new List<SafeZoneRule>();
        private static readonly object rulesLock = new object();

        public static event Action<SafeZoneChangedEventArgs>? SafeZoneChanged;

        public static IDisposable RegisterRule(SafeZoneRule rule)
        {
            if (rule == null)
            {
                return new Subscription(null);
            }
            lock (rulesLock)
            {
                rules.Add(rule);
            }
            return new Subscription(rule);
        }

        public static IDisposable RegisterEvaluator(SafeZoneRule rule)
        {
            return RegisterRule(rule);
        }

        public static bool UnregisterRule(SafeZoneRule? rule)
        {
            if (rule == null)
            {
                return false;
            }
            lock (rulesLock)
            {
                return rules.Remove(rule);
            }
        }

        public static void ClearRules()
        {
            lock (rulesLock)
            {
                rules.Clear();
            }
        }

        public static SafeZoneEvaluation? Evaluate(Pawn? pawn, bool force = false)
        {
            return SafeZoneService.Evaluate(pawn, force);
        }

        public static bool ApplySafeZone(Pawn? pawn)
        {
            return SafeZoneService.ApplySafeZone(pawn);
        }

        public static List<string> EffectiveKeys(Pawn? pawn)
        {
            return SafeZoneService.EffectiveKeys(pawn);
        }

        internal static float InvokeRules(Pawn pawn, SafeZoneRuleContext context)
        {
            List<SafeZoneRule> snapshot;
            lock (rulesLock)
            {
                if (rules.Count == 0)
                {
                    return 0f;
                }
                snapshot = new List<SafeZoneRule>(rules);
            }
            float bonus = 0f;
            for (int i = 0; i < snapshot.Count; i++)
            {
                try
                {
                    float value = snapshot[i](pawn, context);
                    if (!float.IsNaN(value) && !float.IsInfinity(value))
                    {
                        bonus += value;
                    }
                }
                catch (Exception exception)
                {
                    AbysmalSecurityLog.ErrorOnce(
                        "Safe-zone rule failed: " + exception, 733190 + i);
                }
            }
            if (bonus < -1f)
            {
                return -1f;
            }
            if (bonus > 1f)
            {
                return 1f;
            }
            return bonus;
        }

        internal static void RaiseChanged(SafeZoneChangedEventArgs args)
        {
            Action<SafeZoneChangedEventArgs>? handlers = SafeZoneChanged;
            if (handlers == null)
            {
                return;
            }
            try
            {
                handlers(args);
            }
            catch (Exception exception)
            {
                AbysmalSecurityLog.ErrorOnce(
                    "SafeZoneChanged handler failed: " + exception, 733191);
            }
        }

        private sealed class Subscription : IDisposable
        {
            private SafeZoneRule? rule;

            internal Subscription(SafeZoneRule? rule)
            {
                this.rule = rule;
            }

            public void Dispose()
            {
                SafeZoneRule? current = rule;
                rule = null;
                if (current != null)
                {
                    UnregisterRule(current);
                }
            }
        }
    }
}
