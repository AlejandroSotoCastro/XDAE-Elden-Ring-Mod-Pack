using System; using System.Linq; using SoulsFormats; using System.IO;
class P { static void Main(string[] a) {
  var raw = File.ReadAllBytes(a[0]);
  var aes = System.Security.Cryptography.Aes.Create(); aes.Key = new byte[]{0x99,0xBF,0xFC,0x36,0x6A,0x6B,0xC8,0xC6,0xF5,0x82,0x7D,0x09,0x36,0x02,0xD6,0x76,0xC4,0x28,0x92,0xA0,0x1C,0x20,0x7F,0xB0,0x24,0xD3,0xAF,0x4E,0x49,0x3F,0xEF,0x99};
  aes.IV = raw.Take(16).ToArray(); aes.Mode = System.Security.Cryptography.CipherMode.CBC; aes.Padding = System.Security.Cryptography.PaddingMode.None;
  var dec = aes.CreateDecryptor().TransformFinalBlock(raw, 16, raw.Length - 16);
  File.WriteAllBytes(a[2] + ".orig.dcx", dec);
  var bnd = BND4.Read(dec);
  var bf = bnd.Files.First(f => f.Name.EndsWith("EquipParamWeapon.param"));
  var p = PARAM.Read(bf.Bytes); p.ApplyParamdef(PARAMDEF.XmlDeserialize(a[1]));
  int n = 0;
  foreach (var r in p.Rows) if (r.ID == int.Parse(a[3])) { Console.WriteLine("row " + r.ID + " cat " + r["wepmotionCategory"].Value + " was " + r["wepmotionOneHandId"].Value + "/" + r["wepmotionBothHandId"].Value);
    r["wepmotionOneHandId"].Value = byte.Parse(a[4]); r["wepmotionBothHandId"].Value = byte.Parse(a[5]); if (a.Length > 6) { Console.WriteLine("attack set was " + r["spAtkcategory"].Value + " " + r["spAtkcategory"].Value.GetType()); r["spAtkcategory"].Value = Convert.ChangeType(a[6], r["spAtkcategory"].Value.GetType()); } n++; }
  Console.WriteLine("rows changed " + n + " field type " + p.Rows[0]["wepmotionOneHandId"].Value.GetType());
  bf.Bytes = p.Write();
  File.WriteAllBytes(a[2], bnd.Write());
}}
