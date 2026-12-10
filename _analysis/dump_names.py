import mmap, re, collections, os, json

DMP = r'D:\project\xindongxiaozhen\xxx.dmp'
OUT = r'D:\project\xindongxiaozhen\_analysis\re\dump_name_hits.txt'
f = open(DMP, 'rb')
mm = mmap.mmap(f.fileno(), 0, access=mmap.ACCESS_READ)

keys = ['p_player_skeleton', 'p_player', 'LocalPlayer', 'FishingPanel', 'energy_progress', 'SnowSculpture', 'CookPanel', 'BagPanel',
        'p_vfx_fishing_', 'p_bubble_bubble_', 'p_insect_insect', 'p_rock_meteorite', 'ui_item_normal', 'CommonIconForInteract', 'CommonIconForCook',
        'IconsBarWidget', 'TrackingPanel', 'tracking_bar', 'Joy@ani', 'joyAniRoot', 'skill_main_hold', 'drawing_view', 'drawing_canvas', 'preview_drawing',
        'AniRoot@queuegroup', 'AniRoot@ani', 'XDUIRoot', 'startup_root', 'BottomDialogPanel', 'TipPanel', 'DialoguePanel', 'StatusPanel', 'energy_bar',
        'toolrestorer', 'p_rock_', 'p_ore', 'p_tree', 'p_apple', 'p_orange', 'p_blueberry', 'p_raspberry', 'p_mushroom', 'truffle', 'shiitake', 'oyster',
        'pennybun', 'penny_bun', 'Meteor', 'p_vfx_basic_scope', 'quick_action', 'exit@btn', 'close@btn', 'confirm@swapbtn', 'swapbtn', '@rimg', 'cell@btn',
        'color@img', 'add@w', 'touch@w', 'Stick', 'skill_bar', 'main_joy', 'selectColor', 'DrawingPanel', 'snow', 'Snow', 'bubble', 'Bubble', 'fish', 'Fish']

def u16(s): return s.encode('utf-16-le')
ascii_tok = re.compile(rb'[\x20-\x7e]{4,}')
u16_tok = re.compile(rb'(?:[\x20-\x7e]\x00){4,}')

report = []
summary = {}
for k in keys:
    a = k.encode('ascii')
    u = u16(k)
    a_hits = [m.start() for m in re.finditer(re.escape(a), mm)]
    u_hits = [m.start() for m in re.finditer(re.escape(u), mm)]
    summary[k] = (len(a_hits), len(u_hits))
    report.append(f'\n==== {k}  ascii={len(a_hits)} utf16={len(u_hits)} ====')
    # collect distinct tokens containing the key (ascii)
    toks = collections.Counter()
    for h in a_hits[:400]:
        s = max(0, h - 64); e = min(len(mm), h + 96)
        for m in ascii_tok.finditer(mm, s, e):
            t = m.group().decode('ascii', 'replace')
            if k in t:
                toks[t] += 1
    for t, c in list(toks.most_common(40)):
        report.append(f'  A x{c}: {t[:160]}')
    toks2 = collections.Counter()
    for h in u_hits[:400]:
        s = max(0, h - 96); e = min(len(mm), h + 160)
        for m in u16_tok.finditer(mm, s, e):
            t = m.group().decode('utf-16-le', 'replace')
            if k in t:
                toks2[t] += 1
    for t, c in list(toks2.most_common(40)):
        report.append(f'  U x{c}: {t[:160]}')

with open(OUT, 'w', encoding='utf-8') as o:
    o.write('SUMMARY\n')
    for k in keys:
        o.write(f'{k}\tascii={summary[k][0]}\tutf16={summary[k][1]}\n')
    o.write('\n'.join(report))
json.dump(summary, open(OUT + '.json', 'w'))
print('done')
