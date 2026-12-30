using Godot;
using Cubetuzas.Exploracao;

public partial class Terreno
{
    private Pontos investidos,previaPontos;
    private Atributos atributos;
    private readonly Label saldoPontos=new(),estatisticas=new();
    private readonly Label[] linhasPontos=[new(),new(),new(),new(),new()];
    private readonly Button[] aumentar=[new(),new(),new(),new(),new()];
    private readonly Button confirmarPontos=new(){Text="Confirmar pontos"},limparPontos=new(){Text="Desfazer prévia"};

    private void RecalcularAtributos()
    {
        atributos=Atributos.Calcular(ClasseInicial,progressao.Nivel,investidos);
        vidaJogador.AjustarMaxima(atributos.VidaMaxima);
        recursos.Ajustar(atributos);
        barras.QueueRedraw();
    }

    private void PrepararAtributos(HBoxContainer conteudo)
    {
        conteudo.AddChild(new VSeparator());
        var painel=new VBoxContainer{CustomMinimumSize=new(406,0)};
        painel.AddThemeConstantOverride("separation",9);
        conteudo.AddChild(painel);
        var titulo=new Label{Text="Atributos"};
        titulo.AddThemeFontSizeOverride("font_size",32);
        titulo.AddThemeColorOverride("font_color",new Color(MenuCedro.Destaque));
        painel.AddChild(titulo);
        saldoPontos.AddThemeColorOverride("font_color",new Color(MenuCedro.Ativo));
        painel.AddChild(saldoPontos);
        string[] nomes=["Vitalidade","Força","Destreza","Inteligência","Resistência"];
        for(int i=0;i<nomes.Length;i++)
        {
            var id=(Atributo)i;
            var linha=new HBoxContainer();
            painel.AddChild(linha);
            linha.AddChild(new Label{Text=nomes[i],SizeFlagsHorizontal=Control.SizeFlags.ExpandFill});
            linha.AddChild(linhasPontos[i]);
            var b=aumentar[i];
            b.Text="+1";
            b.TooltipText="Aumentar "+nomes[i];
            b.Pressed+=()=>{
                previaPontos=previaPontos.Investir(id,progressao.Nivel);
                ExibirAtributos();
                if(b.Disabled)confirmarPontos.GrabFocus();
            };
            linha.AddChild(b);
        }
        painel.AddChild(new HSeparator());
        estatisticas.AddThemeFontSizeOverride("font_size",18);
        painel.AddChild(estatisticas);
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
        var proposta=Atributos.Calcular(ClasseInicial,progressao.Nivel,previaPontos);
        static int[] Lista(Pontos p)=>[p.Vitalidade,p.Forca,p.Destreza,p.Inteligencia,p.Resistencia];
        var antes=Lista(atributos.Valores);
        var depois=Lista(proposta.Valores);
        for(int i=0;i<aumentar.Length;i++)
        {
            aumentar[i].Disabled=livres==0;
            int extra=depois[i]-antes[i];
            linhasPontos[i].Text=extra==0?$"{antes[i]}  ":$"{antes[i]} + {extra}  ";
            linhasPontos[i].Modulate=new Color(extra==0?MenuCedro.Texto:MenuCedro.Ativo);
        }
        confirmarPontos.Disabled=limparPontos.Disabled=!mudou;
        estatisticas.Text=$"Vida {proposta.VidaMaxima:0}   ·   Defesa {(1-proposta.DanoRecebido)*100:0.#}%\n"+
            $"Dano físico +{(proposta.Fisico-1)*100:0}%   ·   Mágico +{(proposta.Magico-1)*100:0}%\n"+
            $"Agilidade +{(proposta.Agilidade-1)*100:0.#}%   ·   Ritmo +{(proposta.Ritmo-1)*100:0}%\n"+
            $"Capacidade   ·   Mana {proposta.ManaMaxima}   ·   Stamina {proposta.StaminaMaxima}";
    }
}
