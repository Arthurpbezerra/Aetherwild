"""Regenera os ornamentos de ruínas em 16 voxels por bloco. Sem dependências externas."""
from pathlib import Path
from struct import pack
from random import Random
from math import hypot, atan2, pi

destino = Path(__file__).resolve().parents[1] / "jogo/Assets/Ruins"
destino.mkdir(exist_ok=True)
rng = Random(44)
# Ardósia, calcário, bronze, ouro, água-marinha, folhagem, flores.
cores = "192637 25364c 334963 455d76 59768a 7895a0 9bafb0 b7c7b9 694334 a36a39 dc9a47 ffd478 fff3b0 115264 128588 29cdb5 92ffdc d9fff6 174639 29734a 549541 8dbf4c bcd85d b84853 ff855f ffe08b".split()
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

def joia(x,y,z,r):
    for j in range(-r,r+1):
        d=(r-abs(j))*2//3
        for i in range(-d,d+1):
            b=d-abs(i)
            c=10 if b==0 else 12 if b==1 else 14 if b==2 else 17 if i<0 else 16
            caixa(x+i,y-(b//3),z+j,1,4,1,c)

def trepadeira(x,y,z,n):
    for j in range(n):
        x+=rng.choice([-1,0,0,1])
        caixa(x,y,z-j,2,2,2,19)
        if j%3==0:
            d=rng.choice([-2,1])
            caixa(x+d,y-1,z-j,3,2,2,rng.choice([20,21,22]))
            if rng.randrange(6)==0:caixa(x+d,y-2,z-j+1,2,1,2,25)

def pilar(x,y,z,h):
    def anel(k,r,a,c):caixa(x-r,y-r,z+k,2*r,2*r,a,c)
    anel(0,12,3,3)
    anel(3,11,2,6)
    anel(5,10,3,4)
    anel(8,9,1,11)
    for i in range(9,h-9,8):
        anel(i,8,7,rng.choice([4,5,5,6]))
        anel(i+7,8,1,3)
    for a in [-1,1]:
        for b in [-1,1]:caixa(x+a*7-1,y+b*7-1,z+9,2,2,h-18,7)
    for k,r,a,c in [(h-10,9,2,10),(h-8,10,1,12),(h-7,10,3,4),(h-4,11,2,6),(h-2,12,2,3)]:
        anel(k,r,a,c)
    for k in [h//2-4,h//2+5]:anel(k,9,1,11)

iniciar(128,32,112)
# Arco de aduelas escalonadas com juntas, rebordos de bronze e friso luminoso.
for x in range(8,120):
    for z in range(0,93):
        u=x-63.5
        v=max(0,z-39)
        r=int(hypot(u,v))
        if not 30<=r<50:continue
        junta=(int(atan2(v,u)*20/pi*16)%16==0) if v else z%10==0
        pedra=4+int(atan2(v,u)*20/pi)%3 if v else 4+z//10%2
        y,c=(9,3) if junta else (6,pedra)
        if r in (30,31,32,35,46,47,48,49):
            y,c={30:(8,15),31:(7,17),32:(7,14),35:(4,12),46:(5,9),47:(4,11),48:(4,12),49:(6,3)}[r]
        caixa(x,y,z,1,31-y,1,c)
for s in [-1,1]:
    x=64+s*50
    pilar(x,16,0,59)
    joia(x,4,31,10)
    for i in range(5):
        a=x+rng.randint(-10,6)
        caixa(a,6,59,6,17,rng.randint(1,5),rng.choice([19,20,21]))
    for i in range(4):trepadeira(x+rng.randint(-9,9),4,60,rng.randint(7,26))
    for j in range(3):
        a=64+s*(17+9*j)
        z=[85,81,74][j]
        caixa(a-6,8,z,13,19,4,20)
        trepadeira(a,5,z+2,6+j*4)
for j in range(4):
    caixa(49+j*3,6,83+j*4,30-j*6,21,4,[3,6,4,11][j])
caixa(61,7,98,6,10,6,4)
joia(64,2,88,15)
for x in [9,32,45,83,96,116]:
    for i in range(4):caixa(x+rng.randint(-5,2),1,0,4,rng.randint(3,8),rng.randint(2,7),rng.choice([19,20,21,22]))
exportar("Gate")

iniciar(24,24,128)
pilar(12,12,0,128)
for i in [0,1]:
    for s in [0,21]:
        for h in range(-10,11):
            a=abs(h)//2
            if i:caixa(s,11-a,64+h,3,2+2*a,1,16 if a<3 else 11)
            else:caixa(11-a,s,64+h,2+2*a,3,1,16 if a<3 else 11)
for x in [4,9,20]:trepadeira(x,2,124,rng.randint(10,32))
exportar("Column")

iniciar(64,10,86)
for z in range(0,80,8):
    for x in range(-8 if z%16 else 0,64,16):
        caixa(x,7,z,16,3,8,2)
        caixa(x,6,z,15,4,7,rng.choice([3,4,5]))
for x in [0,56]:
    caixa(x,3,0,8,7,80,5)
    caixa(x+2,2,0,2,2,80,7)
for z in [0,8,72,80]:
    caixa(0,2,z,64,8,4,5)
    caixa(0,1,z+3,64,9,1,11)
for i in range(23):
    for s in [-1,1]:
        caixa(31+s*i,4,25+i,2,3,3,6)
        caixa(31+s*i,4,67-i,2,3,3,6)
joia(32,2,47,16)
for x in [6,11,53]:trepadeira(x,2,84,rng.randint(13,30))
exportar("Relief")

iniciar(80,16,96)
for s in [0,64]:
    for z in range(0,96,8):
        caixa(s,0,z,16,16,8,3)
        caixa(s+1,0,z,14,16,7,rng.choice([4,5,6]))
    for z in [2,8,43,47,76,81]:
        caixa(s,0,z,16,16,2,11 if z%2 else 7)
for j in range(4):
    x=5*j
    caixa(16+x,0,80+4*j,5,16,16-4*j,5)
    caixa(59-x,0,80+4*j,5,16,16-4*j,5)
caixa(0,0,92,80,16,4,6)
caixa(0,0,93,80,16,1,12)
trepadeira(11,1,92,23)
trepadeira(66,1,92,13)
exportar("Lintel")

# Tapete de pedra talhada. Um módulo de um bloco, encaixado no eixo do corredor.
for nome,borda,miolo in [("Jade",15,17),("Amber",11,13),("Fern",20,22),("Crown",10,12)]:
    iniciar(16,16,2)
    for y in range(16):
        for x in range(16):
            d=abs(7.5-x)+abs(7.5-y)
            c=3 if x in (0,15) else 10 if x in (1,14) else 2
            if d==5:c=borda
            if d<=2:c=miolo
            if x in (7,8) and d>=6:c=borda
            caixa(x,y,0,1,1,1,c)
    exportar(nome)
