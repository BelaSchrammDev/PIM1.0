using System;

namespace IngameScript
{
    partial class Program
    {
        // formatting of numbers, units and times (pure: no game API, tested in SMS1.Tests/FormatTests.cs)
        static string FormatTime(double h)
        {
            if (h < 1)
            {
                if ((h * 60) > 1) return Math.Round(h * 60, 0) + " min.";
                else return Math.Round(h * 60 * 60, 0) + " s";
            }
            if (h < 24)
            {
                return Math.Round(h, 1) + " h";
            }
            double tage = Math.Round(h / 24, 1);
            if (tage > 365)
            {
                return Math.Round(tage / 365, 1) + " years";
            }
            if (tage < 1.1) return tage + " day";
            else return tage + " days";
        }
        static string FormatDouble(double d) { return d.ToString("0."); }
        static string FormatDoubleWithConversion(double d) { return FormatWithUnitConversation(d, UnitstringsDouble); }
        static string FormatSpeed_MeterProSec(double d) { return FormatWithUnits(d, "0.#", " m/s"); }
        static string FormatSpeed_KmProHour(double d) { return FormatWithUnits((d * 3.6f), "0.#", " km/h"); }
        static string FormatSpeed_MilesProHour(double d) { return FormatWithUnits(((d * 3.6f) * 0.621f), "0.#", " mph"); }
        static string FormatWithUnits(double d, string s, string p) { return d.ToString(s) + p; }
        static string FormatPower(double d) { return FormatWithUnitConversation(d * 1000, UnitstringsPower); }
        static string FormatPowerPerHous(double d) { return FormatWithUnitConversation(d * 1000, UnitstringsPowerPerHour); }
        static string FormatVolume(double fv) { return FormatWithUnitConversation(fv, UnitstringsVolume); }
        static string FormatMass(double d) { return FormatWithUnitConversation(d, UnitstringsMass); }
        static string FormatNewton(double d) { return FormatWithUnitConversation(d, UnitstringsNewton); }

        static string[]
            UnitstringsDouble = new string[] { " 0.# m  " + SoftHyphen, " 0.#    " + SoftHyphen, " 0.# k " + SoftHyphen, " 0.# M" + SoftHyphen },
            UnitstringsMass = new string[] { " 0.0 g  ", " 0.0 kg", " 0.0 T  ", " 0.0 kT" },
            UnitstringsVolume = new string[] { " 0.# mL", " 0.# L  ", " 0.# kL", " 0.# Ml" },
            UnitstringsNewton = new string[] { " 0.# mN ", " 0.# N   ", " 0.# kN ", " 0.# MN" },
            UnitstringsPower = new string[] { " 0.#   W     ", " 0.0 kW   ", " 0.# MW  ", " 0.# GW   " },
            UnitstringsPowerPerHour = new string[] { " 0.#   Wh   ", " 0.0 kWh ", " 0.# MWh", " 0.# GWh " };

        static string FormatWithUnitConversation(double a, string[] p)
        {
            if (a > 900000.0f) return (a / 1000000).ToString(p[3]);
            else if (a > 900.0f) return (a / 1000).ToString(p[2]);
            else if (a > 0 && a < 1.0f) return (a * 1000).ToString(p[0]);
            return a.ToString(p[1]);
        }
        static double getPstr(string lstr)
        {
            var pl = lstr.Split(':')[1].Trim().Split(' ');
            double rd = Convert.ToDouble(pl[0]);
            if (pl[1] == "kW") return rd / 1000;
            else if (pl[1] == "MW") return rd;
            else return rd / 1000000;
        }
        static int getIntegerWithBounds(string cstr, int def = 0, int min = 0, int max = 100)
        {
            string tstr = cstr.Trim().Split('.')[0];
            int result;
            float wr;
            float.TryParse(tstr, out wr);
            result = (int)wr;
            if (result < min) result = min;
            if (result > max) result = max;
            return result;
        }
        static int gINT(string s)
        {
            var r = 0;
            var l = s.Split(':');
            if (l.Length > 1)
            {
                float w;
                if (float.TryParse(l[1].Trim().Split(' ')[0], out w)) r = (int)w;
            }
            return r;
        }
    }
}
