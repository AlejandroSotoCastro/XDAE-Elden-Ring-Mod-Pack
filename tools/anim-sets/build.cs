using System; using System.Linq; using SoulsFormats; using System.IO; using System.Collections.Generic;
class P {
 static bool Want(int id) { return id == 0 || (id >= 20000 && id < 21000) || (id >= 27000 && id < 28000); }
 static bool HasRef(byte[] b) { for (int i = 0; i + 4 <= b.Length; i++) if (b[i]==(byte)'T'&&b[i+1]==(byte)'C'&&b[i+2]==(byte)'R'&&b[i+3]==(byte)'F') return true; return false; }
 static void Main(string[] a) {
  string friendAni=a[0], extrasAni=a[1], hi=a[2], lo=a[3], a1x=a[4], a6xIn=a[5], outAni=a[6], outA6x=a[7];
  int set1 = 4, set2 = 17;
  // friend's self-contained (no compendium ref) hkx for set 000 and 010
  var h0 = new Dictionary<int, byte[]>(); var h1 = new Dictionary<int, byte[]>();
  foreach (var p in new[]{hi, lo, a1x}) foreach (var f in BND4.Read(p).Files) {
    var n = Path.GetFileName(f.Name); if (!n.EndsWith(".hkx") || n.Length < 11) continue;
    int s; if (!int.TryParse(n.Substring(1,3), out s)) continue; int id; if (!int.TryParse(n.Substring(5,6), out id)) continue;
    if (!Want(id) || HasRef(f.Bytes)) continue;
    if (s == 0) h0[id] = f.Bytes; else if (s == 10) h1[id] = f.Bytes; }
  Console.WriteLine("set000 friend hkx: " + string.Join(",", h0.Keys.OrderBy(x=>x).Select(x=>x.ToString()).ToArray()));
  Console.WriteLine("set010 friend hkx: " + string.Join(",", h1.Keys.OrderBy(x=>x).Select(x=>x.ToString()).ToArray()));
  var fr = BND4.Read(friendAni);
  var ex = BND4.Read(extrasAni);
  var newFiles = new List<BinderFile>();
  foreach (var pair in new[]{ Tuple.Create("a00.tae", set1, h0), Tuple.Create("a10.tae", set2, h1) }) {
    var src = TAE.Read(fr.Files.First(x => x.Name.EndsWith("\\" + pair.Item1)).Bytes);
    var keep = src.Animations.Where(x => pair.Item3.ContainsKey((int)x.ID)).ToList();
    // imports must point inside the kept set
    foreach (var an in keep) { var im = an.MiniHeader as TAE.Animation.AnimMiniHeader.ImportOtherAnim;
      if (im != null) { int before = im.ImportFromAnimID; if (before >= 0 && before < 1000000) { if (!h0.ContainsKey(before)) throw new Exception("import target not moved " + before); im.ImportFromAnimID = set1 * 1000000 + before; }
        Console.WriteLine("  import " + pair.Item1 + " " + an.ID + ": " + before + " -> " + im.ImportFromAnimID); } }
    foreach (var an in keep) { var st = an.MiniHeader as TAE.Animation.AnimMiniHeader.Standard;
      if (st != null && st.ImportHKXSourceAnimID >= 0) { int before = st.ImportHKXSourceAnimID; int sid = before % 1000000;
        st.ImportHKXSourceAnimID = pair.Item3.ContainsKey(sid) ? pair.Item2 * 1000000 + sid : -1;
        Console.WriteLine("  hkxsrc " + pair.Item1 + " " + an.ID + ": " + before + " -> " + st.ImportHKXSourceAnimID + " imports=" + st.ImportsHKX); } }
    var missing = pair.Item3.Keys.Where(k => !keep.Any(x => x.ID == k)).ToArray();
    if (missing.Length > 0) Console.WriteLine("hkx without TAE entry in " + pair.Item1 + ": " + string.Join(",", missing.Select(x=>x.ToString()).ToArray()));
    src.Animations = keep; src.ID = 2000 + pair.Item2;
    var bytes = src.Write();
    var chk = TAE.Read(bytes); Console.WriteLine("a" + pair.Item2.ToString("D2") + ".tae anims=" + chk.Animations.Count + " id=" + chk.ID + " ids=" + string.Join(",", chk.Animations.Select(x=>x.ID.ToString()).ToArray()));
    string tname = @"N:\GR\data\INTERROOT_win64\chr\c0000\tae\a" + pair.Item2.ToString("D2") + ".tae";
    if (ex.Files.Any(x => x.ID == 5000000 + pair.Item2)) throw new Exception("TAE slot taken " + pair.Item2);
    var tmpl = ex.Files.First(x => x.Name.EndsWith(".tae"));
    ex.Files.Add(new BinderFile(tmpl.Flags, 5000000 + pair.Item2, tname, bytes));
    foreach (var kv in pair.Item3) newFiles.Add(new BinderFile(Binder.FileFlags.Flag1, 1000000000 + pair.Item2 * 1000000 + kv.Key,
      @"N:\GR\data\INTERROOT_win64\chr\c0000\hkx\a6x_compendium\a" + pair.Item2.ToString("D3") + "_" + kv.Key.ToString("D6") + ".hkx", kv.Value));
  }
  ex.Files = ex.Files.OrderBy(x => x.ID).ToList();
  ex.Write(outAni);
  var six = BND4.Read(a6xIn);
  foreach (var f in newFiles) { if (six.Files.Any(x => x.ID == f.ID)) throw new Exception("hkx slot taken " + f.ID); six.Files.Add(f); }
  six.Files = six.Files.OrderBy(x => x.ID).ToList();
  six.Write(outA6x);
  Console.WriteLine("a6x files now " + six.Files.Count + "; anibnd files " + ex.Files.Count);
 } }
