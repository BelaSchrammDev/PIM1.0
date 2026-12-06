using System.Collections.Generic;
using Sandbox.ModAPI.Ingame;
using VRage.Game.GUI.TextPanel;
using VRage.Game.ModAPI.Ingame;
using VRageMath;

namespace IngameScript
{
    partial class Program
    {
        // helpers that need the game API (the pure formatting is in Format.cs)
        static string getPanelSubtype(IMyTextPanel tp) { return tp.BlockDefinition.ToString().Split('/')[1]; }
        static double gP(IMyTerminalBlock t, int i = 1) { var l = new List<string>(t.DetailedInfo.Split('\n')); if (l.Count > i) return getPstr(l[i]); return 0; }
        static char B6C(Base6Directions.Direction co) { char o = ' '; switch (co) { case Base6Directions.Direction.Forward: o = 'F'; break; case Base6Directions.Direction.Backward: o = 'B'; break; case Base6Directions.Direction.Up: o = 'U'; break; case Base6Directions.Direction.Down: o = 'D'; break; case Base6Directions.Direction.Left: o = 'L'; break; default: o = 'R'; break; } return o; }
        static Vector3I getUpP(IMyCubeBlock cb) { int difp = (cb.Max.Y - cb.Min.Y) + 1; var upp = new Vector3I { }; upp.X = cb.Position.X; upp.Y = cb.Position.Y; upp.Z = cb.Position.Z; switch (B6C(cb.Orientation.Up).ToString()) { case "U": upp.Y -= difp; break; case "D": upp.Y += difp; break; case "F": upp.Z += difp; break; case "B": upp.Z -= difp; break; case "R": upp.X -= difp; break; case "L": upp.X += difp; break; } return upp; }
        static void w2ts(IMyTextSurface tp, string text, float fs, float xp) { tp.TextPadding = xp; tp.FontSize = fs; tp.Alignment = TextAlignment.LEFT; tp.ContentType = ContentType.TEXT_AND_IMAGE; tp.WriteText(text); }
    }
}
