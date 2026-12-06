﻿namespace IngameScript
{
    partial class Program
    {
        // The default terminal menu in both variants: classic (menu=default, the 4 buttons) and extended
        // (menu=defaultextended, up/down/ok/back); also copied into the CustomData of an LCD by menu=copydefault(extended).
        // The sites are built by DefaultSite from the same data, so the bodies are in the script only once.

        // a site: head = "name,Title" (and more lines, e.g. "\n  @titleline(..."), menu = the 4 entries of the classic menu
        // (and more lines of the classic menu only: "\n  @alternative(..." after the @menu line),
        // entries = the entries of the extended menu: "id" @link, "+id" @submenu, "#id" @action, "id:Text" with an own text,
        // body = the body lines, '|' starts an indented line, "\n" before it adds an empty line
        static string DefaultSite(bool extended, string head, string menu, string entries, string body)
        {
            var lines = "";
            if (extended)
                foreach (var e in entries.Split(','))
                    if (e != "") lines += "\n  @" + (e[0] == '+' ? "submenu(" + e.Substring(1) : e[0] == '#' ? "action(" + e.Substring(1) : "link(" + e).Replace(':', ',') + ")";
            return X_LineNewSite + head + ")" + (extended ? lines : "\n  @menu(" + menu + ")") + "\n  @body" + body.Replace("|", "\n    ") + "\n  @endsite\n\n";
        }

        static string DefaultMenu(bool x)
        {
            return "\n" +
                X_Line + "@command(ctrl_ref,Control_all Refinerys,#ctrl_ref#)\n@command(ctrl_ass,Control_all Assemblers,#ctrl_ass#)\n@command(ctrl_all,Control_all Production,#ctrl_all#)\n@command(noctrl_ref,Control_no Refinerys,#noctrl_ref#)\n@command(noctrl_ass,Control_no Assemblers,#noctrl_ass#)\n\n" +
                X_Line + "@titleline(" + tHeadLine + ")\n\n" +
                DefaultSite(x, "main,MainMenu)\n  @titleline(@maingridname,,< Terminal Mainpage >,,@time,@date", "inv_dock,production,energy,hoxy",
                    "main:Mainpage,+inv_comp:Inventory,+production:Production,+energy,+misc", "\n\ninvman(sort,style 3,nomessage)") +
                // the extended menu only: what is not inventory, production or energy (the submenu needs no body)
                (x ? DefaultSite(x, "misc,Misc", "", "damage,docking", "") : "") +
                DefaultSite(x, "inv_comp,Components", "inv_ore_ingot,inv_tool,docking,main)\n  @alternative(inv_dock,Inventory Dockings",
                    "inv_comp,inv_ore_ingot,inv_tool", "\n|inventory[-prototech](component,sort,zero,fillbar,noline,style 2)") +
                DefaultSite(x, "damage,Damage", ",prod_ref,prod_ass,main", "", "|damage_b(style 3)") +
                DefaultSite(x, "production,Production Damage", "damage,prod_ref,prod_ass,main", "production:Overview,+prod_ref,+prod_ass", "\n|refinerys\n|assemblers") +
                DefaultSite(x, "prod_ref,Refinerys", "ctrl_ref,noctrl_ref,resprio,production", "prod_ref,#ctrl_ref,#noctrl_ref,resprio", "\n|refinerys\n|oreprio(sort amount,col 3)") +
                DefaultSite(x, "prod_ass,Assemblers", "ctrl_ass,noctrl_ass,,production", "prod_ass,#ctrl_ass,#noctrl_ass", "\n|assemblers") +
                DefaultSite(x, "resprio,Resources Oreprio", "prod_ref,,production,main", "", "|resources(style 3)\n|oreprio(sort amount,col 3)") +
                DefaultSite(x, "inv_ore_ingot,Ores Ingots", "inv_comp,inv_tool,docking,main", "", "\n|inventory(sort,Ore,Ingot)") +
                DefaultSite(x, "inv_tool,Tools Utils", "inv_comp,inv_ore_ingot,docking,main", "", "\n|inventory(sort,cash,utils,ammo)") +
                DefaultSite(x, "docking,Dockings", "inv_comp,inv_ore_ingot,inv_tool,main", "", "\n|dockings(sort)") +
                DefaultSite(x, "energy,Energy", "batterys,reactors,solarwind,main", "energy:Overview,batterys,reactors,solarwind,+luefter:Gases", "|energy_p|energy(consumption)") +
                DefaultSite(x, "batterys,Batterys", "energy,reactors,solarwind,main", "", "|batterys(sort)") +
                DefaultSite(x, "reactors,Reactors H.Engines", "energy,batterys,solarwind,main", "", "\n|reactors(sort,style 3)\n|hydroengines(style 3)") +
                DefaultSite(x, "solarwind,Solar Wind", "energy,batterys,reactors,main", "", "|solar(gridname,style 4)|wind(gridname,style 4)") +
                DefaultSite(x, "luefter,Airvents", "h_tanks,o_tanks,gasgen,main)\n  @alternative(hoxy,Hydrogen Oxygen", "luefter,h_tanks,o_tanks,gasgen", "|airvents(sort)") +
                DefaultSite(x, "h_tanks,Hydrogen Tanks", "luefter,o_tanks,gasgen,main", "", "\n|hydrogen\n|tanks(sort,hydrogen)") +
                DefaultSite(x, "o_tanks,Oxygen Tanks", "luefter,h_tanks,gasgen,main", "", "\n|oxygen\n|tanks(sort,oxygen)") +
                DefaultSite(x, "gasgen,H2/O2 Generators", "luefter,h_tanks,o_tanks,main", "",
                    "\n|hydrogen(noline)|oxygen\n|writex(Oxygengenerators:,,Ice:(17 left),Full(18%),(13))|line|gasgenerators(notitle,sort){@fN,,@fE,@fIa,@fF0_B(18%),@fF0_R}");
        }
    }
}
