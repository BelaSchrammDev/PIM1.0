using System;
using System.Collections.Generic;

namespace IngameScript
{
    partial class Program
    {
        // The navigation of the extended menu (pure: only the parsed MenuDef and lists, tested in SMS1.Tests).
        // The root are the entries of the first site. open = the sites of the open submenus, open[d] = the submenu opened
        // at depth d: only one branch is open. The entries are the keys of MenuDef.Targets ("L" link, "S" submenu, "A" action).

        // the visible entries (key and depth): the root, below an open submenu its entries, indented
        static void VisibleEntries(MenuDef def, List<string> open, List<string> keys, List<int> depths)
        {
            keys.Clear();
            depths.Clear();
            AddEntries(def, def.Sites[0].Id, 0, open, keys, depths);
        }

        static void AddEntries(MenuDef def, string site, int depth, List<string> open, List<string> keys, List<int> depths)
        {
            var expanded = false;
            foreach (var e in def.Sites.Find(s => s.Id == site).Entries)
            {
                // a gap (unknown id) is not shown
                if (e == "") continue;
                keys.Add(e);
                depths.Add(depth);
                // the depth is limited by the open list: no endless recursion
                if (!expanded && IsOpenSubmenu(def, open, e, depth))
                {
                    expanded = true;
                    AddEntries(def, open[depth], depth + 1, open, keys, depths);
                }
            }
        }

        static bool IsOpenSubmenu(MenuDef def, List<string> open, string entry, int depth)
        {
            return entry[0] == 'S' && open.Count > depth && open[depth] == def.Targets[entry][1];
        }

        // a key of the extended menu (up, down, ok, back): moves the cursor (round), opens and closes submenus.
        // Returns the key of the link or action chosen with ok, "" = the menu stays open, null = close the menu (back at the top).
        static string MenuKey(MenuDef def, List<string> open, ref int cursor, string key)
        {
            var keys = new List<string>();
            var depths = new List<int>();
            VisibleEntries(def, open, keys, depths);
            if (keys.Count == 0) return null;
            cursor = Math.Min(cursor, keys.Count - 1);
            if (key == "up") cursor = (cursor + keys.Count - 1) % keys.Count;
            else if (key == "down") cursor = (cursor + 1) % keys.Count;
            else if (key == "back")
            {
                if (open.Count == 0) return null;
                var closed = open[open.Count - 1];
                open.RemoveAt(open.Count - 1);
                // the cursor on the entry of the closed submenu
                cursor = SubmenuLine(def, open, closed, open.Count, keys, depths);
            }
            else if (key == "ok")
            {
                var e = keys[cursor];
                if (e[0] != 'S') return e;
                var d = depths[cursor];
                var site = def.Targets[e][1];
                var isOpen = IsOpenSubmenu(def, open, e, d);
                // a submenu of the root or of a site that is open above: not opened again (loop)
                var above = open.IndexOf(site);
                if (!isOpen && (site == def.Sites[0].Id || above >= 0 && above < d)) return "";
                // open: closes it and the ones below; closed: closes the other branch at this depth and opens it
                open.RemoveRange(d, open.Count - d);
                if (!isOpen)
                {
                    open.Add(site);
                    // the cursor on the first entry of the opened submenu (a branch closed above it moves the lines)
                    cursor = SubmenuLine(def, open, site, d, keys, depths);
                    if (cursor + 1 < keys.Count && depths[cursor + 1] > d) cursor++;
                }
            }
            return "";
        }

        // the line of the submenu entry of the site at the depth (the visible entries are read again)
        static int SubmenuLine(MenuDef def, List<string> open, string site, int depth, List<string> keys, List<int> depths)
        {
            VisibleEntries(def, open, keys, depths);
            for (int i = 0; i < keys.Count; i++)
                if (depths[i] == depth && keys[i][0] == 'S' && def.Targets[keys[i]][1] == site) return i;
            return 0;
        }

        // the text of the open menu: the title line, then the entries around the cursor (as many as fit).
        // The cursor column (">") and the marker column ("+" closed, "-" open submenu) are filled to the same width
        // (the font is proportional): the entries do not move when the cursor moves or a submenu opens.
        static string MenuText(MenuDef def, List<string> open, int cursor, int lines, string title)
        {
            var keys = new List<string>();
            var depths = new List<int>();
            VisibleEntries(def, open, keys, depths);
            var text = title + "\n";
            int rows = lines - 1, first = Math.Max(0, Math.Min(cursor - rows / 2, keys.Count - rows));
            for (int i = first; i < keys.Count && i < first + rows; i++)
                text += FillTo(i == cursor ? ">" : "", CharWidth('>')) + new string(' ', depths[i] * 2 + 1)
                    + FillTo(keys[i][0] != 'S' ? "" : IsOpenSubmenu(def, open, keys[i], depths[i]) ? "-" : "+", CharWidth('+') + SpaceWidth) + def.Targets[keys[i]][0] + "\n";
            return text;
        }

        // the text, filled with spaces and soft hyphens to the width
        static string FillTo(string text, float width)
        {
            return text + SpaceFillText(width - StringWidth(text));
        }
    }
}
