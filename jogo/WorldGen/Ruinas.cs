using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.WorldGen;

internal enum TipoSala { Entrada, Salao, Bifurcacao, Segredo, Tesouro, Arena, Saguao }
internal record Sala(int X,int Y,int Z,int Pai,TipoSala Tipo)
{
    internal Vector3 Centro=>new(X+.5f,Y+.5f,Z);
    internal int Raio=>Tipo switch {TipoSala.Saguao=>22,TipoSala.Arena=>19,TipoSala.Segredo=>8,TipoSala.Tesouro=>10,_=>12};
}

internal sealed class Ruinas
{
    internal const int Versao=3, Topologia=2, Passo=48, Lado=256, MeioCorredor=4;
    internal const int Vao=MeioCorredor-1;
    internal readonly Sala[] Salas;
    internal readonly Secoes Mundo=new();
    internal readonly int Entrada;
    internal Vector3 Saida=>Salas[0].Centro-Vector3.UnitY*(Salas[0].Raio-1);
    internal Vector3 Inicio=>Saida+Vector3.UnitY*3;
    internal Sala Tesouro=>Salas.First(s=>s.Tipo==TipoSala.Tesouro);
    private static readonly (int X,int Y)[] Rumos=[(0,1),(-1,0),(1,0),(0,-1)];

    private static Sala[]? Planejar(Random r,bool simples)
    {
        var lista=new List<Sala>{new(128,32,10,-1,TipoSala.Entrada),new(128,80,10,0,TipoSala.Saguao)};
        var fins=new[]{TipoSala.Arena,TipoSala.Tesouro,TipoSala.Segredo};
        if(!simples)r.Shuffle(fins);
        // Reserve as três bocas antes de sortear curvas para cada ala.
        for(int k=0;k<3;k++)
            lista.Add(new(128+Rumos[k].X*Passo,80+Rumos[k].Y*Passo,10,1,TipoSala.Salao));
        for(int k=0;k<3;k++)
        {
            int pai=k+2;
            int trechos=simples?1:r.Next(1,k==0?4:3);
            for(int j=1;j<=trechos;j++)
            {
                var origem=lista[pai];
                var livres=Rumos.Select(d=>(x:origem.X+d.X*Passo,y:origem.Y+d.Y*Passo))
                    .Where(p=>p.x>=32 && p.x<=224 && p.y>=80 && p.y<=224 &&
                        !lista.Any(a=>a.X==p.x && a.Y==p.y)).ToArray();
                if(livres.Length==0)return null;
                var (x,y)=simples?(origem.X+Rumos[k].X*Passo,origem.Y+Rumos[k].Y*Passo):livres[r.Next(livres.Length)];
                int z=Math.Clamp(origem.Z+3*(j==1?1:r.Next(-1,2)),7,16);
                lista.Add(new(x,y,z,pai,j==trechos?fins[k]:TipoSala.Salao));
                pai=lista.Count-1;
            }
        }
        return lista.ToArray();
    }

    internal Ruinas(int seed,int entrada)
    {
        Entrada=entrada;
        var r=new Random(unchecked(seed*73856093+entrada*19349663+Topologia));
        Sala[]? plano=null;
        for(int i=0;i<8 && plano==null;i++)plano=Planejar(r,false);
        Salas=plano??Planejar(r,true)!;
        // Instalar apenas as seções tocadas. A carga inicial invalida cada seção uma vez.
        foreach(var s in Salas)Montar(s);
        foreach(var s in Salas.Skip(1))Ligar(Salas[s.Pai],s);
        grades.Clear();
        if(!Validar())throw new InvalidOperationException("Encaixe de ruínas inválido");
    }

    internal int Local(Vector3 p)=>Array.FindIndex(Salas,s=>Math.Abs(p.X-s.Centro.X)<=s.Raio+.5f &&
        Math.Abs(p.Y-s.Centro.Y)<=s.Raio+.5f);

    private readonly Dictionary<Secao,Grade> grades=new();
    private void Por(int x,int y,int z,byte cor)
    {
        const int n=Escalas.Secao;
        var chave=new Secao(x/n,y/n,0);
        if(!grades.TryGetValue(chave,out var grade))
        {
            Mundo.Adicionar(chave,g=>{g.Fill(98);grades.Add(chave,g);});
            grade=grades[chave];
        }
        grade[x%n,y%n,z]=cor;
    }
    internal static bool Pilar(Sala s,int a,int b)=>s.Tipo==TipoSala.Saguao
        ? (a==17 && b is 8 or 17) || (b==17 && a==8) || (a==10 && b==10)
        : a==s.Raio-2 && b==s.Raio-2;

    private void Montar(Sala s)
    {
        int raio=s.Raio,altura=s.Tipo==TipoSala.Saguao?16:s.Tipo==TipoSala.Arena?11:8;
        for(int u=-raio;u<=raio;u++)
        for(int v=-raio;v<=raio;v++)
        {
            int x=s.X+u,y=s.Y+v,a=Math.Abs(u),b=Math.Abs(v);
            bool pilar=Pilar(s,a,b);
            byte piso=98;
            if(s.Tipo==TipoSala.Arena && Math.Abs(u*u+v*v-169)<14)piso=106;
            if(s.Tipo==TipoSala.Entrada && b>=raio-3 && v<0 && a<=2)piso=99;
            if(s.Tipo==TipoSala.Tesouro && a+b<=3)piso=102;
            Por(x,y,s.Z-1,piso);
            for(int h=0;h<altura;h++)
            {
                byte cor=0;
                if(pilar)cor=98;
                else if(a+b>=2*raio-1 || h>=altura-2 && (a==raio || b==raio))cor=80;
                else if(s.Tipo==TipoSala.Segredo && a==raio && b>1 && h<5)cor=101;
                Por(x,y,s.Z+h,cor);
            }
        }

    }

    internal static int Altura(Sala a,Sala b,int t)=>a.Z+Math.Sign(b.Z-a.Z)*Math.Clamp(t-Passo/2+1,0,Math.Abs(b.Z-a.Z));
    private void Ligar(Sala a,Sala b)
    {
        int dx=Math.Sign(b.X-a.X),dy=Math.Sign(b.Y-a.Y);
        for(int t=a.Raio;t<=Passo-b.Raio;t++)
        for(int u=-MeioCorredor;u<=MeioCorredor;u++)
        {
            int x=a.X+dx*t+dy*u,y=a.Y+dy*t-dx*u,z=Altura(a,b,t);
            Por(x,y,z-1,(byte)(u==0?(b.Tipo==TipoSala.Segredo?80:b.Tipo==TipoSala.Tesouro?102:106):99));
            for(int h=0;h<6;h++)Por(x,y,z+h,0);
            if(Math.Abs(u)==MeioCorredor && (t==a.Raio+1 || t==Passo-b.Raio-1))
                for(int h=0;h<6;h++)Por(x,y,z+h,(byte)(h==3?108:100));
        }
    }

    internal bool Validar()
    {
        // Cada sala liga ao centro de uma sala anterior. Verificar a faixa de sete blocos em ambos os sentidos.
        for(int i=1;i<Salas.Length;i++)
        {
            var b=Salas[i];
            if(b.Pai<0 || b.Pai>=i)return false;
            var a=Salas[b.Pai];
            int dx=Math.Sign(b.X-a.X),dy=Math.Sign(b.Y-a.Y);
            if(Math.Abs(b.X-a.X)+Math.Abs(b.Y-a.Y)!=Passo || dx*dy!=0)return false;
            for(int t=0;t<=Passo;t++)
            for(int u=-Vao;u<=Vao;u++)
            {
                int x=a.X+dx*t+dy*u,y=a.Y+dy*t-dx*u,z=Altura(a,b,t);
                if(!Liquido.Bloqueia(Mundo.Ler(x,y,z-1)))return false;
                for(int h=0;h<5;h++)if(Mundo.Ler(x,y,z+h)!=0)return false;
            }
        }
        return true;
    }
}
