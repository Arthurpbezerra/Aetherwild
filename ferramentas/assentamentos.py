"""Peças modulares de assentamentos. Um bloco corresponde a 16 voxels."""
from pathlib import Path
from struct import pack

destino = Path(__file__).resolve().parents[1] / "jogo/Assets/Architecture"
cores = "1c2030 344155 566176 879299 b5c6c9 492930 76412c a56436 d89546 f6c363 fff0bf a12b39 e74935 ff892c ffe267 245b58 409687 8abc55".split()
paleta = b"".join(bytes.fromhex(c+"ff") for c in cores).ljust(1024,bytes(1))
def chunk(tipo,body,children=b""):
    return tipo+pack("<II",len(body),len(children))+body+children

def iniciar(x,y,z):
    global grade,dim
    grade={}
    dim=(x,y,z)

def caixa(x,y,z,l,p,h,c):
    for a in range(max(0,x),min(dim[0],x+l)):
        for b in range(max(0,y),min(dim[1],y+p)):
            for k in range(max(0,z),min(dim[2],z+h)):
                grade[a,b,k]=c

def exportar(nome):
    global grade
    if len(grade)>65536:
        grade={p:c for p,c in grade.items() if any((p[0]+x,p[1]+y,p[2]+z) not in grade
            for x,y,z in [(1,0,0),(-1,0,0),(0,1,0),(0,-1,0),(0,0,1),(0,0,-1)])}
    body=chunk(b"SIZE",pack("<III",*dim))
    body+=chunk(b"XYZI",pack("<I",len(grade))+b"".join(bytes((*p,c)) for p,c in grade.items()))
    body+=chunk(b"RGBA",paleta)
    (destino/(nome+".vox")).write_bytes(b"VOX "+pack("<I",150)+chunk(b"MAIN",b"",body))
    print(nome,len(grade))


# Cobertura de lona com ripas, bainha recortada e franjas.
for estilo,cor in enumerate((12,16),1):
    iniciar(80,30,16)
    for x in range(80):
        c=cor if x//8%2==0 else 11
        for y in range(30):
            caixa(x,y,5+y//3,1,1,2,c)
        caixa(x,0,abs(x%8-4)//2,1,2,6,c)
    caixa(0,2,4,80,2,2,7)
    for x in (2,75):
        for y in range(26):
            caixa(x,y+3,2+y//3,3,1,3,8)
    exportar(f"Toldo_0{estilo}")

# Barril abaulado com aros e tampa de tábuas.
iniciar(16,16,16)
for z in range(16):
    aro=z in (2,3,12,13)
    for x in range(16):
        for y in range(16):
            if (x-7.5)**2+(y-7.5)**2 < (7.8 if aro else 7.4 if 3<z<12 else 6.6)**2:
                caixa(x,y,z,1,1,1,3 if aro else 7+(x//3+y//4)%2)
caixa(9,6,15,3,3,1,10)
exportar("Tonel_01")

# Braseiro de pedra, boca aberta, carvão e grelha de ferro.
iniciar(32,16,48)
for j in range(12):
    margem=max(0,min(9,(j-6)*3))
    for x in range(-4*(j%2),32,8):
        a,b=max(x,margem),min(x+8,32-margem)
        if a>=b:continue
        boca=3<=j<=5 and a>=4 and b<=28
        caixa(a,10 if boca else margem//2,j*4,b-a,6 if boca else 16-margem//2,4,2+(x//4+j)%2)
        if not boca:caixa(a,margem//2,j*4,b-a,1,1,1)
caixa(1,0,10,30,15,3,1)
for x in range(6,26,2):
    caixa(x,3,13,2,6,3+x*7%8,13)
    caixa(x,2,13,2,4,2+x%5,14)
    caixa(x,1,13,2,2,2,15)
for x in range(6,27,4):caixa(x,0,12,1,2,5,2)
caixa(0,0,24,32,16,2,8)
exportar("Forja_01")

iniciar(16,16,16)
caixa(2,2,0,12,12,7,7)
caixa(1,1,4,14,14,2,2)
caixa(4,3,7,10,10,2,3)
caixa(6,5,9,6,6,4,2)
caixa(5,4,12,11,8,3,3)
caixa(5,4,15,11,8,1,5)
for i in range(5):caixa(i,7-i//2,14-i//2,1,2+2*(i//2),1+i//2,4)
exportar("Bigorna_01")

iniciar(16,16,16)
for i in range(4):
    caixa(i*4,0,0,4,16,8,7+i%2)
for j in (0,4,8):
    for y in (0,14):caixa(0,y,j,16,2,2,9)
for x in (1,6,11):
    for y in (2,6,10):
        caixa(x,y,8,4,4,4,(13,15,18)[(x+y)%3])
        caixa(x+1,y+1,12,2,1,1,16)
exportar("Frutas_01")

# Placa dupla face com caneca de espuma.
iniciar(22,4,22)
caixa(1,1,1,20,2,20,6)
for y in (0,3):
    for z in (1,20):caixa(1,y,z,20,1,1,9)
    caixa(5,y,5,9,1,10,9)
    caixa(7,y,6,1,1,8,10)
    for z in (6,13):caixa(14,y,z,4,1,1,10)
    caixa(17,y,7,1,1,6,10)
    caixa(4,y,14,11,1,2,11)
    caixa(6,y,16,6,1,2,11)
    caixa(11,y,12,2,1,2,11)
exportar("Caneca_01")

# Bebedouro de praça com pedestal, bacia e quatro filetes.
iniciar(32,32,32)
for x in range(32):
    for y in range(32):
        r=(x-15.5)**2+(y-15.5)**2
        if r<250:caixa(x,y,0,1,1,7,3 if r>180 else 17)
        if 180<r<250:caixa(x,y,7,1,1,2,5)
        if r<24:caixa(x,y,7,1,1,20,4)
        if r<62:caixa(x,y,18,1,1,3,5)
for i in (7,23):
    caixa(i,15,7,2,2,13,17)
    caixa(15,i,7,2,2,13,17)
caixa(13,13,26,6,6,3,10)
caixa(14,14,29,4,4,3,15)
exportar("Fonte_01")
