using System;
using static Cubetuzas.WorldGen.Continentes;
using V=System.Numerics.Vector3;

namespace Cubetuzas.WorldGen;

internal sealed class TerrenoContinental : IFonteColunas
{
    const int B=Escalas.BlocosPorCelula;
    private readonly Continentes mapa;
    private readonly Clima clima;
    internal readonly Lagos Lagos;
    internal readonly Rios Rios;
    private readonly Aguas agua;
    private readonly Relevo ruido;
    internal readonly Litoral Litoral;
    internal readonly Biomas Biomas;
    internal readonly (int X,int Y) Inicio,Costa;

    // Dois tons por material, a partir do primeiro índice livre depois do líquido.
    internal static readonly V[] Cores=[
        new(.36f,.39f,.45f),new(.47f,.48f,.52f), // pedra
        new(.41f,.49f,.36f),new(.49f,.56f,.41f), // musgo
        new(.91f,.77f,.48f),new(.99f,.86f,.57f), // areia
        new(.84f,.92f,.98f),new(.97f,.99f,1), // neve
        new(.18f,.48f,.27f),new(.24f,.58f,.32f), // floresta
        new(.51f,.72f,.31f),new(.63f,.8f,.39f), // prado
        new(.72f,.62f,.25f),new(.85f,.74f,.32f), // savana
        new(.26f,.5f,.43f),new(.32f,.59f,.49f), // taiga
        new(.09f,.42f,.29f),new(.13f,.5f,.31f)]; // selva

    internal TerrenoContinental(int seed)
    {
        mapa=new(seed);
        Litoral=new(mapa);
        Lagos=new Lagos(mapa,Litoral);
        var d=new Drenagem(mapa,Litoral,Lagos);
        Rios=new Rios(mapa,Litoral,Lagos,d);
        agua=new(Litoral,Lagos,Rios);
        clima=new(mapa,Litoral,d);
        Biomas=new(mapa,Litoral,Lagos,Rios,clima);
        ruido=new(seed);
        (Inicio,Costa)=Janelas(Litoral,Biomas);
    }

    internal static ((int X,int Y),(int X,int Y)) Janelas(Litoral l,Biomas b)
    {
        (int,int) Perto(int x,int y,bool costa)
        {
            int melhor=int.MaxValue,alvo=0;
            for(int i=0;i<b.Dados.Length;i++)
            {
                if((int)b.Dados[i].Tipo<3 || (costa && l.Dados[i]!=Zona.Costa)) continue;
                int dx=i%Lado-x,dy=i/Lado-y;
                int dist=dx*dx+dy*dy;
                if(dist<melhor) { melhor=dist; alvo=i; }
            }
            return (alvo%Lado*B+1,alvo/Lado*B+1);
        }
        return (Perto(99,184,false),Perto(113,154,true));
    }

    internal (int X,int Y,float Angulo)? MargemRio()
    {
        var rota=Rios.Destaque();
        // Procurar uma margem seca com vista para o canal no terço final.
        for(int i=rota.Length*2/3;i<rota.Length;i++)
        {
            var (x,y)=Aguas.Centro(rota[i].De);
            var (a,b)=Aguas.Fim(rota[i]);
            for(int d=3;d<=8;d++)
            foreach(int lado in new[]{-1,1})
            {
                int px=x+lado*d*Math.Sign(b-y),py=y-lado*d*Math.Sign(a-x);
                var solo=Amostrar(px,py);
                if(solo.Topo<0 || solo.Agua>=0 || Math.Abs(solo.Topo-rota[i].Nivel)>2) continue;
                return (px,py,MathF.Atan2(px-x,y-py));
            }
        }
        return null;
    }

    private readonly struct Amostra(int x,int y)
    {
        private readonly float u=Math.Clamp((x+.5f)/B-.5f,0,Lado-1);
        private readonly float v=Math.Clamp((y+.5f)/B-.5f,0,Lado-1);
        public float Campo(ReadOnlySpan<CelulaContinental> m,ReadOnlySpan<CelulaClima> c,int campo)
        {
            int a=(int)u,b=(int)v,i=b*Lado+a;
            int dx=a<Lado-1?1:0,dy=b<Lado-1?Lado:0;
            static float Ler(ReadOnlySpan<CelulaContinental> m,ReadOnlySpan<CelulaClima> c,int i,int k)=>k switch {
                0=>m[i].Altitude,1=>m[i].Caos,2=>c[i].Temperatura,_=>c[i].Umidade};
            float A=Ler(m,c,i,campo),D=Ler(m,c,i+dx,campo);
            float E=Ler(m,c,i+dy,campo),F=Ler(m,c,i+dx+dy,campo);
            return (A+(D-A)*(u-a))*(1-(v-b))+(E+(F-E)*(u-a))*(v-b);
        }
    }

    internal float Altura(int x,int y)=>new Amostra(x,y).Campo(mapa.Dados,clima.Dados,0);

    internal ReadOnlySpan<byte> NiveisAgua=>agua.Niveis;

    public Coluna Amostrar(int x,int y)
    {
        if((uint)x>=Lado*B || (uint)y>=Lado*B) return new(-1,0,0);
        var p=new Amostra(x,y);
        float Campo(int k)=>p.Campo(mapa.Dados,clima.Dados,k);
        float h=Campo(0),t=Campo(2),u=Campo(3);
        float grad=Math.Max(Math.Abs(Altura(x+1,y)-Altura(x-1,y)),Math.Abs(Altura(x,y+1)-Altura(x,y-1)))/2;
        float mata=(float)ruido.Noise(x,y,19*B,317);
        var tipo=Biomas.Avaliar(false,false,false,h,Campo(1),t,u,mata,0,0,0).Tipo;
        int rocha=78+(ruido.Noise(x,y,18,321)>.5?1:0);
        int cor=grad>.83f ? (u>.53f?80:78) :
            Litoral[x/B,y/B] is Zona.Costa or Zona.Oceano ? 82 : tipo switch {
                Bioma.Neve=>84,Bioma.Montanha=>78,Bioma.Deserto=>82,Bioma.Floresta=>86,
                Bioma.Savana=>90,Bioma.Taiga=>92,Bioma.Selva=>94,_=>88};
        return agua.Preencher(x,y,new((int)MathF.Floor(h),(byte)(cor+(ruido.Noise(x,y,5,322)>.5?1:0)),(byte)rocha));
    }
}
