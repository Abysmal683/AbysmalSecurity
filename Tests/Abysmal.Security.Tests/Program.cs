using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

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
            AssertEqual("Abysmal683.Security", ElementValue(root, "packageId"));
            AssertEqual("0.1.0", ElementValue(root, "modVersion"));
            Assert(ElementValue(root, "url") == null,
                "About.xml must not declare a repository <url> yet (identity is provisional and unpublished)");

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
    }
}
