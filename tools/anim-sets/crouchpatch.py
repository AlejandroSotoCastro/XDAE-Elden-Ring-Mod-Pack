# Lets one weapon moveset have its own crouch R1. Args: original c0000.hks (from the game's /action/script), out file, spAtkcategory (81 = Black Knife)
# The game's IsUseStealthAttack() answers "no" for daggers, and then crouch R1 plays the rolling R1. This makes it answer "yes" for one more moveset. Nothing else changes.
import struct, sys
OPS = {4: 'EQ', 28: 'JMP', 90: 'GETGLOBAL_MEM'}
d = open(sys.argv[1], 'rb').read(); N = 157; cat = float(sys.argv[3])
name = struct.pack('>Q', 19) + b'IsUseStealthAttack\0'
end = d.rindex(name)
def consts(p, n):
    out = []
    for _ in range(n):
        t = d[p]; p += 1
        if t == 0: out.append(None)
        elif t == 3: out.append(struct.unpack('>f', d[p:p+4])[0]); p += 4
        elif t == 4: l = struct.unpack('>Q', d[p:p+8])[0]; p += 8; out.append(d[p:p+l-1].decode()); p += l
        else: raise ValueError(t)
    return out, p
found = []
for p in range(end - 9000, end):
    if struct.unpack('>Q', d[p:p+8])[0] != N: continue
    c = (p + 11) & ~3; q = c + 4*N; k = struct.unpack('>I', d[q:q+4])[0]
    if k != 65: continue
    try: K, z = consts(q + 4, k)
    except (ValueError, struct.error): continue
    if 'WEAPON_CATEGORY_LARGE_RAPIER' in K and z < end: found.append((c, q, K, z))
assert len(found) >= 1 and len({f[0] for f in found}) == 1
c, q, K, z = found[0]; w = list(struct.unpack('>%dI' % N, d[c:q]))
assert (K[46], K[54], K[55]) == (110.0, 182.0, 207.0) and cat not in K
jmp = lambda at, to: (w[3] & 0xfe0000ff) | ((to - at - 1 + 65535) << 8)
assert w[67] == jmp(67, 71) and w[115] == jmp(115, 119) and w[72] == jmp(72, 75) and w[120] == jmp(120, 123)
def eq(like, idx): return (w[like] & ~(0xff << 8)) | (idx << 8)
assert eq(71, 54) == w[71] and eq(119, 54) == w[119]
new = dict([(67, jmp(67, 69)), (68, jmp(68, 153)), (69, eq(71, 65)), (70, jmp(70, 75)),            # two-handed
            (115, jmp(115, 117)), (116, jmp(116, 153)), (117, eq(119, 65)), (118, jmp(118, 123))])  # one-handed
for i, v in new.items(): w[i] = v
# one new constant plus three empty ones: 8 bytes, so the alignment of everything after it stays the same
out = d[:c] + struct.pack('>%dI' % N, *w) + struct.pack('>I', 69) + d[q+4:z] + b'\x03' + struct.pack('>f', cat) + b'\0\0\0' + d[z:]
assert len(out) == len(d) + 8 and out[z+8:] == d[z:] and out[:c] == d[:c]
open(sys.argv[2], 'wb').write(out); print('patched', len(new), 'of', N, 'instructions in IsUseStealthAttack; the rest of the script is byte-identical')
