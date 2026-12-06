using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IngameScript
{
    // test access to the private members of Format.cs (only in the test assembly)
    partial class Program
    {
        public static string TestFormatTime(double h) { return FormatTime(h); }
        public static string TestFormatDouble(double d) { return FormatDouble(d); }
        public static string TestFormatDoubleWithConversion(double d) { return FormatDoubleWithConversion(d); }
        public static string TestFormatSpeedMeterProSec(double d) { return FormatSpeed_MeterProSec(d); }
        public static string TestFormatSpeedKmProHour(double d) { return FormatSpeed_KmProHour(d); }
        public static string TestFormatSpeedMilesProHour(double d) { return FormatSpeed_MilesProHour(d); }
        public static string TestFormatPower(double d) { return FormatPower(d); }
        public static string TestFormatPowerPerHour(double d) { return FormatPowerPerHous(d); }
        public static string TestFormatVolume(double d) { return FormatVolume(d); }
        public static string TestFormatMass(double d) { return FormatMass(d); }
        public static string TestFormatNewton(double d) { return FormatNewton(d); }
        public static double TestGetPstr(string line) { return getPstr(line); }
        public static int TestGetIntegerWithBounds(string s, int min = 0, int max = 100) { return getIntegerWithBounds(s, 0, min, max); }
        public static int TestGINT(string s) { return gINT(s); }
    }
}

namespace IngameScript.Tests
{
    /// <summary>
    /// Tests for Format.cs: numbers with units, times and the values read from DetailedInfo.
    /// The results depend on the culture (decimal point), the tests use the invariant culture.
    /// </summary>
    [TestClass]
    public class FormatTests
    {
        CultureInfo previousCulture;

        [TestInitialize]
        public void UseInvariantCulture()
        {
            previousCulture = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        }

        [TestCleanup]
        public void RestoreCulture() { CultureInfo.CurrentCulture = previousCulture; }

        [TestMethod]
        public void FormatTime_SecondsMinutesHoursDaysYears()
        {
            Assert.AreEqual("36 s", Program.TestFormatTime(0.01));
            Assert.AreEqual("30 min.", Program.TestFormatTime(0.5));
            Assert.AreEqual("5.5 h", Program.TestFormatTime(5.5));
            Assert.AreEqual("1 day", Program.TestFormatTime(24));
            Assert.AreEqual("2 days", Program.TestFormatTime(48));
            Assert.AreEqual("1.1 years", Program.TestFormatTime(400 * 24));
        }

        [TestMethod]
        public void FormatDouble_RoundsToInteger()
        {
            Assert.AreEqual("13", Program.TestFormatDouble(12.6));
            Assert.AreEqual("0", Program.TestFormatDouble(0));
        }

        [TestMethod]
        public void FormatSpeed_Units()
        {
            Assert.AreEqual("12.3 m/s", Program.TestFormatSpeedMeterProSec(12.34));
            Assert.AreEqual("36 km/h", Program.TestFormatSpeedKmProHour(10));
            Assert.AreEqual("22.4 mph", Program.TestFormatSpeedMilesProHour(10));
        }

        [TestMethod]
        public void FormatWithUnitConversion_ChoosesThePrefix()
        {
            // volume in L: L, kL above 900, Ml above 900000
            Assert.AreEqual(" 5 L  ", Program.TestFormatVolume(5));
            Assert.AreEqual(" 1.5 kL", Program.TestFormatVolume(1500));
            Assert.AreEqual(" 2 Ml", Program.TestFormatVolume(2000000));
            // mass in kg
            Assert.AreEqual(" 12.0 kg", Program.TestFormatMass(12));
            Assert.AreEqual(" 2.5 T  ", Program.TestFormatMass(2500));
            Assert.AreEqual(" 1.5 MN", Program.TestFormatNewton(1500000));
            // power in MW (converted to kW first)
            Assert.AreEqual(" 2.0 kW   ", Program.TestFormatPower(0.002));
            Assert.AreEqual(" 1.5 MW  ", Program.TestFormatPower(1.5));
            Assert.AreEqual(" 2 GW   ", Program.TestFormatPower(2000));
            Assert.AreEqual(" 500.0 kWh ", Program.TestFormatPowerPerHour(0.5));
            // plain numbers, filled with a soft hyphen
            Assert.AreEqual(" 1.2 k ­", Program.TestFormatDoubleWithConversion(1234));
            Assert.AreEqual(" 42    ­", Program.TestFormatDoubleWithConversion(42));
        }

        [TestMethod]
        public void FormatWithUnitConversion_SmallPrefixOnlyBetweenZeroAndOne()
        {
            Assert.AreEqual(" 500 mL", Program.TestFormatVolume(0.5));
            Assert.AreEqual(" 250 mN ", Program.TestFormatNewton(0.25));
            Assert.AreEqual(" 500   W     ", Program.TestFormatPower(0.0005));
            // 0 and negative values keep the base unit
            Assert.AreEqual(" 0 L  ", Program.TestFormatVolume(0));
            // .NET puts the minus before the leading space of the format (as before the fix)
            Assert.AreEqual("- 5 L  ", Program.TestFormatVolume(-5));
        }

        [TestMethod]
        public void GetPstr_ReadsPowerInMW()
        {
            Assert.AreEqual(0.15, Program.TestGetPstr("Max Output: 150 kW"), 1e-9);
            Assert.AreEqual(2.5, Program.TestGetPstr("Current Output: 2.5 MW"), 1e-9);
            Assert.AreEqual(0.0003, Program.TestGetPstr("Current Input: 300 W"), 1e-12);
        }

        [TestMethod]
        public void GetIntegerWithBounds_CutsAndLimits()
        {
            Assert.AreEqual(42, Program.TestGetIntegerWithBounds(" 42.7 "));
            Assert.AreEqual(100, Program.TestGetIntegerWithBounds("150"));
            Assert.AreEqual(0, Program.TestGetIntegerWithBounds("-5"));
            Assert.AreEqual(0, Program.TestGetIntegerWithBounds("abc"));
            Assert.AreEqual(10, Program.TestGetIntegerWithBounds("50", 0, 10));
        }

        [TestMethod]
        public void GINT_ReadsTheNumberAfterTheColon()
        {
            Assert.AreEqual(75, Program.TestGINT("Stored power: 75 %"));
            Assert.AreEqual(12, Program.TestGINT("Fill: 12.9 L"));
            Assert.AreEqual(0, Program.TestGINT("no colon"));
            Assert.AreEqual(0, Program.TestGINT("Fill: abc"));
        }
    }
}
