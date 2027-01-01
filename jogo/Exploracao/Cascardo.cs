using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

internal enum AcaoInseto { Patrulha, Perseguicao, Preparo, Golpe, Recuperacao, Retorno, Derrotado }

internal sealed partial class Cascardo
{
    internal string Nome {get;init;}="Cascardo";
    internal int Nivel {get;init;}=1;
    internal Vector3 Posto=>origem;
    internal int Id {get;init;}=-1;
    internal System.Collections.Generic.List<Cascardo>? Vizinhos {get;init;}
    internal const float Maxima=90f;
    internal const float Aviso=.78f, Janela=.18f;
    internal readonly Vida Vida=new(Maxima);
    internal Vector3 Posicao {get;private set;}
    internal Vector3 Frente {get;private set;}
    internal AcaoInseto Acao {get;private set;}
    internal float Tempo {get;private set;}
    internal float Impacto {get;private set;}
    private readonly Vector3 origem,eixo;
    private int sentido=1;
    private bool atingiu;

    internal Cascardo(Vector3 posto,Vector3 rua)
    {
        origem=Posicao=posto;
        eixo=Frente=rua;
    }

    internal void Repor(float vida,Vector3 jogador)
    {
        Vida.Restaurar(vida);
        Posicao=Vector3.DistanceSquared(origem,jogador)<1 ? origem+eixo*2 : origem;
        Impacto=0;
        Entrar(Vida.Vivo?AcaoInseto.Patrulha:AcaoInseto.Derrotado);
        if(!Vida.Vivo)Tempo=1;
    }

    internal void Receber(float dano)
    {
        if(!Vida.Vivo)return;
        Impacto=.16f;
        if(Vida.Ferir(dano))Entrar(AcaoInseto.Derrotado);
        else if(Chefe && !Furioso && Vida.Fracao<.5f)
        {
            Furioso=true;
            proxima=4;
            Entrar(AcaoInseto.Recuperacao);
        }
    }

    private void Entrar(AcaoInseto acao)
    {
        Acao=acao;
        proximaBusca=0;
        desvio=default;
        Tempo=0;
        atingiu=false;
    }

    internal bool Avancar(Secoes mundo,Vector3 jogador,float dt,bool atacar=true,bool oculto=false)
    {
        Tempo+=dt;
        Impacto=Math.Max(0,Impacto-dt);
        if(!Vida.Vivo)return false;
        if(Chefe)return CombaterRaiz(mundo,jogador,dt,atacar,oculto);
        if(Guardiao)return Vigiar(mundo,jogador,dt,atacar,oculto);
        if(Vector3.DistanceSquared(origem,jogador)>144)
        {
            if(Posicao!=origem || Acao!=AcaoInseto.Patrulha)Repor(Vida.Atual,jogador);
            return false;
        }
        if(!Brumelo.Livre(mundo,Posicao))return false;
        var delta=jogador-Posicao;
        bool perto=Vector3.DistanceSquared(origem,jogador)<=36 && Math.Abs(delta.Z)<1.35f;
        bool ve=!oculto && perto && Interacao.CaminhoLivre(mundo,Posicao+Vector3.UnitZ,jogador+Vector3.UnitZ);
        delta.Z=0;
        float distancia=delta.Length();
        var rumo=distancia>.001f?delta/distancia:Frente;
        switch(Acao)
        {
            case AcaoInseto.Preparo:
                if(Tempo>=Aviso)Entrar(AcaoInseto.Golpe);
                break;
            case AcaoInseto.Golpe:
                if(Tempo>=Janela)Entrar(AcaoInseto.Recuperacao);
                else if(!atingiu && ve && distancia<=2.05f && Vector3.Dot(Frente,rumo)>.62f)
                {
                    atingiu=true;
                    return true;
                }
                break;
            case AcaoInseto.Recuperacao:
                if(Tempo>=1.1f)Entrar(ve?AcaoInseto.Perseguicao:AcaoInseto.Retorno);
                break;
            case AcaoInseto.Perseguicao:
                if(!ve){Entrar(AcaoInseto.Retorno);break;}
                Frente=rumo;
                if(distancia<=1.55f){if(atacar)Entrar(AcaoInseto.Preparo);}
                else if(!Mover(mundo,jogador,jogador,3.2f*dt))Entrar(AcaoInseto.Retorno);
                break;
            case AcaoInseto.Retorno:
                if(Vector3.DistanceSquared(Posicao,origem)<.01f)Entrar(AcaoInseto.Patrulha);
                else if(ve && distancia<1.6f)Entrar(AcaoInseto.Perseguicao);
                else Mover(mundo,origem,jogador,2.6f*dt);
                break;
            case AcaoInseto.Patrulha:
                if(ve){Entrar(AcaoInseto.Perseguicao);break;}
                var destino=origem+sentido*eixo;
                if(Vector3.DistanceSquared(Posicao,destino)<.01f || !Mover(mundo,destino,jogador,dt))
                    sentido=-sentido;
                break;
        }
        return false;
    }

    // Mesmas restrições da patrulha. Preservar a direção da investida já anunciada.
    internal void Recuar(Secoes mundo,Vector3 jogador,float peso)
    {
        if(Guardiao)return;
        var frente=Frente;
        var destino=Posicao+(Posicao-jogador);
        for(float falta=.28f*peso;falta>0;falta-=.06f)
            if(!Mover(mundo,destino,jogador,Math.Min(.06f,falta)))break;
        Frente=frente;
    }

    private bool Mover(Secoes mundo,Vector3 destino,Vector3 jogador,float passo)
    {
        var d=destino-Posicao;
        d.Z=0;
        if(d.LengthSquared()<.0001f)return false;
        Frente=Vector3.Normalize(d);
        var p=Posicao+Frente*Math.Min(d.Length(),Math.Min(.10f,passo));
        // Faixa livre entre as casas. Não contornar paredes entrando em interiores.
        var offset=p-origem;
        if(Math.Abs(Vector3.Dot(offset,eixo))>5.4f ||
           Math.Abs(offset.X*eixo.Y-offset.Y*eixo.X)>2.7f ||
           Vector3.DistanceSquared(p,jogador)<.94f || !Brumelo.Livre(mundo,p))return false;
        if(Vizinhos!=null)foreach(var outro in Vizinhos)
            if(outro!=this && outro.Vida.Vivo && Vector3.DistanceSquared(p,outro.Posicao)<1.65f &&
                Vector3.DistanceSquared(p,outro.Posicao)<Vector3.DistanceSquared(Posicao,outro.Posicao))return false;
        Posicao=p;
        return true;
    }
}
