import struct, mmap, re, json, os, sys

DMP = r'D:\project\xindongxiaozhen\xxx.dmp'
OUT = r'D:\project\xindongxiaozhen\_analysis\re'
os.makedirs(OUT, exist_ok=True)

f = open(DMP, 'rb')
mm = mmap.mmap(f.fileno(), 0, access=mmap.ACCESS_READ)

# locate metadata header (found earlier at 0x2ba9fca5, version 27, byte-size header)
META = 0x2ba9fca5
sanity, ver = struct.unpack_from('<Ii', mm, META)
assert sanity == 0xFAB11BAF, hex(sanity)
names = ['stringLiteral','stringLiteralData','string','events','properties','methods','parameterDefaultValues',
         'fieldDefaultValues','fieldAndParameterDefaultValueData','fieldMarshaledSizes','parameters','fields',
         'genericParameters','genericParameterConstraints','genericContainers','nestedTypes','interfaces',
         'vtableMethods','interfaceOffsets','typeDefinitions','images','assemblies','fieldRefs','referencedAssemblies',
         'attributeInfo','attributeTypes','unresolvedVirtualCallParameterTypes','unresolvedVirtualCallParameterRanges',
         'windowsRuntimeTypeNames','windowsRuntimeStrings','exportedTypeDefinitions']
H = {}
for i, n in enumerate(names):
    off, size = struct.unpack_from('<Ii', mm, META + 8 + i * 8)
    H[n] = (off, size)
print('metadata version', ver)
total = max(o + s for o, s in H.values())
print('metadata total size', total, hex(total))
print('typeDefinitions size', H['typeDefinitions'][1], 'methods size', H['methods'][1], 'fields size', H['fields'][1], 'images size', H['images'][1])
for cand in (88, 84, 92, 100):
    if H['typeDefinitions'][1] % cand == 0:
        print('  typedef entry size candidate', cand, '-> count', H['typeDefinitions'][1] // cand)
for cand in (32, 36, 28):
    if H['methods'][1] % cand == 0:
        print('  method entry size candidate', cand, '-> count', H['methods'][1] // cand)
for cand in (12, 16):
    if H['fields'][1] % cand == 0:
        print('  field entry size candidate', cand, '-> count', H['fields'][1] // cand)
for cand in (40, 44, 36):
    if H['images'][1] % cand == 0:
        print('  image entry size candidate', cand, '-> count', H['images'][1] // cand)

base = META
def u32(off): return struct.unpack_from('<I', mm, off)[0]
def i32(off): return struct.unpack_from('<i', mm, off)[0]
def cstr(off):
    e = mm.find(b'\0', off)
    return mm[off:e].decode('utf-8', 'replace')

# identifier strings
S_OFF, S_SIZE = H['string']
def s(idx):
    return cstr(base + S_OFF + idx) if idx >= 0 else ''

# string literals
lits = []
L_OFF, L_SIZE = H['stringLiteral']
D_OFF = H['stringLiteralData'][0]
for o in range(base + L_OFF, base + L_OFF + L_SIZE, 8):
    ln, di = struct.unpack_from('<Ii', mm, o)
    lits.append(mm[base + D_OFF + di: base + D_OFF + di + ln].decode('utf-8', 'replace'))
print('string literals', len(lits))

# images
IMG_SIZE = H['images'][1]
img_entry = None
for cand in (40, 44, 36, 32):
    if IMG_SIZE % cand == 0:
        img_entry = cand
        break
images = []
for i, o in enumerate(range(base + H['images'][0], base + H['images'][0] + IMG_SIZE, img_entry)):
    nameIdx = i32(o)
    asmIdx = i32(o + 4)
    typeStart = i32(o + 8)
    typeCount = i32(o + 12)
    images.append((s(nameIdx), asmIdx, typeStart, typeCount))
print('images', len(images))
for im in images:
    print('  IMG', im[0], 'types', im[3])

# type definitions (v27: 88 bytes)
TD_ENTRY = 88
if H['typeDefinitions'][1] % TD_ENTRY != 0:
    print('!! typedef size not multiple of 88')
typedefs = []
TD_OFF, TD_SIZE = H['typeDefinitions']
for o in range(base + TD_OFF, base + TD_OFF + TD_SIZE, TD_ENTRY):
    (nameIdx, nsIdx, byval, declaring, parent, elem, genericContainer, flags,
     fieldStart, methodStart, eventStart, propertyStart, nestedStart, ifaceStart, vtStart, ifaceOffStart) = struct.unpack_from('<16i', mm, o)
    (method_count, property_count, field_count, event_count, nested_count, vt_count, iface_count, ifaceoff_count) = struct.unpack_from('<8H', mm, o + 64)
    bitfield, token = struct.unpack_from('<2I', mm, o + 80)
    typedefs.append(dict(name=s(nameIdx), ns=s(nsIdx), flags=flags, fieldStart=fieldStart, methodStart=methodStart,
                         fieldCount=field_count, methodCount=method_count, token=token))

# methods (v27: 32 bytes)
M_ENTRY = 32
methods = []
M_OFF, M_SIZE = H['methods']
for o in range(base + M_OFF, base + M_OFF + M_SIZE, M_ENTRY):
    nameIdx, declType, retType, paramStart, genericContainer, token = struct.unpack_from('<6i', mm, o)
    mflags, iflags, slot, paramCount = struct.unpack_from('<4H', mm, o + 24)
    methods.append(dict(name=s(nameIdx), decl=declType, token=token, flags=mflags, paramCount=paramCount))

# fields (v27: 12 bytes)
fields = []
F_OFF, F_SIZE = H['fields']
for o in range(base + F_OFF, base + F_OFF + F_SIZE, 12):
    nameIdx, typeIdx, token = struct.unpack_from('<3i', mm, o)
    fields.append(dict(name=s(nameIdx), token=token))

print('typedefs', len(typedefs), 'methods', len(methods), 'fields', len(fields))

# write per-image dump (types with methods/fields) for non-framework assemblies
SKIP = ('mscorlib', 'System', 'Mono', 'netstandard', 'Unity', 'Il2Cpp', 'Microsoft', 'Newtonsoft', 'DG.Tweening', 'com.rlabrecque', 'Harmony', 'Obvious', 'ICSharpCode', 'PacketNet', 'Steamworks', 'InControl', 'Rewired', 'Spine', 'TMPro', 'DOTween', 'Purchas', 'UnityEngine')
with open(os.path.join(OUT, 'il2cpp_types.txt'), 'w', encoding='utf-8') as out:
    for name, asmIdx, typeStart, typeCount in images:
        out.write(f'\n######## IMAGE {name}  (types {typeCount}) ########\n')
        for ti in range(typeStart, typeStart + typeCount):
            if ti >= len(typedefs): break
            td = typedefs[ti]
            full = (td['ns'] + '.' if td['ns'] else '') + td['name']
            out.write(f'\n// {full}  (token 0x{td["token"]:08X})\n')
            for fi in range(td['fieldStart'], td['fieldStart'] + td['fieldCount']):
                if fi < len(fields):
                    out.write(f'//   field {fields[fi]["name"]}\n')
            for mi in range(td['methodStart'], td['methodStart'] + td['methodCount']):
                if mi < len(methods):
                    out.write(f'//   method {methods[mi]["name"]}({methods[mi]["paramCount"]} args)\n')

# assembly summary
with open(os.path.join(OUT, 'images.txt'), 'w', encoding='utf-8') as out:
    for name, asmIdx, typeStart, typeCount in images:
        out.write(f'{name}\t{typeCount}\n')

# string literals dump
with open(os.path.join(OUT, 'string_literals.txt'), 'w', encoding='utf-8') as out:
    for l in lits:
        out.write(l.replace('\n', '\\n').replace('\r', '') + '\n')

# UI path strings
pat = re.compile(r'(GameApp/|XDUIRoot|@btn|@go|@img|@txt|@rimg|@list|@ani|Panel\(Clone\)|p_[a-z]+_[a-z]+_)', re.I)
with open(os.path.join(OUT, 'ui_strings.txt'), 'w', encoding='utf-8') as out:
    for l in lits:
        if pat.search(l) and len(l) < 300:
            out.write(l.replace('\n', '\\n') + '\n')
print('done')
