using System; using System.Linq; using System.Reflection; using System.IO; using System.Collections.Generic; using SoulsFormats; using Havok; using Havok.Files; using Havok.hk2018;
class P {
 static void Main(string[] a) { AppDomain.CurrentDomain.AssemblyResolve += (s, e) => { var p = Path.Combine(@"C:\Users\Alec\Tools\Smithbox\Libs", new AssemblyName(e.Name).Name + ".dll"); return File.Exists(p) ? Assembly.LoadFrom(p) : null; }; Run(a); }
 static MethodInfo MC = typeof(object).GetMethod("MemberwiseClone", BindingFlags.NonPublic | BindingFlags.Instance);
 static void Run(string[] a) {
  // a[0]=behbnd in, a[1]=anibnd with a04/a17, a[2]=behbnd out, a[3..]=set numbers (default 4 17)
  var want_sets = a.Length > 3 ? a.Skip(3).Select(int.Parse).ToArray() : new[]{4, 17};
  var ani = BND4.Read(a[1]);
  var sets = new Dictionary<int, HashSet<long>>();
  foreach (var s in want_sets) sets[s] = new HashSet<long>(TAE.Read(ani.Files.First(x => x.Name.EndsWith("\\a" + s.ToString("D2") + ".tae")).Bytes).Animations.Select(x => x.ID));
  var b = BND4.Read(a[0]);
  var bf = b.Files.First(x => x.Name.EndsWith(@"Behaviors\c0000.hkx"));
  var doc = HavokFile.Read(bf.Bytes, HavokProfile.ER, null);
  var allClips = doc.ObjectsOf<hkbClipGenerator>().ToList();
  var idOf = allClips.GroupBy(c => c.m_animationName).ToDictionary(g => g.Key, g => g.First().m_animationInternalId);
  int next = allClips.Max(c => c.m_animationInternalId) + 1;
  var added = want_sets.ToDictionary(x => x, x => 0); var touched = 0;
  foreach (var cm in doc.ObjectsOf<CustomManualSelectorGenerator>().ToList()) {
    bool idle = cm.m_offsetType == CustomManualSelectorGenerator.OffsetType.IdleCategory, atk = cm.m_offsetType == CustomManualSelectorGenerator.OffsetType.WeaponCategoryRight || cm.m_offsetType == CustomManualSelectorGenerator.OffsetType.WeaponCategoryHandStyle; if (!idle && !atk) continue;
    var clips = cm.m_generators.OfType<hkbClipGenerator>().ToList(); bool t = false;
    foreach (var s in want_sets) {
      if (!sets[s].Contains(cm.m_animId) || (s >= 20) != atk) continue; // sets from 20 up are attack sets, below that base sets
      string want = "a" + s.ToString("D3") + "_" + cm.m_animId.ToString("D6");
      if (clips.Any(c => c.m_animationName == want)) continue;
      var tmpl = (s >= 20 ? clips.FirstOrDefault(c => c.m_animationName == "a020_" + cm.m_animId.ToString("D6")) : s >= 10 ? clips.FirstOrDefault(c => c.m_animationName == "a010_" + cm.m_animId.ToString("D6")) : null) ?? clips.FirstOrDefault(c => s < 20 && c.m_animationName == "a000_" + cm.m_animId.ToString("D6"));
      if (tmpl == null && s >= 20 && (cm.m_animId == 30310 || cm.m_animId == 32310)) tmpl = clips.First(); // crouch attacks: daggers have no clip of their own to copy
      if (tmpl == null) continue;
      var n = (hkbClipGenerator)MC.Invoke(tmpl, null);
      n.m_animationName = want; n.m_name = want + "_XDAE";
      short iid; if (!idOf.TryGetValue(want, out iid)) { iid = (short)next++; idOf[want] = iid; }
      n.m_animationInternalId = iid;
      cm.m_generators.Insert(cm.m_generators.IndexOf(tmpl) + 1, n); added[s]++; t = true;
    }
    if (t) touched++;
  }
  Console.WriteLine("selectors changed " + touched + "; clips added " + string.Join(" ", added.Select(k => "a" + k.Key.ToString("D3") + "=" + k.Value).ToArray()) + "; new internal ids up to " + (next - 1));
  var bytes = HavokFile.Write(doc);
  var chk = HavokFile.Read(bytes, HavokProfile.ER, null);
  Console.WriteLine("reread objects " + chk.get_Objects().Count + " (was " + doc.get_Objects().Count + "), clips " + chk.ObjectsOf<hkbClipGenerator>().Count() + ", of these sets " + chk.ObjectsOf<hkbClipGenerator>().Count(c => want_sets.Any(s => c.m_animationName.StartsWith("a" + s.ToString("D3") + "_"))));
  var roll = chk.ObjectsOf<CustomManualSelectorGenerator>().First(x => x.m_name == "RollingLightFront_CMSG");
  Console.WriteLine("RollingLightFront now: " + string.Join(",", roll.m_generators.OfType<hkbClipGenerator>().Select(c => c.m_animationName + "#" + c.m_animationInternalId).ToArray()));
  bf.Bytes = bytes; b.Write(a[2]);
  var back = BND4.Read(a[2]); Console.WriteLine("written " + new FileInfo(a[2]).Length + " bytes, " + back.Compression + ", behavior " + back.Files.First(x => x.Name.EndsWith(@"Behaviors\c0000.hkx")).Bytes.Length);
 } }
