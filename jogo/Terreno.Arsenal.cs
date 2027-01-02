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
        if(UsaPerfil || boneco==null || ArsenalAberto || esquiva.Ativa || Jogador.Nadando || Personagem.Natacao.Peso>0)return;
        PararCorte();
        salto=false;
        Capturar(false);

        var fundo=new ColorRect();
        arsenal=fundo;
        camada.AddChild(fundo);
        var painel=MenuCedro.Abrir(fundo);
        var linha=new HBoxContainer();
        linha.AddThemeConstantOverride("separation",20);
        painel.AddChild(linha);
        var lista=new VBoxContainer{CustomMinimumSize=new(510,0)};
        lista.AddThemeConstantOverride("separation",9);
        linha.AddChild(lista);
        Label Texto(string texto,string cor,int tamanho)
        {
            var l=new Label{Text=texto,Modulate=new Color(cor)};
            l.AddThemeFontSizeOverride("font_size",tamanho);
            return l;
        }
        lista.AddChild(Texto("Arsenal de treino",MenuCedro.Destaque,32));
        lista.AddChild(Texto("Empréstimo temporário   ·   Esc para sair",MenuCedro.Secundario,18));
        var filtro=new OptionButton();
        foreach(var nome in new[]{"Todas as armas","Espadas","Adagas","Machados","Escudos","Arcos","Cajados"})filtro.AddItem(nome);
        lista.AddChild(filtro);
        var grade=new GridContainer{Columns=2};
        grade.AddThemeConstantOverride("h_separation",8);
        grade.AddThemeConstantOverride("v_separation",6);
        lista.AddChild(grade);
        var coluna=new VBoxContainer();
        var vitrine=new PanelContainer{CustomMinimumSize=new(360,0)};
        vitrine.AddThemeStyleboxOverride("panel",MenuCedro.Caixa(MenuCedro.Superficie,16,16));
        linha.AddChild(vitrine);
        vitrine.AddChild(coluna);
        coluna.AddThemeConstantOverride("separation",12);
        var titulo=Texto("",MenuCedro.Ativo,22);
        titulo.HorizontalAlignment=HorizontalAlignment.Center;
        coluna.AddChild(titulo);
        var caixa=new SubViewportContainer{CustomMinimumSize=new(328,294),SizeFlagsHorizontal=Control.SizeFlags.ShrinkCenter};
        coluna.AddChild(caixa);
        var cena=new SubViewport{Size=new(328,294),OwnWorld3D=true,TransparentBg=true,
            RenderTargetUpdateMode=SubViewport.UpdateMode.Always};
        caixa.AddChild(cena);
        var previa=new Avatar(visual:VisualInicial?.Montar(),porte:Personagem.EscalaVisual);
        float escala=previa.Raiz.Scale.Y;
        cena.AddChild(previa.Raiz);
        cena.AddChild(new Camera3D{Projection=Camera3D.ProjectionType.Orthogonal,Size=4.4f,Position=new(0,1.15f*escala,7),Current=true});
        var giro=new HSlider{MinValue=-180,MaxValue=180,Step=1,Value=28,TooltipText="Girar personagem"};
        coluna.AddChild(giro);
        giro.ValueChanged+=v=>previa.Raiz.RotationDegrees=new(0,(float)v,0);
        previa.Raiz.RotationDegrees=new(0,28,0);
        var dados=Texto("",MenuCedro.Texto,19);
        dados.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        dados.SizeFlagsVertical=Control.SizeFlags.ExpandFill;
        dados.CustomMinimumSize=new(310,78);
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
                dados.Text=m.Classe==Classe.Patrulheiro
                    ? $"Dano máximo  {tiro.Dano*atributos.Fisico:0.##}   ·   Alcance  {tiro.Alcance} bl\nCarga total  {tiro.Soltura/atributos.Ritmo:0.00} s\nSolte para disparar"
                    : $"Dano  {tiro.Dano*atributos.Magico:0.##}   ·   Alcance  {tiro.Alcance} bl\nCiclo automático  {tiro.Ciclo/atributos.Ritmo:0.00} s";
                return;
            }
            var perfil=m.Perfil;
            var ritmo=perfil.Calcular(painelGolpes!.Ajuste with {Tipo=perfil.Serie[0]},atributos.Ritmo,true);
            dados.Text=$"Dano  {perfil.Dano*atributos.Fisico:0.##}   ·   Mobilidade  {1-ritmo.Reducao:P0}\n{perfil.Serie.Length} golpes   ·   Primeiro  {ritmo.Duracao:0.00} s";
        }
        Button Botao(string texto,Action acao)
        {
            var b=new Button{Text=texto,CustomMinimumSize=new(250,34),FocusMode=Control.FocusModeEnum.All,
                MouseDefaultCursorShape=Control.CursorShape.PointingHand};
            b.AddThemeFontSizeOverride("font_size",18);
            b.Pressed+=acao;
            return b;
        }
        var opcoes=new System.Collections.Generic.List<Button>();
        foreach(var m in catalogo)
        {
            var b=Botao(m.Nome,()=>Selecionar(m));
            b.ToggleMode=true;
            b.ButtonGroup=grupo;
            b.ButtonPressed=m==escolha;
            b.AddThemeColorOverride("font_pressed_color",new Color("80E6C8"));
            grade.AddChild(b);
            opcoes.Add(b);
        }
        Classe[] familias=[Classe.Aventureiro,Classe.Ladino,Classe.Guerreiro,Classe.Paladino,Classe.Patrulheiro,Classe.Mago];
        filtro.ItemSelected+=indice=>{
            for(int i=0;i<catalogo.Length;i++)
                opcoes[i].Visible=indice==0 || catalogo[i].Classe==familias[(int)indice-1];
            if(indice!=0 && escolha.Classe!=familias[(int)indice-1])
            {
                int i=opcoes.FindIndex(b=>b.Visible);
                opcoes[i].ButtonPressed=true;
                Selecionar(catalogo[i]);
            }
        };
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
        coluna.AddChild(Botao("Restaurar equipamento",()=>Aplicar(true)));
        var equipar=Botao("Equipar para teste",()=>Aplicar(false));
        MenuCedro.Principal(equipar);
        coluna.AddChild(equipar);
        lista.AddChild(Botao("Cancelar",FecharArsenal));
        opcoes[Math.Max(0,Array.IndexOf(catalogo,escolha))].GrabFocus();
    }
}
