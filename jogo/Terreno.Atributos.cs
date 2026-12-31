using Godot;
using Cubetuzas.Figuras;
using static MenuAventura;
using Cubetuzas.Exploracao;

public partial class Terreno
{
    private Pontos investidos,previaPontos;
    private Atributos atributos;
    private readonly Label saldoPontos=new();
    private readonly Label[] linhasPontos=[new(),new(),new(),new(),new()];
    private readonly Button[] aumentar=[new(),new(),new(),new(),new()];
    private readonly Button confirmarPontos=new(){Text="Confirmar pontos"},limparPontos=new(){Text="Desfazer prévia"};

    private void RecalcularAtributos(bool troca=false)
    {
        atributos=Bolsa.ComTraje(Atributos.Calcular(ClasseInicial,progressao.Nivel,investidos));
        vidaJogador.AjustarMaxima(atributos.VidaMaxima,troca);
        recursos.Ajustar(atributos,troca);
        barras.QueueRedraw();
    }

    private readonly Button[] diminuir=[new(),new(),new(),new(),new()];
    private readonly Label[] bonus=new Label[8];
    private readonly SubViewport vitrineFicha=new(){Size=new(314,325),OwnWorld3D=true,TransparentBg=true,
        RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled};
    private readonly HSlider rotacaoFicha=new(){MinValue=-180,MaxValue=180,Step=1,Value=24,TooltipText="Girar personagem"};
    private Avatar? avatarFicha;
    private readonly Label nomeFicha=Texto("",24,Ouro),classeFicha=Texto("",19,Verde),xpFicha=Texto("",18,Cinza);

    private void MostrarAvatar()
    {
        avatarFicha?.Raiz.Free();
        var a=avatarFicha=new Avatar(visual:VisualInicial?.Montar(),porte:Personagem.EscalaVisual);
        vitrineFicha.AddChild(a.Raiz);
        if(emprestada)a.TrocarTraje(Bolsa.Aparato);
        if(emprestada && Personagem.ModeloTeste is {} emprestimo)emprestimo.Vestir(a);
        else if(emprestada)Equipamento.Inicial(Classe.Aventureiro).Vestir(a);
        else Bolsa.Vestir(a);
        a.Reaplicar();
        GirarFicha(rotacaoFicha.Value);
        nomeFicha.Text=string.IsNullOrWhiteSpace(NomeJogador)?"Explorador":NomeJogador;
        classeFicha.Text=ClasseInicial?.ToString()??"Exploração livre";
        xpFicha.Text=progressao.Maximo?"Nível máximo":$"{progressao.Parcial} / {Progressao.Custo(progressao.Nivel)} XP";
    }

    private void GirarFicha(double angulo)
    {
        if(avatarFicha==null)return;
        avatarFicha.Raiz.RotationDegrees=new(0,(float)angulo,0);
        vitrineFicha.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
    }

    private void PrepararAtributos()
    {
        var conteudo=new HBoxContainer();
        paginaFicha.AddChild(conteudo);
        conteudo.AddThemeConstantOverride("separation",16);
        var retrato=new VBoxContainer();
        Quadro(conteudo,retrato);
        nomeFicha.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        foreach(var l in new[]{nomeFicha,classeFicha,xpFicha})
        {
            l.HorizontalAlignment=HorizontalAlignment.Center;
            retrato.AddChild(l);
        }
        var quadro=new SubViewportContainer{CustomMinimumSize=new(314,325)};
        retrato.AddChild(quadro);
        quadro.AddChild(vitrineFicha);
        vitrineFicha.AddChild(new Camera3D{Projection=Camera3D.ProjectionType.Orthogonal,
            Size=3.15f,Position=new(0,.89f,7),Current=true});
        retrato.AddChild(rotacaoFicha);
        rotacaoFicha.ValueChanged+=GirarFicha;
        quadro.GuiInput+=e=>{
            if(e is InputEventMouseMotion m && (m.ButtonMask&MouseButtonMask.Left)!=0)
                rotacaoFicha.Value=Mathf.Wrap((float)rotacaoFicha.Value+m.Relative.X,-180,180);
        };
        var painel=new VBoxContainer{CustomMinimumSize=new(462,0)};
        painel.AddThemeConstantOverride("separation",6);
        conteudo.AddChild(painel);
        saldoPontos.AddThemeColorOverride("font_color",new Color(Ouro));
        painel.AddChild(saldoPontos);
        string[] nomes=["Vitalidade","Força","Destreza","Inteligência","Resistência"];
        string[] desenhos=["Vitalidade","Espada","Destreza","Inteligencia","Resistencia"];
        for(int i=0;i<nomes.Length;i++)
        {
            var id=(Atributo)i;
            var linha=new HBoxContainer();
            Quadro(painel,linha);
            linha.AddChild(new TextureRect{Texture=Icone(desenhos[i],2),StretchMode=TextureRect.StretchModeEnum.KeepCentered});
            var nome=Texto(nomes[i],20);
            nome.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
            linha.AddChild(nome);
            linha.AddChild(linhasPontos[i]);
            var menos=diminuir[i];
            menos.Text="-1";
            menos.TooltipText="Retirar ponto da prévia";
            Botao(menos);
            linha.AddChild(menos);
            menos.Pressed+=()=>{
                previaPontos=previaPontos.Retirar(id,investidos);
                ExibirAtributos();
                if(menos.Disabled)aumentar[(int)id].GrabFocus();
            };
            var b=aumentar[i];
            b.Text="+1";
            b.TooltipText="Aumentar "+nomes[i];
            Botao(b,true);
            linha.AddChild(b);
            b.Pressed+=()=>{
                previaPontos=previaPontos.Investir(id,progressao.Nivel);
                ExibirAtributos();
                if(b.Disabled)confirmarPontos.GrabFocus();
            };
        }
        var grade=new GridContainer{Columns=2};
        painel.AddChild(grade);
        for(int i=0;i<bonus.Length;i++)
        {
            bonus[i]=Texto("",17);
            var caixa=Quadro(grade,bonus[i]);
            caixa.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
            caixa.CustomMinimumSize=new(225,0);
        }
        var acoes=new HBoxContainer();
        painel.AddChild(acoes);
        foreach(var b in new[]{limparPontos,confirmarPontos})
        {
            b.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
            acoes.AddChild(b);
        }
        MenuCedro.Principal(confirmarPontos);
        limparPontos.Pressed+=()=>{
            previaPontos=investidos;
            ExibirAtributos();
            aumentar[0].GrabFocus();
        };
        confirmarPontos.Pressed+=()=>{
            if(!previaPontos.Validos(progressao.Nivel) || previaPontos==investidos)return;
            investidos=previaPontos;
            RecalcularAtributos();
            ExibirAtributos();
            avisoBolsa.Text="Pontos aplicados. Use P para salvar.";
            fecharBolsa.GrabFocus();
        };
    }

    private void ExibirAtributos()
    {
        int livres=previaPontos.Livres(progressao.Nivel);
        bool mudou=previaPontos!=investidos;
        saldoPontos.Text=$"Nível {progressao.Nivel}   ·   Pontos livres  {livres}"+(mudou?"   ·   Prévia":"");
        var proposta=Bolsa.ComTraje(Atributos.Calcular(ClasseInicial,progressao.Nivel,previaPontos));
        static int[] Lista(Pontos p)=>[p.Vitalidade,p.Forca,p.Destreza,p.Inteligencia,p.Resistencia];
        var antes=Lista(atributos.Valores);
        var depois=Lista(proposta.Valores);
        for(int i=0;i<aumentar.Length;i++)
        {
            aumentar[i].Disabled=livres==0;
            int extra=depois[i]-antes[i];
            diminuir[i].Disabled=extra==0;
            linhasPontos[i].Text=extra==0?$"{antes[i]}  ":$"{antes[i]} > {depois[i]}  ";
            linhasPontos[i].Modulate=new Color(extra==0?MenuCedro.Texto:MenuCedro.Ativo);
        }
        confirmarPontos.Disabled=limparPontos.Disabled=!mudou;
        string[] nomes=["Vida máx.","Defesa","Físico","Mágico","Agilidade","Ritmo","Mana","Stamina"];
        string[] Valores(Atributos a)=>[
            $"{a.VidaMaxima:0}",
            $"{(1-a.DanoRecebido)*100:0.#}%", $"+{(a.Fisico-1)*100:0.#}%", $"+{(a.Magico-1)*100:0.#}%",
            $"+{(a.Agilidade-1)*100:0.#}%", $"+{(a.Ritmo-1)*100:0.#}%",
            $"{a.ManaMaxima}",$"{a.StaminaMaxima}"];
        var atual=Valores(atributos);
        var futuro=Valores(proposta);
        for(int i=0;i<bonus.Length;i++)
        {
            bool mudouValor=atual[i]!=futuro[i];
            bonus[i].Text=mudouValor?$"{nomes[i]}  {atual[i]} > {futuro[i]}":$"{nomes[i]}  {atual[i]}";
            bonus[i].TooltipText=mudouValor?$"Atual  {atual[i]}   ·   Prévia  {futuro[i]}":nomes[i];
            bonus[i].AddThemeColorOverride("font_color",new Color(mudouValor?Verde:Claro));
        }
    }
}
