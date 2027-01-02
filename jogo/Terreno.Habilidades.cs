using System;
using System.Collections.Generic;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private static readonly StringName[] comandos=["habilidade_1","habilidade_2","habilidade_especial"];
    private readonly Habilidades habilidades=new();
    private readonly Label informeMagia=new(){HorizontalAlignment=HorizontalAlignment.Center,
        MouseFilter=Control.MouseFilterEnum.Ignore};
    private float tempoInforme,gesto,soltura,fimGesto;
    private bool aguardaSolo;
    private Habilidade? animando;
    // Saves de exploração livre anteriores ao Aventureiro também usam o arsenal de teste.
    private bool EmprestimoLivre=>emprestada && Armas.AventureiroVersatil && ClasseInicial==null && Personagem.Arma!=null;
    private bool PodeAtingirHostis=>EmprestimoLivre || ClasseInicial!=null || !emprestada && Equipado.HasValue || arena!=MundoAberto;
    private Classe? ClasseAtiva
    {
        get
        {
            if(UsaPerfil && ClasseInicial!=null)return ClasseInicial;
            if(!emprestada)return Armas.ClasseDe(ClasseInicial,Equipado?.Direita,Equipado?.Esquerda==ItemInicial.Escudo);
            if(!EmprestimoLivre && ClasseInicial==null && arena==MundoAberto && V.DistanceSquared(Jogador.Posicao,alvoTreino)>=32*32)return null;
            return Armas.ClasseDe(ClasseInicial,Personagem.Arma,Personagem.Escudo);
        }
    }
    private V FrenteArte=>new(-MathF.Sin(yaw),MathF.Cos(yaw),0);
    private static bool MiraNecessaria(Arte a)=>a is Arte.Fogo or Arte.Meteoro or Arte.Chuva or Arte.Perfurante or Arte.Leque;
    private void InformarMagia(string texto)
    {
        informeMagia.Text=texto;
        tempoInforme=1.6f;
        barras.QueueRedraw();
    }

    private bool ComandarHabilidade(InputEvent e)
    {
        if(e is not (InputEventKey or InputEventMouseButton) || !e.IsPressed() || e.IsEcho())return false;
        if(e is InputEventKey {Keycode:Key.Key1 or Key.Key2 or Key.Key3,AltPressed:true})return false;
        for(int i=0;i<comandos.Length;i++)
        {
            if(!e.IsActionPressed(comandos[i],false))continue;
            if(Habilidade.Buscar(ClasseAtiva,i) is not {} h)InformarMagia(UsaPerfil?"Equipe uma arma na mochila (I)":"Equipe uma arma pela mochila ou teste em T");
            else
            {
                string erro=ConferirMagia(h,false,out _,out _);
                if(erro!="")InformarMagia(erro);
                else if(habilidades.Preparar(h))
                {
                    if(corte.EmCurso)corte.Cancelar();
                    combo.Limpar();
                    Personagem.Ligacao=default;
                    ataqueNaSaida=segurandoAtaque;
                    Personagem.Guarda=false;
                    animando=h;
                    gesto=0;
                    aguardaSolo=h.Tipo==Arte.Sismo && !Jogador.NoChao;
                    soltura=h.Tipo switch {
                        Arte.Salto or Arte.Teleporte when !Jogador.NoChao=>.025f,Arte.Rapido=>.085f,Arte.Teleporte or Arte.Avanco=>.12f,
                        Arte.Fogo=>.36f,Arte.Meteoro=>.50f,Arte.Chuva=>.38f,
                        Arte.Sismo=>.3f,_=>.21f};
                    fimGesto=soltura+(h.Tipo switch {
                        Arte.Rapido=>.09f,Arte.Fogo=>.48f,Arte.Tormenta or Arte.Danca=>.78f,
                        Arte.Salto=>.55f,_=>.32f});
                    Personagem.GolpeEsquerdo=false;
                    Personagem.TempoCorte=Personagem.TempoTiro=-1;
                    Personagem.ArteAtiva=null;
                    continuacao=null;
                    tempoVisual=0;
                    InformarMagia($"{h.Nome}   ·   Grau {h.Grau(progressao.Nivel)}");
                }
            }
            return true;
        }
        return false;
    }

    private string ConferirMagia(Habilidade h,bool soltar,out V inicio,out V alvo)
    {
        inicio=Jogador.Posicao+V.UnitZ*1.1f;
        alvo=inicio;
        var classe=ClasseAtiva;
        bool livre=combateAtivo && vidaJogador.Vivo && PodeExaminar && !esquiva.Ativa &&
            !Jogador.Nadando && Personagem.Natacao.Peso==0 && (!corte.EmCurso ||
                (h.Tipo is Arte.Rapido or Arte.Giro && corte.Tempo>=corte.Ritmo.Inicio)) && !disparo.Ativo &&
            (soltar || animando==null) && viagem==null;
        string Validar(float d,bool linha)=>habilidades.Validar(h,classe,progressao.Nivel,Personagem.Arma,
            livre,recursos,d,linha,Personagem.Escudo);
        string erro=Validar(0,true);
        if(erro!="")return erro;
        if(h.Tipo==Arte.Cura && vidaJogador.Atual>=vidaJogador.Maxima)return "Vida cheia";
        if(h.Tipo is Arte.Avanco or Arte.Salto or Arte.Teleporte)
        {
            if(h.Tipo==Arte.Salto && danoPouso>0)return "Aguarde a aterrissagem";
            if(!Jogador.NoChao)return h.Tipo is Arte.Salto or Arte.Teleporte?"":"Use a partir do chão";
            if(h.Tipo==Arte.Avanco){alvo=Jogador.Posicao+FrenteArte*h.Alcance;return "";}
            if(h.Tipo==Arte.Teleporte)return "";
            if(Jogador.PlanejarArte(h.Tipo,FrenteArte,h.Alcance,out alvo))return "";
            alvo=Jogador.Posicao;
            return Jogador.TrechoLivre(alvo+V.UnitZ*2.5f)?"":"Teto baixo demais";
        }
        if(!MiraNecessaria(h.Tipo))return "";
        if(Personagem.Tiro==null)return "Arma incompatível";
        if(!soltar)return "";
        var olho=Simular(camera.Position);
        var raio=Simular(camera.ProjectRayNormal(CentroMira()));
        var peito=inicio;
        var contato=Projetil.Rastrear(Mundo,olho,olho+raio*(h.Alcance+V.Distance(olho,peito)),
            alvoTreino,inimigos,out alvo,out _);
        var delta=alvo-peito;
        if(V.Dot(delta,raio)<.1f)alvo=peito+raio*h.Alcance;
        else if(delta.Length()>h.Alcance)alvo=peito+V.Normalize(delta)*h.Alcance;
        if(h.Tipo is Arte.Meteoro or Arte.Chuva)
        {
            // A mira livre escolhe o terreno mesmo sem alvo. Nunca lança além da primeira parede.
            delta=alvo-peito;
            if(Interacao.Primeiro(Mundo,peito,V.Normalize(delta),delta.Length(),true,true) is {} trava)
                alvo=trava.Ponto-V.Normalize(delta)*.12f;
            if(contato is ContatoTiro.Livre or ContatoTiro.Parede)
            {
                if(Interacao.Primeiro(Mundo,alvo+V.UnitZ*.1f,-V.UnitZ,48,true,true) is {} chao)
                    alvo=chao.Ponto+V.UnitZ*.3f;
            }
            return "";
        }
        inicio=h.Tipo==Arte.Fogo?Simular(Personagem.EmpunhaduraE.GlobalPosition)+V.UnitZ*.16f:
            Simular(Personagem.Tiro.Origem);
        if(Projetil.Rastrear(Mundo,peito,inicio,alvoTreino,inimigos,out _,out _)!=ContatoTiro.Livre ||
           V.Dot(alvo-inicio,raio)<=.01f)inicio=peito;
        return "";
    }

    private Node3D? esferaPreparo;
    private Arte? continuacao;
    private float tempoVisual;

    private void EncerrarGesto(bool manterPose=false)
    {
        if(animando==null && continuacao==null)return;
        if(esferaPreparo!=null)esferaPreparo.Hide();
        habilidades.Interromper();
        continuacao=manterPose?animando?.Tipo:null;
        animando=null;
        if(continuacao==null)
        {
            Personagem.ArteAtiva=null;
            Personagem.Reaplicar();
        }
    }

    // A janela de controle termina independentemente da duração dos efeitos.
    private bool PosarArte(Arte tipo,float preparo,float retorno)
    {
        float voo=0;
        switch(tipo)
        {
            case Arte.Tormenta: retorno=(tempoVisual-4*GestoArte.IntervaloTormenta)/.22f;break;
            case Arte.Danca: retorno=(tempoVisual-6*GestoArte.IntervaloDanca)/.15f;break;
            case Arte.Avanco: retorno=(tempoVisual-.29f)/.14f;break;
            case Arte.Salto:
                if(viagem!=null)voo=viagem.Tempo/viagem.Duracao;
                else if(danoPouso>0)voo=Mathf.Clamp((10.5f-Jogador.Vertical)/21,0,.96f);
                else if(habilidades.Preparo==null)voo=1;
                if(voo<1)tempoPouso=tempoVisual;
                retorno=(tempoVisual-tempoPouso)/.2f;
                break;
        }
        float angulo=Mathf.Clamp(Mathf.Asin(camera.ProjectRayNormal(CentroMira()).Y),-.85f,.85f);
        Personagem.ArteAtiva=GestoArte.Amostrar(tipo,preparo,tempoVisual,Mathf.Clamp(retorno,0,1),
            angulo,Personagem.CompensacaoPunho,voo);
        Personagem.Reaplicar();
        return retorno<1;
    }
    private float tempoPouso;

    private void AvancarArtes(float dt)
    {
        habilidades.Avancar(dt);
        AtualizarArtes(dt);
        if(continuacao is {} arte)
        {
            tempoVisual+=dt;
            if(corte.EmCurso || disparo.Ativo || esquiva.Ativa || Personagem.Guarda || !PosarArte(arte,1,1))
                EncerrarGesto();
        }
        if(animando is not {} h)return;
        if(habilidades.Preparo==null)tempoVisual+=dt;
        gesto+=dt*RitmoEquipado;
        if(h.Tipo==Arte.Sismo && habilidades.Preparo!=null)
        {
            if(!Jogador.NoChao)
            {
                aguardaSolo=true;
                gesto=Math.Min(gesto,soltura*.8f);
            }
            else if(aguardaSolo)gesto=soltura;
        }
        float preparo=Math.Min(1,gesto/soltura);
        float retorno=Math.Max(0,(gesto-soltura)/(fimGesto-soltura));
        float giro=h.Tipo==Arte.Giro?Mathf.Tau*Mathf.SmoothStep(0,1,Mathf.Clamp((gesto-soltura+.1f)/.36f,0,1)):0;
        Personagem.Raiz.Rotation=new(0,yaw+Mathf.Pi+giro,0);
        bool continuar=PosarArte(h.Tipo,preparo,retorno);
        if(h.Tipo==Arte.Fogo && ComEfeito && habilidades.Preparo!=null)
        {
            if(esferaPreparo==null)
            {
                esferaPreparo=TiroVisual.Criar(false,1);
                AddChild(esferaPreparo);
            }
            esferaPreparo.Visible=preparo<1;
            esferaPreparo.GlobalPosition=Personagem.EmpunhaduraE.GlobalPosition+Vector3.Up*.16f;
            esferaPreparo.Scale=Vector3.One*(.1f+preparo);
            esferaPreparo.Rotation=new(preparo*3,preparo*6,0);
        }
        if(gesto>=soltura && habilidades.Preparo!=null)
        {
            string erro=ConferirMagia(h,true,out var inicio,out var alvo);
            if(erro!=""){InformarMagia(erro);EncerrarGesto();return;}
            if(habilidades.Executar(recursos,()=>AplicarArte(h,inicio,alvo)))
                InformarMagia($"{h.Nome}   ·   -{h.Mana} mana");
            else InformarMagia("Ação interrompida");
        }
        // Permite emendar o básico após a soltura, sem encurtar deslocamentos ou séries.
        bool emendar=segurandoAtaque && habilidades.Preparo==null && viagem==null &&
            (h.Tipo==Arte.Rapido || Distancia && gesto>=soltura+.16f);
        if(gesto>=fimGesto || emendar)
        {
            EncerrarGesto(continuar);
            if(ataqueNaSaida && segurandoAtaque)ComandarAtaque(false);
        }
    }
}
