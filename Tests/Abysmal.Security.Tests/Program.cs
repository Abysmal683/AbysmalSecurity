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
            Run("Contract: Security runtime has no Abysmal Ordered Work references", TestContractSecurityNoOrderedWorkReferences);
            Run("Contract: Security runtime has no Harmony dependency", TestContractSecurityNoHarmony);
            Run("Contract: Security runtime has no legacy or migration reader", TestContractSecurityNoLegacyReader);
            Run("Contract: Security settings defaults and own Scribe keys", TestContractSecuritySettingsDefaults);
            Run("Contract: Security save component schema and default-off safe zones", TestContractSecuritySaveComponentDefaults);
            Run("Contract: SafeZoneApi surface has no normal-zone methods and uses Security log prefix", TestContractSafeZoneApiAndLogPrefix);
            Run("Contract: slice-2 safe-zone service types and logging helpers", TestContractSecuritySafeZoneServiceRuntime);
            Run("Contract: slice-2 resolution decoupled from normal zones and Ordered Work", TestContractSecuritySafeZoneResolutionDecoupling);
            Run("Contract: slice-2 threat snapshot cache and no Tick entry point", TestContractSecuritySafeZoneThreatCacheAndNoTickInSlice2);
            Run("Contract: slice-3 lifecycle decoupled from normal zones and Ordered Work", TestContractSecuritySafeZoneSlice3Lifecycle);
            Run("Contract: slice-3 triggers facade notifies the service", TestContractSecuritySafeZoneSlice3Triggers);
            Run("Contract: slice-3 SafeZoneApi exposes service forwarders and no normal-zone methods", TestContractSecuritySafeZoneSlice3Api);
            Run("Contract: slice-3 component wires reset, triggers and 250-tick loop", TestContractSecuritySafeZoneSlice3Component);
            Run("Contract: slice-3 runtime has no Ordered Work references or Harmony", TestContractSecuritySafeZoneSlice3NoCrossModOrHarmony);
            Run("Contract: UI dialogs extracted without cross-mod or Harmony tokens", TestContractSecurityUiNoCrossModOrHarmony);
            Run("Contract: safe-zone dialog, pickers and settings entry are Security-owned", TestContractSecurityUiDialogsExtracted);
            Run("Contract: no Security main tab and no normal-zone dialog ports", TestContractSecurityUiNoMainTabOrNormalZonePort);
            Run("Contract: settings entry opens safe-zone dialog and tracks module switch", TestContractSecuritySettingsEntryOpensDialogAndUsesModuleSwitch);
            Run("Contract: UI localization keys exist in all languages and none are unused", TestContractSecurityUiLocalizationParityAndUnusedKeys);
            Run("Contract: safe-zone consumer API exposes the stable public surface", TestContractSafeZoneConsumerApiSurface);
            Run("Contract: safe-zone consumer API documents and guards null and unavailable inputs", TestContractSafeZoneConsumerApiDocumentationAndGuards);
            Run("Contract: safe-zone consumer API delegates to store, service, triggers and event", TestContractSafeZoneConsumerApiDelegation);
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
            Run("Safe zone linked maps apply overrides without a source map", TestSafeZoneLinkedMapScopes);
            Run("Safe zone layered overrides resolve pawn map then map then global names and enabled", TestSafeZoneLayeredOverrides);
            Run("Pawn zone clipboard snapshot copies shared zone, overrides, safe lists and enabled override", TestPawnZoneClipboardSnapshot);
            Run("Safe zone map 0 is a valid linked map id and clipboard binding", TestSafeZoneMapZeroSentinel);
            Run("Safe zone unlinked map overrides apply to any map without a source restriction", TestSafeZoneLinkedMapOverrideRules);
            Run("Safe zone candidate picker formats two-line rows, tooltip rows and search", TestSafeZoneCandidatePickerFormatting);
            Run("Safe zone legacy normalization is gone and keys stay plain names", TestSafeZoneLegacyFreeNormalization);
            Run("Safe zone effective list uses per-map own, map override or shared names", TestSafeZoneEffectiveList);
            Run("Safe zone default Home list distinguishes unset and explicit empty", TestSafeZoneHomeDefault);
            Run("Safe zone pawn-map override hierarchy keeps map ownership per map", TestSafeZonePawnMapOverrideHierarchy);
            Run("Safe zone legacy removal drops pawn-wide fallback", TestSafeZoneLegacyNormalizationRemoved);
            Run("Normal-zone link rules mirror per-map pawn overrides", TestNormalZoneLinkRules);
            Run("Normal zone shared assignment and per-map override resolve map by map", TestNormalZoneInheritanceRules);
            Run("Normal zone link, unlink, override removal and reset rules", TestNormalZoneResetAndScopeRules);
            Run("Normal zone apply-to-all follows the map link into shared or map-override scope", TestNormalZoneApplyAllRules);
            Run("Normal zone unlink/override apply-to-all only writes per-map overrides", TestNormalZoneUnlinkOverrideRules);
            Run("Global apply-to-all normal-zone dialog follows the map link mode", TestNormalZoneApplyAllModeRules);
            Run("Safe zone direct helper coverage for zone name predicates and switch labels", TestSafeZoneDirectHelperCoverage);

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

        private static readonly string[] RequiredSecurityRuntimeFiles =
        {
            "AbysmalSecurityMod.cs",
            "AbysmalSecuritySettings.cs",
            "AbysmalSecurityLog.cs",
            "Data/SafeZoneModels.cs",
            "Data/AbysmalSecurityGameComponent.cs",
            "Data/SafeZoneDataRules.cs",
            "Services/SafeZoneStore.cs",
            "Services/SafeZoneApi.cs",
            "Services/SafeZoneConsumerApi.cs",
            "Services/SafeZoneAssignmentService.cs",
            "Services/SafeZoneService.cs",
            "Services/SafeZoneService.Resolution.cs",
            "Services/SafeZoneService.Lifecycle.cs",
            "Services/SafeZoneTriggers.cs"
        };

        private static List<string> CollectSecurityRuntimeFiles()
        {
            string directory = Path.Combine(RepoRoot(), "Source", "Abysmal.Security");
            Assert(Directory.Exists(directory), "Source/Abysmal.Security missing: " + directory);
            List<string> files = new List<string>();
            CollectFiles(directory, "*.cs", files);
            return files;
        }

        private static string ReadSecurityRuntimeFile(string relativePath)
        {
            string path = Path.Combine(RepoRoot(), "Source", "Abysmal.Security",
                relativePath.Replace('/', Path.DirectorySeparatorChar));
            Assert(File.Exists(path), "Security runtime file missing: " + path);
            return File.ReadAllText(path);
        }

        private static void AssertRequiredSecurityRuntimeFiles()
        {
            foreach (string relativePath in RequiredSecurityRuntimeFiles)
            {
                ReadSecurityRuntimeFile(relativePath);
            }
        }

        private static bool MatchesSourcePattern(string source, string pattern)
        {
            return Regex.IsMatch(source, pattern, RegexOptions.Singleline);
        }

        private static void TestContractSecurityNoOrderedWorkReferences()
        {
            AssertRequiredSecurityRuntimeFiles();
            List<string> files = CollectSecurityRuntimeFiles();
            foreach (string file in files)
            {
                string source = File.ReadAllText(file);
                Assert(!source.Contains("AbysmalOrderedWork", StringComparison.Ordinal),
                    Path.GetFileName(file) + " must not reference AbysmalOrderedWork");
                Assert(!source.Contains("Abysmal Ordered Work", StringComparison.Ordinal),
                    Path.GetFileName(file) + " must not mention Abysmal Ordered Work");
            }
            string csproj = File.ReadAllText(Path.Combine(RepoRoot(), "Source", "Abysmal.Security",
                "Abysmal.Security.csproj"));
            Assert(!csproj.Contains("AbysmalOrderedWork", StringComparison.Ordinal),
                "Security csproj must not reference AbysmalOrderedWork");
            Assert(!csproj.Contains("Abysmal.OrderedWork", StringComparison.Ordinal),
                "Security csproj must not reference Abysmal.OrderedWork");
        }

        private static void TestContractSecurityNoHarmony()
        {
            AssertRequiredSecurityRuntimeFiles();
            foreach (string file in CollectSecurityRuntimeFiles())
            {
                string source = File.ReadAllText(file);
                Assert(!source.Contains("brrainz.harmony", StringComparison.OrdinalIgnoreCase),
                    Path.GetFileName(file) + " must not reference Harmony");
                Assert(!source.Contains("HarmonyLib", StringComparison.Ordinal),
                    Path.GetFileName(file) + " must not reference HarmonyLib");
                Assert(!MatchesSourcePattern(source, @"\bclass\s+\w*Harmony\w*\b"),
                    Path.GetFileName(file) + " must not declare a Harmony patch class");
            }
            string csproj = File.ReadAllText(Path.Combine(RepoRoot(), "Source", "Abysmal.Security",
                "Abysmal.Security.csproj"));
            Assert(!csproj.Contains("Harmony", StringComparison.OrdinalIgnoreCase),
                "Security csproj must not reference Harmony");
        }

        private static void TestContractSecurityNoLegacyReader()
        {
            AssertRequiredSecurityRuntimeFiles();
            foreach (string file in CollectSecurityRuntimeFiles())
            {
                string source = File.ReadAllText(file);
                Assert(!Regex.IsMatch(source, @"safe-zones\.json", RegexOptions.IgnoreCase),
                    Path.GetFileName(file) + " must not reference a JSON config reader");
                Assert(!Regex.IsMatch(source, @"\blegacy\b", RegexOptions.IgnoreCase),
                    Path.GetFileName(file) + " must not contain legacy reader tokens");
                Assert(!Regex.IsMatch(source, @"\bmigrat(e|ion|or)\w*\b", RegexOptions.IgnoreCase),
                    Path.GetFileName(file) + " must not contain migration reader tokens");
            }
        }

        private static void TestContractSecuritySettingsDefaults()
        {
            string settings = StripComments(ReadSecurityRuntimeFile("AbysmalSecuritySettings.cs"));
            Assert(MatchesSourcePattern(settings,
                    @"\bDefaultZoneSystemEnabled\s*=\s*SafeZoneFeatureRules\.DefaultZoneSystemEnabled\b"),
                "zone system default must come from SafeZoneFeatureRules.DefaultZoneSystemEnabled");
            Assert(MatchesSourcePattern(settings,
                    @"\bDefaultSafeZoneModuleEnabled\s*=\s*SafeZoneFeatureRules\.DefaultSafeZoneModuleEnabled\b"),
                "safe-zone module default must come from SafeZoneFeatureRules.DefaultSafeZoneModuleEnabled");
            Assert(MatchesSourcePattern(settings,
                    @"\bpublic\s+bool\s+zoneSystemEnabled\s*=\s*DefaultZoneSystemEnabled\s*;"),
                "zoneSystemEnabled must default on");
            Assert(MatchesSourcePattern(settings,
                    @"\bpublic\s+bool\s+safeZoneModuleEnabled\s*=\s*DefaultSafeZoneModuleEnabled\s*;"),
                "safeZoneModuleEnabled must default on");
            Assert(MatchesSourcePattern(settings,
                    @"\bpublic\s+bool\s+safeZonesEnabled\s*(?:=\s*false)?\s*;"),
                "safeZonesEnabled fallback must default off");
            Assert(!MatchesSourcePattern(settings, @"\bpublic\s+bool\s+safeZonesEnabled\s*=\s*true\b"),
                "safeZonesEnabled fallback must not default on");
            Assert(MatchesSourcePattern(settings,
                    @"\bpublic\s+bool\s+logSafeZones\s*(?:=\s*false)?\s*;"),
                "safe-zone summary log toggle must default off");
            Assert(MatchesSourcePattern(settings,
                    @"\bpublic\s+bool\s+logSafeZoneVerbose\s*(?:=\s*false)?\s*;"),
                "safe-zone verbose log toggle must default off");
            foreach (string weight in new[]
            {
                "Danger", "Temperature", "Environment", "Distance", "Comfort"
            })
            {
                Assert(MatchesSourcePattern(settings,
                        @"\bpublic\s+int\s+safeZone" + weight + @"Weight\s*=\s*SafeZoneWeights\.Default" + weight + @"\s*;"),
                    "safeZone" + weight + "Weight must default to SafeZoneWeights.Default" + weight);
            }
            Assert(MatchesSourcePattern(settings, @"\bvoid\s+ResetToDefaults\s*\(\s*\)"),
                "settings must expose ResetToDefaults");
            Assert(MatchesSourcePattern(settings, @"\boverride\s+void\s+ExposeData\s*\(\s*\)"),
                "settings must persist through ExposeData");
            Assert(MatchesSourcePattern(settings, @"Scribe_Values\.Look\("),
                "settings must use own Scribe keys");
            Assert(MatchesSourcePattern(settings, @"SafeZoneWeights\.Clamp\("),
                "settings must clamp loaded weights through Core");
        }

        private static void TestContractSecuritySaveComponentDefaults()
        {
            string component = StripComments(ReadSecurityRuntimeFile("Data/AbysmalSecurityGameComponent.cs"));
            Assert(MatchesSourcePattern(component, @"\bCurrentSchemaVersion\s*=\s*1\b")
                    || MatchesSourcePattern(component, @"\bschemaVersion\s*=\s*1\b"),
                "Security save component schema version must be 1");
            Assert(MatchesSourcePattern(component, @"\bschemaVersion\b"),
                "Security save component must scribe schemaVersion");
            Assert(MatchesSourcePattern(component, @"\bpublic\s+bool\s+safeZoneDefaultEnabled\s*;"),
                "safeZoneDefaultEnabled must default off");
            Assert(!MatchesSourcePattern(component, @"\bsafeZoneDefaultEnabled\s*=\s*true\b"),
                "safeZoneDefaultEnabled must not default on");
            Assert(MatchesSourcePattern(component, @"SafeZoneRules\.DefaultNames\(\)"),
                "safeZoneNames must default to the Core [Home] list");
            Assert(MatchesSourcePattern(component, @"List<PawnSafeZoneRecord>\s+entries"),
                "entries must store own PawnSafeZoneRecord models");
            foreach (string key in new[]
            {
                "schemaVersion", "safeZoneNames", "safeZoneDefaultEnabled",
                "safeZoneMapOverrides", "entries"
            })
            {
                Assert(component.Contains("\"" + key + "\"", StringComparison.Ordinal),
                    "Security save component must scribe own key '" + key + "'");
            }
            Assert(MatchesSourcePattern(component, @"\bGetOrCreate\s*\(\s*\)"),
                "Security save component must expose GetOrCreate");
            Assert(MatchesSourcePattern(component, @"override\s+void\s+LoadedGame\s*\(\s*\)"),
                "Security save component must hook LoadedGame");
            Assert(MatchesSourcePattern(component, @"override\s+void\s+StartedNewGame\s*\(\s*\)"),
                "Security save component must hook StartedNewGame");

            string models = StripComments(ReadSecurityRuntimeFile("Data/SafeZoneModels.cs"));
            foreach (string model in new[]
            {
                "PawnSafeZoneRecord", "PawnSafeZoneList", "PawnSafeZoneMemory", "SafeZoneMapOverride"
            })
            {
                Assert(MatchesSourcePattern(models, @"\bclass\s+" + model + @"\b"),
                    "SafeZoneModels must declare " + model);
            }
            string rules = StripComments(ReadSecurityRuntimeFile("Data/SafeZoneDataRules.cs"));
            Assert(rules.Contains("SafeZoneRules.NormalizeNames", StringComparison.Ordinal),
                "SafeZoneDataRules must normalize names through Core SafeZoneRules");
        }

        private static void TestContractSafeZoneApiAndLogPrefix()
        {
            string api = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneApi.cs"));
            Assert(!api.Contains("AssignNormalZoneToAllPawns", StringComparison.Ordinal),
                "SafeZoneApi must drop AssignNormalZoneToAllPawns");
            Assert(!api.Contains("UnlinkMapAndAssignNormalZoneToAllPawns", StringComparison.Ordinal),
                "SafeZoneApi must drop UnlinkMapAndAssignNormalZoneToAllPawns");
            Assert(!api.Contains("NormalZone", StringComparison.Ordinal),
                "SafeZoneApi must not expose normal-zone methods");
            Assert(api.Contains("SafeZoneChanged", StringComparison.Ordinal),
                "SafeZoneApi must expose the SafeZoneChanged event");
            foreach (string member in new[]
            {
                "RegisterRule", "UnregisterRule", "ClearRules", "InvokeRules", "RaiseChanged"
            })
            {
                Assert(api.Contains(member, StringComparison.Ordinal),
                    "SafeZoneApi must keep " + member);
            }

            string log = StripComments(ReadSecurityRuntimeFile("AbysmalSecurityLog.cs"));
            Assert(log.Contains("[Abysmal Security]", StringComparison.Ordinal),
                "AbysmalSecurityLog must use the [Abysmal Security] prefix");
            foreach (string file in CollectSecurityRuntimeFiles())
            {
                string source = File.ReadAllText(file);
                Assert(!source.Contains("[Abysmal Ordered Work]", StringComparison.Ordinal),
                    Path.GetFileName(file) + " must use the [Abysmal Security] log prefix");
            }
        }

        private static void TestContractSecuritySafeZoneServiceRuntime()
        {
            string service = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneService.cs"));
            Assert(MatchesSourcePattern(service, @"namespace\s+Abysmal\.Security\.Services\b"),
                "SafeZoneService must live in Abysmal.Security.Services");
            Assert(MatchesSourcePattern(service, @"\bpublic\s+enum\s+SafeZoneTrigger\b"),
                "SafeZoneService.cs must define the SafeZoneTrigger enum");
            foreach (string member in new[]
            {
                "Manual", "Draft", "Undraft", "Threat", "MapChange", "Spawn", "Load",
                "Periodic", "Calm"
            })
            {
                Assert(MatchesSourcePattern(service, @"\b" + member + @"\s*=\s*\d+"),
                    "SafeZoneTrigger must keep member " + member);
            }
            Assert(MatchesSourcePattern(service, @"\bSafeZoneEvaluation\b"),
                "SafeZoneService.cs must define SafeZoneEvaluation");
            Assert(MatchesSourcePattern(service, @"\bpartial\s+class\s+SafeZoneService\b"),
                "SafeZoneService must be a partial service class");
            Assert(MatchesSourcePattern(service, @"AbysmalSecurityLog\.SafeZone\b")
                    && MatchesSourcePattern(service, @"AbysmalSecurityLog\.SafeZoneVerbose\b"),
                "Safe-zone logging must route through AbysmalSecurityLog flags");
            Assert(service.Contains("[SafeZone]", StringComparison.Ordinal),
                "Safe-zone diagnostic messages keep the [SafeZone] tag");
            Assert(!MatchesSourcePattern(service, @"\bSafeZoneTriggers\b"),
                "SafeZoneTriggers facade stays out of slice 2 (slice 3)");
            Assert(MatchesSourcePattern(service, @"AbysmalSecuritySettings\.SafeZoneFeatureEnabled\b"),
                "Slice-2 runtime must gate on Security's own SafeZoneFeatureEnabled setting");
            Assert(!MatchesSourcePattern(service, @"AbysmalOrderedWorkSettings\b"),
                "Slice-2 runtime must not use Ordered Work settings");
            Assert(!MatchesSourcePattern(service, @"\bPawnWorkOrder\b"),
                "Slice-2 runtime must use PawnSafeZoneRecord instead of PawnWorkOrder");
            Assert(!MatchesSourcePattern(service, @"\bLog\.(Message|Warning|Error)"),
                "Safe-zone logging must go through AbysmalSecurityLog, not Log directly");
        }

        private static void TestContractSecuritySafeZoneResolutionDecoupling()
        {
            string resolution = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneService.Resolution.cs"));
            Assert(MatchesSourcePattern(resolution, @"namespace\s+Abysmal\.Security\.Services\b"),
                "SafeZoneService.Resolution must live in Abysmal.Security.Services");
            Assert(MatchesSourcePattern(resolution, @"\bpartial\s+class\s+SafeZoneService\b"),
                "SafeZoneService.Resolution must extend the partial service class");
            Assert(MatchesSourcePattern(resolution, @"AbysmalSecuritySettings\.CurrentSafeZoneWeights\b"),
                "Scoring must use Security's own CurrentSafeZoneWeights settings");
            foreach (string member in new[]
            {
                "EvaluateInternal", "EvaluateForMap", "ShouldApply", "ApplyResult", "FindMemory",
                "RestorePawn", "GetThreatSnapshot", "BuildThreatPoints", "ScoreCandidate"
            })
            {
                Assert(MatchesSourcePattern(resolution, @"\b" + member + @"\s*\("),
                    "SafeZoneService.Resolution must keep " + member);
            }
            string service = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneService.cs"));
            Assert(MatchesSourcePattern(resolution, @"SafeZoneAssignmentService\.ResolveSafeZoneArea\b")
                    && MatchesSourcePattern(resolution, @"SafeZoneAssignmentService\.ResolveRememberedArea\b")
                    && MatchesSourcePattern(service, @"SafeZoneAssignmentService\.IsUsablePawn\b"),
                "Safe-zone service files must resolve areas through Security's SafeZoneAssignmentService");
            foreach (string source in new[] { service, resolution })
            {
                Assert(!source.Contains("AbysmalOrderedWork", StringComparison.Ordinal),
                    "Slice-2 safe-zone service files must not reference AbysmalOrderedWork");
                Assert(!source.Contains("Abysmal Ordered Work", StringComparison.Ordinal),
                    "Slice-2 safe-zone service files must not mention Abysmal Ordered Work");
                Assert(!source.Contains("Abysmal.OrderedWork", StringComparison.Ordinal),
                    "Slice-2 safe-zone service files must not use the Ordered Work namespace");
                foreach (string forbidden in new[]
                {
                    "NormalZone", "ReconcileFeatureState", "ResetFeatureState",
                    "ApplyEffectiveNormalZone", "RefreshEffectiveNormalZones",
                    "ResolveEffectiveNormalArea", "ResetNormalZoneOverrides",
                    "ResetNormalZoneOverrideForMap", "HasNormalZoneOverrides",
                    "ResolveEntryArea", "ZoneListEntry", "PolicyModels", "ZonePolicyRules"
                })
                {
                    Assert(!MatchesSourcePattern(source, @"\b" + forbidden + @"\b"),
                        "Slice-2 safe-zone service files must not reference normal-zone symbol "
                            + forbidden);
                }
                Assert(!MatchesSourcePattern(source, @"\bZoneAssignmentService\b"),
                    "Slice-2 safe-zone service files must not call Ordered Work's ZoneAssignmentService");
            }
        }

        private static void TestContractSecuritySafeZoneThreatCacheAndNoTickInSlice2()
        {
            // Asserts the E-S7 runtime shape for slice 2: per-map threat snapshots are
            // cached in ConditionalWeakTable and rebuilt only after the 250-tick
            // freshness window; evaluation has no Tick/GameComponentTick entry point and
            // no per-tick full-map scan (that wiring belongs to slice 3).
            string service = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneService.cs"));
            string resolution = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneService.Resolution.cs"));
            string combined = service + "\n" + resolution;
            Assert(MatchesSourcePattern(combined, @"ConditionalWeakTable<Map,\s*MapThreatSnapshot>"),
                "Threat snapshots must be cached per map in a ConditionalWeakTable");
            Assert(MatchesSourcePattern(service, @"\bPeriodicTicks\s*=\s*250\b"),
                "Threat snapshot freshness uses the 250-tick periodic window");
            Assert(MatchesSourcePattern(resolution, @"threatSnapshots\.TryGetValue\(")
                    && MatchesSourcePattern(resolution, @"SafeZoneRules\.IsThreatSnapshotFresh\("),
                "Threat snapshots must be reused until the cached build tick is stale");
            Assert(MatchesSourcePattern(resolution, @"\bInvalidateThreatSnapshot\s*\("),
                "Threat cache invalidation must stay event-driven");
            Assert(!MatchesSourcePattern(combined, @"\bGameComponentTick\b"),
                "Slice 2 must not wire GameComponentTick (slice 3)");
            Assert(!MatchesSourcePattern(combined, @"\bvoid\s+Tick\s*\("),
                "Slice 2 must not add a Tick entry point (slice 3)");
            Assert(!MatchesSourcePattern(combined, @"\bFind\.Maps\b"),
                "Slice 2 must not add a global per-tick map scan over Find.Maps");
            Assert(!MatchesSourcePattern(combined, @"\bHarmonyLib\b"),
                "Slice-2 safe-zone service files must not use HarmonyLib");
        }

        private static void TestContractSecuritySafeZoneSlice3Lifecycle()
        {
            string lifecycle = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneService.Lifecycle.cs"));
            Assert(MatchesSourcePattern(lifecycle, @"namespace\s+Abysmal\.Security\.Services\b"),
                "SafeZoneService.Lifecycle must live in Abysmal.Security.Services");
            Assert(MatchesSourcePattern(lifecycle, @"\bpartial\s+class\s+SafeZoneService\b"),
                "SafeZoneService.Lifecycle must extend the partial service class");
            foreach (string member in new[]
            {
                "Reset", "ReconcileFeatureState", "ReleaseActiveSafeZones",
                "ReleaseManagedRestrictionsForSaveCleanup", "Tick", "HandleTrigger",
                "Evaluate", "ApplySafeZone", "EffectiveKeys", "EntryHasPawnOverrides",
                "ProcessMap", "PruneSafeZoneMemories", "DetectDraftChange",
                "ComputeMapSignature", "GetThreatState"
            })
            {
                Assert(MatchesSourcePattern(lifecycle, @"\b" + member + @"\s*\("),
                    "SafeZoneService.Lifecycle must keep " + member);
            }
            Assert(MatchesSourcePattern(lifecycle, @"\bSaveCleanupRestrictionAction\b"),
                "Lifecycle must keep the local SaveCleanupRestrictionAction rule");
            Assert(MatchesSourcePattern(lifecycle,
                    @"\bSafeZoneFeatureRules\.ShouldReleaseSafeZoneRestriction\b"),
                "Feature-state reconciliation must use Core SafeZoneFeatureRules");
            Assert(MatchesSourcePattern(lifecycle,
                    @"\bAbysmalSecuritySettings\.SafeZoneFeatureEnabled\b"),
                "Feature-state reconciliation must use Security's own SafeZoneFeatureEnabled setting");
            foreach (string forbidden in new[]
            {
                "NormalZone", "ApplyEffectiveNormalZone", "RefreshEffectiveNormalZones",
                "ResolveEffectiveNormalArea", "ResetNormalZoneOverrides",
                "ResetNormalZoneOverrideForMap", "HasNormalZoneOverrides",
                "ResolveEntryArea", "ZoneListEntry", "PolicyModels", "ZonePolicyRules",
                "ZoneAssignmentService", "PawnWorkOrder", "HarmonyLib", "AbysmalOrderedWork"
            })
            {
                Assert(!MatchesSourcePattern(lifecycle, @"\b" + forbidden + @"\b"),
                    "Slice-3 lifecycle must not reference normal-zone or Ordered Work symbol "
                        + forbidden);
            }
            Assert(!lifecycle.Contains("Abysmal Ordered Work", StringComparison.Ordinal),
                "Slice-3 lifecycle must not mention Abysmal Ordered Work");
            Assert(!lifecycle.Contains("Abysmal.OrderedWork", StringComparison.Ordinal),
                "Slice-3 lifecycle must not use the Ordered Work namespace");
        }

        private static void TestContractSecuritySafeZoneSlice3Triggers()
        {
            string triggers = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneTriggers.cs"));
            Assert(MatchesSourcePattern(triggers, @"namespace\s+Abysmal\.Security\.Services\b"),
                "SafeZoneTriggers must live in Abysmal.Security.Services");
            Assert(MatchesSourcePattern(triggers, @"\bpublic\s+static\s+class\s+SafeZoneTriggers\b"),
                "SafeZoneTriggers must be a public static facade");
            Assert(MatchesSourcePattern(triggers,
                    @"public\s+static\s+void\s+Notify\s*\(\s*SafeZoneTrigger\s+kind\s*,\s*Map\?\s+map\s*=\s*null\s*\)"),
                "SafeZoneTriggers must expose Notify(SafeZoneTrigger, Map? = null)");
            Assert(MatchesSourcePattern(triggers,
                    @"SafeZoneService\.HandleTrigger\s*\(\s*kind\s*,\s*map\s*\)"),
                "SafeZoneTriggers.Notify must forward to SafeZoneService.HandleTrigger");
        }

        private static void TestContractSecuritySafeZoneSlice3Api()
        {
            string api = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneApi.cs"));
            Assert(MatchesSourcePattern(api,
                    @"public\s+static\s+SafeZoneEvaluation\?\s+Evaluate\s*\(\s*Pawn\?\s+pawn\s*,\s*bool\s+force\s*=\s*false\s*\)"),
                "SafeZoneApi must expose Evaluate(Pawn?, bool = false)");
            Assert(MatchesSourcePattern(api,
                    @"public\s+static\s+bool\s+ApplySafeZone\s*\(\s*Pawn\?\s+pawn\s*\)"),
                "SafeZoneApi must expose ApplySafeZone(Pawn?)");
            Assert(MatchesSourcePattern(api,
                    @"public\s+static\s+List<string>\s+EffectiveKeys\s*\(\s*Pawn\?\s+pawn\s*\)"),
                "SafeZoneApi must expose EffectiveKeys(Pawn?)");
            Assert(api.Contains("SafeZoneService.Evaluate(pawn, force)", StringComparison.Ordinal),
                "SafeZoneApi.Evaluate must forward to SafeZoneService.Evaluate");
            Assert(api.Contains("SafeZoneService.ApplySafeZone(pawn)", StringComparison.Ordinal),
                "SafeZoneApi.ApplySafeZone must forward to SafeZoneService.ApplySafeZone");
            Assert(api.Contains("SafeZoneService.EffectiveKeys(pawn)", StringComparison.Ordinal),
                "SafeZoneApi.EffectiveKeys must forward to SafeZoneService.EffectiveKeys");
            Assert(!MatchesSourcePattern(api, @"\bNormalZone\b"),
                "SafeZoneApi must not expose normal-zone methods");
            Assert(!api.Contains("AssignNormalZoneToAllPawns", StringComparison.Ordinal),
                "SafeZoneApi must drop AssignNormalZoneToAllPawns");
            Assert(!api.Contains("UnlinkMapAndAssignNormalZoneToAllPawns", StringComparison.Ordinal),
                "SafeZoneApi must drop UnlinkMapAndAssignNormalZoneToAllPawns");
        }

        private static void TestContractSecuritySafeZoneSlice3Component()
        {
            string component = StripComments(ReadSecurityRuntimeFile("Data/AbysmalSecurityGameComponent.cs"));
            Assert(MatchesSourcePattern(component, @"override\s+void\s+GameComponentTick\s*\(\s*\)"),
                "Security game component must override GameComponentTick");
            Assert(MatchesSourcePattern(component, @"TicksGame\s*%\s*250\s*==\s*0"),
                "Security game component must gate its update loop on the 250-tick window");
            Assert(MatchesSourcePattern(component, @"SafeZoneService\.Tick\s*\(\s*\)"),
                "Security game component must call SafeZoneService.Tick");
            Assert(Regex.Matches(component, @"SafeZoneService\.Reset\s*\(\s*\)").Count >= 3,
                "Security game component must reset the service on construct, load and new game");
            Assert(MatchesSourcePattern(component,
                    @"override\s+void\s+LoadedGame\s*\(\s*\)[\s\S]*?SafeZoneTriggers\.Notify\s*\(\s*SafeZoneTrigger\.Load\s*,\s*null\s*\)"),
                "LoadedGame must notify the Load trigger");
            Assert(MatchesSourcePattern(component,
                    @"override\s+void\s+StartedNewGame\s*\(\s*\)[\s\S]*?SafeZoneTriggers\.Notify\s*\(\s*SafeZoneTrigger\.Spawn\s*,\s*null\s*\)"),
                "StartedNewGame must notify the Spawn trigger");
            Assert(!MatchesSourcePattern(component, @"\bNormalZone\b"),
                "Security game component must not reference normal-zone symbols");
            Assert(!component.Contains("AbysmalOrderedWork", StringComparison.Ordinal),
                "Security game component must not reference AbysmalOrderedWork");
            Assert(!MatchesSourcePattern(component, @"\bHarmonyLib\b"),
                "Security game component must not use HarmonyLib");
        }

        private static void TestContractSecuritySafeZoneSlice3NoCrossModOrHarmony()
        {
            foreach (string relative in new[]
            {
                "Services/SafeZoneService.Lifecycle.cs",
                "Services/SafeZoneTriggers.cs",
                "Services/SafeZoneApi.cs",
                "Data/AbysmalSecurityGameComponent.cs"
            })
            {
                string source = ReadSecurityRuntimeFile(relative);
                Assert(!source.Contains("AbysmalOrderedWork", StringComparison.Ordinal),
                    relative + " must not reference AbysmalOrderedWork");
                Assert(!source.Contains("Abysmal Ordered Work", StringComparison.Ordinal),
                    relative + " must not mention Abysmal Ordered Work");
                Assert(!source.Contains("Abysmal.OrderedWork", StringComparison.Ordinal),
                    relative + " must not use the Ordered Work namespace");
                Assert(!source.Contains("HarmonyLib", StringComparison.Ordinal),
                    relative + " must not reference HarmonyLib");
                Assert(!source.Contains("brrainz.harmony", StringComparison.OrdinalIgnoreCase),
                    relative + " must not reference Harmony");
            }
        }

        private static readonly string[] RequiredSecurityUiFiles =
        {
            "UI/AbysmalSecurityText.cs",
            "UI/SafeZoneUi.cs",
            "UI/Dialog_SafeZoneManager.cs",
            "UI/Dialog_SafeZoneCandidatePicker.cs",
            "UI/Dialog_SafeZoneScopePicker.cs",
            "AbysmalSecurityMod.SettingsWindow.cs"
        };

        private static List<string> CollectSecurityUiFiles()
        {
            string directory = Path.Combine(RepoRoot(), "Source", "Abysmal.Security", "UI");
            Assert(Directory.Exists(directory), "Source/Abysmal.Security/UI missing: " + directory);
            List<string> files = new List<string>();
            CollectFiles(directory, "*.cs", files);
            return files;
        }

        private static void TestContractSecurityUiNoCrossModOrHarmony()
        {
            foreach (string relativePath in RequiredSecurityUiFiles) { ReadSecurityRuntimeFile(relativePath); }
            foreach (string file in CollectSecurityRuntimeFiles())
            {
                string source = File.ReadAllText(file);
                string name = file.Replace(RepoRoot(), "").TrimStart('\\', '/');
                Assert(!source.Contains("AbysmalOrderedWork", StringComparison.Ordinal), name + " must not reference AbysmalOrderedWork");
                Assert(!source.Contains("Abysmal Ordered Work", StringComparison.Ordinal), name + " must not mention Abysmal Ordered Work");
                Assert(!source.Contains("Abysmal.OrderedWork", StringComparison.Ordinal), name + " must not use the Ordered Work namespace");
                Assert(!source.Contains("HarmonyLib", StringComparison.Ordinal), name + " must not reference HarmonyLib");
                Assert(!source.Contains("brrainz.harmony", StringComparison.OrdinalIgnoreCase), name + " must not reference Harmony");
                Assert(!MatchesSourcePattern(source, @"\bclass\s+\w*Harmony\w*\b"), name + " must not declare a Harmony patch class");
            }
            foreach (string file in CollectSecurityUiFiles())
            {
                string source = File.ReadAllText(file);
                Assert(!source.Contains("AbysmalOrderedWorkText", StringComparison.Ordinal), Path.GetFileName(file) + " must not use Ordered Work text helpers");
                Assert(MatchesSourcePattern(source, @"\bnamespace\s+Abysmal\.Security\.UI\b") || file.EndsWith("AbysmalSecurityText.cs", StringComparison.Ordinal),
                    Path.GetFileName(file) + " must live in Abysmal.Security.UI");
            }
        }

        private static void TestContractSecurityUiDialogsExtracted()
        {
            foreach (string relativePath in RequiredSecurityUiFiles) { ReadSecurityRuntimeFile(relativePath); }
            string dialog = StripComments(ReadSecurityRuntimeFile("UI/Dialog_SafeZoneManager.cs"));
            Assert(MatchesSourcePattern(dialog, @"\bclass\s+Dialog_SafeZoneManager\s*:\s*Window\b"), "Dialog_SafeZoneManager must be a Window");
            foreach (string token in new[]
            {
                "SafeZoneStore", "SafeZoneAssignmentService.SafeZoneCandidates", "SafeZoneService", "SafeZoneTriggers", "SafeZoneRules",
                "AbysmalSecurityMod.SafeZoneUiEnabled", "AbysmalSecurityText.T", "SafeZoneRules.BuildScopeMenuEntries",
                "SafeZoneService.HasAnyMapOverrides", "SafeZoneService.HasAnyPawnOverrides", "SafeZoneService.HasPawnOverridesOnMap",
                "SafeZoneService.ResetAllOverrides", "SafeZoneService.ResetAllPawnOverrides", "SafeZoneService.ResetAllMapOverrides",
                "SafeZoneService.ResetAllPawnOverridesOnMap"
            })
            {
                Assert(dialog.Contains(token, StringComparison.Ordinal), "Dialog_SafeZoneManager must use " + token);
            }
            string candidate = StripComments(ReadSecurityRuntimeFile("UI/Dialog_SafeZoneCandidatePicker.cs"));
            Assert(MatchesSourcePattern(candidate, @"\bclass\s+Dialog_SafeZoneCandidatePicker\s*:\s*Window\b"), "Dialog_SafeZoneCandidatePicker must be a Window");
            foreach (string token in new[] { "SafeZoneRules.CandidateMatchesSearch", "SafeZoneRules.CandidateRowLabel", "SafeZoneRules.CandidateMapsDetail", "SafeZoneRules.CandidateTooltip" })
            {
                Assert(candidate.Contains(token, StringComparison.Ordinal), "Dialog_SafeZoneCandidatePicker must use " + token);
            }
            string scope = StripComments(ReadSecurityRuntimeFile("UI/Dialog_SafeZoneScopePicker.cs"));
            Assert(MatchesSourcePattern(scope, @"\bclass\s+Dialog_SafeZoneScopePicker\s*:\s*Window\b"), "Dialog_SafeZoneScopePicker must be a Window");
            foreach (string token in new[] { "SafeZoneScopeMenuEntry", "ResetConfirmSeconds", "armedReset" })
            {
                Assert(scope.Contains(token, StringComparison.Ordinal), "Dialog_SafeZoneScopePicker must keep " + token);
            }
            Assert(!File.Exists(Path.Combine(RepoRoot(), "Source", "Abysmal.Security", "UI", "Dialog_WorkControlDetails.Zone.Safe.cs")),
                "Per-pawn safe-zone UI is deferred to E3b and must not be moved in E3a");
        }

        private static void TestContractSecurityUiNoMainTabOrNormalZonePort()
        {
            string rootDir = RepoRoot();
            List<string> runtimeFiles = CollectSecurityRuntimeFiles();
            foreach (string file in runtimeFiles)
            {
                string source = StripComments(File.ReadAllText(file));
                Assert(!MatchesSourcePattern(source, @"\bMainButtonDef\b"),
                    Path.GetFileName(file) + " must not add a Security main tab");
                Assert(!MatchesSourcePattern(source, @"\bMainTabWindow\w*\b"),
                    Path.GetFileName(file) + " must not add a Security main tab window");
            }
            string defsDir = Path.Combine(rootDir, "Defs");
            if (Directory.Exists(defsDir))
            {
                List<string> defFiles = new List<string>();
                CollectFiles(defsDir, "*.xml", defFiles);
                foreach (string defFile in defFiles)
                {
                    Assert(!File.ReadAllText(defFile).Contains("MainButtonDef", StringComparison.Ordinal),
                        "Defs must not add a Security MainButtonDef: " + defFile);
                }
            }
            foreach (string file in CollectSecurityUiFiles())
            {
                string source = StripComments(File.ReadAllText(file));
                foreach (string forbidden in new[]
                {
                    "Dialog_ZonePicker", "Dialog_WorkControlDetails", "ZoneListEntry",
                    "ZoneAreaInfo", "ZonePolicyRules", "ApplyAllNormal", "NormalZone",
                    "ResolveEntryArea", "DescribeMapAreas", "TryCreateZoneArea",
                    "PawnSafeZoneTooltip", "Dialog_ZoneManager"
                })
                {
                    Assert(!MatchesSourcePattern(source, @"\b" + forbidden + @"\b"),
                        Path.GetFileName(file) + " must not port normal-zone dialog code " + forbidden);
                }
            }
        }

        private static void TestContractSecuritySettingsEntryOpensDialogAndUsesModuleSwitch()
        {
            string settingsWindow = StripComments(ReadSecurityRuntimeFile("AbysmalSecurityMod.SettingsWindow.cs"));
            string mod = StripComments(ReadSecurityRuntimeFile("AbysmalSecurityMod.cs"));
            string combined = settingsWindow + "\n" + mod + "\n" + StripComments(ReadSecurityRuntimeFile("UI/SafeZoneUi.cs"));
            Assert(settingsWindow.Contains("SafeZoneUi.WeightSlider", StringComparison.Ordinal), "Settings entry must use Security weight sliders");
            Assert(MatchesSourcePattern(settingsWindow, @"override\s+void\s+DoSettingsWindowContents\s*\(\s*Rect\s+inRect\s*\)"), "Security Mod must override DoSettingsWindowContents");
            Assert(MatchesSourcePattern(settingsWindow, @"Find\.WindowStack\.Add\s*\(\s*new\s+Dialog_SafeZoneManager"), "Settings entry must open Dialog_SafeZoneManager");
            foreach (string token in new[]
            {
                "Settings.zoneSystemEnabled", "Settings.safeZoneModuleEnabled", "SafeZoneStore.CopyDefaultEnabled", "SafeZoneStore.SaveDefaultEnabled",
                "SafeZoneService.ReconcileFeatureState", "SafeZoneTriggers.Notify", "ApplySafeZoneModuleSwitch", "SafeZoneSwitches.ModuleId",
                "SafeZoneWeights.Clamp", "AbysmalSecurityText.T"
            })
            {
                Assert(combined.Contains(token, StringComparison.Ordinal), "Settings entry and module must use " + token);
            }
            Assert(MatchesSourcePattern(mod, @"\bSafeZoneSwitches\.Register\s*\(\s*graph\s*\)"), "Mod must register the safe-zone switch nodes");
            Assert(MatchesSourcePattern(combined, @"\b(?:Switches\.(?:SetEnabled|Enable|Disable)|ApplySafeZoneModuleSwitch)\s*\("), "Settings/module must drive the Core switch graph state");
            Assert(MatchesSourcePattern(combined, @"\bSafeZoneModuleSwitchEnabled\b"), "Safe-zone UI must honour the Core module switch state");
        }

        private static void TestContractSecurityUiLocalizationParityAndUnusedKeys()
        {
            HashSet<string> codeKeys = new HashSet<string>(StringComparer.Ordinal);
            Regex keyPattern = new Regex(@"""(Abysmal\.Security\.[A-Za-z0-9_.]+)""");
            foreach (string file in CollectSecurityRuntimeFiles())
            {
                string source = File.ReadAllText(file);
                foreach (Match match in keyPattern.Matches(source))
                {
                    codeKeys.Add(match.Groups[1].Value);
                }
            }
            string[] requiredKeys =
            {
                "Abysmal.Security.Zone.Manager.SafeZonesTitle", "Abysmal.Security.Zone.Manager.SafeZoneAdd",
                "Abysmal.Security.Zone.Manager.ScopePickerTitle", "Abysmal.Security.Zone.SafeZoneCandidatePickerTitle",
                "Abysmal.Security.Zone.SafeZones.Home", "Abysmal.Security.Common.NoMatches",
                "Abysmal.Security.Config.General.ZoneSystemEnabled", "Abysmal.Security.Config.General.SafeZoneSection",
                "Abysmal.Security.Config.General.SafeZonesEnabled", "Abysmal.Security.Config.General.SafeZonesOpen"
            };
            foreach (string key in requiredKeys) { Assert(codeKeys.Contains(key), "UI code must reference localization key " + key); }
            foreach (string language in new[] { "English", "Spanish", "SpanishLatin" })
            {
                string path = Path.Combine(RepoRoot(), "Languages", language, "Keyed", "Abysmal.Security.xml");
                List<string> keys;
                List<string> errors = CollectLocalizationErrors(path, out keys);
                Assert(errors.Count == 0, language + ": " + string.Join("; ", errors));
                HashSet<string> languageKeys = new HashSet<string>(keys, StringComparer.Ordinal);
                foreach (string key in codeKeys)
                {
                    Assert(languageKeys.Contains(key),
                        language + " is missing code key " + key);
                }
                foreach (string key in requiredKeys)
                {
                    Assert(languageKeys.Contains(key),
                        language + " is missing required key " + key);
                }
                foreach (string key in languageKeys)
                {
                    if (string.Equals(key, "Abysmal.Security.ModName", StringComparison.Ordinal))
                    {
                        continue;
                    }
                    Assert(codeKeys.Contains(key),
                        language + " has unused localization key " + key);
                }
            }
        }

        private static string DocBlockBefore(string source, string memberPattern)
        {
            string normalized = source.Replace("\r\n", "\n");
            Match match = Regex.Match(normalized,
                @"((?:[ \t]*///[^\n]*\n)+)[ \t]*" + memberPattern);
            return match.Success ? match.Groups[1].Value : "";
        }

        private static void TestContractSafeZoneConsumerApiSurface()
        {
            string raw = ReadSecurityRuntimeFile("Services/SafeZoneConsumerApi.cs");
            string api = StripComments(raw);
            Assert(MatchesSourcePattern(api, @"namespace\s+Abysmal\.Security\.Services\b"),
                "SafeZoneConsumerApi must live in Abysmal.Security.Services");
            Assert(MatchesSourcePattern(api, @"\bpublic\s+static\s+class\s+SafeZoneConsumerApi\b"),
                "SafeZoneConsumerApi must be a public static class");
            Assert(MatchesSourcePattern(api,
                    @"\bpublic\s+const\s+string\s+OwnerPackageId\s*=\s*""Abysmal683\.AbysmalSecurity""\s*;"),
                "SafeZoneConsumerApi must expose OwnerPackageId Abysmal683.AbysmalSecurity");
            Assert(MatchesSourcePattern(api, @"\bpublic\s+static\s+bool\s+IsAvailable\s*\{"),
                "SafeZoneConsumerApi must expose IsAvailable property");
            Assert(MatchesSourcePattern(api, @"\bpublic\s+static\s+bool\s+IsAuthoritativeOwner\s*\{"),
                "SafeZoneConsumerApi must expose IsAuthoritativeOwner marker");

            Assert(MatchesSourcePattern(api, @"\bpublic\s+enum\s+SafeZoneLayer\b"),
                "SafeZoneConsumerApi must declare SafeZoneLayer");
            foreach (string layer in new[] { "GlobalSharedDefault", "MapOverride", "PawnOwnOverride" })
            {
                Assert(MatchesSourcePattern(api, @"\b" + layer + @"\s*=\s*\d+"),
                    "SafeZoneLayer must declare " + layer);
            }
            foreach (string dto in new[] { "SafeZoneEntry", "SafeZonePawnState", "SafeZoneMapState" })
            {
                Assert(MatchesSourcePattern(api, @"\bpublic\s+sealed\s+class\s+" + dto + @"\b"),
                    "SafeZoneConsumerApi must declare public DTO " + dto);
            }

            foreach (string signature in new[]
            {
                @"public\s+static\s+SafeZonePawnState\?\s+GetPawnState\s*\(\s*Pawn\?\s+pawn\s*,\s*Map\?\s+map\s*\)",
                @"public\s+static\s+SafeZoneMapState\?\s+GetMapState\s*\(\s*Map\?\s+map\s*\)",
                @"public\s+static\s+bool\s+HasRestoreMemory\s*\(\s*Pawn\?\s+pawn\s*,\s*Map\?\s+map\s*\)",
                @"public\s+static\s+List<string>\s+GetCandidateNames\s*\(\s*IEnumerable<string>\?\s+presentNames\s*=\s*null\s*\)",
                @"public\s+static\s+bool\s+SetPawnOwnOverride\s*\(\s*Pawn\?\s+pawn\s*,\s*Map\?\s+map\s*,\s*bool\s+own\s*\)",
                @"public\s+static\s+bool\s+SetPawnOwnNames\s*\(\s*Pawn\?\s+pawn\s*,\s*Map\?\s+map\s*,\s*IEnumerable<string>\?\s+names\s*\)",
                @"public\s+static\s+bool\s+ClearPawnOwnNames\s*\(\s*Pawn\?\s+pawn\s*,\s*Map\?\s+map\s*\)",
                @"public\s+static\s+bool\s+SetPawnEnabledOverride\s*\(\s*Pawn\?\s+pawn\s*,\s*Map\?\s+map\s*,\s*bool\s+enabled\s*\)",
                @"public\s+static\s+bool\s+ClearPawnEnabledOverride\s*\(\s*Pawn\?\s+pawn\s*,\s*Map\?\s+map\s*\)",
                @"public\s+static\s+bool\s+ResetPawnOverridesOnMap\s*\(\s*Pawn\?\s+pawn\s*,\s*Map\?\s+map\s*\)",
                @"public\s+static\s+bool\s+ResetPawnOverrides\s*\(\s*Pawn\?\s+pawn\s*\)",
                @"public\s+static\s+int\s+ResetAllOverrides\s*\(\s*\)",
                @"public\s+static\s+int\s+ResetAllPawnOverrides\s*\(\s*\)",
                @"public\s+static\s+int\s+ResetAllMapOverrides\s*\(\s*\)",
                @"public\s+static\s+int\s+ResetAllPawnOverridesOnMap\s*\(\s*Map\?\s+map\s*\)"
            })
            {
                Assert(MatchesSourcePattern(api, signature),
                    "SafeZoneConsumerApi is missing contract signature: " + signature);
            }

            Assert(!MatchesSourcePattern(api, @"\binterface\s+\w+"),
                "SafeZoneConsumerApi must not introduce an interface dependency");
            Assert(!MatchesSourcePattern(api,
                    @"public\s+[^\n]*\b(PawnSafeZoneRecord|PawnSafeZoneList|SafeZoneMapOverride|AbysmalSecurityGameComponent|PawnSafeZoneMemory)\b"),
                "SafeZoneConsumerApi must not expose internal store types");
            foreach (string forbidden in new[]
            {
                "AbysmalOrderedWork", "Abysmal.OrderedWork", "Abysmal Ordered Work",
                "HarmonyLib", "brrainz.harmony", "PawnWorkOrder"
            })
            {
                Assert(!raw.Contains(forbidden, StringComparison.Ordinal),
                    "SafeZoneConsumerApi must not contain token " + forbidden);
            }
            string apiEvent = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneApi.cs"));
            Assert(!MatchesSourcePattern(apiEvent, @"\bNormalZone\b")
                    && !apiEvent.Contains("AssignNormalZoneToAllPawns", StringComparison.Ordinal),
                "SafeZoneApi must still have no normal-zone methods");
            Assert(!MatchesSourcePattern(api, @"\bNormalZone\b"),
                "SafeZoneConsumerApi must not expose normal-zone methods");
        }

        private static void TestContractSafeZoneConsumerApiDocumentationAndGuards()
        {
            string raw = ReadSecurityRuntimeFile("Services/SafeZoneConsumerApi.cs");
            string api = StripComments(raw);
            Assert(MatchesSourcePattern(api, @"!IsAvailable"),
                "SafeZoneConsumerApi must guard module availability through !IsAvailable");
            Assert(MatchesSourcePattern(api, @"\bpawn\s*==\s*null") 
                    && MatchesSourcePattern(api, @"\bmap\s*==\s*null"),
                "SafeZoneConsumerApi must guard null pawn and map inputs");
            Assert(MatchesSourcePattern(api, @"\btry\b") && MatchesSourcePattern(api, @"\bcatch\s*\(\s*Exception"),
                "SafeZoneConsumerApi must wrap calls in a no-throw boundary");
            Assert(api.Contains("AbysmalSecurityLog.ErrorOnce", StringComparison.Ordinal),
                "SafeZoneConsumerApi must report swallowed exceptions through AbysmalSecurityLog");
            Assert(MatchesSourcePattern(api, @"\bSafeZoneFeatureRules\.IsSafeZoneFeatureEnabled\b"),
                "SafeZoneConsumerApi availability must use Core SafeZoneFeatureRules");
            Assert(MatchesSourcePattern(api, @"\bSafeZoneModuleSwitchEnabled\b"),
                "SafeZoneConsumerApi availability must honour the module switch");

            Dictionary<string, string[]> expectations = new Dictionary<string, string[]>
            {
                { "IsAvailable", new[] { "unavailable", "soft", "optional", "no hard dependency" } },
                { "IsAuthoritativeOwner", new[] { "unavailable", "soft", "optional", "no hard dependency" } },
                { "GetPawnState", new[] { "Returns null", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "GetMapState", new[] { "Returns null", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "HasRestoreMemory", new[] { "false", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "GetCandidateNames", new[] { "empty", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "SetPawnOwnOverride", new[] { "false", "no-op", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "SetPawnOwnNames", new[] { "false", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "ClearPawnOwnNames", new[] { "false", "no-op", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "SetPawnEnabledOverride", new[] { "false", "no-op", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "ClearPawnEnabledOverride", new[] { "false", "no-op", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "ResetPawnOverridesOnMap", new[] { "false", "no-op", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "ResetPawnOverrides", new[] { "false", "no-op", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "ResetAllOverrides", new[] { "0", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "ResetAllPawnOverrides", new[] { "0", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "ResetAllMapOverrides", new[] { "0", "unavailable", "null", "soft", "optional", "no hard dependency" } },
                { "ResetAllPawnOverridesOnMap", new[] { "0", "no-op", "unavailable", "null", "soft", "optional", "no hard dependency" } }
            };
            foreach (KeyValuePair<string, string[]> expectation in expectations)
            {
                string block = DocBlockBefore(raw,
                    @"public\s+static\s+[^\n]+?\b" + expectation.Key + @"\s*(?:\(|\{)");
                Assert(block.Length > 0,
                    "SafeZoneConsumerApi member " + expectation.Key + " is missing XML documentation");
                foreach (string token in expectation.Value)
                {
                    Assert(block.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0,
                        "SafeZoneConsumerApi " + expectation.Key + " documentation must mention '" + token + "'");
                }
            }
        }

        private static void TestContractSafeZoneConsumerApiDelegation()
        {
            string api = StripComments(ReadSecurityRuntimeFile("Services/SafeZoneConsumerApi.cs"));
            foreach (string token in new[]
            {
                "SafeZoneStore.CopyEffectivePawnNames(",
                "SafeZoneStore.CopyEffectivePawnEnabled(",
                "SafeZoneStore.CopyEffectiveMapNames(",
                "SafeZoneStore.CopyEffectiveMapEnabled(",
                "SafeZoneStore.CopyPawnMapNames(",
                "SafeZoneStore.FindPawnMapList(",
                "SafeZoneStore.HasMapOverride(",
                "SafeZoneStore.SetPawnMapMode(",
                "SafeZoneStore.SavePawnMapNames(",
                "SafeZoneStore.SavePawnMapEnabled(",
                "SafeZoneAssignmentService.SafeZoneCandidates(",
                "SafeZoneService.FindMemory(",
                "SafeZoneService.ResetAllOverrides(",
                "SafeZoneService.ResetAllPawnOverrides(",
                "SafeZoneService.ResetAllMapOverrides(",
                "SafeZoneService.ResetAllPawnOverridesOnMap(",
                "SafeZoneService.ResetPawnOverridesOnMap(",
                "SafeZoneService.ResetPawnOverrides(",
                "SafeZoneApi.RaiseChanged(",
                "SafeZoneTriggers.Notify("
            })
            {
                Assert(api.Contains(token, StringComparison.Ordinal),
                    "SafeZoneConsumerApi must delegate through " + token);
            }
            foreach (string forbidden in new[]
            {
                "new PawnSafeZoneList", "new PawnSafeZoneRecord", "new SafeZoneMapOverride",
                "safeZoneMapLists", ".safeZoneNames", ".safeZoneMapOverrides",
                "NormalizeNames(", "NormalizeEnabledOverride("
            })
            {
                Assert(!api.Contains(forbidden, StringComparison.Ordinal),
                    "SafeZoneConsumerApi must not duplicate store rules: " + forbidden);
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

        private static void TestSafeZoneLinkedMapScopes()
        {
            Assert(SafeZoneRules.UseMapOverride(true),
                "Any map with an override uses it");
            Assert(!SafeZoneRules.UseMapOverride(false),
                "A linked map without override uses the shared config");
            List<string> shared = new List<string> { "Home", "Barn" };
            List<string> map = new List<string> { "Docs" };
            AssertSequence(new[] { "Docs" },
                SafeZoneRules.MapEffectiveNames(true, map, shared));
            AssertSequence(new[] { "Home", "Barn" },
                SafeZoneRules.MapEffectiveNames(false, map, shared));
            Assert(SafeZoneRules.IsEnabled(false, true, true,
                    SafeZoneEnabledOverride.Inherit),
                "An unlinked map's enabled override beats global off");
            Assert(!SafeZoneRules.IsEnabled(true, true, false,
                    SafeZoneEnabledOverride.Inherit),
                "An unlinked map's disabled override beats global on");
            Assert(SafeZoneRules.CanToggleMapOverride(true),
                "R47 S73: every concrete map can link/unlink its override");
            Assert(!SafeZoneRules.CanToggleMapOverride(false),
                "No map cannot toggle an override");
            Assert(SafeZoneRules.ResolveScopeControlState(true, true)
                    == SafeZoneScopeControlState.Override,
                "A map with an override shows its unique state");
            Assert(SafeZoneRules.ResolveScopeControlState(true, false)
                    == SafeZoneScopeControlState.Inherits,
                "A linked map without an override shows the shared state");
        }

        private static void TestSafeZoneLayeredOverrides()
        {
            List<string> global = new List<string> { "Home", "Barn" };
            List<string> map = new List<string> { "Docs" };
            List<string> pawnMap = new List<string> { "Farm" };
            AssertSequence(new[] { "Farm" },
                SafeZoneRules.EffectiveNames(true, pawnMap, true, map, global));
            AssertSequence(new[] { "Docs" },
                SafeZoneRules.EffectiveNames(false, pawnMap, true, map, global));
            AssertSequence(new[] { "Home", "Barn" },
                SafeZoneRules.EffectiveNames(false, null, false, map, global));
            AssertEqual(0, SafeZoneRules.EffectiveNames(true, new List<string>(),
                true, map, global).Count);
            AssertEqual(0, SafeZoneRules.EffectiveNames(false, null,
                true, new List<string>(), global).Count);
            AssertEqual(0, SafeZoneRules.EffectiveNames(false, null,
                false, null, new List<string>()).Count);

            AssertSequence(new[] { "Docs" },
                SafeZoneRules.MapEffectiveNames(true, map, global));
            AssertSequence(new[] { "Home", "Barn" },
                SafeZoneRules.MapEffectiveNames(false, map, global));
            AssertSequence(new[] { "Docs" }, SafeZoneRules.CopyNamesForOverride(map));
            AssertSequence(new[] { "Home" }, SafeZoneRules.CopyNamesForOverride(null));
            AssertEqual(0, SafeZoneRules.CopyNamesForOverride(new List<string>()).Count);

            Assert(SafeZoneRules.IsEnabled(false, true, true,
                SafeZoneEnabledOverride.Inherit),
                "Map enabled default overrides global off");
            Assert(!SafeZoneRules.IsEnabled(true, true, false,
                SafeZoneEnabledOverride.Inherit),
                "Map disabled default overrides global on");
            Assert(!SafeZoneRules.IsEnabled(false, false, false,
                SafeZoneEnabledOverride.Inherit),
                "Absent map override uses global off");
            Assert(SafeZoneRules.IsEnabled(true, false, false,
                SafeZoneEnabledOverride.Inherit),
                "Absent map override uses global on");
            Assert(SafeZoneRules.IsEnabled(false, true, false,
                SafeZoneEnabledOverride.On),
                "Pawn On overrides map and global off");
            Assert(!SafeZoneRules.IsEnabled(true, true, true,
                SafeZoneEnabledOverride.Off),
                "Pawn Off overrides map and global on");
        }

        private static void TestPawnZoneClipboardSnapshot()
        {
            ZoneBinding first = new ZoneBinding
            {
                MapUniqueId = 1,
                AreaId = 10,
                AreaUniqueId = " area-1 ",
                AreaLabel = " Docs ",
                ZoneKey = " docs "
            };
            ZoneBinding unrestricted = new ZoneBinding
            {
                MapUniqueId = 2,
                AreaId = 5,
                AreaUniqueId = "old-area",
                AreaLabel = "Old",
                ZoneKey = "old",
                Unrestricted = true
            };
            ZoneBinding duplicate = new ZoneBinding
            {
                MapUniqueId = 1,
                AreaId = 11,
                AreaUniqueId = "area-2",
                AreaLabel = " Barn",
                ZoneKey = ""
            };
            ZoneBinding invalid = new ZoneBinding { MapUniqueId = -1, AreaId = 9 };
            List<ZoneBinding> bindings = SafeZoneRules.CopyClipboardBindings(
                new[] { first, unrestricted, duplicate, invalid, null });
            AssertEqual(2, bindings.Count);
            AssertEqual(11, bindings[0].AreaId);
            AssertEqual("area-2", bindings[0].AreaUniqueId);
            AssertEqual("Barn", bindings[0].AreaLabel);
            Assert(!bindings[0].Unrestricted, "Duplicate map binding is replaced by the last one");
            Assert(!ReferenceEquals(first, bindings[0]),
                "Clipboard binding is an independent copy");
            Assert(bindings[1].Unrestricted, "Unrestricted binding stays unrestricted");
            AssertEqual(0, bindings[1].AreaId);
            AssertEqual("", bindings[1].AreaUniqueId);
            AssertEqual("", bindings[1].AreaLabel);
            AssertEqual("", bindings[1].ZoneKey);

            SafeZoneClipboardList crowded = new SafeZoneClipboardList
            {
                MapUniqueId = 1,
                Names = new List<string> { " home ", "Docs", "DOCS", "", "a", "b", "c" }
            };
            SafeZoneClipboardList empty = new SafeZoneClipboardList
            {
                MapUniqueId = 2,
                Names = new List<string>(),
                EnabledOverride = SafeZoneEnabledOverride.Off
            };
            SafeZoneClipboardList replacement = new SafeZoneClipboardList
            {
                MapUniqueId = 1,
                Names = new List<string> { "Barn" },
                EnabledOverride = SafeZoneEnabledOverride.On
            };
            SafeZoneClipboardList invalidList = new SafeZoneClipboardList
            {
                MapUniqueId = -1,
                Names = new List<string> { "x" }
            };
            List<SafeZoneClipboardList> lists = SafeZoneRules.CopyClipboardSafeLists(
                new[] { crowded, empty, replacement, invalidList, null });
            replacement.Names.Add("Injected");
            AssertEqual(2, lists.Count);
            AssertEqual(1, lists[0].MapUniqueId);
            AssertSequence(new[] { "Barn" }, lists[0].Names);
            Assert(lists[0].EnabledOverride == SafeZoneEnabledOverride.On,
                "Per-map enable override is copied with the safe-zone list");
            AssertEqual(2, lists[1].MapUniqueId);
            AssertEqual(0, lists[1].Names.Count);
            Assert(lists[1].EnabledOverride == SafeZoneEnabledOverride.Off,
                "Explicit Off enable override survives clipboard copy");

            PawnZoneClipboardSnapshot snapshot = SafeZoneRules.CopyClipboardSnapshot(
                " Alice ", true, false, " Barn ", bindings, lists);
            AssertEqual("Alice", snapshot.SourceLabel);
            Assert(snapshot.HasSharedNormalZone && !snapshot.SharedNormalZoneUnrestricted
                    && snapshot.SharedNormalZoneArea == "Barn",
                "Shared normal-zone area name is copied trimmed");
            AssertEqual(2, snapshot.Bindings.Count);
            AssertEqual(2, snapshot.SafeLists.Count);
            PawnZoneClipboardSnapshot sharedNone = SafeZoneRules.CopyClipboardSnapshot(
                "Bob", true, true, "Ignored", null, null);
            Assert(sharedNone.HasSharedNormalZone && sharedNone.SharedNormalZoneUnrestricted
                    && sharedNone.SharedNormalZoneArea == "",
                "Explicit shared none stays distinct from no shared binding");
            PawnZoneClipboardSnapshot noShared = SafeZoneRules.CopyClipboardSnapshot(
                "Cid", false, false, "Barn", null, null);
            Assert(!noShared.HasSharedNormalZone && !noShared.SharedNormalZoneUnrestricted
                    && noShared.SharedNormalZoneArea == "",
                "No shared binding drops any area name");
            PawnZoneClipboardSnapshot blankShared = SafeZoneRules.CopyClipboardSnapshot(
                "Dan", true, false, "   ", null, null);
            Assert(!blankShared.HasSharedNormalZone
                    && !blankShared.SharedNormalZoneUnrestricted,
                "Blank shared area name normalizes to no shared binding");
            PawnZoneClipboardSnapshot emptySnapshot = SafeZoneRules.CopyClipboardSnapshot(
                null, false, false, null, null, null);
            AssertEqual("", emptySnapshot.SourceLabel);
            AssertEqual(0, emptySnapshot.Bindings.Count);
            AssertEqual(0, emptySnapshot.SafeLists.Count);
            Assert(!emptySnapshot.HasSharedNormalZone,
                "Empty snapshot has no shared normal-zone assignment");
            Assert(snapshot.SafeLists[0].EnabledOverride == SafeZoneEnabledOverride.On
                    && snapshot.SafeLists[1].EnabledOverride == SafeZoneEnabledOverride.Off,
                "Snapshot keeps each map enable override");
        }

        private static void TestSafeZoneMapZeroSentinel()
        {
            AssertEqual(-1, SafeZoneRules.UnsetMapUniqueId);
            List<ZoneBinding> bindings = SafeZoneRules.CopyClipboardBindings(
                new[]
                {
                    new ZoneBinding { MapUniqueId = 0, AreaId = 4 },
                    new ZoneBinding { MapUniqueId = -1, AreaId = 9 }
                });
            AssertEqual(1, bindings.Count);
            AssertEqual(0, bindings[0].MapUniqueId);
            List<SafeZoneClipboardList> lists = SafeZoneRules.CopyClipboardSafeLists(
                new[]
                {
                    new SafeZoneClipboardList
                    {
                        MapUniqueId = 0,
                        Names = new List<string> { "Home" }
                    },
                    new SafeZoneClipboardList
                    {
                        MapUniqueId = -1,
                        Names = new List<string> { "Ignored" }
                    }
                });
            AssertEqual(1, lists.Count);
            AssertEqual(0, lists[0].MapUniqueId);
        }

        private static void TestSafeZoneLinkedMapOverrideRules()
        {
            Assert(SafeZoneRules.UseMapOverride(true),
                "A map with an override always uses it");
            Assert(!SafeZoneRules.UseMapOverride(false),
                "A linked map without override uses shared config");

            List<string> global = new List<string> { "Home", "Barn" };
            List<string> map = new List<string> { "Docs" };
            AssertSequence(new[] { "Docs" },
                SafeZoneRules.MapEffectiveNames(true, map, global));
            AssertSequence(new[] { "Home", "Barn" },
                SafeZoneRules.MapEffectiveNames(false, map, global));
            Assert(SafeZoneRules.ResolveEditScope(true)
                    == SafeZoneEditScope.MapOverride,
                "R47 S73: any unlinked map edits its own config");
            Assert(!SafeZoneRules.IsEnabled(true, true, false,
                    SafeZoneEnabledOverride.Inherit),
                "An unlinked map override disabled default wins over global on");
            Assert(SafeZoneRules.IsEnabled(false, true, true,
                    SafeZoneEnabledOverride.Inherit),
                "An unlinked map override enabled default wins over global off");
            Assert(!SafeZoneRules.IsEnabled(true, true, false,
                    SafeZoneEnabledOverride.Inherit),
                "Unlinked map override disabled default stays disabled");
            Assert(SafeZoneRules.IsEnabled(true, false, false,
                    SafeZoneEnabledOverride.Inherit),
                "Linked map ignores absent override and uses global on");
            Assert(!SafeZoneRules.IsEnabled(false, false, true,
                    SafeZoneEnabledOverride.Inherit),
                "Linked map ignores absent override and uses global off");
        }

        private static void TestSafeZoneCandidatePickerFormatting()
        {
            AssertEqual("Barn", SafeZoneRules.CandidateRowLabel(" Barn ", "barn"));
            AssertEqual("barn", SafeZoneRules.CandidateRowLabel("  ", "barn"));
            AssertEqual("", SafeZoneRules.CandidateRowLabel(null, null));

            List<string> labels = new List<string>
            {
                "Colony", " Outpost ", "colony", "", null, "Farm"
            };
            AssertEqual("Colony, Outpost, Farm",
                SafeZoneRules.CandidateMapsDetail(labels));
            AssertEqual("", SafeZoneRules.CandidateMapsDetail(null));
            AssertEqual("Colony, Outpost, Farm",
                SafeZoneRules.CandidateMapsTooltip(labels));
            AssertEqual("Colony, Outpost\nFarm, Docs",
                SafeZoneRules.CandidateMapsTooltip(
                    new[] { "Colony", "Outpost", "Farm", "Docs" }, 2));
            AssertEqual("Colony\nOutpost",
                SafeZoneRules.CandidateMapsTooltip(new[] { "Colony", "Outpost" }, 1));
            AssertEqual("", SafeZoneRules.CandidateMapsTooltip(new[] { " ", "" }));

            AssertEqual("Barn\nMaps with this zone:\nColony, Outpost, Farm\nDocs",
                SafeZoneRules.CandidateTooltip("Barn", "barn", "Maps with this zone:",
                    new[] { "Colony", "Outpost", "Farm", "Docs" }));
            AssertEqual("Barn\nColony, Outpost",
                SafeZoneRules.CandidateTooltip("Barn", "barn", "",
                    new[] { "Colony", "Outpost" }));
            AssertEqual("Barn",
                SafeZoneRules.CandidateTooltip("Barn", "barn", "Maps with this zone:",
                    new string[0]));

            Assert(SafeZoneRules.CandidateMatchesSearch("", "Barn", "barn", labels),
                "Empty search matches every candidate");
            Assert(SafeZoneRules.CandidateMatchesSearch("bar", "Barn", "barn", labels),
                "Search matches the zone label case-insensitively");
            Assert(SafeZoneRules.CandidateMatchesSearch("barn", "", "barn", labels),
                "Search matches the stored name");
            Assert(SafeZoneRules.CandidateMatchesSearch("outp", "Barn", "barn", labels),
                "Search matches a map label containing the zone");
            Assert(!SafeZoneRules.CandidateMatchesSearch("docs", "Barn", "barn", labels),
                "Search rejects zones without a matching label, name or map");
        }

        private static void TestSafeZoneLegacyFreeNormalization()
        {
            AssertSequence(new[] { "Home", "Docs" },
                SafeZoneRules.CopyNamesForOverride(new[] { " home ", "Docs", "DOCS" }));
            AssertSequence(new[] { "Home" }, SafeZoneRules.CopyNamesForOverride(null));
            AssertEqual(0, SafeZoneRules.CopyNamesForOverride(new List<string>()).Count);
            // R48 S77: stored names are plain logical names; no legacy definition
            // key is resolved through a label map anymore.
            AssertSequence(new[] { "docs", "Farm" },
                SafeZoneRules.NormalizeNames(new[] { " docs ", "Farm", "FARM", "" }));
            AssertSequence(new[] { "Home" },
                SafeZoneRules.EffectiveNames(new[] { "home" }));
            AssertSequence(new[] { "Home" },
                SafeZoneRules.EffectiveNames((IEnumerable<string>)null));
            AssertEqual(0, SafeZoneRules.EffectiveNames(new List<string>()).Count);
        }

        private static void TestSafeZoneEffectiveList()
        {
            List<string> global = new List<string> { " Home ", "Barn", "Farm" };
            List<string> mapOverride = new List<string> { "Docs" };
            List<string> pawnOwn = new List<string> { "own", " OWN ", "den" };
            AssertSequence(new[] { "Home", "Barn", "Farm" },
                SafeZoneRules.EffectiveNames(false, pawnOwn, false, mapOverride, global));
            AssertSequence(new[] { "Docs" },
                SafeZoneRules.EffectiveNames(false, pawnOwn, true, mapOverride, global));
            AssertSequence(new[] { "own", "den" },
                SafeZoneRules.EffectiveNames(true, pawnOwn, true, mapOverride, global));
            AssertSequence(Array.Empty<string>(),
                SafeZoneRules.EffectiveNames(true, null, true, mapOverride, global));
        }

        private static void TestSafeZoneHomeDefault()
        {
            Assert(SafeZoneRules.IsHomeKey("home"), "Home key matches");
            Assert(SafeZoneRules.IsHomeKey(" HOME "), "Home key trims and ignores case");
            Assert(SafeZoneRules.IsHomeKey(SafeZoneRules.HomeName), "Home name matches Home");
            AssertEqual("Home", SafeZoneRules.HomeName);
            Assert(!SafeZoneRules.IsHomeKey("home-2"), "Only Home matches the reserved key");
            Assert(!SafeZoneRules.IsHomeKey(null), "Null is not Home");
            List<string> defaults = SafeZoneRules.DefaultNames();
            AssertSequence(new[] { "Home" }, defaults);
            AssertSequence(new[] { "Home" }, SafeZoneRules.EffectiveNames((IEnumerable<string>)null));
            AssertSequence(new[] { "Docs" },
                SafeZoneRules.EffectiveNames(new[] { " Docs " }));
            AssertEqual(0, SafeZoneRules.EffectiveNames(new List<string>()).Count);
            AssertSequence(new[] { "Home" },
                SafeZoneRules.EffectiveNames(new[] { "home" }));
        }

        private static void TestSafeZonePawnMapOverrideHierarchy()
        {
            List<string> global = new List<string> { "Home", "Barn" };
            List<string> mapOverride = new List<string> { "Docs" };
            List<string> pawnOwn = new List<string> { "Farm" };
            AssertSequence(new[] { "Farm" },
                SafeZoneRules.EffectiveNames(true, pawnOwn, true, mapOverride, global));
            AssertSequence(new[] { "Docs" },
                SafeZoneRules.EffectiveNames(false, pawnOwn, true, mapOverride, global));
            AssertSequence(new[] { "Home", "Barn" },
                SafeZoneRules.EffectiveNames(false, pawnOwn, false, null, global));
            AssertEqual(0, SafeZoneRules.EffectiveNames(true, new List<string>(),
                true, mapOverride, global).Count);
            AssertSequence(new[] { "Docs" },
                SafeZoneRules.MapEffectiveNames(true, mapOverride, global));
            AssertSequence(new[] { "Home", "Barn" },
                SafeZoneRules.MapEffectiveNames(false, mapOverride, global));

            Assert(SafeZoneRules.EffectivePawnEnabled(true, true, false, true,
                    SafeZoneEnabledOverride.Inherit) == false,
                "R47 S73: an unlinked map ignores its active map enabled default over global");
            Assert(SafeZoneRules.EffectivePawnEnabled(false, true, true, true,
                    SafeZoneEnabledOverride.Inherit),
                "R47 S73: an unlinked map enabled default applies from global off");
            Assert(!SafeZoneRules.EffectivePawnEnabled(true, true, false, true,
                    SafeZoneEnabledOverride.Inherit),
                "Per-map entry with Inherit enable follows the effective map");
            Assert(SafeZoneRules.EffectivePawnEnabled(true, false, false, true,
                    SafeZoneEnabledOverride.Inherit),
                "Linked map with Inherit per-map enable uses global on");
            Assert(!SafeZoneRules.EffectivePawnEnabled(true, true, false, false,
                    SafeZoneEnabledOverride.On),
                "No per-map entry inherits the effective map off instead of a pawn-wide on");
            Assert(SafeZoneRules.EffectivePawnEnabled(true, false, false, false,
                    SafeZoneEnabledOverride.Off),
                "No per-map entry inherits the shared global on instead of a pawn-wide off");
            Assert(!SafeZoneRules.EffectivePawnEnabled(false, false, false, false,
                    SafeZoneEnabledOverride.On),
                "A pawn without a per-map entry never enables safe zones when the shared default is off");
            Assert(!SafeZoneRules.EffectivePawnEnabled(true, true, false, true,
                    SafeZoneEnabledOverride.Off),
                "Pawn-map Off still disables on any map");
            Assert(SafeZoneRules.EnabledOverrideFor(true) == SafeZoneEnabledOverride.On
                    && SafeZoneRules.EnabledOverrideFor(false) == SafeZoneEnabledOverride.Off,
                "Override toggle copies effective enable into On or Off");
        }

        private static void TestSafeZoneLegacyNormalizationRemoved()
        {
            AssertSequence(new[] { "Home" },
                SafeZoneRules.EffectiveNames((IEnumerable<string>)null));
            AssertEqual(0, SafeZoneRules.EffectiveNames(new List<string>()).Count);
            Assert(SafeZoneRules.EffectivePawnEnabled(false, false, false, false,
                    SafeZoneEnabledOverride.On) == false,
                "R48 S77: no pawn-wide fallback enable override survives");
            Assert(SafeZoneRules.EffectiveNames(false, new[] { "Legacy" },
                    false, null, new[] { "Home" }).SequenceEqual(new[] { "Home" }),
                "R48 S77: a pawn without a per-map list ignores any pawn-wide list input");
            List<ZoneBinding> overrides = new List<ZoneBinding>
            {
                new ZoneBinding { MapUniqueId = 1, AreaLabel = "Barn", ZoneKey = "Barn" }
            };
            Assert(SafeZoneRules.ResolveNormalZone(true, false, "Barn", overrides, 2).Kind
                    == NormalZoneResolutionKind.Shared,
                "R48 S77: linked maps resolve only the shared normal zone, no principal-map fallback");
        }

        private static void TestNormalZoneLinkRules()
        {
            List<ZoneBinding> overrides = new List<ZoneBinding>
            {
                new ZoneBinding { MapUniqueId = 1, AreaLabel = "Barn", ZoneKey = "Barn" }
            };
            Assert(SafeZoneRules.IsNormalZoneLinked(overrides, 2),
                "Normal-zone map without override is linked to the pawn shared zone");
            Assert(!SafeZoneRules.IsNormalZoneLinked(overrides, 1),
                "Normal-zone map with override is unique/unlinked");
            Assert(SafeZoneRules.IsNormalZoneLinked(null, 1),
                "No overrides means every valid map is linked");
            Assert(!SafeZoneRules.IsNormalZoneLinked(overrides, -1),
                "Invalid map id is never linked");
        }

        private static void TestNormalZoneInheritanceRules()
        {
            List<ZoneBinding> overrides = new List<ZoneBinding>
            {
                new ZoneBinding
                {
                    MapUniqueId = 2,
                    AreaId = 20,
                    AreaUniqueId = "A20",
                    AreaLabel = "Docs",
                    ZoneKey = "Docs"
                }
            };
            NormalZoneResolution shared = SafeZoneRules.ResolveNormalZone(
                true, false, "Barn", overrides, 1);
            Assert(shared.Kind == NormalZoneResolutionKind.Shared
                    && shared.HasResolution && shared.IsShared
                    && !shared.IsOverride,
                "Linked map without override resolves the shared assignment");
            AssertEqual(1, shared.Binding.MapUniqueId);
            AssertEqual(0, shared.Binding.AreaId);
            AssertEqual("", shared.Binding.AreaUniqueId);
            AssertEqual("Barn", shared.Binding.AreaLabel);
            AssertEqual("Barn", shared.Binding.ZoneKey);
            Assert(!shared.Binding.Unrestricted,
                "Shared binding resolves by area name on the target map");
            AssertEqual("Barn", SafeZoneRules.NormalZoneAreaName(shared.Binding));

            NormalZoneResolution overrideResolved = SafeZoneRules.ResolveNormalZone(
                true, false, "Barn", overrides, 2);
            Assert(overrideResolved.Kind == NormalZoneResolutionKind.Override
                    && overrideResolved.IsOverride
                    && overrideResolved.Binding.AreaId == 20,
                "Unlinked map explicit override wins over the shared assignment");

            NormalZoneResolution explicitClear = SafeZoneRules.ResolveNormalZone(
                true, false, "Barn",
                new List<ZoneBinding> { new ZoneBinding { MapUniqueId = 2, Unrestricted = true } }, 2);
            Assert(explicitClear.Kind == NormalZoneResolutionKind.Override
                    && explicitClear.Unrestricted && !explicitClear.IsShared,
                "Explicit unrestricted override clears the shared zone on that map");

            NormalZoneResolution sharedClear = SafeZoneRules.ResolveNormalZone(
                true, true, "", overrides, 3);
            Assert(sharedClear.Kind == NormalZoneResolutionKind.Shared
                    && sharedClear.Unrestricted
                    && sharedClear.Binding.MapUniqueId == 3,
                "Explicit shared Unrestricted resolves unrestricted on linked maps");

            NormalZoneResolution none = SafeZoneRules.ResolveNormalZone(
                false, false, "", null, 4);
            Assert(none.Kind == NormalZoneResolutionKind.None
                    && !none.HasResolution && none.Binding == null,
                "No shared binding and no override leaves live vanilla restrictions");
            NormalZoneResolution emptyShared = SafeZoneRules.ResolveNormalZone(
                true, false, "  ", null, 4);
            Assert(emptyShared.Kind == NormalZoneResolutionKind.None,
                "Blank shared area name resolves none");
            NormalZoneResolution invalidMap = SafeZoneRules.ResolveNormalZone(
                true, false, "Barn", overrides, -1);
            Assert(invalidMap.Kind == NormalZoneResolutionKind.None
                    && !invalidMap.HasResolution,
                "Invalid map id has no resolution");
            NormalZoneResolution mapZero = SafeZoneRules.ResolveNormalZone(
                true, false, "Barn",
                new List<ZoneBinding>
                {
                    new ZoneBinding { MapUniqueId = 0, AreaId = 10, AreaLabel = "Yard", ZoneKey = "Yard" }
                }, 0);
            Assert(mapZero.Kind == NormalZoneResolutionKind.Override
                    && mapZero.Binding.MapUniqueId == 0,
                "Map id 0 is a valid override key");
            AssertEqual("LabelOnly", SafeZoneRules.NormalZoneAreaName(
                new ZoneBinding { AreaLabel = " LabelOnly " }));
            AssertEqual("Home", SafeZoneRules.NormalizeSharedAreaName("home"));
            AssertEqual("", SafeZoneRules.NormalizeSharedAreaName(null));
        }

        private static void TestNormalZoneResetAndScopeRules()
        {
            List<ZoneBinding> bindings = new List<ZoneBinding>
            {
                new ZoneBinding { MapUniqueId = 1, AreaId = 10, AreaLabel = "Barn", ZoneKey = "Barn" },
                new ZoneBinding { MapUniqueId = 2, Unrestricted = true },
                new ZoneBinding { MapUniqueId = 3, AreaId = 30, AreaLabel = "Docs", ZoneKey = "Docs" }
            };
            Assert(SafeZoneRules.HasNormalZoneOverrides(bindings),
                "Any per-map binding is an override");
            Assert(!SafeZoneRules.HasNormalZoneOverrides(null)
                    && !SafeZoneRules.HasNormalZoneOverrides(new List<ZoneBinding>()),
                "No bindings means no overrides");
            Assert(SafeZoneRules.HasNormalZoneOverrideForMap(bindings, 2)
                    && SafeZoneRules.HasNormalZoneOverrideForMap(bindings, 3),
                "Matches each unlinked override map");
            Assert(!SafeZoneRules.HasNormalZoneOverrideForMap(bindings, 4),
                "Linked map without an entry has no override");
            Assert(!SafeZoneRules.HasNormalZoneOverrideForMap(bindings, -1),
                "Invalid map id has no override");

            List<ZoneBinding> oneCleared = SafeZoneRules.RemoveNormalZoneOverride(bindings, 2);
            AssertEqual(2, oneCleared.Count);
            Assert(oneCleared[0].MapUniqueId == 1 && oneCleared[1].MapUniqueId == 3,
                "Relinking removes only that map override");
            Assert(!ReferenceEquals(oneCleared[0], bindings[0]),
                "Relinked override list contains independent copies");
            AssertEqual(3, SafeZoneRules.RemoveNormalZoneOverride(bindings, -1).Count);

            List<ZoneBinding> cleared = SafeZoneRules.RemoveAllNormalZoneOverrides(bindings);
            AssertEqual(0, cleared.Count);
            AssertEqual(0, SafeZoneRules.RemoveAllNormalZoneOverrides(null).Count);

            List<ZoneBinding> unlinkedNone = SafeZoneRules.UpsertNormalZoneOverride(
                bindings, 4, true, "Docs");
            ZoneBinding map4 = SafeZoneBindings.FindBinding(unlinkedNone, 4);
            Assert(map4 != null && map4.Unrestricted && map4.AreaLabel == "",
                "Unlink base explicit none stores an explicit unrestricted override");
            List<ZoneBinding> unlinkedArea = SafeZoneRules.UpsertNormalZoneOverride(
                unlinkedNone, 4, false, " Barn ");
            ZoneBinding replaced = SafeZoneBindings.FindBinding(unlinkedArea, 4);
            Assert(replaced != null && !replaced.Unrestricted
                    && replaced.AreaLabel == "Barn" && replaced.ZoneKey == "Barn"
                    && SafeZoneRules.HasNormalZoneOverrides(unlinkedArea),
                "Override assignment replaces the map entry with the area name");
            List<ZoneBinding> blankArea = SafeZoneRules.UpsertNormalZoneOverride(
                unlinkedArea, 4, false, " ");
            Assert(SafeZoneBindings.FindBinding(blankArea, 4).Unrestricted,
                "Blank override area name degrades to explicit none");

            ZoneBinding fromSharedArea = SafeZoneRules.CreateNormalZoneOverrideFromInherited(
                true, false, " Barn ", 5);
            Assert(fromSharedArea.MapUniqueId == 5 && !fromSharedArea.Unrestricted
                    && fromSharedArea.AreaLabel == "Barn"
                    && fromSharedArea.ZoneKey == "Barn",
                "Unlink copies the inherited shared area name as the override base");
            ZoneBinding fromSharedNone = SafeZoneRules.CreateNormalZoneOverrideFromInherited(
                true, true, "", 5);
            Assert(fromSharedNone.MapUniqueId == 5 && fromSharedNone.Unrestricted,
                "Unlink copies an explicit shared none as explicit none");
            ZoneBinding fromNoShared = SafeZoneRules.CreateNormalZoneOverrideFromInherited(
                false, false, "", 6);
            Assert(fromNoShared.MapUniqueId == 6 && fromNoShared.Unrestricted,
                "Unlink without a shared binding bases the override on explicit none");
            Assert(SafeZoneRules.CreateNormalZoneOverrideFromInherited(
                    true, false, "Barn", -1) == null,
                "Unlink refuses an invalid map id");

            List<SafeZoneScopeMenuEntry> withMapReset = SafeZoneRules.BuildScopeMenuEntries(
                SafeZoneScopeControlState.Inherits, true, true, true, true);
            AssertEqual(5, withMapReset.Count);
            Assert(withMapReset[2].Kind == SafeZoneScopeMenuEntryKind.ResetAllPawnOverrides
                    && withMapReset[2].Enabled,
                "All-pawn reset remains available before map reset");
            Assert(withMapReset[3].Kind == SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap
                    && withMapReset[3].Enabled,
                "Map-scoped pawn reset is offered when enabled and overrides exist");
            Assert(withMapReset[4].Kind == SafeZoneScopeMenuEntryKind.ResetAllMapOverrides
                    && withMapReset[4].Enabled,
                "Map reset stays last after map-scoped pawn reset");

            List<SafeZoneScopeMenuEntry> noMapPawnOverrides = SafeZoneRules.BuildScopeMenuEntries(
                SafeZoneScopeControlState.Override, false, false, false, false);
            AssertEqual(5, noMapPawnOverrides.Count);
            Assert(noMapPawnOverrides[3].Kind == SafeZoneScopeMenuEntryKind.ResetPawnOverridesOnMap
                    && !noMapPawnOverrides[3].Enabled,
                "Map-scoped pawn reset is disabled without map overrides");

            List<SafeZoneScopeMenuEntry> allDisabled = SafeZoneRules.BuildScopeMenuEntries(
                SafeZoneScopeControlState.Inherits, false, false, false, false);
            AssertEqual(5, allDisabled.Count);
            Assert(allDisabled[4].Kind == SafeZoneScopeMenuEntryKind.ResetAllMapOverrides
                    && !allDisabled[4].Enabled,
                "Every reset stays listed in order and disabled with nothing to reset");
        }

        private static void TestNormalZoneApplyAllRules()
        {
            Assert(SafeZoneRules.ResolveNormalZoneApplyAllScope(false, false)
                    == NormalZoneApplyAllScope.Shared,
                "A linked map (no map override) applies to the shared pawn normal zone");
            Assert(SafeZoneRules.ResolveNormalZoneApplyAllScope(true, false)
                    == NormalZoneApplyAllScope.MapOverride,
                "An unlinked map applies only to that map's per-pawn overrides");
            Assert(SafeZoneRules.ResolveNormalZoneApplyAllScope(false, true)
                    == NormalZoneApplyAllScope.MapOverride,
                "The explicit unlink/override action forces the map-override scope");
            Assert(SafeZoneRules.ResolveNormalZoneApplyAllScope(true, true)
                    == NormalZoneApplyAllScope.MapOverride,
                "Forcing the override on an already unlinked map stays map-only");

            NormalZoneApplyAllPlan sharedPlan = SafeZoneRules.ResolveNormalZoneApplyAll(
                false, false, " Barn ");
            Assert(sharedPlan.Scope == NormalZoneApplyAllScope.Shared
                    && sharedPlan.TouchesSharedConfig,
                "Linked map apply-to-all touches the shared pawn normal zone");
            Assert(!sharedPlan.Unrestricted && sharedPlan.AreaName == "Barn",
                "Assigned zone name is trimmed and kept as the shared area name");

            NormalZoneApplyAllPlan sharedNone = SafeZoneRules.ResolveNormalZoneApplyAll(
                false, false, "   ");
            Assert(sharedNone.Scope == NormalZoneApplyAllScope.Shared
                    && sharedNone.TouchesSharedConfig && sharedNone.Unrestricted
                    && sharedNone.AreaName == "",
                "Assigning none sets an explicit shared Unrestricted assignment");
            Assert(SafeZoneRules.ResolveNormalZoneApplyAll(false, false, null).Unrestricted,
                "Null zone name means none");

            NormalZoneApplyAllPlan unlinkedPlan = SafeZoneRules.ResolveNormalZoneApplyAll(
                true, false, "Docs");
            Assert(unlinkedPlan.Scope == NormalZoneApplyAllScope.MapOverride
                    && !unlinkedPlan.TouchesSharedConfig
                    && unlinkedPlan.AreaName == "Docs" && !unlinkedPlan.Unrestricted,
                "Unlinked map apply-to-all writes only per-map overrides and never shared config");

            NormalZoneApplyAllPlan forcedPlan = SafeZoneRules.ResolveNormalZoneApplyAll(
                false, true, "Home");
            Assert(forcedPlan.Scope == NormalZoneApplyAllScope.MapOverride
                    && !forcedPlan.TouchesSharedConfig
                    && forcedPlan.AreaName == "Home",
                "Unlink/override apply-to-all keeps linked maps' shared config untouched");
            AssertEqual("Home", SafeZoneRules.ResolveNormalZoneApplyAll(
                false, true, "home").AreaName);
            Assert(SafeZoneRules.ResolveNormalZoneApplyAll(false, true, " ").Unrestricted,
                "Unlink/override apply-to-all with none writes explicit per-map unrestricted");
        }

        private static void TestNormalZoneUnlinkOverrideRules()
        {
            // The explicit action creates a per-map override for each affected pawn
            // on the map while the pawn's shared assignment stays untouched.
            List<ZoneBinding> shared = new List<ZoneBinding>();
            NormalZoneApplyAllPlan plan = SafeZoneRules.ResolveNormalZoneApplyAll(
                false, true, " Barn ");
            Assert(plan.Scope == NormalZoneApplyAllScope.MapOverride
                    && !plan.TouchesSharedConfig,
                "Unlink/override action always targets per-map overrides");
            List<ZoneBinding> updated = SafeZoneRules.UpsertNormalZoneOverride(
                shared, 2, plan.Unrestricted, plan.AreaName);
            ZoneBinding created = SafeZoneBindings.FindBinding(updated, 2);
            Assert(created != null && !created.Unrestricted
                    && created.AreaLabel == "Barn" && created.ZoneKey == "Barn",
                "Unlink/override creates a per-map override with the assigned zone on that map");
            Assert(shared.Count == 0,
                "Creating the per-map override leaves other maps and shared input untouched");
            Assert(SafeZoneRules.IsNormalZoneLinked(updated, 3),
                "Only the targeted map is unlinked; other maps stay linked");
            Assert(!SafeZoneRules.IsNormalZoneLinked(updated, 2),
                "The targeted map is unlinked for the pawn");

            NormalZoneApplyAllPlan nonePlan = SafeZoneRules.ResolveNormalZoneApplyAll(
                false, true, "");
            List<ZoneBinding> cleared = SafeZoneRules.UpsertNormalZoneOverride(
                updated, 2, nonePlan.Unrestricted, nonePlan.AreaName);
            ZoneBinding clearedBinding = SafeZoneBindings.FindBinding(cleared, 2);
            Assert(clearedBinding != null && clearedBinding.Unrestricted
                    && clearedBinding.AreaLabel == "",
                "Unlink/override with none stores an explicit per-map unrestricted override");

            List<ZoneBinding> replaced = SafeZoneRules.UpsertNormalZoneOverride(
                cleared, 2, false, "Docs");
            AssertEqual("Docs", SafeZoneBindings.FindBinding(replaced, 2).AreaLabel);
            Assert(SafeZoneRules.ResolveNormalZone(true, false, "Home", replaced, 2).Kind
                    == NormalZoneResolutionKind.Override,
                "The per-map override wins over the untouched shared assignment on that map");
            Assert(SafeZoneRules.ResolveNormalZone(true, false, "Home", replaced, 3).Kind
                    == NormalZoneResolutionKind.Shared,
                "Other linked maps keep resolving the shared normal zone");
        }

        private static void TestNormalZoneApplyAllModeRules()
        {
            Assert(SafeZoneRules.ResolveNormalZoneApplyAllMode(false)
                    == NormalZoneApplyAllMode.SharedLinked,
                "A linked map opens the apply-to-all dialog in shared-linked mode");
            Assert(SafeZoneRules.ResolveNormalZoneApplyAllMode(true)
                    == NormalZoneApplyAllMode.MapOverrideOnly,
                "An unlinked map opens the apply-to-all dialog in map-only mode");
            Assert(SafeZoneRules.ApplyAllNormalZoneAffectsLinkedMaps(false)
                    && !SafeZoneRules.ApplyAllNormalZoneAffectsLinkedMaps(true),
                "Only the linked map primary assign changes linked maps");
            Assert(SafeZoneRules.ResolveNormalZoneApplyAllScope(false, true)
                    == NormalZoneApplyAllScope.MapOverride,
                "The explicit unlink-and-assign-here action always uses map overrides");
        }

        private static void TestSafeZoneDirectHelperCoverage()
        {
            Assert(SafeZoneRules.IsHomeKey(" home "),
                "IsHomeKey trims and matches case-insensitively");
            Assert(!SafeZoneRules.IsHomeKey("Home-2"),
                "IsHomeKey rejects non-Home names");
            Assert(!SafeZoneRules.IsHomeKey(null),
                "IsHomeKey treats null as not Home");
            Assert(SafeZoneRules.NameEquals(" Barn ", "barn"),
                "NameEquals trims and ignores case");
            Assert(!SafeZoneRules.NameEquals("", ""),
                "NameEquals never matches empty names");
            Assert(!SafeZoneRules.NameEquals(null, "Barn"),
                "NameEquals treats null as empty");
            AssertSequence(new[] { "Home" }, SafeZoneRules.DefaultNames());
            AssertEqual("Own override: On", SafeZoneRules.FormatSwitchLabel(
                "Own override:", true, "On", "Off"));
            AssertEqual("Own override: Off", SafeZoneRules.FormatSwitchLabel(
                "Own override:", false, "On", "Off"));
            AssertEqual("On", SafeZoneRules.FormatSwitchLabel(null, true, "On", "Off"));
            AssertEqual("", SafeZoneRules.FormatSwitchLabel("", true, "", ""));
            AssertEqual("Shared", SafeZoneRules.FormatSwitchLabel(
                "{0}", true, " Shared ", "Off"));
        }
    }
}
