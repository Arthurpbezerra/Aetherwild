using System;
using System.Linq;
using System.Collections.Generic;
using Godot;
using Cubetuzas.Figuras;
using Cubetuzas.Exploracao;

public partial class Criacao
{
    private Classe classe=Classe.Aventureiro;
    private readonly Dictionary<Classe,Button> opcoes=new();
    private Control[] aparenciaUi=[],classeUi=[];
    private Button voltarClasse=null!,confirmar=null!;
    private Label identidade=null!;
    private readonly Label[] tecnicas=new Label[3],custos=new Label[3];

    private void MontarClasses(int inicio)
    {
        aparenciaUi=pagina.GetChildren().Skip(inicio).Cast<Control>().ToArray();
        int passo=pagina.GetChildCount();
        Texto("A E T H E R W I L D",38,16,400,14,Verde);
        Texto("Escolha sua classe",36,38,680,32,Tinta);
        identidade=Texto("",36,98,500,22,Ouro);
        identidade.ClipText=true;
        Texto("Toda aparência pode usar qualquer classe.",558,98,558,17);
        Texto($"Nível 1    ·    {Inventario.SaldoInicial} moedas    ·    Vida e mana cheias",558,126,558,15,Ouro);
        Bloco(558,163,558,578,Painel);
        Texto("Classe",590,185,230,16,Verde);
        Texto("Equipamento inicial",835,185,240,16,Verde);
        foreach(var c in Enum.GetValues<Classe>())
        {
            int y=220+50*opcoes.Count;
            var b=Botao("     "+c,590,y,494,44,()=>Escolher(c));
            b.Alignment=HorizontalAlignment.Left;
            opcoes.Add(c,b);
            Texto(Equipamento.Inicial(c).Descricao,835,y+8,230,16,Tinta);
        }
        Texto("Habilidades iniciais",590,527,316,16,Verde);
        Texto("Custo",962,527,122,16,Verde);
        for(int i=0;i<3;i++)
        {
            int y=558+33*i;
            Texto($"{i+1}",590,y,32,17,Ouro);
            tecnicas[i]=Texto("",626,y,332,16,Tinta);
            custos[i]=Texto("",962,y,128,16);
        }
        voltarClasse=Botao("Voltar à aparência",590,678,212,46,()=>Alternar(false));
        confirmar=Botao("Confirmar e explorar",816,678,268,46,Explorar);
        Estilo(confirmar,Ouro,Fundo);
        classeUi=pagina.GetChildren().Skip(passo).Cast<Control>().ToArray();
        foreach(var c in classeUi) c.Hide();
    }

    private void Alternar(bool escolherClasse)
    {
        foreach(var c in aparenciaUi) c.Visible=!escolherClasse;
        foreach(var c in classeUi) c.Visible=escolherClasse;
        if(escolherClasse)
        {
            identidade.Text=nome.Text.Trim();
            Girar(0);
            Zoom(3.05f-camera.Size);
            Escolher(classe);
        }
        else Atualizar();
    }

    private void Escolher(Classe nova)
    {
        classe=nova;
        foreach(var (c,b) in opcoes)
            Estilo(b,c==classe?"24533D":"323934",c==classe?Verde:Tinta,c==classe?Verde:"");
        for(int i=0;i<3;i++)
        {
            var habilidade=Habilidade.Buscar(classe,i)!;
            tecnicas[i].Text=habilidade.Nome;
            custos[i].Text=$"{habilidade.Mana:0} mana";
        }
        // A vitrine usa as mesmas variantes de equipamento da mochila inicial.
        var amostra=new Inventario();
        amostra.Iniciar(classe);
        amostra.Vestir(previa);
        vitrine.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
    }
}
