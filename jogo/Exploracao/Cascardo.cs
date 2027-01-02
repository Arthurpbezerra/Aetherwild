using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

internal enum Casco { Folha, Corredor, Couracado }
internal enum AcaoInseto { Patrulha, Perseguicao, Preparo, Golpe, Recuperacao, Retorno, Derrotado }

internal sealed partial class Cascardo
{
    internal Casco Variante {get;init;}
    private readonly string? nome;
    internal string Nome {get=>nome??(Variante switch {
        Casco.Corredor=>"Cascardo Corredor",Casco.Couracado=>"Cascardo Couraçado",_=>"Cascardo"});init=>nome=value;}
    internal float Antecipacao=>Variante switch {Casco.Corredor=>.38f,Casco.Couracado=>.62f,_=>Aviso};
    private float CorridaInseto=>Variante switch {Casco.Corredor=>9f,Casco.Couracado=>6.2f,_=>7.5f};
    private float AlcanceCargaInseto=>Variante switch {Casco.Corredor=>5.6f,Casco.Couracado=>5.45f,_=>5.3f};
    private const float LimiteCacada=28, Lembranca=3.5f;
    private float ritmoInseto;
    private bool cargaInterrompida;
    internal int Nivel {get;init;}=1;
    internal Vector3 Posto=>origem;
    internal int Id {get;init;}=-1;
    internal System.Collections.Generic.List<Cascardo>? Vizinhos {get;init;}
    internal const float Maxima=90f;
    internal const float Aviso=.46f, Janela=.24f;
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
        memoria=0;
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
            proxima=2;
            Elo=0;
            Entrar(AcaoInseto.Recuperacao);
        }
    }

    private void Entrar(AcaoInseto acao)
    {
        Acao=acao;
        ritmoInseto=0;
        cargaInterrompida=false;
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
        float afastamento=Vector3.DistanceSquared(origem,jogador);
        if(afastamento>(Id>=0?42*42:144))
        {
            if(Posicao!=origem || Acao!=AcaoInseto.Patrulha)Repor(Vida.Atual,jogador);
            return false;
        }
        if(!mundo.Residente((int)Posicao.X,(int)Posicao.Y) || Id<0 && !Brumelo.Livre(mundo,Posicao))return false;
        var delta=jogador-Posicao;
        // Detecção curta, perseguição mais longa. Na arena conservar a faixa de treino.
        bool emCaca=Acao is not (AcaoInseto.Patrulha or AcaoInseto.Retorno);
        bool perto=Id<0?afastamento<=36:emCaca
            ?afastamento<=LimiteCacada*LimiteCacada && delta.LengthSquared()<=22*22
            :afastamento<=121;
        bool ve=!oculto && perto && Math.Abs(delta.Z)<(Id>=0 && emCaca?4f:1.35f) &&
            Interacao.CaminhoLivre(mundo,Posicao+Vector3.UnitZ,jogador+Vector3.UnitZ);
        if(ve && Id>=0){ultimo=jogador;memoria=Lembranca;}
        else memoria=Math.Max(0,memoria-dt);
        bool contatoVertical=Math.Abs(delta.Z)<1.35f;
        delta.Z=0;
        float distancia=delta.Length();
        var rumo=distancia>.001f?delta/distancia:Frente;
        switch(Acao)
        {
            case AcaoInseto.Preparo:
                if(Tempo>=Antecipacao)Entrar(AcaoInseto.Golpe);
                break;
            case AcaoInseto.Golpe:
                // Percurso em subpassos, sem redirecionar após o aviso ou atravessar obstáculos.
                float trecho=AlcanceCargaInseto*Math.Clamp(Janela-Tempo+dt,0,dt)/Janela;
                bool contato=false;
                while(trecho>0 && !cargaInterrompida)
                {
                    float passo=Math.Min(.09f,trecho);
                    var direcao=Frente;
                    cargaInterrompida=!Mover(mundo,Posicao+direcao,jogador,passo);
                    Frente=direcao;
                    trecho-=passo;
                    var alvo=jogador-Posicao;
                    alvo.Z=0;
                    float frente=Vector3.Dot(alvo,Frente);
                    float largura=Variante==Casco.Couracado?1.02f:.82f;
                    if(ve && contatoVertical && frente>=0 && frente<=1.45f && alvo.LengthSquared()-frente*frente<=largura*largura &&
                       Interacao.CaminhoLivre(mundo,Posicao+Vector3.UnitZ,jogador+Vector3.UnitZ))
                        contato=cargaInterrompida=true;
                }
                if(Tempo>=Janela || cargaInterrompida)Entrar(AcaoInseto.Recuperacao);
                return contato;
            case AcaoInseto.Recuperacao:
                if(Tempo>=(Variante switch {Casco.Corredor=>.49f,Casco.Couracado=>.88f,_=>.65f}))
                    Entrar(ve || memoria>0?AcaoInseto.Perseguicao:AcaoInseto.Retorno);
                break;
            case AcaoInseto.Perseguicao:
                if(!ve)
                {
                    if(memoria<=0)Entrar(AcaoInseto.Retorno);
                    else if(Vector3.DistanceSquared(Posicao,ultimo)>1)
                        for(float falta=CorridaInseto*dt;falta>0;falta-=.09f)
                            if(!Mover(mundo,ultimo,jogador,Math.Min(falta,.09f)))break;
                    break;
                }
                Frente=rumo;
                if(atacar && contatoVertical && distancia<=(Variante==Casco.Corredor?3.1f:2.25f))
                    Entrar(AcaoInseto.Preparo);
                else if(distancia>1.25f)
                {
                    ritmoInseto=Math.Min(CorridaInseto,ritmoInseto+dt*36);
                    for(float falta=ritmoInseto*dt;falta>0;falta-=.09f)
                        if(!Mover(mundo,jogador,jogador,Math.Min(falta,.09f)))break;
                }
                break;
            case AcaoInseto.Retorno:
                if(Vector3.DistanceSquared(Posicao,origem)<.01f)Entrar(AcaoInseto.Patrulha);
                else if(ve)Entrar(AcaoInseto.Perseguicao);
                else if(Id>=0 && Tempo>12 && afastamento>30*30)Repor(Vida.Atual,jogador);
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
        if(Id>=0 ? offset.LengthSquared()>LimiteCacada*LimiteCacada :
           Math.Abs(Vector3.Dot(offset,eixo))>5.4f || Math.Abs(offset.X*eixo.Y-offset.Y*eixo.X)>2.7f)return false;
        if(Id<0)
        {
            if(!Brumelo.Livre(mundo,p))return false;
        }
        else
        {
            // A carga não sobe nem desce degraus. A marcha aceita um bloco de desnível.
            if(!Piso(mundo,ref p) || Acao==AcaoInseto.Golpe && p.Z!=Posicao.Z)return false;
            for(int x=(int)(p.X-.42f);x<=p.X+.42f;x++)
            for(int y=(int)(p.Y-.42f);y<=p.Y+.42f;y++)
            {
                int z=(int)p.Z;
                if(!mundo.Residente(x,y) || mundo.Ler(x,y,z+1)!=0 ||
                    !Liquido.Bloqueia(mundo.Ler(x,y,z-1)) && !Liquido.Bloqueia(mundo.Ler(x,y,z-2)))return false;
            }
        }
        if(Vector3.DistanceSquared(p,jogador)<.94f)return false;
        if(Vizinhos!=null)foreach(var outro in Vizinhos)
            if(outro!=this && outro.Vida.Vivo && Vector3.DistanceSquared(p,outro.Posicao)<1.65f &&
                Vector3.DistanceSquared(p,outro.Posicao)<Vector3.DistanceSquared(Posicao,outro.Posicao))return false;
        Posicao=p;
        return true;
    }
}
