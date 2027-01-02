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

    private Label? painelVida;
    private int LadoEncontro=>Semente%2==0?1:-1;

    private V AlvoProximo(V p)
    {
        var h=MaisProximo(p,true);
        return h!=null && (!vidaTreino.Vivo || V.DistanceSquared(p,h.Posicao)<V.DistanceSquared(p,alvoTreino) ||
            !Interacao.CaminhoLivre(Mundo,p+V.UnitZ,alvoTreino+V.UnitZ))
            ?h.Posicao:alvoTreino;
    }

    private void PrepararEncontro(Partida? salva)
    {
        saque.Restaurar(salva?.Saques);
        progressao.Receber(salva?.Experiencia??0);
        investidos=salva?.Investidos??default;
        RecalcularAtributos();
        vidaJogador.Restaurar(salva?.VidaJogador??vidaJogador.Maxima);
        recursos.Restaurar(atributos,salva?.Reservas);
        if(vila==null || !combateAtivo)return;
        var posto=vila.Ponto(13*LadoEncontro,0);
        Jogador.Hostis=inimigos;
        hostil=new Cascardo(posto,vila.Ponto(14*LadoEncontro,0)-posto){Vizinhos=inimigos};
        if(salva?.Grupos is {} grupos)foreach(var g in grupos)
        {
            feridos[g.Id]=g.Vida;
            if(g.Vida==0)retornos[g.Id]=g.Restante??Progressao.Intervalo;
        }
        hostil.Repor(salva?.VidaCascardo??Cascardo.Maxima,Jogador.Posicao);

        painelVida=new Label{Position=new(16,290),MouseFilter=Control.MouseFilterEnum.Ignore};
        painelVida.AddThemeConstantOverride("outline_size",5);
        painelVida.AddThemeFontOverride("font",cedro);
        painelVida.AddThemeFontSizeOverride("font_size",20);
        camada.AddChild(painelVida);
        ExibirEncontro();
    }

    private void IrAoEncontro(int quantidade=-1)
    {
        if(vila==null || hostil==null)return;
        var (x,y)=vila.Celula(7*LadoEncontro,0);
        terceira=true;
        Posicionar(x,y,Mathf.Atan2(-LadoEncontro*vila.Dy,-LadoEncontro*vila.Dx),manterArma:true);
        if(Distancia)pitch=-.27f;
        arena=quantidade<0?TreinoIndividual:quantidade;
        if(quantidade<0)
        {
            hostil.Repor(hostil.Vida.Vivo?hostil.Vida.Atual:Cascardo.Maxima,Jogador.Posicao);
            inimigos.Add(hostil);
        }
        else for(int i=0;i<quantidade;i++)
        {
            var p=vila.Ponto((i==0?12:11)*LadoEncontro,i==0?0:i==1?-2:2);
            if(!Brumelo.Livre(Mundo,p))p=vila.Ponto((i==1?10:14)*LadoEncontro,0);
            if(Brumelo.Livre(Mundo,p))inimigos.Add(new Cascardo(p,vila.Ponto(14*LadoEncontro,0)-vila.Ponto(13*LadoEncontro,0))
                {Id=-2-i,Vizinhos=inimigos,Variante=(Casco)i});
        }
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
        if(!DentroRuina)AtualizarBandos(dt);
        intervaloAtaque-=dt;
        for(int i=0;i<inimigos.Count;i++)
            if(AvancarInimigo(inimigos[i],dt))return;
        if(semDano>=6 && vidaJogador.Atual<vidaJogador.Maxima &&
            (MaisProximo(Jogador.Posicao) is not {} perto || V.DistanceSquared(Jogador.Posicao,perto.Posicao)>64))
        {
            curando+=dt;
            if(curando>=1){vidaJogador.Curar(10);curando-=1;}
        }
    }

    private bool AvancarInimigo(Cascardo hostil,float dt)
    {
        var anterior=hostil.Acao;
        bool contato=hostil.Avancar(Mundo,Jogador.Posicao,dt,intervaloAtaque<=0,habilidades.Veu>0);
        if(contato || hostil.Acao is AcaoInseto.Perseguicao or AcaoInseto.Preparo or AcaoInseto.Golpe)
            recursos.Hostilidade();
        if(hostil.Acao!=anterior && hostil.Acao==AcaoInseto.Preparo)
        {
            intervaloAtaque=.36f;
            if(hostil.Guardiao)
            {
                int outros=0;
                foreach(var h in inimigos)
                    if(h!=hostil && h.Guardiao && h.Vida.Vivo &&
                        V.DistanceSquared(h.Posicao,Jogador.Posicao)<=12*12)outros++;
                intervaloAtaque=hostil.Preparo+hostil.DuracaoGolpe+.2f+.08f*Math.Min(2,outros);
            }
            SomDe(Som.Alerta);
        }
        if(hostil.Acao!=anterior && hostil.Acao==AcaoInseto.Golpe)SomDe(!hostil.Chefe?Som.Corte:hostil.AcaoRaiz switch {
            InvestidaRaiz.Varredura=>Som.Corte,InvestidaRaiz.Investida=>Som.Vento,
            InvestidaRaiz.Raizes=>Som.Pedra,InvestidaRaiz.Estilhacos=>Som.Magia,_=>Som.Abalo},.9f);
        if(contato && !esquiva.Protegido && habilidades.Barreira<=0)
        {
            if(Personagem.Guarda && Combo.Frontal(hostil.Posicao-Jogador.Posicao,Personagem.Raiz.Rotation.Y-Mathf.Pi))
            {
                Resposta(Som.Defesa,Jogador.Posicao+V.UnitZ-hostil.Frente*.6f,.65f);
                if(ArmaAtiva.Guarda)recursos.RecuperarLenda(0,6);
                AvisoPartida(ArmaAtiva.Guarda?"Guarda arcana":"Bloqueio frontal");
                return false;
            }
            semDano=curando=0;
            float antes=vidaJogador.Atual;
            bool morreu=vidaJogador.Ferir(BalanceamentoCombate.DanoRegional(hostil.Nivel)*hostil.Potencia*atributos.DanoRecebido);
            if(DentroRuina && antes>vidaJogador.Atual)acertosRuina++;
            Resposta(Som.Acerto,Jogador.Posicao+V.UnitZ,.85f,"Você",antes-vidaJogador.Atual);
            if(morreu)return Renascer();
        }
        return false;
    }

    private bool Renascer()
    {
        terceira=true;
        bool interna=DentroRuina;
        if(interna)RetornarAoSalao();
        else {Reiniciar();Mostrar(-1);}
        vidaJogador.Restaurar(vidaJogador.Maxima);
        recursos.Restaurar(atributos);
        resumoCorte="";
        AvisoPartida(interna?"Derrota · retorno à entrada. Tentativa preservada.":"Você renasceu no início. Seus itens foram preservados.");
        return true;
    }

    private void ExibirEncontro()
    {
        if(painelVida==null)return;
        PosarBandos();
        var alvo=MaisProximo(Jogador.Posicao);
        painelVida.Visible=PodeExaminar && menuGrafico is not {Visible:true};
        if(!painelVida.Visible)return;
        bool ferido=semDano<.4f && vidaJogador.Atual<vidaJogador.Maxima;
        bool perto=alvo!=null && V.DistanceSquared(alvo.Posicao,Jogador.Posicao)<(Distancia?1600:144);
        string estado=alvo?.Acao switch
        {
            AcaoInseto.Preparo=>"Preparando investida! Afaste-se",
            AcaoInseto.Golpe=>"Investida",
            AcaoInseto.Recuperacao=>"Recuperando",
            AcaoInseto.Perseguicao=>"Perseguindo",
            AcaoInseto.Retorno=>"Voltando",
            _=>"Patrulha"
        };
        string info=perto?$"{RotuloInimigo(alvo!)} {alvo!.Vida.Exibida}/{alvo.Vida.Maxima}  ·  {estado}":UsaPerfil?"Clique  Atacar   ·   1–3  Habilidades":AtalhosDeTeste?"U  Enfrentar Cascardo   ·   F7  Comparar":"U  Enfrentar Cascardo";
        var anunciando=inimigos.Find(h=>!h.Chefe && h.Acao==AcaoInseto.Preparo);
        bool alerta=anunciando!=null;
        painelVida.Modulate=ferido?new Color("FF7062"):
            alerta?new Color("FFD05C"):Colors.White;
        painelVida.Visible=atalhos || alerta;
        painelVida.Position=new(16,atalhos?250:14);
        string texto=atalhos?$"{info}\n{EstadoDefesa()}   ·   L  Efeitos {efeitos}":anunciando?.AvisoGolpe??"";
        if(painelVida.Text!=texto)painelVida.Text=texto;
    }
}
