using System;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IngameScript.Tests
{
    /// <summary>
    /// Golden-master test for the classic default terminal menu (the definition players copy with menu=copydefault).
    /// Golden/DefaultMenu.golden.txt was created from the defMenu literal of SMS 1.5a before the extended menu (2026-12-05):
    /// the classic default menu must not change when DefaultSite builds the extended variant too.
    /// Intended change since then: the 2 @alternative lines come after the @menu line (same meaning; only in the classic variant).
    /// Intended changes: run once with environment variable SMS_UPDATE_GOLDEN=1, then review the diff in git.
    /// </summary>
    [TestClass]
    public class DefaultMenuTests
    {
        const string GoldenFileName = "DefaultMenu.golden.txt";

        static string SourceGoldenPath([CallerFilePath] string thisFile = "") =>
            Path.Combine(Path.GetDirectoryName(thisFile), "Golden", GoldenFileName);

        [TestMethod]
        public void ClassicDefaultMenu_MatchesGolden()
        {
            var actual = Program.DefaultMenuDefinition;
            if (Environment.GetEnvironmentVariable("SMS_UPDATE_GOLDEN") == "1")
            {
                File.WriteAllText(SourceGoldenPath(), actual.Replace("\n", "\r\n"));
                Assert.Inconclusive("golden file updated: review the diff in git");
            }
            Assert.AreEqual(File.ReadAllText(SourceGoldenPath()).Replace("\r\n", "\n"), actual);
        }
    }
}
