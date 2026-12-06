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
        //VC
        public class VC
        {
            Func<double, string> _FormatFunction;
            public char id = '#';
            public string mS = "#";
            public double R, M, C, m = -1, c = -1;
            public MDIs mC = new MDIs(pW);
            MDIs mM = new MDIs(pW, false, "()");
            MDIbar mB = new MDIbar();
            MDIs mR = new MDIs(zW);
            public VC(char iid)
            {
                id = iid; if ("xXyYzZ".Contains(id)) { mS = ("@" + id + (id < 'x' ? "+" : "-") + "THRUST").ToUpper(); _FormatFunction = FormatNewton; } else { _FormatFunction = FormatPower; }
                switch (id)
                {
                    case '#': mS = "@f#"; _FormatFunction = FormatDouble; break;
                    case 'h': mS = "@fH"; _FormatFunction = FormatDouble; break;
                    case 't': mS = "@fET"; _FormatFunction = FormatNewton; break;
                    case 'G': mS = "@SPEED"; _FormatFunction = FormatSpeed_MeterProSec; break;
                    case 'm': mS = "@MPHSPEED"; _FormatFunction = FormatSpeed_MilesProHour; break;
                    case 'k': mS = "@KMHSPEED"; _FormatFunction = FormatSpeed_KmProHour; break;
                    case 'M': mS = "@fM"; break;
                    case 'S': mS = "@fS"; _FormatFunction = FormatPowerPerHous; break;
                    case 'E': mS = "@fO"; break;
                    case 'I': mS = "@fI"; break;
                    case 'V': mS = "@fV"; _FormatFunction = FormatVolume; break;
                    case 'H': case 'O': case 'C': mS = "@fV" + id; _FormatFunction = FormatVolume; break;
                }
            }
            public VC(char iid, string w, Func<double, string> f) { id = iid; mS = w; _FormatFunction = f; }
            public string gFs(char t = 'C') { string r = mS; switch (t) { case 'M': r += "_M"; break; case 'B': r += "_B"; break; case 'R': r += "_R"; break; } return r; }
            public void addm(Dictionary<string, MDI> mL)
            {
                mL.Add(mS, mC);
                mL.Add(gFs('M'), mM);
                mL.Add(gFs('B'), mB);
                mL.Add(gFs('R'), mR);
            }
            public void calc()
            {
                if (m != M) mM.sT(_FormatFunction(M));
                if (c != C) mC.sT(_FormatFunction(C));
                c = C;
                m = M;
                if (M != 0) R = (C * 100) / M;
                else R = 0;
                mB.sB((int)Math.Round(R, 0));
                mR.sZ(R);
            }
            public void sF(Func<double, string> q) { _FormatFunction = q; }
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
            public bool isID(string i, char t) { if (t != tc) return false; foreach (VC v in vcl) if (i.Contains(v.id)) return true; return false; }
            void AddCopy(dyDisplayableVariable opv) { foreach (VC v in opv.vcl) aV(v.id, v.M, v.C); }
            void AddCopy(dyDisplayableVariable opv, string f) { foreach (VC v in opv.vcl) if (f.Contains(v.id)) aV(v.id, v.M, v.C); }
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

                foreach (VC v in wp.vcl)
                {
                    v.C = naturalGravity == 0 ? 0 : v.M / naturalGravity;
                    v.M = shipTotalMass == 0 ? 1 : shipTotalMass;
                }

                foreach (dyDisplayableVariable pv in pvl) pv.Refresh();
            }
        }
    }
}
