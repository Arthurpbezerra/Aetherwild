using System;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private readonly Vida vidaJogador=new(Vida.MaximaJogador),vidaTreino=new(90);
    private float rearme,semDano,curando;
    private Cascardo? hostil;
    private CascardoVisual? carapaca;
    private Label? painelVida;
    private int LadoEncontro=>Semente%2==0?1:-1;

    private V AlvoProximo(V p)=>hostil is {Vida.Vivo:true} h &&
        V.DistanceSquared(p,h.Posicao)<V.DistanceSquared(p,alvoTreino)?h.Posicao:alvoTreino;

    private void PrepararEncontro(Partida? salva)
    {
        if(vila==null || boneco==null)return;
        var posto=vila.Ponto(13*LadoEncontro,0);
        Jogador.Hostil=hostil=new Cascardo(posto,vila.Ponto(14*LadoEncontro,0)-posto);
        vidaJogador.Restaurar(salva?.VidaJogador??Vida.MaximaJogador);
        hostil.Repor(salva?.VidaCascardo??Cascardo.Maxima,Jogador.Posicao);
        carapaca=new CascardoVisual();
        AddChild(carapaca.Raiz);
        painelVida=new Label{Position=new(16,290),MouseFilter=Control.MouseFilterEnum.Ignore};
        painelVida.AddThemeConstantOverride("outline_size",5);
        camada.AddChild(painelVida);
        ExibirEncontro();
    }

    private void IrAoEncontro()
    {
        if(vila==null || hostil==null)return;
        var (x,y)=vila.Celula(7*LadoEncontro,0);
        terceira=true;
        Posicionar(x,y,Mathf.Atan2(-LadoEncontro*vila.Dy,-LadoEncontro*vila.Dx),manterArma:true);
        if(Distancia)pitch=-.27f;
        hostil.Repor(hostil.Vida.Vivo?hostil.Vida.Atual:Cascardo.Maxima,Jogador.Posicao);
        if(!CorpoACorpo && !Distancia)
        {
            Equipamento.Inicial(Classe.Aventureiro).Vestir(Personagem);
            emprestada=true;
            IluminarFigura(Personagem.Raiz);
        }
        Mostrar(-1);
    }

    private void AvancarEncontro(float dt)
    {
        if(hostil==null)return;
        if(rearme>0 && (rearme-=dt)<=0)
        {
            vidaTreino.Restaurar(90);
            ultimoTotal=-1;
        }
        semDano+=dt;
        var anterior=hostil.Acao;
        bool contato=hostil.Avancar(Mundo,Jogador.Posicao,dt);
        if(hostil.Acao!=anterior && hostil.Acao==AcaoInseto.Preparo)SomDe(Som.Alerta);
        if(hostil.Acao!=anterior && hostil.Acao==AcaoInseto.Golpe)SomDe(Som.Corte,.9f);
        if(contato && !esquiva.Protegido)
        {
            if(Personagem.Guarda && Combo.Frontal(hostil.Posicao-Jogador.Posicao,Personagem.Raiz.Rotation.Y-Mathf.Pi))
            {
                Resposta(Som.Defesa,Jogador.Posicao+V.UnitZ+-hostil.Frente*.6f,.65f);
                AvisoPartida("Bloqueio frontal");
                return;
            }
            semDano=curando=0;
            float antes=vidaJogador.Atual;
            bool morreu=vidaJogador.Ferir(BalanceamentoCombate.DanoCascardo);
            Resposta(Som.Acerto,Jogador.Posicao+V.UnitZ,.85f,"Você",antes-vidaJogador.Atual);
            if(morreu)
            {
                terceira=true;
                Reiniciar();
                Mostrar(-1);
                vidaJogador.Restaurar(Vida.MaximaJogador);
                hostil.Repor(hostil.Vida.Atual,Jogador.Posicao);
                resumoCorte="";
                AvisoPartida("Você renasceu no início. Seus itens foram preservados.");
            }
        }
        else if(semDano>=6 && vidaJogador.Atual<Vida.MaximaJogador &&
                (!hostil.Vida.Vivo || V.DistanceSquared(Jogador.Posicao,hostil.Posicao)>64))
        {
            curando+=dt;
            if(curando>=1){vidaJogador.Curar(10);curando-=1;}
        }
    }

    private void ExibirEncontro()
    {
        if(hostil==null || painelVida==null || carapaca==null)return;
        var p=hostil.Posicao;
        carapaca.Raiz.Visible=vista<0 && Mundo.Residente((int)p.X,(int)p.Y) &&
            (hostil.Vida.Vivo || hostil.Tempo<.5f);
        if(carapaca.Raiz.Visible)carapaca.Posar(hostil,ComEfeito);
        painelVida.Visible=PodeExaminar && menuGrafico is not {Visible:true};
        if(!painelVida.Visible)return;
        bool ferido=semDano<.4f && vidaJogador.Atual<Vida.MaximaJogador;
        bool perto=V.DistanceSquared(p,Jogador.Posicao)<(Distancia?1600:144);
        string estado=hostil.Acao switch
        {
            AcaoInseto.Preparo=>"Preparando investida! Afaste-se",
            AcaoInseto.Golpe=>"Investida",
            AcaoInseto.Recuperacao=>"Recuperando",
            AcaoInseto.Perseguicao=>"Perseguindo",
            AcaoInseto.Retorno=>"Voltando",
            _=>"Patrulha"
        };
        string info=!hostil.Vida.Vivo?"Cascardo derrotado  ·  U  Repetir":
            perto?$"Cascardo {hostil.Vida.Exibida}/90  ·  {estado}":"U  Enfrentar Cascardo";
        painelVida.Modulate=ferido?new Color("FF7062"):
            perto && hostil.Acao==AcaoInseto.Preparo?new Color("FFD05C"):Colors.White;
        string texto=$"Vida {vidaJogador.Exibida}/{Vida.MaximaJogador}  ·  {info}\n{EstadoDefesa()}   ·   L  Efeitos {efeitos}";
        if(painelVida.Text!=texto)painelVida.Text=texto;
    }
}
