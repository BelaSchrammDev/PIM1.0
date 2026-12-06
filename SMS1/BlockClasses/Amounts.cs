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
        //A
        public abstract class dyAmount : dyBlockDisplayable
        {
            public GaugeValue amountVC;
            public void addAmountVC(Func<double, string> f, string field = "@fAm") { amountVC = new GaugeValue('A', field, f); amountVC.AddFieldsTo(MDIs); vcl.Add(amountVC); }
            public override int CompareTo(dyBlockDisplayable other) { if (sortColumn.StartsWith(SortAmount)) { dyAmount oi = other as dyAmount; if (oi.amountVC.Current == amountVC.Current) return 0; if (sortColumn.EndsWith(SortBack)) return oi.amountVC.Current > amountVC.Current ? -1 : 1; else return oi.amountVC.Current > amountVC.Current ? 1 : -1; } return base.CompareTo(other); }
        }
        static List<dyCargouse> cargouseList = new List<dyCargouse>();
        class dyCargouse : dyAmount
        {
            public dyCargouse(String name)
            {
                setName(name);
                sT("@fG", name);
                changeNeed(ChangeType.Cargouse_add);
                addAmountVC(FormatVolume, "@fVC");
            }
            public void setUse(float current, float max)
            {
                if (current != amountVC.Current || max != amountVC.Max)
                {
                    changeNeed(ChangeType.Cargouse_change_amount);
                    amountVC.Current = current;
                    amountVC.Max = max;
                    Display();
                }
            }
        }
        static void setCargouse(string name, float current, float max)
        {
            dyCargouse cargouse = null;
            foreach (dyCargouse cuse in cargouseList)
            {
                if (cuse.Name == name)
                {
                    cargouse = cuse;
                    break;
                }
            }
            if (cargouse == null)
            {
                cargouse = new dyCargouse(name);
                cargouseList.Add(cargouse);
            }
            else cargouse.del = false;
            cargouse.setUse(current, max);
        }
        //IIT
        public class dyInventory : dyAmount
        {
            Func<double, string> aF;
            double am, av;
            MDIs q = new MDIs(pW, true);
            IMyCubeGrid ig = null;
            public smsItemType sy;
            public dyInventory(MyItemType tstr, IMyCubeGrid iig = null, int xsd = 0)
            {
                sy = GetSMSItemType(tstr);
                setName(sy.name);
                if (sy.IfItemtypeOreOrIngot())
                {
                    if (sy.IsItemVolumetype()) aF = FormatVolume;
                    else if (sy.IsItemMasstype()) aF = FormatMass;
                    else aF = FormatDoubleWithConversion;
                }
                else aF = FormatDouble;
                addAmountVC(aF);
                amountVC.Current = -1;
                changeNeed(ChangeType.Inventar_add);
                ig = iig;
                MDIs.Add("@fQ", q);
                sM("@fAmM", 0, pW);
                sM("@fAmV", 0, pW);
            }
            public double getAmount() { return amountVC.Current; }
            public override void Display()
            {
                var qu = sy.ass;
                q.sT(qu == 0 ? (sy.pmax != 0 ? "--- idle ---" : " ") : aF(qu));
                double ma = amountVC.Max, oa = amountVC.Current; amountVC.Max = sy.max;
                amountVC.Current = sy.GetAmount(ig);
                if (oa == amountVC.Current && ma == amountVC.Max) return;
                if (amountVC.Current == 0 ^ oa == 0)
                {
                    changeNeed(ChangeType.Inventar_change_null);
                }
                string oas = amountVC.CurrentItem.text;
                amountVC.UpdateFields();
                if (oas != amountVC.CurrentItem.text)
                {
                    av = sy.GetVolume(amountVC.Current);
                    am = sy.GetMass(amountVC.Current);
                    sT("@fAmV", FormatVolume(av));
                    sM("@fAmM", am);
                    changeNeed(ChangeType.Inventar_change_amount);
                }
            }
            public override int CompareTo(dyBlockDisplayable other) { if (sortColumn.StartsWith("VOLUME") || sortColumn.StartsWith("MASS")) { dyInventory oi = other as dyInventory; double x = 0, xo = 0; if (sortColumn.StartsWith("VOLUME")) { x = av; xo = oi.av; } else { x = am; xo = oi.am; } if (xo == x) return 0; if (sortColumn.EndsWith(SortBack)) return xo > x ? -1 : 1; else return xo > x ? 1 : -1; } return base.CompareTo(other); }
        }
        //Ip
        class IPrio : dyAmount
        {
            public string type;
            IPrio(string tstr, int pr = 0) { setName(tstr); type = tstr; addAmountVC(FormatDouble); amountVC.Current = pr; amountVC.Max = 100; changeNeed(ChangeType.Ingotprio_add); }
            public void setPrio(int newIngotprio)
            {
                del = false;
                if (newIngotprio == 0 || amountVC.Current != newIngotprio)
                {
                    amountVC.Current = newIngotprio;
                    changeNeed(newIngotprio == 0 ? ChangeType.Ingotprio_set_null : ChangeType.Ingotprio_change_amount);
                }
            }
            public static IPrio getPrio(List<IPrio> pl, string pt) { foreach (IPrio ip in pl) { if (ip.type == pt) return ip; } IPrio np = new IPrio(pt); pl.Add(np); return np; }
        }
        //OII
        class dyResourceOreIngot : dyBlockDisplayable
        {
            smsItemType sto, sti; public int of = 0; public double oa = -1, ia = -1;
            public dyResourceOreIngot(string ist)
            {
                sto = GetSMSItemType(gITo(ist));
                sti = GetSMSItemType(gITi(ist + (ist == "Deuterium" ? "Container" : "")));
                setName(ist);
                changeNeed(ChangeType.Resource_add);
                sD("@fRr", 0, 8, true);
                sM("@fRi", 0, 27, true);
                sM("@fRo", 0, 27, true);
            }
            public override void Display()
            {
                sD("@fRr", of);
                double ooa = oa, oia = ia;
                oa = sto.GetMass(sto.GetAmount());
                ia = sti.GetMass(sti.GetAmount());
                if ((ooa == 0 ^ oa == 0) || (oia == 0 ^ ia == 0)) changeNeed(ChangeType.Resource_change_null);
                sM("@fRo", oa);
                sM("@fRi", ia);
            }
        }
    }
}
