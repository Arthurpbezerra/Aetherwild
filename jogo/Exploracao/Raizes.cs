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
    internal float PausaRaiz=>Furioso?.82f:1.22f;
    internal float Onda=>Tempo*(Furioso?11:9);
    internal float AlcanceCarga {get;private set;}
    internal float AvisoRaiz=>(AcaoRaiz switch {
        InvestidaRaiz.Ruptura=>1.18f, InvestidaRaiz.Raizes=>1.08f,
        InvestidaRaiz.Varredura=>.94f,InvestidaRaiz.Investida=>.88f,_=>.98f})*(Furioso?.85f:1);
    internal float JanelaRaiz=>AcaoRaiz switch {
        InvestidaRaiz.Investida=>.65f,InvestidaRaiz.Ruptura=>Furioso?1.65f:2f,_=>.38f};
    internal string Instrucao=>AcaoRaiz switch {
        InvestidaRaiz.Esmagamento=>"Esmagamento · saia da marca",
        InvestidaRaiz.Varredura=>"Varredura · recue",
        InvestidaRaiz.Investida=>"Investida · desvie de lado",
        InvestidaRaiz.Raizes=>"Raízes · saia dos círculos",
        InvestidaRaiz.Ruptura=>"Ruptura · pule a onda",
        _=>"Estilhaços · entre nas brechas"};
    // Cada padrão reserva uma investida e uma resposta de área contra o recuo.
    private static readonly InvestidaRaiz[] longe=[
        InvestidaRaiz.Investida,InvestidaRaiz.Raizes,InvestidaRaiz.Estilhacos,
        InvestidaRaiz.Investida,InvestidaRaiz.Ruptura,InvestidaRaiz.Raizes];
    private int proxima;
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
        return Acao==AcaoInseto.Recuperacao && d.Z is >=.75f and <=2.25f &&
            Vector3.Dot(Plano(d),Frente)>.3f;
    }
    internal Vector3 Raiz(int i)=>Marca+(i==0?Vector3.Zero:
        new Vector3(-Frente.Y,Frente.X,0)*(i==1?3:-3));
    internal Vector3 Estilhaco(int i)
    {
        float a=i*.52f;
        return Frente*MathF.Cos(a)+new Vector3(-Frente.Y,Frente.X,0)*MathF.Sin(a);
    }
    internal int Pares=>Furioso?2:1;
    internal bool NaArena(Vector3 p)=>planta!.Local(p)==Id/2;
    private bool AndarChefe(Secoes m,Vector3 p,Vector3 jogador)
    {
        if(Vector3.DistanceSquared(Plano(p-jogador),Vector3.Zero)<1.45f*1.45f)return false;
        for(int x=(int)(p.X-1);x<=p.X+1;x++)
        for(int y=(int)(p.Y-1);y<=p.Y+1;y++)
            if(m.Ler(x,y,(int)p.Z+1)!=0 || !NaArena(new(x+.5f,y+.5f,p.Z)))return false;
        Posicao=p;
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
            int fase=proxima%6;
            if(r>3.3f && fase is 0 or 1 or 3 &&
                Tempo<(Furioso?.52f:.78f) && AndarChefe(m,Posicao+Frente*dt*(Furioso?7.4f:5.9f),jogador))
                return false;
            bool afastado=r>3.3f;
            var escolhido=afastado?longe[fase]:(InvestidaRaiz)fase;
            // Atravessar o limiar entre golpes não deve repetir a mesma ameaça.
            if(proxima>0 && escolhido==AcaoRaiz)
            {
                fase=(fase+1)%6;
                escolhido=afastado?longe[fase]:(InvestidaRaiz)fase;
            }
            AcaoRaiz=escolhido;
            proxima=fase+1;
            Marca=new(jogador.X,jogador.Y,Posicao.Z);
            avancou=0;
            AlcanceCarga=Math.Min(Furioso?12:10,r+2);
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
            Entrar(AcaoInseto.Recuperacao);
            return false;
        }
        if(atingiu || !visao)return false;
        switch(AcaoRaiz)
        {
            case InvestidaRaiz.Investida:
                float passo=Math.Min(AlcanceCarga-avancou,dt*(Furioso?20:16));
                if(passo>0 && AndarChefe(m,Posicao+Frente*passo,jogador))avancou+=passo;
                else avancou=AlcanceCarga;
                atingiu=Plano(jogador-Posicao).LengthSquared()<1.9f*1.9f;
                break;
            case InvestidaRaiz.Ruptura:
                atingiu=Math.Abs(r-Onda)<.5f && jogador.Z-Posicao.Z<.55f;
                break;
            case InvestidaRaiz.Varredura:atingiu=r<=4.3f;break;
            case InvestidaRaiz.Esmagamento:atingiu=Plano(jogador-Marca).Length()<2.45f;break;
            case InvestidaRaiz.Raizes:
                for(int i=0;i<3;i++)atingiu|=Plano(jogador-Raiz(i)).Length()<1.35f;
                break;
            case InvestidaRaiz.Estilhacos:
                for(int i=-Pares;i<=Pares;i++)
                {
                    var linha=Estilhaco(i);
                    float t=Vector3.Dot(d,linha);
                    atingiu|=t is >=0 and <=17 && (d-linha*t).Length()<.55f;
                }
                break;
        }
        return atingiu;
    }
}
