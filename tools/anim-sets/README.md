# Hand of Malenia animation sets

Scripts used on 2026-12-21 to build the Hand-only base sets `a04`/`a17` and point the Hand at them.

- `build.cs`: reads the original author's `c0000.anibnd`, `c0000_a00_hi`, `c0000_a00_lo` and `c0000_a1x` (commit `67a2d83`), the unedited `extras/c0000.anibnd.dcx` and the committed `c0000_a6x`, and writes the new `c0000.anibnd.dcx` (with `a04.tae`, `a17.tae`) and `c0000_a6x.anibnd.dcx` (with `a004_*`, `a017_*`). Args: friendAnibnd extrasAnibnd hi lo a1x a6xIn outAnibnd outA6x.
- `reg.cs`: decrypts `regulation.bin`, sets `wepmotionOneHandId` 4 and `wepmotionBothHandId` 17 on EquipParamWeapon `9020000`, writes the BND as DCX. Args: regulation.bin EquipParamWeapon.xml out.dcx (also writes out.dcx.orig.dcx).
- `regpack.py`: checks that only the expected bytes changed, sets the version, recompresses with Smithbox's zstd settings and PKCS7 pads. Args: orig.dcx new.dcx OLDVER NEWVER out.dcx. Encrypt the result with AES-256-CBC (key in the plan doc's history, IV = first 16 bytes of the old file, no padding).

Built without a .NET SDK: compile with `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe -nostdlib -noconfig`, referencing `System.Private.CoreLib`, `System.Runtime`, `System.Console`, `System.Linq`, `System.Collections`, `System.IO` (and `System.Security.Cryptography` for `reg.cs`) from `C:\Program Files\dotnet\shared\Microsoft.NETCore.App\9.0.x\` plus DS Anim Studio 5's `SoulsFormats.dll`. Copy DS Anim Studio 5's DLLs next to the output and add a `.runtimeconfig.json` for `net9.0`, then run with `dotnet <name>.dll`.
