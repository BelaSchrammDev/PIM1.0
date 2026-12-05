using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IngameScript.Tests
{
    /// <summary>
    /// The menu examples of the Steam guides (SMS1/SteamGuide/en and de, "03 Terminal menus.txt") must parse without errors:
    /// the [code] blocks that contain @site (extended) or @newsite (classic).
    /// </summary>
    [TestClass]
    public class GuideExamplesTests
    {
        static string GuidePath(string language, [CallerFilePath] string thisFile = "") =>
            Path.Combine(Path.GetDirectoryName(thisFile), "..", "SMS1", "SteamGuide", language, "03 Terminal menus.txt");

        [DataTestMethod]
        [DataRow("en")]
        [DataRow("de")]
        public void MenuExamples_ParseWithoutErrors(string language)
        {
            var text = File.ReadAllText(GuidePath(language)).Replace("\r\n", "\n");
            int found = 0;
            var parts = text.Split(new[] { "[code]" }, System.StringSplitOptions.None);
            // parts[0] is the text before the first code block
            for (int i = 1; i < parts.Length; i++)
            {
                var code = parts[i].Split(new[] { "[/code]" }, System.StringSplitOptions.None)[0];
                var extended = code.Contains("@site(");
                if (!extended && !code.Contains("@newsite(")) continue;
                found++;
                var menu = Program.Parse(code, extended);
                Assert.AreEqual("", menu.Errors, code);
                Assert.AreEqual(!extended, menu.Classic, code);
            }
            Assert.AreEqual(2, found);
        }
    }
}
