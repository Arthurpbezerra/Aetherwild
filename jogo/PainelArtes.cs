using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using static MenuAventura;

internal static class PainelArtes
{
    // Oito linhas de oito pixels por símbolo, na ordem de Arte.
    private static readonly ulong[] desenhos=[
        0x3C4281819F42060E,0x000824FEFE240800,0x81245A18185A2481,
        0x1818187E1834C326,0x183C7E181881423C,0x81425A7E3C241818,
        0x03070E1C38704880,0x3C42819999423C18,0x8142241818245AA5,
        0x99DB5A1818181800,0x183C7E1818183C24,0x4444115544115511,
        0x1034347AFEFE763C,0x245A818181815A24,0x01050B173E7E7C38,
        0x7EFFFFBD99815A24,0x18187E7E7E181800,0x3C4281A59981423C];
    internal static Color Cor(Classe classe)=>new(classe switch {
        Classe.Mago=>"CEADFF",Classe.Ladino=>"6FE2EC",Classe.Guerreiro=>"FF966F",
        Classe.Patrulheiro=>"97ECA1",Classe.Paladino=>"FFDB80",_=>"B6D8FF"});
    internal static void Desenhar(Control tela,Habilidade h,int x,int y,int escala,Color cor)
    {
        ulong bits=desenhos[(int)h.Tipo];
        for(int i=0;i<64;i++)
            if(((bits>>(63-i))&1)!=0)
                tela.DrawRect(new Rect2(x+i%8*escala,y+i/8*escala,escala,escala),cor);
    }

    internal static string Efeito(Habilidade h,int nivel)
    {
        float p=h.Potencia(nivel);
        return h.Tipo switch {
            Arte.Furia=>$"+{(p-1)*100:0.#}% físico por 6 s",
            Arte.Veu or Arte.Barreira=>$"{p:0.#} s de duração",
            Arte.Cura=>$"{p:0.#} de cura base",
            Arte.Teleporte=>$"{p*h.Alcance:0.#} blocos",
            _=>$"{p:0.##}x dano por impacto"};
    }
    internal static string Proximo(Habilidade h,int nivel)
    {
        int g=h.Grau(nivel);
        if(g==h.Graus.Length)return "Grau máximo";
        int n=h.Graus[g].Nivel;
        return $"Nível {n}   ·   {Efeito(h,n)}";
    }
}

public partial class Terreno
{
    private readonly VBoxContainer paginaArtes=new();
    private readonly Button abaArtes=new(){Text="Habilidades",ToggleMode=true,
        SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};

    private void AbrirArtes()
    {
        confirmarDescarte=false;
        paginaLoja.Visible=false;
        paginaFicha.Visible=paginaBolsa.Visible=false;
        paginaArtes.Visible=true;
        abaFicha.SetPressedNoSignal(false);
        abaBolsa.SetPressedNoSignal(false);
        abaArtes.SetPressedNoSignal(true);
        abaArtes.GrabFocus();
        foreach(Node n in paginaArtes.GetChildren()){paginaArtes.RemoveChild(n);n.QueueFree();}
        var classe=ClasseAtiva;
        avisoBolsa.Text=previaPontos!=investidos?"Há pontos em prévia na ficha.":"";
        if(classe==null)
        {
            paginaArtes.AddChild(Texto("Exploração livre   ·   Equipe uma arma na mochila ou experimente uma no treino.",18,Ouro));
            return;
        }
        paginaArtes.AddChild(Texto($"{classe}    ·    Nível {progressao.Nivel}    ·    Evolução automática por nível",20,Ouro));
        for(int i=0;i<3;i++)
        {
            var h=Habilidade.Buscar(classe,i)!;
            var linha=new HBoxContainer();
            Quadro(paginaArtes,linha);
            var selo=new Control{CustomMinimumSize=new(68,82)};
            selo.Draw+=()=>PainelArtes.Desenhar(selo,h,8,16,6,PainelArtes.Cor(h.Classe));
            linha.AddChild(selo);
            var info=new VBoxContainer();
            linha.AddChild(info);
            bool ok=h.Aceita(Personagem.Arma,Personagem.Escudo);
            string requisito=Equipamento.Inicial(h.Classe).Descricao;
            info.AddChild(Texto($"{i+1}   {h.Nome}    ·    Grau {h.Grau(progressao.Nivel)}    ·    {h.Mana:0} mana",20,Ouro));
            info.AddChild(Texto($"Requer {requisito}    ·    "+(ok?"Equipado":"Incompatível"),17,ok?Verde:"FF987F"));
            info.AddChild(Texto("Atual    "+PainelArtes.Efeito(h,progressao.Nivel)));
            info.AddChild(Texto(PainelArtes.Proximo(h,progressao.Nivel),17,Cinza));
        }
    }
}
