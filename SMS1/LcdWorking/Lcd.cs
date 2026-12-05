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
        //LCD
        public abstract class LCD : TextRenderEngine
        {
            public IMyTextPanel lcd; public string ly = "";
            // SmallTextPanel gets some padding; LCD panels: up to 40 lines on a full 512 px height
            public void InitLCD(IMyTextPanel p, int nl = 0) { lcd = p; ly = getPanelSubtype(p); tsg = lcd.CubeGrid; SetSurfaceConstants(p, ly.Contains("SmallTextPanel") ? 1.5f : 0, 40); setLinesBounds(nl); }
        }
        //infoLCD
        class LCD_Infolcd : LCD
        {
            public Vector3I linkpos; public List<IMyTextPanel> extlcds = new List<IMyTextPanel>();
            public LCD_Infolcd(IMyTextPanel panel) { linkpos = getUpP(panel); InitLCD(panel); }
            // low surfaces (corner LCDs) may go down to 1 line
            void setMML()
            {
                maxl = readableLines;
                minl = maxl < 10 ? 1 : 5;
            }
            public void Calc(Parameter pm)
            {
                setName(pm.Name);
                setMML();
                ApplyDisplayOptions(pm, lcd.CustomData);
            }
            public bool RemoveELCD(IMyTextPanel elcd) { if (extlcds.Contains(elcd)) { ClearELCDs(); return true; } return false; }
            public void ClearELCDs() { extlcds.Clear(); pnum = 1; linkpos = getUpP(lcd); }
            public void AddPanel(IMyTextPanel np) { if (ly == getPanelSubtype(np) && !extlcds.Contains(np)) { extlcds.Add(np); pnum++; linkpos = getUpP(np); np.WriteText("Init Linklcd....", false); } }
            public override void writeToPanel() { int cos = 0; WriteSurface(lcd, pages.Count > cos ? pages[cos++] : ""); foreach (var t in extlcds) { t.FontColor = lcd.FontColor; t.BackgroundColor = lcd.BackgroundColor; WriteSurface(t, pages.Count > cos ? pages[cos++] : ""); } }
        }
        //terminalLCD
        public class LCD_Terminal : LCD
        {
            const string mDefBegin = "  / Menudefinition for custommenus:";
            public string lcd_id = "";
            // clicked: the number of the click (the smallest waits longest), 0 = not waiting
            public int urgent;
            static int clickNumber;
            ST mkdt = new ST(KEEPMENU);
            MenuMode mmode = MenuMode.Default;
            TerminalMenu menu = null;
            // the ID of the terminal whose menu is cloned (menu=<ID>)
            string cloneId = "",
                // the hint for a key of the other menu variant ("" = none)
                keyHint = "";
            TerminalSite curSite = null;
            string oldCustomData = "nix";
            // the extended menu: open = shown on the panel (paused), the open submenus and the cursor (kept until the menu is reset)
            List<string> openSubmenus = new List<string>();
            int curml, cursor;
            public LCD_Terminal(IMyTextPanel tp)
            {
                lfix = true;
                minl = 35;
                maxl = 35;
                InitLCD(tp, 35);
                iwith = with;
                ifNewCustomData();
            }
            void setMenu(TerminalMenu newmenu = null)
            {
                if (newmenu != null)
                {
                    if (newmenu != menu && menu != null && menu.terminals.Contains(this)) menu.terminals.Remove(this);
                    menu = newmenu;
                    menu.terminals.Add(this);
                }
                // the classic menu has a column for the 4 buttons, the extended one is shown alone when opened
                with = iwith - (menu.Extended ? 0 : menu.maxMenuWith);
                resetMenu();
            }
            // back to the main page, the extended menu closed and collapsed (new menu, KeepMenu time over)
            void resetMenu()
            {
                paused = false;
                openSubmenus.Clear();
                cursor = 0;
                keyHint = "";
                setNewTerminalSite(menu?.mainmenu);
            }
            // the CustomData (line 6: menu=...): default, custom, copydefault (each with "extended" appended) or the ID of another terminal
            bool ifNewCustomData()
            {
                if (oldCustomData == lcd.CustomData) return false;
                oldCustomData = lcd.CustomData;
                var cdl = oldCustomData.Split('\n');
                // a new terminal: the extended default menu
                if (cdl.Length < 7)
                {
                    mmode = MenuMode.Default;
                    setMenu(defaultMenus[1]);
                    writeCustomData();
                    return false;
                }
                else if (cdl[5].Trim().StartsWith("menu="))
                {
                    var mdef = oldCustomData.Substring(oldCustomData.IndexOf(mDefBegin) + mDefBegin.Length + 1);
                    var value = cdl[5].Substring(cdl[5].IndexOf('=') + 1).Trim();
                    var modestr = value.ToUpper();
                    var extended = modestr.EndsWith("EXTENDED");
                    if (extended) modestr = modestr.Remove(modestr.Length - 8);
                    var defaultMenu = defaultMenus[extended ? 1 : 0];
                    if (modestr == "DEFAULT" || modestr == "")
                    {
                        mmode = MenuMode.Default;
                        setMenu(defaultMenu);
                        writeCustomData();
                    }
                    else if (modestr == "COPYDEFAULT")
                    {
                        var custommenu = new TerminalMenu { Extended = extended };
                        custommenu.parseMenuDefinition(defaultMenu.oldMenuDef);
                        mmode = MenuMode.Custom;
                        setMenu(custommenu);
                        writeCustomData();
                    }
                    else if (modestr == "CUSTOM")
                    {
                        // a new menu object unless this terminal has its own custom menu of the same variant (its clones get the change too)
                        if (mmode != MenuMode.Custom || menu.Extended != extended)
                        {
                            var custommenu = new TerminalMenu { Extended = extended };
                            if (custommenu.parseMenuDefinition(mdef))
                            {
                                mmode = MenuMode.Custom;
                                setMenu(custommenu);
                                writeCustomData();
                            }
                        }
                        else if (menu.parseMenuDefinition(mdef))
                        {
                            foreach (var t in menu.terminals) t.setMenu();
                            writeCustomData();
                        }
                    }
                    else
                    {
                        // a clone: "MenuClone from terminal <ID>" (written back by writeCustomData) or the ID typed by the player;
                        // the menu of the other terminal is looked up in every Calc (its ID is known only after its own Calc)
                        mmode = MenuMode.MenuClone;
                        var written = modestr.StartsWith("MENUCLONE");
                        cloneId = written ? value.Substring(value.LastIndexOf(' ') + 1) : value;
                        if (!written) writeCustomData();
                        return false;
                    }
                }
                return true;
            }
            // the clone follows the menu of the other terminal; not found: a hint in the title line, the CustomData stays
            void getCloneMenu()
            {
                foreach (var t in LCDts)
                    if (t != this && t.menu != null && t.lcd_id.ToUpper() == cloneId.ToUpper())
                    {
                        if (t.menu != menu) setMenu(t.menu);
                        return;
                    }
                if (menu != null) menu.terminals.Remove(this);
                menu = null;
                curSite = null;
                displayDefinition = "writex_i(!! Menu clone " + cloneId + " not found !!)\n";
            }
            void writeCustomData()
            {
                var menustr = mmode != MenuMode.Custom ? "\n" : menu == null ? "no menu connected\n" : menu.oldMenuDef;
                // custom menu: the errors of the definition as comment lines before the definition
                // (menu= must stay line 6: CustomData of older versions is read the same way)
                lcd.CustomData = "  / Menu: append extended for the menu with up/down/ok/back\n  / default - the defaultmenu is used\n  / custom - specify your own menu structure\n  / copydefault - copies the defaultmenu as custom\n  / or the ID from other terminal to clone the menu\nmenu="
                    + mmode + (mmode == MenuMode.MenuClone ? " from terminal " + cloneId : menu.Extended ? "Extended" : "") + "\n"
                    + (mmode == MenuMode.Custom && menu != null ? menu.def.Errors : "") + mDefBegin + "\n" + menustr;
                oldCustomData = lcd.CustomData;
            }
            public void Calc(Parameter pm)
            {
                var changed = ifNewCustomData();
                setName(pm.Name);
                if (pm.IsParameter("Terminal")) lcd_id = pm.GetParameter("Terminal");
                else lcd_id = "xxx";
                if (pm.IsParameter("Keepmenu")) mkdt.sec = getIntegerWithBounds(pm.GetParameter("Keepmenu"));
                if (mmode == MenuMode.MenuClone) getCloneMenu();
                if (!changed && mkdt.ifS()) resetMenu();
            }
            // a key: 1-4 (classic menu) or up/down/ok/back (extended menu); other texts are ignored
            public void Action(string command)
            {
                if (curSite == null) return;
                var key = command.ToLower();
                var extendedKey = key == "up" || key == "down" || key == "ok" || key == "back";
                int comnum = key.Length == 1 ? "1234".IndexOf(key) : -1;
                if (!extendedKey && comnum < 0) return;
                // a key of the other variant: a hint in the title line, until a right key comes or the KeepMenu time is over
                if (extendedKey != menu.Extended)
                {
                    SetKeyHint(menu.Extended ? "!! Use up/down/ok/back !!" : "!! Use keys 1-4 !!");
                    return;
                }
                if (keyHint != "") SetKeyHint("");
                if (menu.Extended)
                {
                    ExtendedMenuKey(key);
                    return;
                }
                if (comnum >= curSite.commands.Count || curSite.commands[comnum] == null) return;
                var site = curSite.commands[comnum].scheduleCommand();
                if (site == null) return;
                setNewTerminalSite(site);
                // a new site: rendered before the cycle goes on (RenderUrgentTerminals), in the order of the clicks
                urgent = ++clickNumber;
            }
            // up/down/ok/back: the first key opens the menu, ok on a link or an action and back at the top close it.
            // The open menu is written to the panel at once (in the run of the key), the rendering is paused meanwhile.
            void ExtendedMenuKey(string key)
            {
                mkdt.UD();
                if (paused)
                {
                    var chosen = MenuKey(menu.def, openSubmenus, ref cursor, key);
                    if (chosen != "")
                    {
                        // closed: the chosen link shows its site, an action runs; rendered at once (RenderUrgentTerminals),
                        // until then a hint instead of the menu
                        WriteSurface(lcd, "\n  " + (chosen == null ? "Loading" : chosen[0] == 'A' ? menu.def.Targets[chosen][0] : "Loading " + menu.def.Targets[chosen][0]) + " ...");
                        paused = false;
                        renderPhase = RenderPhase.ReadCommands;
                        if (chosen != null) setNewTerminalSite(menu.entries[chosen].scheduleCommand());
                        urgent = ++clickNumber;
                        return;
                    }
                }
                // not waiting for RenderUrgentTerminals (a paused terminal is never done there)
                paused = true;
                urgent = 0;
                WriteSurface(lcd, MenuText(menu.def, openSubmenus, cursor, maxlines, "Menu"));
            }
            // the hint for a key of the other variant ("" = removed): in the title line of the open menu or of the site
            void SetKeyHint(string hint)
            {
                keyHint = hint;
                mkdt.UD();
                if (paused) WriteSurface(lcd, MenuText(menu.def, openSubmenus, cursor, maxlines, hint == "" ? "Menu" : hint));
                else
                {
                    setNewTerminalSite(curSite);
                    urgent = ++clickNumber;
                }
            }
            void setNewTerminalSite(TerminalSite tsite)
            {
                if (tsite == null) return;
                renderPhase = RenderPhase.ReadCommands;
                mkdt.UD();
                curSite = tsite;
                // the column of the classic menu (the extended menu has none)
                if (!menu.Extended) tsite.setMenu(maxlines);
                // a wrong key or errors in the menu definition: a hint in the title line (the errors are in the CustomData)
                displayDefinition = "writex_i(" + (menu == null ? tHeadLine : keyHint != "" ? keyHint : menu.def.Errors != "" ? "!! Menu error - see CustomData !!" : tsite.Def.TitleLine) + ")\nwritex_i(@*(filled))\n" + tsite.Def.Body;
            }
            public override void checkWriteToPanel() { if (displayLines.Count < maxlines) for (int i = displayLines.Count; i < maxlines; i++) writeX("(filled)"); }
            public override void writeToPanel() { WriteSurface(lcd, pages.Count > 0 ? pages[0] : ""); curml = 0; }
            public override void clearWriteValues() { curml = 0; }
            public override void addEndOfLineStr() { if (curSite != null && curml < curSite.mel.Count) pageText += curSite.mel[curml++]; else pageText += "\n"; }
        }
    }
}
