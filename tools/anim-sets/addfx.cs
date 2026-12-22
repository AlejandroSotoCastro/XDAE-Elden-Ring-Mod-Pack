using System; using System.Linq; using SoulsFormats; using System.IO; using System.Collections.Generic;
// Adds effect events to the Black Knife's TAEs, following a list (blackknife-effects.txt). Run it after addset.cs, on packs without these effects.
// args: anibndIn list anibndOut
class P {
 static System.Globalization.CultureInfo ic = System.Globalization.CultureInfo.InvariantCulture; static Dictionary<int,TAE.Event> tmpl = new Dictionary<int,TAE.Event>(); static int added = 0;
 static float F(string s) { return float.Parse(s, ic); } static float Rnd(float t) { return (float)Math.Round(Math.Max(0, t) * 30) / 30f; }
 // same layout as the game's own event of that type; events of one type share a group inside an animation
 static void Add(TAE.Animation x, int type, float s, float e, byte[] p) { var t = tmpl[type]; var n = new TAE.Event(Rnd(s), Math.Max(Rnd(s) + 1/30f, Rnd(e)), type, t.Unk04, p, false);
  var same = x.Events.FirstOrDefault(q => q.Type == type && q.Group != null); if (same != null) n.Group = same.Group; else if (t.Group != null) { n.Group = t.Group.GetClone(); x.EventGroups.Add(n.Group); } x.Events.Add(n); added++; }
 static byte[] Put(int type, params int[] v) { var y = (byte[])tmpl[type].GetParameterBytes(false).Clone(); for (int i = 0; i < v.Length; i++) BitConverter.GetBytes(v[i]).CopyTo(y, i * 4); return y; }
 static void Main(string[] a) { var b = BND4.Read(a[0]); Func<string,BinderFile> file = n => b.Files.First(f => f.Name.EndsWith("\\" + n + ".tae"));
  var bod = TAE.Read(file("a836").Bytes).Animations.First(q => q.ID == 40000); tmpl[96] = bod.Events.First(e => e.Type == 96 && BitConverter.ToInt32(e.GetParameterBytes(false), 0) == 450273); tmpl[2] = bod.Events.First(e => e.Type == 2);
  tmpl[118] = b.Files.Where(f => f.Name.EndsWith(".tae")).SelectMany(f => TAE.Read(f.Bytes).Animations).SelectMany(x => x.Events).First(e => e.Type == 118 && e.GetParameterBytes(false).Skip(4).Take(8).SequenceEqual(new byte[]{0,0,0x3c,0x28,0xff,0xff,1,0}));
  var taes = new Dictionary<int,TAE>();
  foreach (var l in File.ReadAllLines(a[1]).Where(l => l.Trim() != "" && !l.StartsWith("#")).Select(l => l.Split('|').Select(q => q.Trim()).ToArray())) foreach (var set in l[0].Split(' ').Select(int.Parse)) { if (!taes.ContainsKey(set)) { taes[set] = TAE.Read(file("a" + set.ToString("D2")).Bytes); if (taes[set].Animations.Any(x => x.Events.Any(e => e.Type == 96 && BitConverter.ToInt32(e.GetParameterBytes(false), 0) / 10 == 45027))) throw new Exception("already has the effects"); }
   foreach (var id in l[1].Split(' ').Select(long.Parse)) { var x = taes[set].Animations.First(q => q.ID == id); var h = x.Events.Where(e => e.Type == 1).ToList(); float h0 = h.Count > 0 ? h.Min(e => e.StartTime) : -1, h1 = h.Count > 0 ? h.Max(e => e.EndTime) : -1; if (l[3] == "hits" && h0 < 0) throw new Exception("no hit " + id);
    if (l[2] == "glow") { float s = h0 - 0.4f; if (l[3] != "hits") { var t = l[3].Split('-').Select(F).ToArray(); s = t[0]; h0 = t[1]; h1 = t[2]; }
     Add(x, 96, s, h1 + 0.25f, Put(96, 450274, 55)); Add(x, 96, h0 - 0.15f, h1 + 0.2f, Put(96, 450273, 121)); Add(x, 96, h0, h1, Put(96, 450270, 120)); }
    else if (l[2] == "slash") foreach (var t in l[3] == "hits" ? new[]{h0} : l[3].Split(' ').Select(F).ToArray()) Add(x, 2, t, t + 0.1f, Put(2));
    else { var t = l[3].Split('-').Select(F).ToArray(); if (l[2] == "trail") Add(x, 118, t[0], t[1], Put(118, 621020)); else Add(x, 96, t[0], t[1], Put(96, int.Parse(l[2]), int.Parse(l[4]))); } } }
  foreach (var k in taes) { foreach (var x in k.Value.Animations) x.Events = x.Events.OrderBy(e => e.StartTime).ToList(); file("a" + k.Key.ToString("D2")).Bytes = k.Value.Write(); }
  b.Write(a[2]);
  // check: everything that was there is still there, unchanged
  var o = BND4.Read(a[0]); var n2 = BND4.Read(a[2]); int same2 = 0; Func<TAE.Event,string> key = e => e.Type + "|" + e.StartTime + "|" + e.EndTime + "|" + BitConverter.ToString(e.GetParameterBytes(false)).TrimEnd("-0".ToCharArray()) /* the reader counts alignment zeros as data */; int now = 0;
  for (int i = 0; i < o.Files.Count; i++) { if (o.Files[i].Name != n2.Files[i].Name || o.Files[i].ID != n2.Files[i].ID) throw new Exception("order"); if (o.Files[i].Bytes.SequenceEqual(n2.Files[i].Bytes)) { same2++; continue; } var p = TAE.Read(o.Files[i].Bytes); var q = TAE.Read(n2.Files[i].Bytes); if (p.Animations.Count != q.Animations.Count) throw new Exception("anims"); foreach (var x in p.Animations) { var y = q.Animations.First(z => z.ID == x.ID); var left = y.Events.Select(key).ToList(); foreach (var e in x.Events) if (!left.Remove(key(e))) throw new Exception("lost event in " + x.ID); now += left.Count; if (y.Events.Any(e => e.Group == null) && !x.Events.Any(e => e.Group == null)) Console.WriteLine("no group in " + x.ID); } Console.WriteLine("changed " + Path.GetFileName(o.Files[i].Name)); }
  Console.WriteLine("events added " + added + ", found in the written file " + now + "; files unchanged " + same2 + "/" + o.Files.Count); } }
