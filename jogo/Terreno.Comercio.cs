using Godot;
using System;
using System.Linq;
using Cubetuzas.Exploracao;
using static MenuAventura;

public partial class Terreno
{
    private FichaLocal? vendedor;
    private readonly Button abaLoja=new(){Text="Comércio",Visible=false};
    private readonly VBoxContainer paginaLoja=new(){Visible=false,CustomMinimumSize=new(640,0)};
    private static bool Atende(FichaLocal f)=>f.Trabalho is Oficio.Feira or Oficio.Carpintaria or Oficio.Forja or Oficio.Taverna;

    private void MostrarLoja(bool vender,string aviso="")
    {
        if(vendedor is not {} f)return;
        confirmarDescarte=false;
        paginaArtes.Visible=paginaBolsa.Visible=paginaFicha.Visible=false;
        foreach(var aba in new[]{abaArtes,abaFicha,abaBolsa})aba.SetPressedNoSignal(false);
        foreach(Node n in paginaLoja.GetChildren()){paginaLoja.RemoveChild(n);n.QueueFree();}
        paginaLoja.Visible=true;
        avisoBolsa.Text=aviso;
        paginaLoja.AddChild(Texto($"{f.Nome}   ·   {f.Profissao}   ·   {Bolsa.Moedas} moedas",20,Ouro));
        void Acao(Control pai,string titulo,Action usar,bool destaque=false)
        {
            var b=new Button{Text=titulo,SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};
            Botao(b,destaque);
            pai.AddChild(b);
            b.Pressed+=()=>{if(vendedor==f && paginaLoja.Visible && b.IsInsideTree())usar();};
        }
        if(f.Trabalho==Oficio.Taverna)
        {
            void Servico(bool completo)=>MostrarLoja(false,Bolsa.Descansar(completo,vidaJogador,recursos,atributos));
            Acao(paginaLoja,$"Infusão   ·   Mana completa   ·   {Inventario.Infusao} moedas",()=>Servico(false));
            Acao(paginaLoja,$"Descanso   ·   Vida, mana e vigor   ·   {Inventario.Pernoite} moedas",()=>Servico(true));
            return;
        }
        var modos=new HBoxContainer();
        paginaLoja.AddChild(modos);
        Acao(modos,"Comprar",()=>MostrarLoja(false),!vender);
        Acao(modos,"Vender",()=>MostrarLoja(true),vender);
        var estoque=Bolsa.Estoque(f);
        var itens=vender?Bolsa.Pecas.Where(i=>i.Local==LocalItem.Mochila):estoque;
        var janela=new ScrollContainer{CustomMinimumSize=new(0,296),HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};
        paginaLoja.AddChild(janela);
        var lista=new VBoxContainer{SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};
        janela.AddChild(lista);
        foreach(var item in itens)
        {
            var modelo=ModeloItem.Buscar(item.Modelo);
            int preco=Inventario.Preco(item)/(vender?2:1);
            var linha=new HBoxContainer();
            lista.AddChild(linha);
            var nome=Texto($"{modelo.Nome}  ·  Nv. {item.Nivel}  ·  {item.Raridade}",16);
            nome.CustomMinimumSize=new(390,0);
            nome.ClipText=true;
            nome.MouseFilter=Control.MouseFilterEnum.Stop;
            nome.TooltipText=modelo.Nome+"\n"+modelo.Descricao+string.Concat(item.Bonus.Select(b=>$"\n{b.Tipo} +{b.Valor:0.##}"));
            linha.AddChild(nome);
            Acao(linha,$"{(vender?"Vender":"Comprar")}   {preco} moedas",()=>
                MostrarLoja(vender,Bolsa.Negociar(f,item.Id,!vender)));
        }
        if(lista.GetChildCount()==0)lista.AddChild(Texto(vender?"Nenhuma peça solta na mochila.":"Estoque esgotado."));
    }
}
