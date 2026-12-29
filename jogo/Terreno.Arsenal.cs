using System;
using Cubetuzas.Figuras;
using Godot;

public partial class Terreno
{
    private Control? arsenal;
    private bool ArsenalAberto=>arsenal!=null;

    private void FecharArsenal()
    {
        arsenal?.QueueFree();
        arsenal=null;
        Capturar(true);
    }

    private void AbrirArsenal()
    {
        if(boneco==null || ArsenalAberto || esquiva.Ativa || Jogador.Nadando || Personagem.Natacao.Peso>0)return;
        PararCorte();
        salto=false;
        Capturar(false);

        var fundo=new ColorRect{Color=new Color("071422CC")};
        arsenal=fundo;
        camada.AddChild(fundo);
        fundo.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var painel=new PanelContainer();
        fundo.AddChild(painel);
        var estilo=new StyleBoxFlat{BgColor=new Color("112539"),ContentMarginLeft=20,ContentMarginRight=20,
            ContentMarginTop=18,ContentMarginBottom=18};
        estilo.SetCornerRadiusAll(14);
        painel.AddThemeStyleboxOverride("panel",estilo);
        var linha=new HBoxContainer();
        linha.AddThemeConstantOverride("separation",20);
        painel.AddChild(linha);
        var lista=new VBoxContainer();
        linha.AddChild(lista);
        Label Texto(string texto,string cor,int tamanho)
        {
            var l=new Label{Text=texto,Modulate=new Color(cor)};
            l.AddThemeFontSizeOverride("font_size",tamanho);
            return l;
        }
        lista.AddChild(Texto("ARSENAL   /   TREINO","FFCF83",21));
        lista.AddChild(Texto("Empréstimo temporário   ·   Esc para sair","A6C2D2",14));
        var grade=new GridContainer{Columns=2};
        grade.AddThemeConstantOverride("h_separation",8);
        grade.AddThemeConstantOverride("v_separation",6);
        lista.AddChild(grade);
        var coluna=new VBoxContainer();
        linha.AddChild(coluna);
        var titulo=Texto("","82E4CC",17);
        coluna.AddChild(titulo);
        var caixa=new SubViewportContainer{CustomMinimumSize=new(310,254)};
        coluna.AddChild(caixa);
        var cena=new SubViewport{Size=new(310,254),OwnWorld3D=true,TransparentBg=true,
            RenderTargetUpdateMode=SubViewport.UpdateMode.Always};
        caixa.AddChild(cena);
        var previa=new Avatar(visual:VisualInicial?.Montar());
        cena.AddChild(previa.Raiz);
        cena.AddChild(new Camera3D{Projection=Camera3D.ProjectionType.Orthogonal,Size=4.4f,Position=new(0,1.15f,7),Current=true});
        var giro=new HSlider{MinValue=-180,MaxValue=180,Step=1,Value=28,TooltipText="Girar personagem"};
        coluna.AddChild(giro);
        giro.ValueChanged+=v=>previa.Raiz.RotationDegrees=new(0,(float)v,0);
        previa.Raiz.RotationDegrees=new(0,28,0);
        var dados=Texto("","E1ECF2",15);
        coluna.AddChild(dados);
        var grupo=new ButtonGroup();
        var catalogo=ModeloArma.Catalogo;
        var escolha=Personagem.ModeloTeste??Array.Find(catalogo,m=>m.Classe==ClasseInicial)??catalogo[0];
        void Selecionar(ModeloArma m)
        {
            escolha=m;
            m.Vestir(previa);
            previa.Reaplicar();
            titulo.Text=m.Nome;
            if(m.Disparo is {} tiro)
            {
                dados.Text=$"Dano  {tiro.Dano:0.###}   ·   Alcance  {tiro.Alcance} bl\nCiclo automático  {tiro.Ciclo:0.00} s";
                return;
            }
            var perfil=m.Perfil;
            var ritmo=perfil.Calcular(painelGolpes!.Ajuste with {Tipo=perfil.Serie[0]});
            dados.Text=$"Dano  {perfil.Dano:0.###}   ·   Mobilidade  {1-ritmo.Reducao:P0}\n{perfil.Serie.Length} golpes   ·   Primeiro  {ritmo.Duracao:0.00} s";
        }
        Button Botao(string texto,Action acao)
        {
            var b=new Button{Text=texto,CustomMinimumSize=new(190,30),FocusMode=Control.FocusModeEnum.None,
                MouseDefaultCursorShape=Control.CursorShape.PointingHand};
            b.AddThemeFontSizeOverride("font_size",14);
            b.Pressed+=acao;
            return b;
        }
        foreach(var m in catalogo)
        {
            var b=Botao(m.Nome,()=>Selecionar(m));
            b.ToggleMode=true;
            b.ButtonGroup=grupo;
            b.ButtonPressed=m==escolha;
            b.AddThemeColorOverride("font_pressed_color",new Color("80E6C8"));
            grade.AddChild(b);
        }
        Selecionar(escolha);
        void Aplicar(bool restaurar)
        {
            if(restaurar)DevolverEquipamento();
            else
            {
                escolha.Vestir(Personagem);
                emprestada=true;
            }
            manual=false;
            ultimaFase="arsenal";
            resumoCorte=leituraMira="";
            Personagem.Reaplicar();
            IluminarFigura(Personagem.Raiz);
            FecharArsenal();
        }
        grade.AddChild(Botao("Restaurar equipamento",()=>Aplicar(true)));
        var equipar=Botao("Equipar para teste",()=>Aplicar(false));
        equipar.Modulate=new Color("85E9CD");
        coluna.AddChild(equipar);
        lista.AddChild(Botao("Cancelar",FecharArsenal));
        void Ajustar()
        {
            var tamanho=painel.GetCombinedMinimumSize();
            painel.Size=tamanho;
            float escala=Math.Min(1,Math.Min(fundo.Size.X/tamanho.X,fundo.Size.Y/tamanho.Y));
            painel.Scale=Vector2.One*escala;
            painel.Position=(fundo.Size-tamanho*escala)/2;
        }
        fundo.Resized+=Ajustar;
        painel.MinimumSizeChanged+=Ajustar;
        Ajustar();
    }
}
