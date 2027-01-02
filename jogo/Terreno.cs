using System;
using System.Diagnostics;
using System.Collections.Generic;
using Godot;
using Cubetuzas.WorldGen;
using Cubetuzas.Exploracao;
using Cubetuzas.Voxels;
using D = System.Numerics.Vector2;
using V = System.Numerics.Vector3;

public partial class Terreno : Node3D
{
    [Export] public bool AtalhosDeTeste { get; set; }
    [Export] public int Semente { get; set; } = 42;
    internal static readonly V[] Cores = [V.Zero, new(.31f,.32f,.42f), new(.76f,.48f,.30f),
        new(.10f,.39f,.38f), new(.12f,.48f,.40f), new(.17f,.56f,.40f),
        new(.27f,.63f,.41f), new(.40f,.70f,.42f), new(.56f,.77f,.42f),
        new(.72f,.82f,.47f), new(.86f,.86f,.54f), new(.99f,.90f,.64f), ..Arvore.Cores, ..Floresta.Cores,
        new(.65f,.53f,.32f),new(.81f,.72f,.48f),new(.83f,.74f,.56f),new(.04f,.53f,.69f), ..TerrenoContinental.Cores, ..Povoado.Cores];
    internal bool Historico { get; set; }
    internal TerrenoContinental? Continente { get; private set; }
    private readonly ShaderMaterial copas=new(), plantas=new();
    private readonly Camera3D camera = new() { Projection=Camera3D.ProjectionType.Orthogonal };
    private int vista;
    internal Secoes Mundo { get; private set; } = null!;
    internal Corpo Jogador { get; private set; } = null!;
    internal bool Mostruario { get; set; }
    internal bool FiguraAnterior { get; set; }
    internal bool Automatico { get; set; }
    internal Cubetuzas.Figuras.Aparencia? VisualInicial {get;set;}
    internal Cubetuzas.Figuras.Classe? ClasseInicial {get;set;}
    internal Cubetuzas.Figuras.Equipamento? Equipado=>Bolsa.Equipado;
    internal string NomeJogador {get;set;}="";
    internal Avatar Personagem { get; private set; } = null!;
    private bool terceira=true;
    private float yaw, pitch;
    private readonly Orbita orbita=new();
    private bool salto;
    private readonly Label ajuda = new();
    private MapaAventura? atlas;
    private readonly Cartografia carta=new();
    private Image? mapaBase;
    private void Cartografar()
    {
        if(expedicoes.Atual is {} planta)
        {
            expedicoes.Revelar(planta.Local(Jogador.Posicao));
            saloes!.GetNode<OmniLight3D>("Lanterna").Position=MalhaGodot.World(Jogador.Posicao+V.UnitZ*2);
            return;
        }
        if(vila==null || Continente==null || arena!=MundoAberto)return;
        if(carta.Visitar(Jogador.Posicao,vila.Ruinas) is {} r)
            AvisoPartida($"Descoberta · {r.Nome} · Nível recomendado {NivelRuina(r)}");
    }

    private int NivelRuina(Entrada r)=>Progressao.NivelRegional(
        r.Y/Escalas.Secao*Bandos.Setores+r.X/Escalas.Secao,
        new(Continente!.Inicio.X,Continente.Inicio.Y),Bandos.Dificuldade(r.Bioma));
    private readonly CanvasLayer camada=new();

    public override void _Ready()
    {
        AtalhosDeTeste = !UsaPerfil && (AtalhosDeTeste || Array.Exists(OS.GetCmdlineUserArgs(),
            a=>a=="--atalhos-teste" || a.StartsWith("--validar-",StringComparison.Ordinal)));
        RenderingServer.SetDefaultClearColor(new Color("152339"));
        AddChild(camera);
        camera.Environment=atmosfera;
        copas.Shader=plantas.Shader=GD.Load<Shader>("res://Vento.gdshader");
        plantas.SetShaderParameter("planta",true);
        agua.Shader=GD.Load<Shader>("res://Agua.gdshader");
        PrepararSol();
        PrepararContato();
        GetViewport().SizeChanged += Enquadrar;
        var salva=AbrirPartida();
        if(!UsaPerfil && salva==null && erroPartida==null && ClasseInicial==null && GetParent()==GetTree().Root &&
            OS.IsDebugBuild() && OS.GetCmdlineUserArgs().Length==0 && !Automatico && !Mostruario && !Historico &&
            Armas.AventureiroVersatil)
        {
            ClasseInicial=Cubetuzas.Figuras.Classe.Aventureiro;
            VisualInicial=Cubetuzas.Figuras.Aparencia.Modelos[0].Visual;
            NomeJogador="Aventureiro";
        }
        Construir();
        Personagem=new Avatar(FiguraAnterior,VisualInicial?.Montar(),luzVibrante);
        if(ClasseInicial is {} classe)
        {
            if(salva==null) Bolsa.Iniciar(classe);
            Bolsa.Vestir(Personagem);
        }
        else if(salva!=null)Bolsa.Vestir(Personagem);
        IluminarFigura(Personagem.Raiz);
        AddChild(Personagem.Raiz);
        AddChild(camada);
        PrepararVisao();
        PrepararInteracao();
        PrepararBolsa();
        PrepararMissao();
        PrepararHud();
        PrepararVila();
        camada.AddChild(ajuda);
        ajuda.Position = new Vector2(16,14);
        ajuda.AddThemeConstantOverride("outline_size",5);
        ajuda.AddThemeColorOverride("font_outline_color",new Color("142236"));
        Reiniciar();
        if(salva!=null) RestaurarPartida(salva);
        Mostrar(-1);
        var opcoes=OS.GetCmdlineUserArgs();
        if(luzVibrante)Previa(1);
        PrepararGraficos(opcoes);
        compararPassadas=Array.IndexOf(opcoes,"--validar-24x")>=0 || Array.IndexOf(opcoes,"--validar-24x.1")>=0;
        if(Array.IndexOf(opcoes,"--validar-24w")>=0 || Array.IndexOf(opcoes,"--validar-24x")>=0 || Array.IndexOf(opcoes,"--validar-24x.1")>=0)MedirPassada();
        if(Array.IndexOf(opcoes,"--validar-24u")>=0)ValidarTransicao();
        if(Array.IndexOf(opcoes,"--validar-24t")>=0)ValidarDetalhe();
        if(Array.IndexOf(opcoes,"--validar-24pq")>=0)ValidarPaisagem();
        if(Array.IndexOf(opcoes,"--validar-24n")>=0)ValidarGraficos();
        if(Array.IndexOf(opcoes,"--validar-24m")>=0) ValidarCor();
        if(Array.IndexOf(opcoes,"--validar-24l")>=0 || Array.IndexOf(opcoes,"--validar-24rs")>=0) ValidarHorizonte();
        if(Array.IndexOf(opcoes,"--validar-24j")>=0 || Array.IndexOf(opcoes,"--validar-24h")>=0 || Array.IndexOf(opcoes,"--validar-24i")>=0) CompararEstilos();
        if(Array.IndexOf(opcoes,"--validar-24g")>=0 || Array.IndexOf(opcoes,"--validar-24o")>=0)
        {
            if(Array.IndexOf(opcoes,"--vibrante")>=0)Previa(1);
            if(Array.IndexOf(opcoes,"--suave")>=0)Previa(2);
            PerfilVila();
        }
        PrepararTreino();
        PrepararEncontro(salva);
        carta.Restaurar(salva?.Mapa);
        Cartografar();
        if(combateAtivo)PrepararEfeitos();
        if(erroPartida!=null) AvisoPartida(erroPartida+" Arquivo preservado.");
        else if(Desenvolvedor) AvisoPartida("Treino   ·   F1 Ajuda   ·   T Alvo   ·   X Arsenal   ·   U Cascardo");
        else if(salva!=null) AvisoPartida("Partida carregada    ·    Semente "+Semente);
        RetomarRuina(salva?.Ruinas);
        if(UsaPerfil && salva==null && erroPartida==null)
        {
            primeiraGravacao=true;
            SalvarPartida();
        }
        if(Array.IndexOf(opcoes,"--validar-44")>=0)ValidarTravessia();
        if(Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-22")>=0 || Array.IndexOf(OS.GetCmdlineUserArgs(),"--gravar-23")>=0) ValidarAmizade();
        else if(Teste23) ValidarRetomada();
        if(Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-24")>=0 || Array.IndexOf(OS.GetCmdlineUserArgs(),"--retomar-24")>=0) ValidarVila(salva);
        if(Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-21")>=0) ValidarBrumelo();
        if(Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-19")>=0 || Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-20")>=0) ValidarInteracao();
        if(Continente!=null && Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-nado")>=0) ValidarNado();
        if(Continente!=null && Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-camera")>=0) ValidarCamera();
        if(Continente!=null && Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-locomocao")>=0) ValidarLocomocao();
        if(Continente!=null && Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-16c")>=0) ValidarContinente();
    }

    internal Fluxo Fluxo { get; private set; } = null!;
    private readonly Dictionary<Secao,MeshInstance3D> nos=new();
    private readonly StandardMaterial3D material=new() { VertexColorUseAsAlbedo=true,
        Roughness=1, SpecularMode=BaseMaterial3D.SpecularModeEnum.Disabled };
    internal readonly ShaderMaterial agua=new();
    // O céu não muda entre câmeras. Evita recriar as texturas de radiância a cada carga.
    private static readonly Sky Ceu=new() { SkyMaterial=new ShaderMaterial { Shader=GD.Load<Shader>("res://Ceu.gdshader") }};
    private readonly Godot.Environment atmosfera=new()
    {
        BackgroundMode=Godot.Environment.BGMode.Sky, Sky=Ceu,
        AmbientLightSource=Godot.Environment.AmbientSource.Color,
        AmbientLightColor=new Color("d8ebff"),AmbientLightEnergy=.68f,
        FogEnabled=true,FogDensity=.0035f,FogLightColor=new Color("bde2ed"),FogSkyAffect=.16f
    };
    public override void _ExitTree()
    {
        if(arquivoGrafico!=null)GetViewport().Msaa3D=aaInicial;
        FinalizarGravacao(true);
        // Desvincula os recursos exclusivos antes que a próxima câmera ocupe a janela.
        camera.Environment=null;
        ambienteRuina.Dispose();
        atmosfera.Dispose();
    }

    internal int Faces { get; private set; }
    internal int Instalados { get; private set; }
    internal double VegetacaoMs, DadosMs, MalhaMs, EnvioMs, MaiorEnvioMs;

    private Floresta? vegetacao;
    private void Construir()
    {
        Mundo=new Secoes();
        long inicioMapa=Stopwatch.GetTimestamp();
        if(!Mostruario && !Historico) Continente=new(Semente);
        double mapaMs=Stopwatch.GetElapsedTime(inicioMapa).TotalMilliseconds;
        if(Continente!=null)
        {
            var t=Stopwatch.GetTimestamp();
            vila=new Povoado(Continente,Semente);
            GD.Print($"Povoado {vila.Nome} praça={vila.Ponto(0,0)} direção={vila.Dx},{vila.Dy} planejamento={Stopwatch.GetElapsedTime(t).TotalMilliseconds:F2} ms");
        }
        if(Continente!=null) vegetacao=new Floresta(Semente,continente:Continente){Vila=vila};
        Fluxo=Continente!=null ? new Fluxo(Semente,Cores,vegetacao){Fonte=vila} : Mostruario ? new Fluxo(Semente,Cores,null,Arvore.Demonstracao(Semente))
            : new Fluxo(Semente,Cores,new Floresta(Semente,true));
        PrepararHorizonte();
        var (x,y)=Continente?.Inicio ?? (75,40);
        Fluxo.Planejar(new V(x+.5f,y+.5f,0),Remover);
        Fluxo.Inicializar(Instalar);
        GD.Print(FormattableString.Invariant($"seed={Semente} sections={Mundo.Quantidade} faces={Faces} mapa={mapaMs:F3} fill={DadosMs-VegetacaoMs:F3} vegetacao={VegetacaoMs:F3} mesh={MalhaMs:F3} upload={EnvioMs:F3} ms"));
        MaiorEnvioMs=0;
    }

    private void Remover(Chunk c)
    {
        focoVista=Vector2.Inf;
        var visual=TransferirParaVista(c);
        if(visual==null)
        {
            MarcarJanela(c,false);
            RemoverObjetos(c);
        }
        for (int z=0;z<Escalas.Altura/Escalas.Secao;z++)
        {
            var s=new Secao(c.X,c.Y,z);
            Mundo.Remover(s);
            if (!nos.Remove(s,out var node)) continue;
            var mesh=(ArrayMesh)node.Mesh;
            for(int i=0;i<mesh.GetSurfaceCount();i++) Faces-=mesh.SurfaceGetArrayIndexLen(i)/6;
            if(visual!=null)
            {
                node.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
                node.Reparent(visual,false);
            }
            else
            {
                node.Free();
                mesh.Dispose();
            }
        }
    }

    private double envioObjetosMs,maiorEnvioObjetosMs;
    private MeshInstance3D MalhaSecao(Secao s,Malha m,Malha l,byte[]? vento)
    {
        var mesh=new ArrayMesh();
        if(m.Faces>0)
        {
            MalhaGodot.Adicionar(mesh,m,vento);
            mesh.SurfaceSetMaterial(0,vento==null?material:copas);
        }
        if(l.Faces>0)
        {
            MalhaGodot.Adicionar(mesh,l);
            mesh.SurfaceSetMaterial(mesh.GetSurfaceCount()-1,agua);
        }
        var node=new MeshInstance3D { Mesh=mesh,ExtraCullMargin=vento==null?0:.08f,
            Position=MalhaGodot.World(new V(s.X,s.Y,s.Z)*Escalas.Secao) };
        return node;
    }

    private void Instalar(Resultado resultado)
    {
        long t=Stopwatch.GetTimestamp();
        focoVista=Vector2.Inf;
        RecuperarMalhas(resultado.Chave);
        MarcarJanela(resultado.Chave,true);
        foreach (var (s,g,m,l,vento) in resultado.Partes)
        {
            Mundo.Instalar(s,g);
            if (m.Faces+l.Faces==0) continue;
            if(!nos.ContainsKey(s))
            {
                var node=MalhaSecao(s,m,l,vento);
                nos.Add(s,node);
                AddChild(node);
            }
            Faces+=m.Faces+l.Faces;
        }
        if(vila!=null)
        {
            long inicioObjetos=Stopwatch.GetTimestamp();
            InstalarObjetos(resultado.Chave,resultado.Modelos);
            double custo=Stopwatch.GetElapsedTime(inicioObjetos).TotalMilliseconds;
            envioObjetosMs+=custo;
            maiorEnvioObjetosMs=Math.Max(maiorEnvioObjetosMs,custo);
        }
        Instalados++;
        DadosMs+=resultado.DadosMs;
        VegetacaoMs+=resultado.VegetacaoMs;
        MalhaMs+=resultado.MalhaMs;
        double ms=Stopwatch.GetElapsedTime(t).TotalMilliseconds;
        EnvioMs+=ms;
        MaiorEnvioMs=Math.Max(MaiorEnvioMs,ms);
    }

    public override void _Process(double delta)
    {
        if(amostrandoVila)MedirAmostraVila();
        if(DentroRuina)
        {
            picoRuina=Math.Max(picoRuina,delta*1000);
            if(PodeExaminar)segundosRuina+=delta;
        }
        if(confirmarRuina!=null && (Time.GetTicksMsec()>limiteRuina || Portal()!=confirmarRuina))
        {
            confirmarRuina=null;
            duracao=0;
        }
        if (!DentroRuina && Fluxo.Pendentes>0) Fluxo.Processar(Instalar);
        FinalizarGravacao();
        if(!DentroRuina)AtualizarVila((float)delta);
        AtualizarTreino((float)delta);
        ulong marca=quadrosBando>=0?Time.GetTicksUsec():0;
        ExibirEncontro();
        figuraChefe?.Posar(chefe!);
        if(quadrosBando>=0)
        {
            ulong agora=Time.GetTicksUsec();
            posesUs+=agora-marca;
            marca=agora;
        }
        ExibirEfeitos((float)delta);
        if(quadrosBando>=0)efeitosUs+=Time.GetTicksUsec()-marca;
        MedirBandos();
        AtualizarDiagnostico();
        if(!DentroRuina)AtualizarHorizonte();
        AtualizarContato();
        AtualizarMissao((float)delta);
        AtualizarInteracao((float)delta);
        AtualizarPortais();
        AtualizarSaque((float)delta);
        AtualizarHud();
    }

    internal void Mostrar(int index)
    {
        vista=index;
        atmosfera.FogEnabled=vista<0;
        if(horizonte!=null)
        {
            horizonte.Visible=!DentroRuina && vista<0;
            paisagem.Visible=!DentroRuina && vista<0;
            camera.Far=vista<0?alcancesVista[vistaAtual]+8:4000;
        }
        Personagem.Raiz.Visible=vista>=0 || terceira;
        salto=false;
        ajuda.Visible=!Automatico;
        camera.Projection=vista<0 ? Camera3D.ProjectionType.Perspective : Camera3D.ProjectionType.Orthogonal;
        if (vista<0) AtualizarCamera();
        else Enquadrar();
        AtualizarVisao(0,true);
        if (!Automatico) Capturar(vista<0);
    }

    private void Capturar(bool ativo)
    {
        Input.MouseMode=ativo ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
        AtualizarAjuda();
    }

    private void AtualizarAjuda()
    {
        bool ativo=Input.MouseMode==Input.MouseModeEnum.Captured;
        ajuda.Text=vista>=0 ? "Alt + 1–3  Vistas     4  Explorar" :
            ativo && Jogador.Nadando ? "WASD  Nadar   Shift  Acelerar   Espaço  Subir / sair   Ctrl  Mergulhar   M  Mapa" :
            ativo ? "WASD  Andar   Shift  Correr   Espaço  Pular   E  Usar   I  Mochila   C  Personagem   P  Salvar   V  Câmera   1–3  Habilidades   M  Mapa   F3  Gráficos   Esc  Cursor" :
            "Clique para explorar    ·    Passe o cursor sobre a barra de XP";
    }

    internal void Reiniciar(bool margem=false)
    {
        int x=margem ? Lago.X : 75,y=margem ? Lago.Y+10 : 40;
        if(Continente!=null) (x,y)=margem ? Continente.Costa : Continente.Inicio;
        Posicionar(x,y,margem ? Mathf.Pi : Mathf.Pi/2);
    }

    private void Posicionar(int x,int y,float angulo,bool manterArma=false)
    {
        Fluxo.Planejar(new V(x+.5f,y+.5f,0),Remover);
        Fluxo.Inicializar(Instalar);
        int z=Escalas.Altura-1;
        if(vila!=null) z=vila.Amostrar(x,y).Topo;
        else while (z>0 && !Liquido.Solido(Mundo.Ler(x,y,z))) z--;
        rampa=0;
        esquiva.Reiniciar();
        PararCorte();
        leituraMira="";
        ultimaFase="posição";
        LimparTiros();
        LimparEfeitos();
        if(!manterArma)DevolverEquipamento();
        Jogador=new Corpo(Mundo,new V(x+.5f,y+.5f,z+1));
        SairArena();
        Jogador.Hostis=inimigos;
        if(boneco!=null)Jogador.Boneco=alvoTreino;
        if(vila!=null && !Automatico) Jogador.Morador=Casa;
        SituarBrumelo(x,y);
        yaw=angulo;
        pitch=-.42f;
        Personagem.Reiniciar(yaw+Mathf.Pi);
        Personagem.Raiz.Position=MalhaGodot.World(Jogador.Posicao);
        orbita.Reiniciar(Jogador.Posicao.Z);
        mergulhoCamera=0;
        duracao=0;
        salto=false;
        AtualizarCamera();
        AtualizarVisao(0,true);
    }

    private void AtualizarCamera(float dt=0)
    {
        AtualizarFoco(dt);
        camera.Rotation=new Vector3(pitch,yaw,0);
        var pes=Jogador.Posicao;
        float imersao=Mathf.SmoothStep(Corpo.LinhaAgua+.1f,Corpo.Altura,Jogador.Imersao);
        mergulhoCamera=Mathf.MoveToward(mergulhoCamera,imersao,dt*5);
        if(!terceira)
        {
            Personagem.Raiz.Visible=false;
            // Na descida, manter os olhos dentro do volume livre do corpo.
            float olhos=Math.Min(orbita.Altura+Corpo.Olhos-.18f*mergulhoCamera,pes.Z+Corpo.Altura-.16f);
            camera.Position=MalhaGodot.World(new V(pes.X,pes.Y,olhos));
            AtualizarVisao(dt);
            return;
        }
        var alvo=new V(pes.X,pes.Y,orbita.Altura+1.25f-.22f*mergulhoCamera);
        if(alturaMira>0 && Interacao.CaminhoLivre(Mundo,alvo,alvo+V.UnitZ*(alturaMira+.17f)))
            alvo.Z+=alturaMira;
        var eixo=camera.Basis.Z;
        float distancia=orbita.Resolver(Mundo,alvo,new V(eixo.X,-eixo.Z,eixo.Y),dt,chefe?.Vida.Vivo==true && alturaMira==0?1.6f:0);
        // Aproximar no mergulho sem reescrever o zoom nem ultrapassar a colisão.
        distancia=Mathf.Lerp(distancia,Mathf.Min(distancia,2.65f),mergulhoCamera);
        Personagem.Raiz.Visible=distancia>=1.15f && habilidades.Veu<=0;
        camera.Position=MalhaGodot.World(alvo)+eixo*distancia;
        AtualizarVisao(dt);
    }

    internal void AlternarCamera()
    {
        terceira=!terceira;
        AtualizarCamera();
        AtualizarVisao(0,true);
    }

    private float rampa;
    private static bool Ensaio24y=>Array.IndexOf(OS.GetCmdlineUserArgs(),"--24y")>=0;
    private bool compararPassadas;
    internal float Velocidade=>Jogador.Imersao>0
        ? Mathf.Lerp(Corpo.BaseAgua,Corpo.LimiteAgua,PassadaSuave)
        : Mathf.Lerp(Corpo.Caminhada,Personagem.Movimento.VelocidadeCorrida,PassadaSuave)*atributos.Agilidade;
    private float PassadaSuave=>Cubetuzas.Figuras.Passada.Suave(rampa);
    internal void Mover(D direcao,bool pular,float dt,bool correr=false,bool subir=false,bool mergulhar=false)
    {
        bool ativoAntes=Jogador.Nadando;
        if(!ativoAntes && Jogador.Imersao==0 && !recursos.PodeCorrer)correr=false;
        var anterior=Jogador.Posicao;
        if(Jogador.NoChao || Jogador.Nadando)
            rampa=Cubetuzas.Figuras.Passada.Rampa(rampa,correr && direcao!=D.Zero,dt);
        float intensidade=PassadaSuave;
        float ritmo=Velocidade;
        if(corte.EmCurso && dt>0)
        {
            var golpe=corte.Ritmo;
            float perda=golpe.TempoPerdido(corte.Tempo+dt)-golpe.TempoPerdido(corte.Tempo);
            ritmo*=Math.Clamp(1-perda/dt,1-golpe.Reducao,1);
        }
        // A recuperação restringe ações, mas já permite andar e mudar de direção.
        float trecho=Math.Clamp(esquiva.Passo.Duracao-esquiva.Tempo,0,dt);
        float percurso=esquiva.Avancar(dt);
        if(trecho>0)
        {
            Jogador.Avancar(esquiva.Direcao,false,trecho,percurso/trecho,esquivando:true);
            anterior=Jogador.Posicao;
            if(!Jogador.NoChao || Jogador.Imersao>0)esquiva.Interromper();
        }
        if(viagem!=null)MoverArte(dt);
        else if(dt>trecho)
        {
            bool saltoLivre=pular && !esquiva.Ativa;
            Jogador.Avancar(direcao,saltoLivre,dt-trecho,Historico ? 6 : ritmo,subir || saltoLivre,mergulhar);
        }
        bool correndo=correr && direcao!=D.Zero && Jogador.NoChao && Jogador.Imersao==0 &&
            !esquiva.Ativa && (anterior.X!=Jogador.Posicao.X || anterior.Y!=Jogador.Posicao.Y);
        recursos.Avancar(dt,correndo);
        if(ativoAntes!=Jogador.Nadando && !Automatico && atlas==null && vista<0 && Input.MouseMode==Input.MouseModeEnum.Captured)
            AtualizarAjuda();
        if(!DentroRuina)Fluxo.Planejar(Jogador.Posicao,Remover);
        // A distância da esquiva não conta como uma passada.
        AnimarJogador(anterior,dt,intensidade);
        if(esquiva.Ativa)
        {
            if(esquiva.Tempo<esquiva.Passo.Duracao)
                Personagem.Raiz.Rotation=new(0,Mathf.Atan2(esquiva.Direcao.X,-esquiva.Direcao.Y),0);
            Personagem.PosarEsquiva(esquiva.Passo,esquiva.Tempo);
        }
        orbita.Acompanhar(Jogador.Posicao.Z,dt);
        AtualizarCamera(dt);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (menuGrafico is {Visible:true} || BolsaAberta || atlas!=null || Automatico || vista>=0 || Input.MouseMode!=Input.MouseModeEnum.Captured) return;
        if(EditandoGolpe || ArsenalAberto)return;
        if(!Input.IsMouseButtonPressed(MouseButton.Left))segurandoAtaque=ataqueNaSaida=false;
        if(pausaImpacto>0)
        {
            float pausa=Math.Min(pausaImpacto,(float)delta);
            pausaImpacto-=pausa;
            delta-=pausa;
            if(delta<.000001)return;
        }
        if(segurandoAtaque)ComandarAtaque(false);
        tempoXp=Math.Max(0,tempoXp-(float)delta);
        AtualizarGuarda();
        AvancarBrumelo((float)delta);
        Mover(DirecaoTeclas(),salto,(float)delta,Input.IsPhysicalKeyPressed(Key.Shift),
            Input.IsPhysicalKeyPressed(Key.Space),Input.IsPhysicalKeyPressed(Key.Ctrl));
        ulong marca=quadrosBando>=0?Time.GetTicksUsec():0;
        tempoInforme=Math.Max(0,tempoInforme-(float)delta);
        AvancarArtes((float)delta);
        AvancarTiros((float)delta);
        AvancarEncontro((float)delta);
        if(DentroRuina)AvancarRunas((float)delta);
        if(DentroRuina)AtualizarChefe();
        Cartografar();
        if(quadrosBando>=0)simulacaoUs+=Time.GetTicksUsec()-marca;
        salto=false;
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (menuGrafico is {Visible:true} || BolsaAberta || atlas!=null || Automatico || vista>=0) return;
        if(EditandoGolpe || ArsenalAberto)return;
        if (e is InputEventMouseButton {ButtonIndex:MouseButton.Left} botao)
        {
            if(!botao.Pressed)
            {
                if(ArcoEquipado)disparo.SoltarArco();
                segurandoAtaque=ataqueNaSaida=false;
                return;
            }
            if(Input.MouseMode!=Input.MouseModeEnum.Captured)Capturar(true);
            else ComandarAtaque(true);
            return;
        }
        if (Input.MouseMode!=Input.MouseModeEnum.Captured) return;
        if(ComandarHabilidade(e))return;
        if(terceira && e is InputEventMouseButton {Pressed:true} roda)
        {
            float passos=roda.Factor>0 ? roda.Factor : 1;
            if(roda.ButtonIndex==MouseButton.WheelUp) orbita.Aproximar(passos);
            if(roda.ButtonIndex==MouseButton.WheelDown) orbita.Aproximar(-passos);
        }
        if (e is InputEventMouseMotion m)
        {
            float sensibilidade=.0025f*Mathf.Tan(Mathf.DegToRad(camera.Fov/2))/Mathf.Tan(Mathf.DegToRad(37.5f));
            yaw-=m.Relative.X*sensibilidade;
            pitch=Math.Clamp(pitch-m.Relative.Y*sensibilidade,-1.56f,1.56f);
            AtualizarCamera();
        }
        if (e is InputEventKey {Pressed:true,Echo:false} k)
        {
            if(ComandoTentativa(k.Keycode))return;
            if(DentroRuina && k.Keycode==Key.G && vinculos.LunecoDomado)
            {
                TrocarPet(vinculos.Alternar().Ativo);
                AvisoPartida($"{vinculos.Ativo} acompanha você.");
                return;
            }
            if(DentroRuina && k.Keycode is Key.U or Key.T or Key.R or Key.G or Key.F)return;
            if (k.Keycode==Key.Escape) { PararCorte(); salto=false; Capturar(false); }
            if(UsaPerfil && (k.Keycode is Key.X or Key.T or Key.U || k.Keycode==Key.F1 && k.ShiftPressed))return;
            if(!AtalhosDeTeste && k.Keycode is Key.Key0 or Key.Key7 or Key.Key8 or Key.Key9
                or Key.F4 or Key.F7 or Key.N or Key.Z or Key.R)return;
            if (k.Keycode is Key.Key9 or Key.X) { AbrirArsenal(); GetViewport().SetInputAsHandled(); return; }
            if (k.Keycode==Key.Key0 && !corte.EmCurso && Personagem.EspadaAtiva!=null)
            {
                combo.Limpar();
                manual=!manual;
                ultimaFase="modo";
            }
            if (k.Keycode==Key.Q) Esquivar();
            if (k.Keycode==Key.Key7 && !esquiva.Ativa)testarDash=!testarDash;
            if (k.Keycode==Key.Key8 && !esquiva.Ativa)testarProtecao=!testarProtecao;
            if (k.Keycode==Key.E && !UsarPortal() && !UsarMecanismo() && !Conversar() && !UsarSaque()) Examinar();
            if (k.Keycode==Key.F) Coletar();
            if (k.Keycode==Key.G) Oferecer();
            if (k.Keycode==Key.F7 && hostil!=null)CompararBandos();
            if (k.Keycode==Key.U && !compararPassadas) IrAoEncontro(k.ShiftPressed?3:-1);
            if (k.Keycode==Key.T && !compararPassadas) IrAoTreino();
            if (k.Keycode==Key.L && !k.Echo)AlternarEfeitos();
            if(k.Keycode==Key.F4 && !FiguraAnterior)
            {
                GetViewport().SetInputAsHandled();
                if(corte.EmCurso || disparo.Ativo || esquiva.Ativa)
                {
                    AvisoPartida("F4   ·   Aguarde o fim do movimento");
                    return;
                }
                var porte=Personagem.EscalaVisual switch
                {
                    Avatar.PorteVisual.Original=>Avatar.PorteVisual.CompactoD,
                    Avatar.PorteVisual.CompactoD=>Avatar.PorteVisual.MiniaturaB,
                    _=>Avatar.PorteVisual.Original
                };
                Personagem.AplicarPorte(porte);
                Personagem.Reaplicar();
                AvisoPartida(porte switch
                {
                    Avatar.PorteVisual.CompactoD=>"F4   ·   D   Compacto 75%",
                    Avatar.PorteVisual.MiniaturaB=>"F4   ·   B   Miniatura 75%",
                    _=>"F4   ·   A   Original"
                });
                return;
            }
            if(k.Keycode==Key.F1 && k.ShiftPressed && OS.IsDebugBuild())
            {
                if(PodeExaminar && !DentroRuina)IniciarAmostraVila();
                return;
            }
            if (k.Keycode==Key.F1)atalhos=!atalhos;
            if (k.Keycode==Key.Y) AlternarAssistencia();
            if (k.Keycode==Key.N) AlternarDiagnostico();
            if (k.Keycode==Key.Z)
            {
                AlternarAjustes();
                GetViewport().SetInputAsHandled();
            }
            if (k.Keycode==Key.Space) salto=true;
            if (k.Keycode==Key.R) { Reiniciar(); AtualizarAjuda(); }
            if (k.Keycode==Key.V) AlternarCamera();
        }
    }

    public override void _Notification(int what)
    {
        if (what==NotificationApplicationFocusOut && atlas==null && !Automatico && IsNodeReady() && vista<0)
        {
            if(Personagem!=null)PararCorte();
            salto=false;
            Capturar(false);
        }
    }

    private void Enquadrar()
    {
        if (vista<0) return;
        var size=GetViewport().GetVisibleRect().Size;
        if (size.X<=0 || size.Y<=0) return;
        var center=MalhaGodot.World(new V(Escalas.Janela/2+Fluxo.Origem.X*Escalas.Secao,
            Escalas.Janela/2+Fluxo.Origem.Y*Escalas.Secao,Continente==null?24:Jogador.Posicao.Z*.65f));
        var offset=vista switch {1=>Vector3.Up,2=>Vector3.Back,_=>new Vector3(1,1.12f,1.4f)};
        camera.LookAtFromPosition(center+offset.Normalized()*250,center,vista==1 ? Vector3.Forward : Vector3.Up);
        float height=vista switch {1=>138,2=>Continente==null?75:150,_=>Continente==null?164:202};
        camera.Size=Math.Max(height,(vista==0 ? 193 : 138)*size.Y/size.X);
    }

    private void FecharMapa()
    {
        atlas?.QueueFree();
        atlas=null;
        Mostrar(vista);
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (Automatico || @event is not InputEventKey {Pressed:true,Echo:false} key) return;
        if(ArsenalAberto)
        {
            if(key.Keycode is Key.Escape or Key.X || AtalhosDeTeste && key.Keycode==Key.Key9)FecharArsenal();
            GetViewport().SetInputAsHandled();
            return;
        }
        if(EditandoGolpe)
        {
            if(key.Keycode is Key.Z or Key.Escape)AlternarAjustes();
            else if(key.Keycode==Key.C)painelGolpes?.Proximo();
            GetViewport().SetInputAsHandled();
            return;
        }
        if(menuGrafico is {Visible:true})
        {
            if(key.Keycode is Key.Escape or Key.F3)FecharGraficos();
            GetViewport().SetInputAsHandled();
            return;
        }
        if(key.Keycode==Key.F3 && arquivoGrafico!=null && !BolsaAberta && atlas==null && vista<0)
        {
            PararCorte();
            AbrirGraficos();
            GetViewport().SetInputAsHandled();
            return;
        }
        if(vendedor!=null)
        {
            if(key.Keycode==Key.Escape)FecharLoja();
            GetViewport().SetInputAsHandled();
            return;
        }
        if(key.Keycode==Key.P && (BolsaAberta || PodeExaminar))
        {
            GetViewport().SetInputAsHandled();
            SalvarPartida();
            return;
        }
        if(BolsaAberta)
        {
            if(key.Keycode==Key.Escape && confirmarDescarte)DetalharBolsa();
            else if(key.Keycode==Key.Escape || key.Keycode==Key.I && paginaBolsa.Visible ||
               key.Keycode==Key.C && paginaFicha.Visible)AbrirBolsa(false);
            else if(key.Keycode is Key.I or Key.C)Pagina(key.Keycode==Key.C);
            GetViewport().SetInputAsHandled();
            return;
        }
        if(key.Keycode==Key.Tab && PodeExaminar && animal!=null)
        {
            detalharMissao=!detalharMissao;
            atalhos=false;
            GetViewport().SetInputAsHandled();
            return;
        }
        if((key.Keycode is Key.I or Key.C) && PodeExaminar)
        {
            PararCorte();
            AbrirBolsa(true,key.Keycode==Key.C);
            GetViewport().SetInputAsHandled();
            return;
        }
        if((key.Keycode==Key.M || key.Keycode==Key.Escape && atlas!=null) && Continente!=null && vila!=null)
        {
            PararCorte();
            if(atlas==null)
            {
                Cartografar();
                atlas=new MapaAventura{Fechar=FecharMapa,PermitirCompleto=!UsaPerfil};
                if(expedicoes.Atual is {} planta)atlas.IniciarInterior(planta,expedicoes.Reveladas,
                    new Vector2(Jogador.Posicao.X,Jogador.Posicao.Y),terceira?Personagem.Raiz.Rotation.Y-Mathf.Pi:yaw);
                else atlas.Iniciar(mapaBase??=MapaAventura.TerrenoBase(vila),carta,vila,NivelRuina,new Vector2(Jogador.Posicao.X,Jogador.Posicao.Y),
                    terceira?Personagem.Raiz.Rotation.Y-Mathf.Pi:yaw);
                camada.AddChild(atlas);
                Input.MouseMode=Input.MouseModeEnum.Visible;
                ajuda.Visible=false;
                salto=false;
            }
            else FecharMapa();
            return;
        }
        if(atlas!=null) return;
        if(DentroRuina || !AtalhosDeTeste)return;
        switch (key.Keycode)
        {
            case Key.T when compararPassadas && vista<0:
                var passo=Personagem.Movimento;
                passo.Variante=passo.Alternativa(Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-24x")>=0);
                AvisoPartida($"Corrida {passo.Nome}   ·   {passo.VelocidadeCorrida} blocos/s   ·   T para alternar");
                break;
            case Key.H when horizonte!=null && vista<0:
                vistaAtual=(vistaAtual+1)%alcancesVista.Length;
                ConfigurarVista();
                AvisarAlcance();
                break;
            case Key.O when luzVibrante:
                AlternarContato();
                AvisoPartida(contatoAtivo?"Contato · completo":"Contato · leve");
                break;
            case Key.K when luzVibrante:
                Sombras((alcanceSol+1)%alcances.Length);
                AvisoPartida(sol.ShadowEnabled?$"Sombras · {alcances[alcanceSol]} blocos":"Sombras desligadas");
                break;
            case Key.B when estilo!=0:
                brilhoAtivo=!brilhoAtivo;
                AplicarBrilho();
                AvisoPartida(brilhoAtivo?"Brilho seletivo ligado":"Brilho seletivo desligado");
                break;
            case Key.J:
                Previa((estilo+1)%3);
                AvisoPartida(nomesEstilo[estilo]+"   ·   J para alternar");
                break;
            case Key.Key1 when key.AltPressed: Mostrar(0); break;
            case Key.Key2 when key.AltPressed: Mostrar(1); break;
            case Key.Key3 when key.AltPressed: Mostrar(2); break;
            case Key.Key6:
                if(Continente?.MargemRio() is { } rio)
                {
                    Posicionar(rio.X,rio.Y,rio.Angulo);
                    Mostrar(-1);
                }
                break;
            case Key.Key5: Reiniciar(true); Mostrar(-1); break;
            case Key.Key4: Mostrar(-1); break;
        }
        if((key.Keycode is Key.H or Key.O or Key.K or Key.B or Key.J) && !GravarGraficos(ValoresGraficos()))
            AvisoPartida("Não foi possível gravar as opções gráficas.");
    }
}
