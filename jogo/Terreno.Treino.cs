using System;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Cubetuzas.Voxels;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private readonly CorteEspada corte=new();
    private readonly Combo combo=new();
    private bool manual;
    private bool CorpoACorpo=>Personagem.Arma is ItemInicial.Espada or ItemInicial.Adaga or ItemInicial.Machado;
    private Armas ArmaAtiva=>emprestada?Armas.Neutras:Bolsa.PerfilArmas;
    private float RitmoEquipado=>ArmaAtiva.Ritmo(atributos.Ritmo);
    private AcertoArma RolarArma(float dano,bool basico=false)=>emprestada?
        new(dano,false,Lenda.Nenhuma):ArmaAtiva.Resolver(dano,Random.Shared.NextSingle(),Random.Shared.NextSingle(),basico);

    // Efeitos derivados vão direto ao dano, sem gerar outra rolagem ou outro gatilho.
    private void AcertarBasico(Cascardo? alvo,V ponto)
    {
        var golpe=RolarArma(Personagem.Perfil.Dano*MultiplicadorFisico,true);
        Acertar(alvo==null?ContatoTiro.Boneco:ContatoTiro.Cascardo,golpe.Dano,ponto,PesoArma,
            hostil:alvo,critico:golpe.Critico);
        if(golpe.Efeito==Lenda.Seiva && alvo!=null && arena==MundoAberto)
        {
            vidaJogador.Curar(2);
            Rastro(Arte.Cura,Jogador.Posicao,.7f,.32f);
        }
        if(golpe.Efeito==Lenda.Folego && alvo is {Vida.Vivo:false})
            recursos.RecuperarLenda(15,0);
        if(golpe.Efeito==Lenda.Abalo && golpe.Critico)
            Impactar(Arte.Sismo,ponto,golpe.Dano*.35f,2.5f);
    }

    private float MultiplicadorFisico=>atributos.Fisico*habilidades.Multiplicador;

    private void AtualizarGuarda()
    {
        bool ativa=animando==null && Personagem.Escudo && !esquiva.Ativa && !corte.EmCurso && !Jogador.Nadando &&
            Personagem.Natacao.Peso==0 && Input.IsMouseButtonPressed(MouseButton.Right);
        if(ativa==Personagem.Guarda)return;
        Personagem.Guarda=ativa;
        if(ativa){combo.Limpar();Personagem.Ligacao=default;resumoCorte="";}
        ultimaFase="guarda";
    }
    private PainelGolpes? painelGolpes;
    private bool EditandoGolpe=>painelGolpes?.Aberto==true;

    private void AlternarAjustes()
    {
        if(painelGolpes==null)return;
        PararCorte();
        salto=false;
        painelGolpes.Painel.Visible=!EditandoGolpe;
        if(EditandoGolpe)PosicionarAjustes();
        Capturar(!EditandoGolpe);
    }

    private void PosicionarAjustes()
    {
        if(painelGolpes==null)return;
        var janela=GetViewport().GetVisibleRect().Size;
        var painel=painelGolpes.Painel;
        var tam=painel.GetCombinedMinimumSize();
        float escala=Math.Min(1,Math.Min(janela.X/(tam.X+32),janela.Y/(tam.Y+32)));
        painel.Size=tam;
        painel.Scale=Vector2.One*escala;
        painel.Position=new Vector2(janela.X-(tam.X+16)*escala,(janela.Y-tam.Y*escala)/2);
    }
    private bool combateAtivo;
    private Node3D? boneco;
    private Label? painelTreino;
    private StandardMaterial3D? tecidoAlvo;
    private V alvoTreino,origemCorte;
    private bool emprestada;
    private string leituraMira="";

    private void DefinirAssistencia(Assistencia nivel)
    {
        assistencia=nivel;
        leituraMira=resumoCorte="";
        ultimaFase="alteração de mira";
    }

    private void AlternarAssistencia()
    {
        DefinirAssistencia((Assistencia)(((int)assistencia+1)%modosMira.Length));
        if(!GravarGraficos(ValoresGraficos()))AvisoPartida("Ajuste de mira apenas nesta sessão.");
    }

    private int acertos,ultimoTotal=-1;
    private Assistencia ultimaMira;
    private bool ultimoEmprestimo;
    private string ultimaFase="";
    private float direcaoCorte,impacto;
    private string resumoCorte="";

    private void PrepararTreino()
    {
        if(vila==null || Automatico || FiguraAnterior || compararPassadas ||
           Array.Exists(OS.GetCmdlineUserArgs(),x=>x.StartsWith("--validar-") && x!="--validar-44" || x=="--teste"))return;
        combateAtivo=true;
        if(UsaPerfil)
        {
            // O mesmo sentinela usado pelas ruínas deixa o alvo fora do mundo.
            alvoTreino=new(-500,-500,0);
            return;
        }
        alvoTreino=vila.Ponto(3,0);
        Jogador.Boneco=alvoTreino;
        boneco=new Node3D{Name="BonecoDeTreino",Position=MalhaGodot.World(alvoTreino),
            Rotation=new Vector3(0,Mathf.Atan2(-vila.Dx,vila.Dy),0)};
        AddChild(boneco);
        var madeira=new StandardMaterial3D{AlbedoColor=new Color("78452A")};
        var palha=new StandardMaterial3D{AlbedoColor=new Color("F1B953")};
        tecidoAlvo=new StandardMaterial3D{AlbedoColor=new Color("BE4330")};
        void Bloco(Vector3 centro,Vector3 tamanho,Material material)
        {
            boneco.AddChild(new MeshInstance3D{Position=centro,Mesh=new BoxMesh{Size=tamanho},MaterialOverride=material});
        }
        Bloco(new(0,.09f,0),new(.74f,.18f,.74f),madeira);
        Bloco(new(0,.39f,0),new(.27f,.62f,.27f),madeira);
        Bloco(new(0,1.10f,0),new(.74f,.94f,.74f),palha);
        Bloco(new(0,1.1f,0),new(.78f,.61f,.78f),tecidoAlvo);
        Bloco(new(0,1.1f,.4f),new(.41f,.41f,.04f),palha);
        Bloco(new(0,1.1f,.43f),new(.21f,.21f,.04f),tecidoAlvo);
        Bloco(new(0,1.8f,0),new(.46f,.46f,.46f),palha);
        Bloco(new(0,1.85f,0),new(.48f,.13f,.48f),tecidoAlvo);
        foreach(int lado in new[]{-1,1})
        {
            Bloco(new(lado*.56f,1.39f,0),new(.38f,.19f,.2f),madeira);
            Bloco(new(lado*.13f,1.85f,.25f),new(.08f,.08f,.04f),madeira);
        }
        painelTreino=new Label{Position=new(16,132),MouseFilter=Control.MouseFilterEnum.Ignore};
        painelTreino.AddThemeConstantOverride("outline_size",5);
        painelTreino.AddThemeColorOverride("font_color",new Color("FFE195"));
        camada.AddChild(painelTreino);
        painelGolpes=new PainelGolpes(()=>{ultimaFase="ajuste";resumoCorte="";},AlternarAjustes);
        camada.AddChild(painelGolpes.Painel);
        GetViewport().SizeChanged+=PosicionarAjustes;
        PosicionarAjustes();
        AtualizarTreino(0);
    }

    private void IrAoTreino()
    {
        if(boneco==null || vila==null)return;
        var (x,y)=vila.Celula(3,Distancia?-8:Personagem.ModeloTeste?.Grande==true?-3:-1);
        Posicionar(x,y,Mathf.Atan2(-vila.Dx,vila.Dy),manterArma:true);
        if(!CorpoACorpo && !Distancia)
        {
            Equipamento.Inicial(Classe.Aventureiro).Vestir(Personagem);
            emprestada=true;
        }
        terceira=true;
        pitch=Distancia?-.16f:-.94f;
        leituraMira="";
        ultimaFase="treino";
        IluminarFigura(Personagem.Raiz);
        Mostrar(-1);
        resumoCorte="";
        acertos=0;
    }

    private void DevolverEquipamento()
    {
        if(!emprestada)return;
        emprestada=false;
        Bolsa.Vestir(Personagem);
        IluminarFigura(Personagem.Raiz);
    }

    private void IniciarCorte()
    {
        if(animando!=null || esquiva.Ativa || !combateAtivo || !CorpoACorpo || Personagem.Arma is not {} arma || Jogador.Nadando ||
           Personagem.Natacao.Peso>0 || !combo.Solicitar(corte,arma,Personagem.Escudo,
               Personagem.Dupla,painelGolpes?.Ajuste??AjusteGolpe.Padrao,manual && arma==ItemInicial.Espada,RitmoEquipado))return;
        Personagem.Guarda=false;
        Personagem.GolpeEsquerdo=combo.Esquerda;
        tocouParede=false;
        Personagem.RitmoGolpe=corte.Ritmo;
        origemCorte=Jogador.Posicao;
        var alvo=AlvoProximo(origemCorte);
        var d=alvo-origemCorte;
        bool livre=d.LengthSquared()<16 && Mundo.Residente((int)alvo.X,(int)alvo.Y) &&
            Interacao.CaminhoLivre(Mundo,origemCorte+V.UnitZ,alvo+V.UnitZ);
        var miraGolpe=MiraTreino.Calcular(assistencia,yaw+Mathf.Pi,d,livre);
        direcaoCorte=miraGolpe.Rumo;
        leituraMira=d.LengthSquared()>64?"":$"Desvio do golpe  {miraGolpe.Erro:0.#}° → {miraGolpe.Restante:0.#}°   {miraGolpe.Motivo}";
        ultimaFase="início";
    }

    private void PararCorte(bool preservarRepeticao=false)
    {
        EncerrarGesto();
        combo.Limpar();
        Personagem.Ligacao=default;
        if(!preservarRepeticao)segurandoAtaque=ataqueNaSaida=false;
        trilha?.Limpar();
        if(!corte.EmCurso && !Personagem.Guarda && !disparo.Ativo)return;
        disparo.Cancelar();
        Personagem.TempoTiro=-1;
        Personagem.Guarda=false;
        corte.Cancelar();
        Personagem.TempoCorte=-1;
        Personagem.Reaplicar();
    }

    private bool Parede(int x,int y,int z)=>!Mundo.Residente(x,y) || Liquido.Bloqueia(Mundo.Ler(x,y,z));

    private void AnimarJogador(V anterior,float dt,float intensidade)
    {
        if(Jogador.Nadando)
        {
            PararCorte();
            ultimaFase="água";
        }
        // Subdividir apenas a animação do golpe. A física do jogador já avançou uma vez.
        int passos=corte.EmCurso?Math.Clamp((int)MathF.Ceiling(12*dt/(corte.Ritmo.Fim-corte.Ritmo.Inicio)),1,32):1;
        var de=anterior;
        for(int i=1;i<=passos;i++)
        {
            var ate=V.Lerp(anterior,Jogador.Posicao,(float)i/passos);
            bool golpe=corte.EmCurso;
            float antes=corte.Tempo;
            var fio=golpe?Personagem.Fio():default;
            if(golpe)corte.Avancar(dt/passos);
            bool repetir=segurandoAtaque && !(manual && Personagem.Arma==ItemInicial.Espada);
            if(golpe || !repetir && !combo.Pendente)
                combo.Animar(corte.Ritmo,golpe?corte.Tempo:-1,dt/passos,repetir);
            Personagem.Ligacao=combo.Ligacao;
            Personagem.TempoCorte=corte.EmCurso?corte.Tempo:-1;
            Personagem.Raiz.Position=MalhaGodot.World(ate);
            Personagem.Avancar(ate-de,Jogador.NoChao,dt/passos,intensidade,Jogador.Nadando,Jogador.Vertical,
                Personagem.Guarda?yaw+Mathf.Pi:golpe && corte.Tempo<corte.Ritmo.Fim?direcaoCorte:null);
            if(golpe)
            {
                var atual=Personagem.Fio();
                bool ativo=corte.Tempo>=corte.Ritmo.Inicio && antes<corte.Ritmo.Fim;
                if(ativo && ComEfeito)
                {
                    float inicio=Math.Max(antes,corte.Ritmo.Inicio), fim=Math.Min(corte.Tempo,corte.Ritmo.Fim);
                    float intervalo=Math.Max(.000001f,corte.Tempo-antes);
                    trilha?.Amostrar(fio.Ate(atual,(inicio-antes)/intervalo),inicio);
                    trilha?.Amostrar(fio.Ate(atual,(fim-antes)/intervalo),fim);
                }
                else trilha?.Limpar();
                if(ativo)
                {
                    var arma=Personagem.Arma;
                    bool unica=arma==ItemInicial.Adaga;
                    float menor=float.PositiveInfinity;
                    Cascardo? escolhido=null;
                    V ponto=default;
                    void Testar(V pes,Cascardo? alvo)
                    {
                        if(V.DistanceSquared(pes,ate)>=16 ||
                           !corte.Atingir(antes,fio,atual,de+V.UnitZ,ate+V.UnitZ,pes,Parede,
                               alvo!=null,alvo?.Id??-100,arma,unica,alvo))return;
                        if(!unica)
                        {
                            AcertarBasico(alvo,corte.Contato);
                            return;
                        }
                        float distancia=V.DistanceSquared(pes,ate);
                        if(distancia<menor)(menor,escolhido,ponto)=(distancia,alvo,corte.Contato);
                    }
                    if(vidaTreino.Vivo)Testar(alvoTreino,null);
                    foreach(var h in inimigos)if(h.Vida.Vivo)Testar(h.Posicao,h);
                    if(float.IsFinite(menor) && corte.Registrar(escolhido?.Id??-100,true))
                        AcertarBasico(escolhido,ponto);
                }
                if(ativo && ComEfeito && !tocouParede && !corte.Acertou)
                {
                    var d=atual.Ponta-atual.Base;
                    if(d.LengthSquared()>.00001f && Interacao.Primeiro(Mundo,atual.Base,V.Normalize(d),d.Length(),true) is {} parede)
                    {
                        tocouParede=true;
                        Resposta(Som.Pedra,parede.Ponto,.4f);
                    }
                }
                // Só ao fechar a janela sabemos que a lâmina passou no ar.
                if(antes<corte.Ritmo.Fim && corte.Tempo>=corte.Ritmo.Fim && !tocouParede && !corte.Acertou)
                    SomDe(Som.Vento,PesoArma);
                if(!corte.EmCurso)
                    resumoCorte=$"{(corte.Acertou?"Acerto":"Erro")}   ·   deslocamento {V.Distance(origemCorte,ate):0.00} bl";
            }
            de=ate;
        }
        if(!corte.EmCurso && combo.Atualizar(dt))IniciarCorte();
    }

    private void AtualizarTreino(float dt)
    {
        if(combateAtivo && (!PodeExaminar || EditandoGolpe || menuGrafico is {Visible:true}))PararCorte();
        if(boneco==null || painelTreino==null)return;
        boneco.Visible=!DentroRuina && vista<0 && Mundo.Residente((int)alvoTreino.X,(int)alvoTreino.Y);
        painelTreino.Visible=atalhos && PodeExaminar && menuGrafico is not {Visible:true} && !Jogador.Nadando;
        if(impacto>0)
        {
            impacto=Math.Max(0,impacto-dt);
            tecidoAlvo!.AlbedoColor=ComEfeito && impacto>0?new Color("FFF8CA"):new Color("BE4330");
        }
        if(!painelTreino.Visible)return;
        if(!AtalhosDeTeste)
        {
            string ajudaTreino=$"T  Treino   ·   X  Arsenal   ·   Clique  Atacar   ·   Y  Mira {assistencia}";
            if(V.DistanceSquared(Jogador.Posicao,alvoTreino)<32*32)
                ajudaTreino+=$"\nAlvo {vidaTreino.Exibida}/90   ·   Acertos {acertos}";
            if(painelTreino.Text!=ajudaTreino)painelTreino.Text=ajudaTreino;
            return;
        }
        string texto="T  Treino   ·   9  Arsenal   ·   Z  Ajustes";
        if(Personagem.PerfilTiro is {} perfil)
        {
            string fase=!disparo.Ativo?"Pronto":disparo.Tempo<perfil.Preparo?"Preparando":
                disparo.Tempo<perfil.Soltura?"Mirando":"Recuperação";
            if(ArcoEquipado && disparo.Ativo && disparo.Tempo<perfil.Soltura)
                fase=$"Carga {disparo.Carga:0%}";
            string comando=ArcoEquipado?"Solte para disparar   ·   Direito  Zoom":"Segure para repetir";
            texto=$"{Personagem.ModeloTeste?.Nome??Personagem.Arma.ToString()}   ·   9  Arsenal   ·   {comando}   ·   {fase}\n"+
                  $"Alcance {perfil.Alcance} bl   ·   Alvo {vidaTreino.Exibida}/90   ·   Acertos {acertos}";
        }
        else if(CorpoACorpo)
        {
            string fase=Personagem.Guarda?"Guarda frontal":corte.EmCurso?
                $"{combo.Etapa} · {(Personagem.Dupla?"2 mãos":combo.Esquerda?"E":"D")} · {corte.Ritmo.Fase(corte.Tempo)}{(combo.Pendente?" +":"")}":resumoCorte;
            if(assistencia==ultimaMira && emprestada==ultimoEmprestimo && fase==ultimaFase &&
                acertos==ultimoTotal && painelTreino.Text!=texto)return;
            (ultimaMira,ultimoEmprestimo,ultimaFase,ultimoTotal)=(assistencia,emprestada,fase,acertos);
            string nome=Personagem.ModeloTeste?.Nome??Personagem.EspadaAtiva?.Titulo??(Personagem.Arma==ItemInicial.Adaga?"Adagas":"Machado");
            string modo=Personagem.EspadaAtiva==null?"Combo":manual?$"0  Manual · Z  {painelGolpes!.Nome}":"0  Combo";
            texto=$"{nome}   ·   9  Arsenal   ·   Clique  Atacar{(Personagem.Escudo?"   ·   Direito  Guarda":"")}   ·   Y  Mira {assistencia}\n"+
                  $"{modo}   ·   Z  {Math.Clamp(painelGolpes!.Ajuste.AttackSpeed*RitmoEquipado,.5f,3f):0.00}×   ·   Alvo {vidaTreino.Exibida}/90   ·   Acertos {acertos}   ·   {fase}\n"+
                  leituraMira;
        }
        if(painelTreino.Text!=texto)painelTreino.Text=texto;
    }
}
