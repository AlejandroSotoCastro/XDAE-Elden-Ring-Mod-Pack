import ctypes, struct, sys
z = ctypes.CDLL(r"C:\Users\Alec\Tools\Smithbox\Libs\libzstd.dll")
for f in ('ZSTD_compressBound','ZSTD_decompress','ZSTD_compress2','ZSTD_getFrameContentSize'): getattr(z,f).restype = ctypes.c_size_t
z.ZSTD_isError.restype = ctypes.c_uint; z.ZSTD_createCCtx.restype = ctypes.c_void_p
z.ZSTD_getFrameContentSize.restype = ctypes.c_ulonglong
def unz(d):
    usize, csize = struct.unpack(">II", d[0x1C:0x24]); b = ctypes.create_string_buffer(usize)
    n = z.ZSTD_decompress(b, usize, d[0x4C:0x4C+csize], csize); assert n == usize, n; return bytearray(b.raw[:n])
orig_dcx, new_dcx, oldv, newv, out = sys.argv[1:6]
o = open(orig_dcx,'rb').read(); nw = open(new_dcx,'rb').read()
print('headers equal (ignoring sizes):', o[:0x1C]==nw[:0x1C], o[0x24:0x4C]==nw[0x24:0x4C])
A = unz(o); B = unz(nw)
print('len', len(A), len(B))
diff = [i for i in range(min(len(A),len(B))) if A[i]!=B[i]]
print('diff bytes', len(diff), 'first', diff[:4], 'last', diff[-4:])
rows = len(sys.argv) > 6 and sys.argv[6] == 'rows'  # rows were added, so the size changes; check the rows with grabparams.cs instead
assert rows or (len(A)==len(B) and len(diff) <= 20)
assert B[0x18:0x20] == oldv.encode(); B[0x18:0x20] = newv.encode()
level = o[0x30]; bound = z.ZSTD_compressBound(ctypes.c_size_t(len(B))); dst = ctypes.create_string_buffer(bound)
cc = ctypes.c_void_p(z.ZSTD_createCCtx())
for p, v in ((100, level), (101, 16), (200, 0), (201, 0), (202, 0)):
    assert not z.ZSTD_isError(ctypes.c_size_t(z.ZSTD_CCtx_setParameter(cc, p, v)))
c = z.ZSTD_compress2(cc, dst, ctypes.c_size_t(bound), bytes(B), ctypes.c_size_t(len(B))); assert not z.ZSTD_isError(ctypes.c_size_t(c))
hdr = bytearray(o[:0x4C]); struct.pack_into(">II", hdr, 0x1C, len(B), c)
dcx = bytes(hdr) + dst.raw[:c]; dcx += b"\0" * ((-len(dcx)) % 16); dcx += bytes([16]) * 16
open(out,'wb').write(dcx)
assert unz(dcx) == B
print('ok level', level, 'out', len(dcx), 'version', bytes(B[0x18:0x20]))
