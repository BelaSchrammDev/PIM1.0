using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Sandbox.ModAPI.Ingame;
using SpaceEngineers.Game.ModAPI.Ingame;
using VRage.Game.GUI.TextPanel;
using VRage.Game.ModAPI.Ingame;
using VRageMath;

namespace IngameScript
{
    partial class Program
    {
        // a value with its maximum (e.g. stored power and capacity of a battery), shown in the templates by four fields:
        // FieldKey the current value, FieldKey_M the maximum, FieldKey_B a bar, FieldKey_R the percentage
        public class GaugeValue
        {
            Func<double, string> _format;
            // the kind of value ('S' stored power, 'V' volume, ...), found by getVC
            public char Id;
            public string FieldKey;
            public double Max, Current, Percent;
            // the values the fields show: formatted again only when they change
            double _shownMax = -1, _shownCurrent = -1;
            public MDIs CurrentItem = new MDIs(pW);
            MDIs _maxItem = new MDIs(pW, false, "()");
            MDIbar _barItem = new MDIbar();
            MDIs _percentItem = new MDIs(zW);
            public GaugeValue(char id)
            {
                Id = id;
                if ("xXyYzZ".Contains(id)) { FieldKey = ("@" + id + (id < 'x' ? "+" : "-") + "THRUST").ToUpper(); _format = FormatNewton; } else { _format = FormatPower; }
                switch (id)
                {
                    case '#': FieldKey = "@f#"; _format = FormatDouble; break;
                    case 'h': FieldKey = "@fH"; _format = FormatDouble; break;
                    case 't': FieldKey = "@fET"; _format = FormatNewton; break;
                    case 'G': FieldKey = "@SPEED"; _format = FormatSpeed_MeterProSec; break;
                    case 'm': FieldKey = "@MPHSPEED"; _format = FormatSpeed_MilesProHour; break;
                    case 'k': FieldKey = "@KMHSPEED"; _format = FormatSpeed_KmProHour; break;
                    case 'M': FieldKey = "@fM"; break;
                    case 'S': FieldKey = "@fS"; _format = FormatPowerPerHous; break;
                    case 'E': FieldKey = "@fO"; break;
                    case 'I': FieldKey = "@fI"; break;
                    case 'V': FieldKey = "@fV"; _format = FormatVolume; break;
                    case 'H': case 'O': case 'C': FieldKey = "@fV" + id; _format = FormatVolume; break;
                }
            }
            public GaugeValue(char id, string fieldKey, Func<double, string> format) { Id = id; FieldKey = fieldKey; _format = format; }
            public void AddFieldsTo(Dictionary<string, MDI> fields)
            {
                fields.Add(FieldKey, CurrentItem);
                fields.Add(FieldKey + "_M", _maxItem);
                fields.Add(FieldKey + "_B", _barItem);
                fields.Add(FieldKey + "_R", _percentItem);
            }
            public void UpdateFields()
            {
                if (_shownMax != Max) _maxItem.sT(_format(Max));
                if (_shownCurrent != Current) CurrentItem.sT(_format(Current));
                _shownCurrent = Current;
                _shownMax = Max;
                Percent = Max != 0 ? Current * 100 / Max : 0;
                _barItem.sB((int)Math.Round(Percent, 0));
                _percentItem.sZ(Percent);
            }
            public void SetFormat(Func<double, string> format) { _format = format; }
        }
        //PV
        public class dyDisplayableVariable : dyBlockDisplayable
        {
            static dyDisplayableVariable tp = null;
            static dyDisplayableVariable wp = null;
            char tc = 'g';
            public IMyCubeGrid BlockCubeGrid;
            public dyDisplayableVariable(string ts, IMyCubeGrid blockCubeGrid)
            {
                setName(ts);
                BlockCubeGrid = blockCubeGrid;
                sT("@fG", "");
                if (blockCubeGrid == null) tc = 's';
                else sT("@fG", blockCubeGrid.CustomName);

                if (ts == "Total") tc = '_';
                else changeNeed(ChangeType.PV_add);
            }
            public bool isID(string i, char t) { if (t != tc) return false; foreach (GaugeValue v in vcl) if (i.Contains(v.Id)) return true; return false; }
            void AddCopy(dyDisplayableVariable opv) { foreach (GaugeValue v in opv.vcl) aV(v.Id, v.Max, v.Current); }
            void AddCopy(dyDisplayableVariable opv, string f) { foreach (GaugeValue v in opv.vcl) if (f.Contains(v.Id)) aV(v.Id, v.Max, v.Current); }
            public override void Display() { if (BlockCubeGrid != null) sT("@fG", BlockCubeGrid.CustomName); base.Display(); }
            public static dyDisplayableVariable getPV(IMyCubeGrid cg, string bt, bool create = true, string v = "")
            {
                foreach (dyDisplayableVariable pv in pvl)
                    if (pv.BlockCubeGrid == cg && pv.Name == bt)
                    {
                        pv.del = false;
                        return pv;
                    }
                if (!create) return null;
                dyDisplayableVariable npv = new dyDisplayableVariable(bt, cg);
                pvl.Add(npv);
                foreach (var y in v) npv.getVC(y);
                return npv;
            }
            public static void RefreshVar()
            {
                if (wp == null) wp = getPV(null, "WtoT");
                else wp.del = false;

                if (tp == null) tp = getPV(null, "Total");
                else tp.del = false;

                for (int i = 0; i < pvl.Count; i++)
                {
                    dyDisplayableVariable pv = pvl[i];
                    if (pv.BlockCubeGrid != null)
                    {
                        getPV(null, pv.Name).AddCopy(pv);
                        if (pv.Name != "JumpDrives") tp.AddCopy(pv, "SMEI");
                    }
                }

                for (int i = pvl.Count - 1; i >= 0; i--)
                    if (pvl[i].del)
                    {
                        changeNeed(ChangeType.PV_add);
                        pvl.Remove(pvl[i]);
                    }

                foreach (dyDisplayableVariable pv in pvl)
                    if (pv.Name.EndsWith("Thrust") && pv.tc == 's')
                        wp.AddCopy(pv);

                foreach (GaugeValue v in wp.vcl)
                {
                    v.Current = naturalGravity == 0 ? 0 : v.Max / naturalGravity;
                    v.Max = shipTotalMass == 0 ? 1 : shipTotalMass;
                }

                foreach (dyDisplayableVariable pv in pvl) pv.Refresh();
            }
        }
    }
}
