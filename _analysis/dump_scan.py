import struct, sys, mmap, re, json, bisect

path = r'D:\project\xindongxiaozhen\xxx.dmp'
f = open(path, 'rb')
mm = mmap.mmap(f.fileno(), 0, access=mmap.ACCESS_READ)

sig, ver, nstreams, dirRva, checksum, ts, flags = struct.unpack_from('<4sIIIIIQ', mm, 0)
print('sig', sig, 'ver', hex(ver), 'streams', nstreams, 'flags', hex(flags))
streams = {}
for i in range(nstreams):
    stype, size, rva = struct.unpack_from('<III', mm, dirRva + i * 12)
    streams[stype] = (size, rva)
print('streams', {k: hex(v[1]) for k, v in streams.items()})

if 7 in streams:
    size, rva = streams[7]
    arch, level, rev, ncpu, proctype, major, minor, build = struct.unpack_from('<HHHBBIII', mm, rva)
    print('arch', arch, 'ncpu', ncpu, 'os', major, minor, build)

modules = []
if 4 in streams:
    size, rva = streams[4]
    n = struct.unpack_from('<I', mm, rva)[0]
    for i in range(n):
        o = rva + 4 + i * 108
        base, msize, csum, tds, nameRva = struct.unpack_from('<QIIII', mm, o)
        nlen = struct.unpack_from('<I', mm, nameRva)[0]
        name = mm[nameRva + 4:nameRva + 4 + nlen * 2].decode('utf-16-le', 'replace')
        modules.append((base, msize, name))
    print('modules', n)
    for base, msize, name in modules:
        low = name.lower()
        if low.endswith('.exe') or 'gameassembly' in low or 'unityplayer' in low or 'melonloader' in low or 'harmony' in low or 'il2cpp' in low or 'version.dll' in low:
            print('  MOD', hex(base), hex(msize), name)

ranges = []
if 9 in streams:
    size, rva = streams[9]
    nranges, baseRva = struct.unpack_from('<QQ', mm, rva)
    for i in range(nranges):
        start, dsize = struct.unpack_from('<QQ', mm, rva + 16 + i * 16)
        ranges.append((baseRva, start, dsize))
        baseRva += dsize
elif 5 in streams:
    size, rva = streams[5]
    n = struct.unpack_from('<I', mm, rva)[0]
    for i in range(n):
        start, dsize, fileRva = struct.unpack_from('<QII', mm, rva + 4 + i * 16)
        ranges.append((fileRva, start, dsize))
print('memory ranges', len(ranges))
starts = [r[1] for r in ranges]

def file_to_va(off):
    for fileRva, start, dsize in ranges:
        if fileRva <= off < fileRva + dsize:
            return start + (off - fileRva)
    return None

def va_to_file(va):
    i = bisect.bisect_right(starts, va) - 1
    if i >= 0:
        fileRva, start, dsize = ranges[i]
        if start <= va < start + dsize:
            return fileRva + (va - start)
    return None

def module_of(va):
    for base, msize, name in modules:
        if base <= va < base + msize:
            return name
    return None

# search for Il2Cpp global-metadata header magic 0xFAB11BAF
hits = [m.start() for m in re.finditer(re.escape(b'\xaf\x1b\xb1\xfa'), mm)]
print('metadata magic hits', len(hits))
meta_off = None
for h in hits:
    if h + 64 > len(mm):
        continue
    sanity, mver = struct.unpack_from('<Ii', mm, h)
    if 24 <= mver <= 40:
        vals = struct.unpack_from('<40I', mm, h + 8)
        va = file_to_va(h)
        print('  candidate off', hex(h), 'ver', mver, 'va', hex(va) if va else None, 'module', module_of(va) if va else None)
        print('  header', [hex(v) for v in vals[:12]])
        meta_off = h
        meta_ver = mver
        break

json.dump({'modules': [(b, s, n) for b, s, n in modules], 'ranges': ranges}, open(r'D:\project\xindongxiaozhen\_analysis\dump_index.json', 'w'))
print('index saved')
