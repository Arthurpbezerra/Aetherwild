using System;
using System.Numerics;
using Cubetuzas.Voxels;
using Cubetuzas.WorldGen;

namespace Cubetuzas.Exploracao;

internal enum InvestidaRaiz { Esmagamento, Varredura, Investida, Raizes, Ruptura, Estilhacos }

internal sealed partial class Cascardo
{
    internal bool Chefe {get;private init;}
    internal bool Furioso {get;private set;}
    internal InvestidaRaiz AcaoRaiz {get;private set;}
    internal float RaioCorpo=>Chefe?1.05f:.61f;
    internal float Topo=>Chefe?3.65f:1.51f;
    internal const float Esmagamento=5.5f, Varredura=7.5f, RaioRaiz=1.6f, RaioCarga=1.9f, LarguraEstilhaco=.62f;
    internal int TotalRaizes=>Furioso?7:5;
    internal int Elo {get;private set;}
    internal int TotalCombo=>Furioso?3:2;
    internal bool NucleoExposto=>Acao==AcaoInseto.Recuperacao && Elo==0;
    internal float PausaRaiz=>Elo>0?(Furioso?.45f:.75f):(Furioso?1.15f:1.4f);
    internal float Onda=>Tempo*(Furioso?16:13);
    internal float Voo=>Math.Min(26,Tempo*32);
    internal Vector3 PartidaCarga {get;private set;}
    internal float Percorrido=>avancou;
    internal float AlcanceCarga {get;private set;}
    internal float AvisoRaiz=>(AcaoRaiz switch {
        InvestidaRaiz.Ruptura=>1.18f, InvestidaRaiz.Raizes=>1.08f,
        InvestidaRaiz.Varredura=>.94f,InvestidaRaiz.Investida=>.88f,_=>.98f})*(Furioso?.85f:1);
    internal float JanelaRaiz=>AcaoRaiz switch {
        InvestidaRaiz.Investida=>AlcanceCarga/(Furioso?25:21)+.05f,
        InvestidaRaiz.Estilhacos=>.86f,InvestidaRaiz.Ruptura=>Furioso?1.7f:2.1f,_=>.42f};
    internal string Instrucao=>AcaoRaiz switch {
        InvestidaRaiz.Esmagamento=>"Esmagamento · saia da marca",
        InvestidaRaiz.Varredura=>"Varredura · recue",
        InvestidaRaiz.Investida=>"Investida · desvie de lado",
        InvestidaRaiz.Raizes=>"Raízes · saia dos círculos",
        InvestidaRaiz.Ruptura=>"Ruptura · pule a onda",
        _=>"Estilhaços · entre nas brechas"};
    private static readonly InvestidaRaiz[][] series=[
        [InvestidaRaiz.Esmagamento,InvestidaRaiz.Ruptura,InvestidaRaiz.Raizes],
        [InvestidaRaiz.Investida,InvestidaRaiz.Varredura,InvestidaRaiz.Esmagamento],
        [InvestidaRaiz.Raizes,InvestidaRaiz.Estilhacos,InvestidaRaiz.Investida]];
    private int proxima=-1,serie;
    private float avancou;
    internal static Cascardo Invocar(Ruinas mapa,int nivel,System.Collections.Generic.List<Cascardo> grupo)
    {
        int i=Array.FindIndex(mapa.Salas,s=>s.Tipo==TipoSala.Arena);
        var sala=mapa.Salas[i];
        var h=new Cascardo(sala.Centro,Vector3.UnitY){Chefe=true,Nome="Guardião das Raízes",
            Id=2*i+1,Nivel=nivel,Vizinhos=grupo,planta=mapa};
        h.Vida.AjustarMaxima(280+20*(nivel-1));
        h.Entrar(AcaoInseto.Recuperacao);
        return h;
    }

    // A coroa é vulnerável o tempo todo. O núcleo se abre ao recuperar.
    internal bool PontoFraco(Vector3 ponto)
    {
        if(!Chefe)return false;
        var d=ponto-Posicao;
        if(d.Z>=2.72f)return true;
        return NucleoExposto && d.Z is >=.75f and <=2.25f &&
            Vector3.Dot(Plano(d),Frente)>.3f;
    }
    private readonly Vector3[] brotos=new Vector3[7];
    internal Vector3 Raiz(int i)=>brotos[i];
    private void MarcarRaizes(Secoes m)
    {
        brotos[0]=Marca;
        int n=1;
        // Se uma direção cai no muro, escolher outra posição livre do mesmo painel.
        for(int camada=1;camada<=3 && n<TotalRaizes;camada++)
        for(int i=0;i<12 && n<TotalRaizes;i++)
        {
            float a=MathF.Atan2(Frente.Y,Frente.X)+i*MathF.Tau/(TotalRaizes-1)+camada*.28f;
            var p=Marca+new Vector3(MathF.Cos(a),MathF.Sin(a),0)*(camada*4.25f);
            if(!NaArena(p) || m.Ler((int)p.X,(int)p.Y,(int)p.Z)!=0)continue;
            bool livre=true;
            for(int j=0;j<n;j++)if(Vector3.DistanceSquared(p,brotos[j])<12)livre=false;
            if(livre)brotos[n++]=p;
        }
        // Junto às quinas, completar o padrão para o interior da arena.
        for(int i=0;i<8 && n<TotalRaizes;i++)
        {
            var p=planta!.Salas[Id/2].Centro+new Vector3(MathF.Cos(i*MathF.PI/4),MathF.Sin(i*MathF.PI/4),0)*6;
            bool livre=true;
            for(int j=0;j<n;j++)if(Vector3.DistanceSquared(p,brotos[j])<12)livre=false;
            if(livre)brotos[n++]=p;
        }
        while(n<TotalRaizes)brotos[n++]=Marca;
    }
    internal Vector3 Estilhaco(int i)
    {
        float a=i*.38f;
        return Frente*MathF.Cos(a)+new Vector3(-Frente.Y,Frente.X,0)*MathF.Sin(a);
    }
    internal int Pares=>Furioso?3:2;
    internal bool NaArena(Vector3 p)=>planta!.Local(p)==Id/2;
    private bool AndarChefe(Secoes m,Vector3 p,Vector3 jogador)
    {
        if(Vector3.DistanceSquared(Plano(p-jogador),Vector3.Zero)<1.45f*1.45f)return false;
        if(!CaminhoChefe(m,p))return false;
        Posicao=p;
        return true;
    }
    private bool CaminhoChefe(Secoes m,Vector3 p)
    {
        for(int x=(int)(p.X-1);x<=p.X+1;x++)
        for(int y=(int)(p.Y-1);y<=p.Y+1;y++)
            if(m.Ler(x,y,(int)p.Z+1)!=0 || !NaArena(new(x+.5f,y+.5f,p.Z)))return false;
        return true;
    }
    private bool CombaterRaiz(Secoes m,Vector3 jogador,float dt,bool livre,bool oculto)
    {
        var d=Plano(jogador-Posicao);
        float r=d.Length();
        var olho=Posicao+Vector3.UnitZ*1.4f;
        bool visao=Interacao.CaminhoLivre(m,olho,jogador+Vector3.UnitZ);
        if(Acao==AcaoInseto.Recuperacao)
        {
            if(Tempo>=PausaRaiz)Entrar(AcaoInseto.Perseguicao);
            return false;
        }
        if(Acao==AcaoInseto.Perseguicao)
        {
            if(oculto || !visao || r<.01f)return false;
            Frente=d/r;
            if(!livre)return false;
            if(Elo==0)
            {
                if(proxima<0)proxima=r>7?1:0;
                serie=proxima;
                if(serie==0 && r>4 && Tempo<.52f &&
                   AndarChefe(m,Posicao+Frente*dt*(Furioso?10.5f:8),jogador))return false;
                if(serie==0 && r>7)serie=1;
                proxima=(serie+1)%series.Length;
            }
            AcaoRaiz=series[serie][Elo];
            Marca=new(jogador.X,jogador.Y,Posicao.Z);
            if(AcaoRaiz==InvestidaRaiz.Raizes)MarcarRaizes(m);
            PartidaCarga=Posicao;
            avancou=0;
            AlcanceCarga=Furioso?20:16;
            if(AcaoRaiz==InvestidaRaiz.Investida)
            {
                float livreAte=0;
                for(float passo=.25f;passo<=AlcanceCarga;passo+=.25f)
                {
                    if(!CaminhoChefe(m,Posicao+Frente*passo))break;
                    livreAte=passo;
                }
                AlcanceCarga=livreAte;
            }
            Entrar(AcaoInseto.Preparo);
            return false;
        }
        if(Acao==AcaoInseto.Preparo)
        {
            if(Tempo>=AvisoRaiz)Entrar(AcaoInseto.Golpe);
            return false;
        }
        if(Tempo>=JanelaRaiz)
        {
            Elo=(Elo+1)%TotalCombo;
            Entrar(AcaoInseto.Recuperacao);
            return false;
        }
        if(atingiu || !visao)return false;
        switch(AcaoRaiz)
        {
            case InvestidaRaiz.Investida:
                float ate=Math.Min(AlcanceCarga,Tempo*(Furioso?25:21));
                while(avancou<ate)
                {
                    float passo=Math.Min(ate,avancou+.2f);
                    if(!AndarChefe(m,PartidaCarga+Frente*passo,jogador))break;
                    avancou=passo;
                    if(Plano(jogador-Posicao).LengthSquared()<=RaioCarga*RaioCarga)break;
                }
                atingiu=Plano(jogador-Posicao).LengthSquared()<=RaioCarga*RaioCarga;
                break;
            case InvestidaRaiz.Ruptura:
                atingiu=Math.Abs(r-Onda)<.5f && jogador.Z-Posicao.Z<.55f;
                break;
            case InvestidaRaiz.Varredura:atingiu=r<=Varredura;break;
            case InvestidaRaiz.Esmagamento:atingiu=Plano(jogador-Marca).Length()<=Esmagamento;break;
            case InvestidaRaiz.Raizes:
                for(int i=0;i<TotalRaizes;i++)atingiu|=Plano(jogador-Raiz(i)).Length()<=RaioRaiz;
                break;
            case InvestidaRaiz.Estilhacos:
                for(int i=-Pares;i<=Pares;i++)
                {
                    var linha=Estilhaco(i);
                    float t=Vector3.Dot(d,linha);
                    atingiu|=t>=0 && t<=Voo+.35f && t>=Voo-32*dt-.35f && (d-linha*t).Length()<=LarguraEstilhaco;
                }
                break;
        }
        return atingiu;
    }
}
