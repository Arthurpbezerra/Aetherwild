using System;
using System.Linq;
using System.Collections.Generic;
using Godot;
using Cubetuzas.Figuras;

public partial class Criacao
{
    private Classe classe=Classe.Aventureiro;
    private readonly Dictionary<Classe,Button> opcoes=new();
    private Control[] aparenciaUi=[],classeUi=[];
    private Button voltarClasse=null!,confirmar=null!;
    private Label identidade=null!;

    private void MontarClasses(int inicio)
    {
        aparenciaUi=pagina.GetChildren().Skip(inicio).Cast<Control>().ToArray();
        int passo=pagina.GetChildCount();
        Texto("A E T H E R W I L D",38,16,400,14,Verde);
        Texto("Escolha sua classe",36,38,680,32,Tinta);
        identidade=Texto("",36,98,500,22,Ouro);
        identidade.ClipText=true;
        Texto("Toda aparência pode usar qualquer classe.",558,98,558,17);
        Bloco(558,163,558,578,Painel);
        Texto("Classe",590,185,230,16,Verde);
        Texto("Equipamento inicial",835,185,240,16,Verde);
        foreach(var c in Enum.GetValues<Classe>())
        {
            int y=228+70*opcoes.Count;
            var b=Botao("     "+c,590,y,494,58,()=>Escolher(c));
            b.Alignment=HorizontalAlignment.Left;
            opcoes.Add(c,b);
            Texto(Equipamento.Inicial(c).Descricao,835,y+15,230,16,Tinta);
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
            Estilo(b,c==classe?"195154":"23394D",c==classe?Verde:Tinta,c==classe?Verde:"");
        Equipamento.Inicial(classe).Vestir(previa);
        vitrine.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
    }
}
