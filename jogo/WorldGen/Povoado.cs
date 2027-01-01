using System;
using System.Collections.Generic;
using System.Numerics;

namespace Cubetuzas.WorldGen;

// Planta global imutável durante a geração dos chunks. +V segue a rua de entrada.
internal sealed partial class Povoado : IFonteColunas
{
    internal static readonly Vector3[] Cores=[
        new(.78f,.60f,.39f),new(.87f,.70f,.48f),new(.51f,.48f,.48f),new(.68f,.65f,.60f),
        new(.32f,.18f,.13f),new(.59f,.34f,.19f),new(.81f,.55f,.30f),new(.99f,.86f,.63f),
        new(.63f,.20f,.13f),new(.84f,.31f,.16f),new(.08f,.34f,.38f),new(.12f,.51f,.52f),
        new(1,.77f,.23f),new(.98f,.95f,.81f),new(.24f,.55f,.26f),new(.96f,.45f,.41f)];
    private readonly TerrenoContinental baseMundo;
    private readonly Relevo sorte;
    private readonly Dictionary<(int,int),Coluna> pisos=new();
    private readonly Dictionary<(int,int),Dictionary<int,byte>> estruturas=new();
    internal readonly int Dx,Dy,Distancia,Z;
    internal readonly List<(int U,int V,int Lado)> Portas=new();
    internal readonly string Nome;
    internal (int X,int Y) Celula(int u,int v)=>centroLocal is {} p?(p.X+u,p.Y+v):(baseMundo.Inicio.X+Dx*(v+Distancia)+Dy*u,
        baseMundo.Inicio.Y+Dy*(v+Distancia)-Dx*u);
    internal Vector3 Ponto(int u,int v)
    {
        var (x,y)=Celula(u,v);
        return new(x+.5f,y+.5f,Z+1);
    }

    public Coluna Amostrar(int x,int y)=>pisos.TryGetValue((x,y),out var c)?c:baseMundo.Amostrar(x,y);
    internal byte[] NiveisAgua()
    {
        var niveis=baseMundo.NiveisAgua.ToArray();
        foreach(var ((x,y),c) in pisos)
            niveis[y*Escalas.Mapa*Escalas.BlocosPorCelula+x]=(byte)Math.Max(0,c.Agua);
        return niveis;
    }

    internal bool Reservado(int x,int y)=>pisos.ContainsKey((x,y));
    internal Dictionary<int,byte>? Blocos(int x,int y)=>estruturas.GetValueOrDefault((x,y));

    internal Povoado(TerrenoContinental mundo,int seed)
    {
        baseMundo=mundo;
        sorte=new(seed);
        Nome=new[]{"Vale do Mel","Vila Cedro","Vila Aurora","Pedra Clara"}[Math.Min(3,(int)(sorte.Value(0,0,501)*4))];
        var (sx,sy)=mundo.Inicio;
        int origem=mundo.Amostrar(sx,sy).Topo;
        double melhor=double.MaxValue;
        foreach(var (dx,dy) in new[]{(1,0),(0,-1),(0,1),(-1,0)})
        for(int d=35;d<=47;d+=4)
        {
            int cx=sx+dx*d,cy=sy+dy*d;
            if(cx<23 || cy<23 || cx>=1001 || cy>=1001) continue;
            int baixo=160,alto=0,soma=0,agua=0;
            for(int i=-16;i<=16;i+=4)
            for(int j=-16;j<=16;j+=4)
            {
                var c=mundo.Amostrar(cx+i,cy+j);
                baixo=Math.Min(baixo,c.Topo);
                alto=Math.Max(alto,c.Topo);
                soma+=c.Topo;
                if(c.Agua>=0) agua++;
            }
            int media=(soma+40)/81;
            double custo=agua*100+alto-baixo+Math.Abs(media-origem)*.5+d*.09+
                sorte.Value(cx,cy,502)*3+(dx==-1?12:0);
            if(custo>=melhor) continue;
            melhor=custo;
            Dx=dx; Dy=dy; Distancia=d;
            Z=Math.Clamp(media,Math.Max(49,origem-d+20),Math.Min(145,origem+d-20));
        }
        if(Distancia==0) throw new InvalidOperationException("Sem área para o povoado");
        // Patamar central e talude gradual. Não tocar no curso da água fora do lote.
        for(int u=-22;u<=22;u++)
        for(int v=-20;v<=22;v++)
        {
            var (x,y)=Celula(u,v);
            var c=mundo.Amostrar(x,y);
            int borda=Math.Max(Math.Abs(u)-17,Math.Max(v-17,-15-v));
            if(borda>0 && c.Agua>=0) continue;
            int h=Z+(int)Math.Round((c.Topo-Z)*Math.Clamp(borda/6.0,0,1));
            byte piso=c.Superficie>=86?c.Superficie:(byte)88;
            if(Math.Abs(u)<=2 || Math.Abs(v)<=1 || Math.Abs(u)<=6 && Math.Abs(v)<=5 ||
                Math.Abs(u)<=9 && Math.Abs(Math.Abs(v)-8)<=1)
                piso=(byte)((Math.Abs(u)<=6 && Math.Abs(v)<=5?98:96)+(sorte.Value(x,y,503)>.68?1:0));
            pisos[(x,y)]=new(h,piso,c.Rocha);
        }
        for(int i=1;i<=Distancia-15;i++)
        {
            int h=origem+(int)Math.Round((Z-origem)*Math.Max(0,i-3)/(double)(Distancia-18));
            for(int u=-1;u<=1;u++)
            {
                var p=Celula(u,i-Distancia);
                var c=mundo.Amostrar(p.X,p.Y);
                pisos[p]=new(h,i<=2?c.Superficie:(byte)(c.Agua>=0?102:96+Math.Abs(u)),c.Rocha);
            }
        }
        Casa(0,10,0,5,7,106);
        foreach(int lado in new[]{-1,1})
        foreach(int v in new[]{-8,8})
        {
            int r=sorte.Value(lado,v,504)>.5?4:3;
            Casa(lado*8,v,lado,r,sorte.Value(lado,v,505)<.5?7:8,104);
        }
        foreach(int u in new[]{-5,5})
        foreach(int v in new[]{-5,5})
        {
            for(int z=1;z<=4;z++) Por(u,v,z,z==1?98:100);
            Adicionar("Lantern_Amber",2,Ponto(u,v)+4*Vector3.UnitZ,0);
            Por(u,v,5,112);
            Por(u-Math.Sign(u),v,1,101);
            Adicionar("Flower_Meadow",u<0?1:2,Ponto(u-Math.Sign(u),v)+Vector3.UnitZ,0);
        }
        PlanejarRuinas();
        PlanejarRede();
    }

    private void Por(int u,int v,int z,int cor)
    {
        var p=Celula(u,v);
        if(z==0) { pisos[p]=pisos[p] with {Superficie=(byte)cor}; return; }
        if(!estruturas.TryGetValue(p,out var coluna)) estruturas[p]=coluna=new();
        coluna[Z+z]=(byte)cor;
    }

    private void Casa(int u,int v,int lado,int raio,int fundo,int telha,Uso uso=Uso.Moradia,int parede=103)
    {
        Portas.Add((u,v,lado));
        void Bloco(int x,int y,int h,int id)=>Por(u+(lado==0?x:lado*y),v+(lado==0?y:-lado*x),h,id);
        for(int x=-raio;x<=raio;x++)
        for(int y=0;y<=fundo;y++)
        {
            Bloco(x,y,0,uso==Uso.Ferraria?98+(y%2):101+(y%2));
            if(Math.Abs(x)<raio && y!=0 && y!=fundo) continue;
            for(int h=1;h<=5;h++)
            {
                if(y==0 && Math.Abs(x)<=1 && h<=4) continue;
                bool poste=Math.Abs(x)==raio && (y==0 || y==fundo) || y==0 && Math.Abs(x)==2;
                if(uso==Uso.Mercado && y==0 && Math.Abs(x)==2 && h is 2 or 3)continue;
                if(h is 2 or 3 && (Math.Abs(x)==raio?y is 3 or 4:Math.Abs(x)==raio-1)) continue;
                Bloco(x,y,h,poste || h==5?100:h==1?98:uso==Uso.Ferraria?99:parede);
            }
        }
        MontarCasa(u,v,lado,raio,fundo,telha==106?2:1,Bloco,uso);
    }
}
