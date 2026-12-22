using System; using System.Linq; using SoulsFormats; using System.IO; using System.Collections.Generic;
// Adds base sets (TAE + hkx) to the player's packs. Events come from the game's own entries, in the order the source TAEs are listed.
// With a move list (last arg, ending in .txt), rolls that have a landing time get their events stretched so that movement (jump table 11) is handed back on landing.
// If the hkx folder has a timing.txt (written by retarget.cs for attacks), the events are bent so that hits and the point where the next move can start match the new clip.
// args: anibndIn a6xIn hkxFolder(aSSS_NNNNNN.hkx) anibndOut a6xOut set=tae[,tae...] ...   e.g. 5=a00 18=a10,a00
class P {
 // over-weight rolls use the heavy roll's events, as on the Hand of Malenia
 static Dictionary<long,long> Alias = new Dictionary<long,long>{ {30310,30400}, {32310,32400},{27130,27120},{27131,27121},{27132,27122},{27133,27123}};
 static float Rnd(float t) { return (float)Math.Round(t * 30) / 30f; }
 static System.Reflection.MethodInfo MC = typeof(object).GetMethod("MemberwiseClone", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
 static List<TAE.Event> Hits(TAE.Animation x) { return x.Events.Where(e => e.Type == 1).OrderBy(e => e.StartTime).ToList(); }
 static void Bend(TAE.Animation x, float[][] hits, float cancel, float dur) {
  x.Events.RemoveAll(e => e.Type == 608 || e.Type == 800); // the game's own speed-up and extra lunge for the dagger clip
  var p = Hits(x); if (hits.Length == 0) { foreach (var e in x.Events) if (e.EndTime < 50) e.EndTime = Math.Min(e.EndTime, dur); return; }
  if (p.Count == 0) throw new Exception("template has no hit " + x.ID);
  while (p.Count > hits.Length) { x.Events.Remove(p.Last()); p.RemoveAt(p.Count - 1); }
  var A = new List<float[]>{ new[]{0f, 0f} };
  // charged attacks: keep the game's own charge time (SpEffect 100280 runs while the button is held, jump table 110 follows it)
  var ch = x.Events.Where(e => e.Type == 67 && BitConverter.ToInt32(e.GetParameterBytes(false), 0) == 100280).ToList(); if (ch.Count > 0) { float ce = Math.Max(ch.Max(e => e.EndTime), x.Events.Where(e => Jt(e) == 110 && e.StartTime < p[0].StartTime).Select(e => e.EndTime).DefaultIfEmpty(0).Max()); A.Add(new[]{ce, ce}); } for (int k = 0; k < p.Count; k++) { A.Add(new[]{p[k].StartTime, hits[k][0]}); A.Add(new[]{p[k].EndTime, hits[k][1]}); }
  float lastE = hits.Last()[1], pc = x.Events.Where(e => Jt(e) == 4).Select(e => e.StartTime).DefaultIfEmpty(p.Last().EndTime + 0.4f).Max(); float ec = Math.Max(lastE + 0.05f, Math.Min(cancel, lastE + 1f)); if (pc <= p.Last().EndTime) pc = p.Last().EndTime + 0.1f;
  float pe = x.Events.Where(e => e.Type == 0).Max(e => e.EndTime), ee = Math.Max(dur + 0.3f, ec + 0.8f); A.Add(new[]{pc, ec}); if (pe > pc + 0.5f) A.Add(new[]{pc + 0.4f, ec + 0.4f}); A.Add(new[]{Math.Max(pe, pc + 0.41f), ee});
  Func<float,float> f = t => { if (t > 50) return t; for (int i = 1; i < A.Count; i++) if (t <= A[i][0]) { float w = A[i][0] - A[i-1][0]; return w <= 0 ? A[i][1] : A[i-1][1] + (t - A[i-1][0]) / w * (A[i][1] - A[i-1][1]); } return t - A.Last()[0] + A.Last()[1]; };
  var last = p.Last(); float ps = last.StartTime, pn = last.EndTime; var twins = x.Events.Where(e => (e == last || e.Type == 226 || new[]{5,56,57,72}.Contains(Jt(e))) && e.StartTime >= ps - 0.05f && e.StartTime <= pn).ToList();
  foreach (var e in x.Events) { e.StartTime = Rnd(f(e.StartTime)); e.EndTime = e.EndTime > 50 ? e.EndTime : Math.Max(e.StartTime + 1/30f, Rnd(f(e.EndTime))); }
  for (int k = p.Count; k < hits.Length; k++) { float d = hits[k][0] - hits[p.Count - 1][0]; foreach (var e in twins) { var c = (TAE.Event)MC.Invoke(e, null); c.StartTime = Rnd(e.StartTime + d); c.EndTime = Rnd(e.EndTime + d); x.Events.Add(c); } }
 }
 static int Jt(TAE.Event e) { return e.Type == 0 ? BitConverter.ToInt32(e.GetParameterBytes(false), 0) : -1; }
 static void Main(string[] a) {
  var land = new Dictionary<long,float>(); if (a.Last().EndsWith(".txt")) { foreach (var l in File.ReadAllLines(a.Last()).Where(l => !l.StartsWith("#")).Select(l => l.Split('|')).Where(l => l.Length > 3)) foreach (var d in l[2].Trim().Split(' ')) land[long.Parse(d)] = float.Parse(l[3], System.Globalization.CultureInfo.InvariantCulture); a = a.Take(a.Length - 1).ToArray(); }
  var ani = BND4.Read(a[0]); var six = BND4.Read(a[1]); int n0 = ani.Files.Count, s0 = six.Files.Count;
  foreach (var spec in a.Skip(5)) { int set = int.Parse(spec.Split('=')[0]); var taes = spec.Split('=')[1].Split(','); string sn = set.ToString("D2");
   var hkx = Directory.GetFiles(a[2], "a" + set.ToString("D3") + "_*.hkx").ToDictionary(p => long.Parse(Path.GetFileNameWithoutExtension(p).Substring(5)), p => File.ReadAllBytes(p));
   if (hkx.Count == 0) throw new Exception("no hkx for set " + set);
   if (ani.Files.Any(x => x.ID == 5000000 + set || x.Name.EndsWith("\\a" + sn + ".tae"))) throw new Exception("TAE slot taken");
   BinderFile tmpl = ani.Files.First(x => x.Name.EndsWith("\\" + taes[0] + ".tae")); var res = TAE.Read(tmpl.Bytes); var list = new List<TAE.Animation>(); var used = new Dictionary<string,int>();
   var tf = Path.Combine(a[2], "timing.txt"); var ic = System.Globalization.CultureInfo.InvariantCulture; var timing = File.Exists(tf) ? File.ReadAllLines(tf).Select(l => l.Split('|').Select(q => q.Trim()).ToArray()).ToDictionary(l => long.Parse(l[0])) : null;
   foreach (var id in hkx.Keys.OrderBy(x => x)) { long want = Alias.ContainsKey(id) ? Alias[id] : id; TAE.Animation x = null;
    foreach (var t in taes) { x = TAE.Read(ani.Files.First(f => f.Name.EndsWith("\\" + t + ".tae")).Bytes).Animations.FirstOrDefault(q => q.ID == want); if (x != null) { used[t] = (used.ContainsKey(t) ? used[t] : 0) + 1; break; } }
    // finishers keep the game's own events, from the set all weapons share for them
    if (timing != null && timing[id][1].StartsWith("keep")) { // "keep old new [old new ...] [src=animation] [judge=n]": the stab (damage, blood, sounds) and the dagger coming out move to their new times
     var kw = timing[id][1].Split(' ').Skip(1).ToArray(); var opt = kw.Where(q => q.Contains("=")).Select(q => q.Split('=')).ToDictionary(q => q[0], q => q[1]); var mv = kw.Where(q => !q.Contains("=")).Select(q => float.Parse(q, ic)).ToArray(); long src = opt.ContainsKey("src") ? long.Parse(opt["src"]) : want; int moved = 0;
     x = TAE.Read(ani.Files.First(f => f.Name.EndsWith("\\a23.tae")).Bytes).Animations.First(q => q.ID == src); var was = x.Events.ToDictionary(e => e, e => e.StartTime);
     for (int k = 0; k < mv.Length; k += 2) foreach (var e in x.Events) if (e.Type != 0 && e.EndTime - e.StartTime < 0.5f && was[e] > mv[k] - 0.31f && was[e] < mv[k] + 0.06f) { e.StartTime = Rnd(e.StartTime + mv[k+1] - mv[k]); e.EndTime = Rnd(e.EndTime + mv[k+1] - mv[k]); moved++; }
     if (opt.ContainsKey("judge")) foreach (var e in x.Events.Where(e => e.Type == 304)) { var y = e.GetParameterBytes(false); BitConverter.GetBytes(int.Parse(opt["judge"])).CopyTo(y, 4); e.SetParameterBytes(false, y, false); }
     x.Events = x.Events.OrderBy(e => e.StartTime).ToList(); Console.WriteLine("  " + id + " finisher: " + moved + " stab events moved, damage at " + x.Events.First(e => e.Type == 304).StartTime.ToString("0.00") + ", clip end " + timing[id][3]); }
    else if (timing != null) { var tm = timing[id]; var hits = tm[1] == "-" ? new float[0][] : tm[1].Split(' ').Select(hw => hw.Split('-').Select(q => float.Parse(q, ic)).ToArray()).ToArray();
     // prefer the source set whose own attack has the same number of hits
     foreach (var t in taes) { var y = TAE.Read(ani.Files.First(f => f.Name.EndsWith("\\" + t + ".tae")).Bytes).Animations.FirstOrDefault(q => q.ID == want); if (y != null && Hits(y).Count == hits.Length) { x = y; break; } }
     Bend(x, hits, tm[2] == "-" ? 0 : float.Parse(tm[2], ic), float.Parse(tm[3], ic));
     Console.WriteLine("  " + id + " hits " + string.Join(" ", Hits(x).Select(e => BitConverter.ToInt32(e.GetParameterBytes(false), 8) + "@" + e.StartTime.ToString("0.00") + "-" + e.EndTime.ToString("0.00")).ToArray()) + " (clip " + tm[1] + "), next attack " + string.Join(",", x.Events.Where(e => Jt(e) == 4).Select(e => e.StartTime.ToString("0.00")).ToArray()) + ", move " + string.Join(",", x.Events.Where(e => Jt(e) == 11).Select(e => e.StartTime.ToString("0.00")).ToArray()) + ", clip end " + tm[3]); }
    if (timing != null && timing[id].Length > 4) foreach (var e in x.Events.Where(e => e.Type == 1)) { var y = e.GetParameterBytes(false); BitConverter.GetBytes(int.Parse(timing[id][4])).CopyTo(y, 8); e.SetParameterBytes(false, y, false); Console.WriteLine("  " + id + " hit now uses behavior " + timing[id][4]); }
    if (x == null) throw new Exception("no TAE entry for " + id); var h = x.MiniHeader as TAE.Animation.AnimMiniHeader.Standard; if (h == null) throw new Exception("needs Standard header " + id);
    h.ImportsHKX = false; if (h.ImportHKXSourceAnimID >= 0) h.ImportHKXSourceAnimID = set * 1000000 + (int)id; x.ID = id; list.Add(x);
    if (land.ContainsKey(id)) { float k = land[id] / x.Events.First(e => Jt(e) == 11).StartTime; foreach (var e in x.Events) { e.StartTime *= k; e.EndTime *= k; }
     Console.WriteLine("  " + id + " stretched x" + k.ToString("0.00") + ": invincible until " + x.Events.Where(e => Jt(e) == 8).Max(e => e.EndTime).ToString("0.00") + ", attack from " + x.Events.First(e => Jt(e) == 4).StartTime.ToString("0.00") + ", move from " + x.Events.First(e => Jt(e) == 11).StartTime.ToString("0.00")); } }
   res.Animations = list; res.ID = 2000 + set; var bytes = res.Write();
   Console.WriteLine("a" + sn + ".tae anims " + TAE.Read(bytes).Animations.Count + " from " + string.Join(" ", used.Select(k => k.Key + ":" + k.Value).ToArray()));
   ani.Files.Add(new BinderFile(tmpl.Flags, 5000000 + set, @"N:\GR\data\INTERROOT_win64\chr\c0000\tae\a" + sn + ".tae", bytes));
   foreach (var kv in hkx) { int id = 1000000000 + set * 1000000 + (int)kv.Key; if (six.Files.Any(x => x.ID == id)) throw new Exception("hkx slot taken"); six.Files.Add(new BinderFile(Binder.FileFlags.Flag1, id, @"N:\GR\data\INTERROOT_win64\chr\c0000\hkx\a6x_compendium\a" + set.ToString("D3") + "_" + kv.Key.ToString("D6") + ".hkx", kv.Value)); } }
  ani.Files = ani.Files.OrderBy(x => x.ID).ToList(); ani.Write(a[3]); six.Files = six.Files.OrderBy(x => x.ID).ToList(); six.Write(a[4]);
  Func<string,string,int> same = (p, q) => { var y = BND4.Read(q).Files.ToDictionary(f => f.ID); return BND4.Read(p).Files.Count(f => y.ContainsKey(f.ID) && y[f.ID].Name == f.Name && y[f.ID].Bytes.SequenceEqual(f.Bytes)); };
  Console.WriteLine("anibnd " + n0 + " -> " + ani.Files.Count + ", unchanged " + same(a[0], a[3]) + "; a6x " + s0 + " -> " + six.Files.Count + ", unchanged " + same(a[1], a[4]));
 } }
