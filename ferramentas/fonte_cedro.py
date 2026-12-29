"""Gera a fonte original do HUD. Requer Python 3 e fonttools apenas para editar."""
from pathlib import Path
from string import ascii_uppercase, ascii_lowercase, digits
from fontTools.fontBuilder import FontBuilder
from fontTools.pens.ttGlyphPen import TTGlyphPen

# Uma linha por par hexadecimal. A primeira linha está no topo.
rows = {}
def add(chars, data):
    for c, pattern in zip(chars, data.split(), strict=True):
        rows[c] = list(bytes.fromhex(pattern))

add(ascii_uppercase, """
0e11111f111111 1e11111e11111e 0f10101010100f 1c12111111121c 1f10101e10101f
1f10101e101010 0f10101711110f 1111111f111111 07020202020207 0701010101110e
11121418141211 1010101010101f 111b1515111111 11191513111111 0e11111111110e
1e11111e101010 0e11111115120d 1e11111e141211 0f10100e01011e 1f040404040404
1111111111110e 111111110a0a04 11111115151b11 11110a040a1111 11110a04040404
1f01020408101f
""")
add(ascii_lowercase, """
00000e010f110f 10101e1111111e 00000f1010100f 01010f1111110f 00000e111f100e
03040704040404 00000f1111110f010e 10101e11111111 01000101010101 010001010101010102
101011121c1211 06020202020203 00001a15151515 00001e11111111 00000e1111110e
00001e1111111e1010 00000f1111110f0101 00000b0c080808 00000f100e011e 04040f04040403
0000111111110f 00001111110a04 0000111115150a 0000110a040a11 0000111111110f010e
00001f0204081f
""")
add(digits, """
0e11131519110e 040c040404040e 0e11010204081f 1e01010601011e 02060a121f0202
1f10101e01011e 0e10101e11110e 1f010204080808 0e11110e11110e 0e11110f01010e
""")
add(" !?.,:;·+-/()%[]'←→↑↓…×−–=°", """
00000000000000 01010101010001 0e110102040004 00000000000001 000000000000010102
00000100000100 0000010000010102 00000001000000 000004041f0404 000000001f0000
01010204081010 01020202020201 02010101010102 19190204081313 03020202020203
03010101010103 01010000000000 0004081f080400 0004021f020400 040e1504040404
04040404150e04 00000000000015 0000110a040a11 000000001f0000 000000001f0000
00001f001f0000 02050200000000
""")
for base, forms in zip("AEIOUaeiou", ["ÁÀÂÃÄ","ÉÈÊẼË","ÍÌÎĨÏ","ÓÒÔÕÖ","ÚÙÛŨÜ",
                                    "áàâãä","éèêẽë","íìîĩï","óòôõö","úùûũü"]):
    for char, accent in zip(forms, [[2,4],[8,4],[4,10],[13,22],[10,0]]):
        body = rows[base][2:] if base.islower() else rows[base]
        if base in "Ii":
            body = [b << (2 if base=="i" else 1) for b in body]
        rows[char] = accent + [0] + body
for c in "Çç":
    rows[c] = rows["C" if c=="Ç" else "c"] + [2,6]

fb = FontBuilder(1200, isTTF=True)
mapping = {ord(c): "uni%04X"%ord(c) for c in rows}
glyphs = {".notdef": TTGlyphPen(None).glyph()}
metrics = {".notdef": (600,0)}
for c, pattern in rows.items():
    pen = TTGlyphPen(None)
    width = max(3, max(pattern).bit_length()) if c==" " else max(pattern).bit_length()
    top = 1000 if len(pattern)==10 else 800 if len(pattern)==8 and c in "áàâãäéèêẽëíìîĩïóòôõöúùûũü" else 700
    for i, bits in enumerate(pattern):
        line = f"{bits:0{width}b}"
        x = 0
        while x < width:
            if line[x]=="0":
                x += 1
                continue
            start = x*100
            while x < width and line[x]=="1":
                x += 1
            y = top-i*100
            pen.moveTo((start,y))
            pen.lineTo((100*x,y))
            pen.lineTo((100*x,y-100))
            pen.lineTo((start,y-100))
            pen.closePath()
    name = mapping[ord(c)]
    glyphs[name] = pen.glyph()
    metrics[name] = (600 if c.isdigit() else (width+1)*100,0)
fb.setupGlyphOrder(list(glyphs))
fb.setupCharacterMap(mapping)
fb.setupGlyf(glyphs)
fb.setupHorizontalMetrics(metrics)
fb.setupHorizontalHeader(ascent=1000, descent=-200)
fb.setupNameTable(dict(familyName="Cedro Pixel",styleName="Regular",fullName="Cedro Pixel Regular",
                       psName="CedroPixel-Regular",uniqueFontIdentifier="Aetherwild-CedroPixel-1"))
fb.setupOS2(sTypoAscender=1000,sTypoDescender=-200,usWinAscent=1000,usWinDescent=200)
fb.setupPost()
fb.setupMaxp()
out = Path(__file__).resolve().parents[1]/"jogo/Assets/HUD/CedroPixel.ttf"
out.parent.mkdir(parents=True,exist_ok=True)
fb.save(out)
print(len(mapping), "caracteres")
