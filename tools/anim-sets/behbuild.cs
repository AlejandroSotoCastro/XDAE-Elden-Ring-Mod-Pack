using System; using System.Linq; using System.Reflection; using System.IO; using System.Collections.Generic; using SoulsFormats; using Havok; using Havok.Files; using Havok.hk2018;
class P {
 static void Main(string[] a) { AppDomain.CurrentDomain.AssemblyResolve += (s, e) => { var p = Path.Combine(@"C:\Users\Alec\Tools\Smithbox\Libs", new AssemblyName(e.Name).Name + ".dll"); return File.Exists(p) ? Assembly.LoadFrom(p) : null; }; Run(a); }
 static MethodInfo MC = typeof(object).GetMethod("MemberwiseClone", BindingFlags.NonPublic | BindingFlags.Instance);
 static void Run(string[] a) {
  // a[0]=behbnd in, a[1]=anibnd with a04/a17, a[2]=behbnd out
  var ani = BND4.Read(a[1]);
  var sets = new Dictionary<int, HashSet<long>>();
  foreach (var s in new[]{4, 17}) sets[s] = new HashSet<long>(TAE.Read(ani.Files.First(x => x.Name.EndsWith("\\a" + s.ToString("D2") + ".tae")).Bytes).Animations.Select(x => x.ID));
  var b = BND4.Read(a[0]);
  var bf = b.Files.First(x => x.Name.EndsWith(@"Behaviors\c0000.hkx"));
  var doc = HavokFile.Read(bf.Bytes, HavokProfile.ER, null);
  var allClips = doc.ObjectsOf<hkbClipGenerator>().ToList();
  var idOf = allClips.GroupBy(c => c.m_animationName).ToDictionary(g => g.Key, g => g.First().m_animationInternalId);
  int next = allClips.Max(c => c.m_animationInternalId) + 1;
  var added = new Dictionary<int,int>{{4,0},{17,0}}; var touched = 0;
  foreach (var cm in doc.ObjectsOf<CustomManualSelectorGenerator>().ToList()) {
    if (cm.m_offsetType != CustomManualSelectorGenerator.OffsetType.IdleCategory) continue;
    var clips = cm.m_generators.OfType<hkbClipGenerator>().ToList(); bool t = false;
    foreach (var s in new[]{4, 17}) {
      if (!sets[s].Contains(cm.m_animId)) continue;
      string want = "a" + s.ToString("D3") + "_" + cm.m_animId.ToString("D6");
      if (clips.Any(c => c.m_animationName == want)) continue;
      var tmpl = (s == 17 ? clips.FirstOrDefault(c => c.m_animationName == "a010_" + cm.m_animId.ToString("D6")) : null) ?? clips.FirstOrDefault(c => c.m_animationName == "a000_" + cm.m_animId.ToString("D6"));
      if (tmpl == null) continue;
      var n = (hkbClipGenerator)MC.Invoke(tmpl, null);
      n.m_animationName = want; n.m_name = want + "_XDAE";
      short iid; if (!idOf.TryGetValue(want, out iid)) { iid = (short)next++; idOf[want] = iid; }
      n.m_animationInternalId = iid;
      cm.m_generators.Insert(cm.m_generators.IndexOf(tmpl) + 1, n); added[s]++; t = true;
    }
    if (t) touched++;
  }
  Console.WriteLine("selectors changed " + touched + "; clips added a004=" + added[4] + " a017=" + added[17] + "; new internal ids up to " + (next - 1));
  var bytes = HavokFile.Write(doc);
  var chk = HavokFile.Read(bytes, HavokProfile.ER, null);
  Console.WriteLine("reread objects " + chk.get_Objects().Count + " (was " + doc.get_Objects().Count + "), clips " + chk.ObjectsOf<hkbClipGenerator>().Count() + ", a004/a017 clips " + chk.ObjectsOf<hkbClipGenerator>().Count(c => c.m_animationName.StartsWith("a004") || c.m_animationName.StartsWith("a017")));
  var roll = chk.ObjectsOf<CustomManualSelectorGenerator>().First(x => x.m_name == "RollingLightFront_CMSG");
  Console.WriteLine("RollingLightFront now: " + string.Join(",", roll.m_generators.OfType<hkbClipGenerator>().Select(c => c.m_animationName + "#" + c.m_animationInternalId).ToArray()));
  bf.Bytes = bytes; b.Write(a[2]);
  var back = BND4.Read(a[2]); Console.WriteLine("written " + new FileInfo(a[2]).Length + " bytes, " + back.Compression + ", behavior " + back.Files.First(x => x.Name.EndsWith(@"Behaviors\c0000.hkx")).Bytes.Length);
 } }
