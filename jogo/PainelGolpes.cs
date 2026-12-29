using System;
using Godot;
using Cubetuzas.Exploracao;

// Mesmo editor de treino nas duas cenas. Só "Salvar" altera o arquivo do usuário.
internal sealed class PainelGolpes
{
    private const string Arquivo="user://treino-espadas.cfg";
    private static readonly string[] Nomes=["Horizontal direito","Horizontal esquerdo","Diagonal descendente",
        "Diagonal ascendente","Vertical","Estocada"];
    private static readonly string[] Chaves=["attack_speed","preparo","execucao","recuperacao","tronco","mobilidade"];
    private static readonly string[] Campos=["Attack Speed","Preparação","Execução","Recuperação","Tronco","Mobilidade"];
    private readonly OptionButton seletor=new();
    private readonly HSlider[] barras=new HSlider[6];
    private readonly Label[] valores=new Label[6];
    private readonly Label resumo=new(){HorizontalAlignment=HorizontalAlignment.Center};
    private readonly Action atualizar;
    private bool sincronizando;
    internal readonly PanelContainer Painel=new(){Visible=false,CustomMinimumSize=new(290,0)};
    internal AjusteGolpe Ajuste {get;private set;}=AjusteGolpe.Padrao;
    internal string Nome=>Nomes[seletor.Selected];
    internal bool Aberto=>Painel.Visible;

    internal PainelGolpes(Action mudou,Action fechar)
    {
        atualizar=mudou;
        var fundo=new StyleBoxFlat{BgColor=new Color("102133FA"),ContentMarginLeft=14,ContentMarginRight=14,
            ContentMarginTop=10,ContentMarginBottom=10};
        fundo.SetCornerRadiusAll(10);
        Painel.AddThemeStyleboxOverride("panel",fundo);
        var caixa=new VBoxContainer();
        caixa.AddThemeConstantOverride("separation",3);
        Painel.AddChild(caixa);
        var titulo=new Label{Text="TREINO   /   COMBATE",Modulate=new Color("FFD385")};
        caixa.AddChild(titulo);
        foreach(string nome in Nomes)seletor.AddItem(nome);
        seletor.FocusMode=Control.FocusModeEnum.None;
        seletor.ItemSelected+=_=>Ler();
        caixa.AddChild(seletor);
        for(int i=0;i<barras.Length;i++)
        {
            var linha=new HBoxContainer();
            linha.AddChild(new Label{Text=Campos[i],SizeFlagsHorizontal=Control.SizeFlags.ExpandFill});
            valores[i]=new Label{Modulate=new Color("72E6D0")};
            linha.AddChild(valores[i]);
            caixa.AddChild(linha);
            barras[i]=new HSlider{MinValue=i>=4?0:.50,MaxValue=i==0?2.5:i==4?1.5:2,Step=.05,
                FocusMode=Control.FocusModeEnum.None,CustomMinimumSize=new(0,17)};
            barras[i].ValueChanged+=_=>Ler();
            caixa.AddChild(barras[i]);
        }
        resumo.AddThemeFontSizeOverride("font_size",14);
        caixa.AddChild(resumo);
        var acoes=new HBoxContainer();
        caixa.AddChild(acoes);
        void Botao(string texto,Action acao)
        {
            var b=new Button{Text=texto,FocusMode=Control.FocusModeEnum.None,SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};
            b.Pressed+=acao;
            acoes.AddChild(b);
        }
        Botao("Padrão",()=>Preencher(null));
        Botao("Salvar",Salvar);
        Botao("Fechar",fechar);
        using var cfg=new ConfigFile();
        Preencher(FileAccess.FileExists(Arquivo) && cfg.Load(Arquivo)==Error.Ok?cfg:null,false);
    }

    private void Preencher(ConfigFile? cfg,bool avisar=true)
    {
        sincronizando=true;
        seletor.Select(Math.Clamp(cfg?.GetValue("golpes","tipo",0).AsInt32()??0,0,Nomes.Length-1));
        for(int i=0;i<barras.Length;i++)
        {
            double valor=cfg?.GetValue("golpes",Chaves[i],1.0).AsDouble()??1;
            barras[i].Value=double.IsFinite(valor)?valor:1;
        }
        sincronizando=false;
        Ler(avisar);
    }

    private void Ler(bool avisar=true)
    {
        if(sincronizando)return;
        float V(int i)=>(float)barras[i].Value;
        Ajuste=new((Golpe)seletor.Selected,V(0),V(1),V(2),V(3),V(4),V(5));
        for(int i=0;i<barras.Length;i++)valores[i].Text=$"{V(i):0.00}×";
        resumo.Text=$"Espada 1M  {Ajuste.Calcular(false).Duracao*1000:0} ms   /   2 mãos  {Ajuste.Calcular(true).Duracao*1000:0} ms";
        if(avisar)atualizar();
    }

    private void Salvar()
    {
        using var cfg=new ConfigFile();
        cfg.SetValue("golpes","tipo",seletor.Selected);
        for(int i=0;i<barras.Length;i++)cfg.SetValue("golpes",Chaves[i],barras[i].Value);
        resumo.Text=cfg.Save(Arquivo)==Error.Ok?"Salvo para as próximas execuções":"Falha ao salvar os ajustes";
    }

    internal void Proximo()
    {
        seletor.Select((seletor.Selected+1)%Nomes.Length);
        Ler();
    }
}
