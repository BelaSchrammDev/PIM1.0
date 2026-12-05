using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IngameScript
{
    // test access to the navigation of the extended menu
    partial class Program
    {
        public static string Key(MenuDef def, List<string> open, ref int cursor, string key) { return MenuKey(def, open, ref cursor, key); }
        public static string Text(MenuDef def, List<string> open, int cursor, int lines) { return MenuText(def, open, cursor, lines, "Menu"); }
        public static float Width(string text) { return StringWidth(text); }
    }
}

namespace IngameScript.Tests
{
    /// <summary>
    /// Tests for the navigation of the extended menu: up/down (round), ok on submenus (only one branch open), links and actions,
    /// back, the loop protection and the text with indentation and window.
    /// </summary>
    [TestClass]
    public class MenuNavigationTests
    {
        const string Definition =
            "@site(main, Main)\n@link(main, Mainpage)\n@submenu(a)\n@submenu(b)\n@action(x, Do X)\n@end\n" +
            "@site(a, Page A)\n@link(a, Overview)\n@submenu(c)\n@submenu(main, Back to main)\n@end\n" +
            "@site(b, Page B)\n@link(b)\n@submenu(a, A again)\n@end\n" +
            "@site(c, Page C)\n@link(c)\n@nothere(x)\n@link(nix)\n@end";

        static Program.MenuDef Def() { return Program.Parse(Definition); }

        // the menu text without the fill (spaces, soft hyphens) before the entry texts: "Menu\n>Mainpage\n+Page A\n..."
        static string Visible(string text)
        {
            var result = "";
            foreach (var line in text.TrimEnd('\n').Split('\n'))
            {
                int start = 0;
                while (start < line.Length && !char.IsLetterOrDigit(line[start])) start++;
                result += line.Substring(0, start).Replace(" ", "").Replace("\u00AD", "") + line.Substring(start) + "\n";
            }
            return result;
        }

        // the width before the entry text of each line (after the title)
        static float[] TextStart(string text)
        {
            var lines = text.TrimEnd('\n').Split('\n');
            var widths = new float[lines.Length - 1];
            for (int i = 1; i < lines.Length; i++)
            {
                int start = 0;
                while (!char.IsLetterOrDigit(lines[i][start])) start++;
                widths[i - 1] = Program.Width(lines[i].Substring(0, start));
            }
            return widths;
        }

        static string Press(Program.MenuDef def, List<string> open, ref int cursor, params string[] keys)
        {
            string result = "";
            foreach (var k in keys) result = Program.Key(def, open, ref cursor, k);
            return result;
        }

        [TestMethod]
        public void Text_RootCollapsed()
        {
            Assert.AreEqual("Menu\n>Mainpage\n+Page A\n+Page B\nDo X\n", Visible(Program.Text(Def(), new List<string>(), 0, 10)));
        }

        [TestMethod]
        public void UpDown_AreRound()
        {
            var def = Def();
            var open = new List<string>();
            int cursor = 0;
            Assert.AreEqual("", Press(def, open, ref cursor, "up"));
            Assert.AreEqual(3, cursor);
            Press(def, open, ref cursor, "down");
            Assert.AreEqual(0, cursor);
        }

        [TestMethod]
        public void Ok_OnSubmenu_OpensAndCloses_OnlyOneBranch()
        {
            var def = Def();
            var open = new List<string>();
            int cursor = 1;
            Assert.AreEqual("", Press(def, open, ref cursor, "ok"));
            CollectionAssert.AreEqual(new[] { "A" }, open);
            // the cursor on the first entry of the opened submenu
            Assert.AreEqual("Menu\nMainpage\n-Page A\n>Overview\n+Page C\n+Back to main\n+Page B\nDo X\n", Visible(Program.Text(def, open, cursor, 10)));
            // open C below A: the cursor on its first entry
            Press(def, open, ref cursor, "down", "ok");
            CollectionAssert.AreEqual(new[] { "A", "C" }, open);
            Assert.AreEqual(4, cursor);
            // B at the root: closes A (and C), opens B
            cursor = 6;
            Press(def, open, ref cursor, "ok");
            CollectionAssert.AreEqual(new[] { "B" }, open);
            // ok on the open B: closed, the cursor stays on it
            cursor = 2;
            Press(def, open, ref cursor, "ok");
            CollectionAssert.AreEqual(new string[0], open);
            Assert.AreEqual(2, cursor);
        }

        [TestMethod]
        public void Ok_OnOtherBranch_CursorOnItsFirstEntry()
        {
            var def = Def();
            var open = new List<string>();
            int cursor = 1;
            // A open (lines: main, A, Overview, C, Back to main, B, X), then B: A closes above B, the lines move up
            Press(def, open, ref cursor, "ok");
            cursor = 5;
            Press(def, open, ref cursor, "ok");
            CollectionAssert.AreEqual(new[] { "B" }, open);
            StringAssert.Contains(Visible(Program.Text(def, open, cursor, 10)), "-Page B\n>Page B\n");
            // a submenu of a site without entries: the cursor stays on the submenu
            def = Program.Parse("@site(main, M)\n@submenu(e)\n@link(main)\n@end\n@site(e, Empty)\n@end");
            open.Clear();
            cursor = 0;
            Press(def, open, ref cursor, "ok");
            CollectionAssert.AreEqual(new[] { "E" }, open);
            Assert.AreEqual(0, cursor);
        }

        [TestMethod]
        public void Ok_OnLinkOrAction_ReturnsTheKey()
        {
            var def = Def();
            var open = new List<string>();
            int cursor = 0;
            Assert.AreEqual("LMAIN|Mainpage", Press(def, open, ref cursor, "ok"));
            cursor = 3;
            Assert.AreEqual("AX", Press(def, open, ref cursor, "ok"));
            // a link in a submenu; the open submenus stay (shown again the next time)
            cursor = 1;
            Assert.AreEqual("LA|Overview", Press(def, open, ref cursor, "ok", "ok"));
            CollectionAssert.AreEqual(new[] { "A" }, open);
        }

        [TestMethod]
        public void Back_ClosesTheInnermost_CursorOnIt_AtTheTopNull()
        {
            var def = Def();
            var open = new List<string>();
            int cursor = 1;
            Press(def, open, ref cursor, "ok", "down", "ok");
            CollectionAssert.AreEqual(new[] { "A", "C" }, open);
            Assert.AreEqual("", Press(def, open, ref cursor, "back"));
            CollectionAssert.AreEqual(new[] { "A" }, open);
            Assert.AreEqual(3, cursor);
            Press(def, open, ref cursor, "back");
            Assert.AreEqual(1, cursor);
            Assert.IsNull(Press(def, open, ref cursor, "back"));
        }

        [TestMethod]
        public void Loop_SubmenuOfRootOrOpenSite_IsNotOpened()
        {
            var def = Def();
            var open = new List<string>();
            int cursor = 1;
            // "Back to main" in A: main is the root
            Press(def, open, ref cursor, "ok", "down", "down", "ok");
            CollectionAssert.AreEqual(new[] { "A" }, open);
            Assert.AreEqual(4, cursor);
            // "A again" in B: A is not open above B, so it opens (another branch)
            open.Clear();
            cursor = 2;
            Press(def, open, ref cursor, "ok", "down", "ok");
            CollectionAssert.AreEqual(new[] { "B", "A" }, open);
            // the title, main, A, B, below B: its link and A, below that A: its 3 entries; then X
            Assert.AreEqual(10, Program.Text(def, open, cursor, 20).Split('\n').Length - 1);
        }

        [TestMethod]
        public void Text_Window_FollowsTheCursor()
        {
            var def = Def();
            var open = new List<string> { "A", "C" };
            // 8 entries, 4 rows: the cursor in the middle of the window, the window inside the list
            Assert.AreEqual("Menu\n>Mainpage\n-Page A\nOverview\n-Page C\n", Visible(Program.Text(def, open, 0, 5)));
            StringAssert.StartsWith(Visible(Program.Text(def, open, 4, 5)), "Menu\nOverview\n-Page C\n>Page C\n");
            StringAssert.EndsWith(Visible(Program.Text(def, open, 7, 5)), ">Do X\n");
        }

        [TestMethod]
        public void Text_EntriesDoNotMove_CursorAndMarkerColumnsHaveOneWidth()
        {
            var def = Def();
            // depths of the 8 entries with A and C open: main, A, Overview, C, Page C, Back to main, B, X
            var open = new List<string> { "A", "C" };
            var depth = new[] { 0, 0, 1, 1, 2, 1, 0, 0 };
            var reference = TextStart(Program.Text(def, open, 0, 20));
            // every cursor position: the texts start at the same width, per depth (a fill is up to 1 soft hyphen off)
            for (int cursor = 0; cursor < 8; cursor++)
            {
                var start = TextStart(Program.Text(def, open, cursor, 20));
                for (int i = 0; i < 8; i++)
                {
                    Assert.AreEqual(reference[i], start[i], 0.3f, "cursor " + cursor + ", entry " + i);
                    Assert.AreEqual(reference[0] + depth[i] * 2 * Program.Width(" "), start[i], 0.3f, "depth of entry " + i);
                }
            }
            // a submenu closed ("+") or opened ("-"): its text does not move
            Assert.AreEqual(TextStart(Program.Text(def, new List<string>(), 0, 20))[1], reference[1], 0.3f);
        }
    }
}
