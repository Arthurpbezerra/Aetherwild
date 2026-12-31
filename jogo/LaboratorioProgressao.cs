using System;
using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using static MenuAventura;

public partial class LaboratorioProgressao : ColorRect
{
    public override void _Ready()
    {
        var painel=MenuCedro.Abrir(this);
        Color=new Color("0D151D");
        Moldura(painel);
        var coluna=new VBoxContainer();
        painel.AddChild(coluna);
        coluna.AddChild(Texto("Laboratório de progressão    /    F.6",25,Ouro));
        coluna.AddChild(Texto("Simulação isolada   ·   Sem pontos distribuídos   ·   Clique na habilidade para testar o custo",16,Cinza));
        var lados=new HBoxContainer();
        coluna.AddChild(lados);
        lados.AddThemeConstantOverride("separation",16);
        Montar(lados,1);
        Montar(lados,10);
    }

    private static void Montar(Control pai,int inicial)
    {
        var caixa=new VBoxContainer{CustomMinimumSize=new(432,0)};
        Quadro(pai,caixa);
        var classe=new OptionButton();
        var nivel=new OptionButton();
        var arma=new OptionButton();
        var topo=new HBoxContainer();
        caixa.AddChild(topo);
        foreach(var c in Enum.GetValues<Classe>())classe.AddItem(c.ToString(),(int)c);
        for(int i=1;i<=Progressao.Limite;i++)nivel.AddItem($"Nível {i}",i);
        nivel.Select(inicial-1);
        foreach(var m in ModeloArma.Catalogo)arma.AddItem(m.Nome);
        foreach(var b in new[]{classe,nivel,arma})
        {
            b.SizeFlagsHorizontal=SizeFlags.ExpandFill;
            Botao(b);
            (b==arma?(Control)caixa:topo).AddChild(b);
        }
        var resumo=Texto("",17);
        caixa.AddChild(resumo);
        var saldo=Texto("",18,Verde);
        caixa.AddChild(saldo);
        var reserva=new Recursos();
        var acoes=new Button[3];
        var detalhes=new Label[3];
        var aviso=Texto("",16,Ouro);
        Classe ClasseAtual()=>(Classe)classe.GetSelectedId();
        Habilidade ArteAtual(int i)=>Habilidade.Buscar(ClasseAtual(),i)!;
        Atributos Valores()=>Atributos.Calcular(ClasseAtual(),nivel.GetSelectedId(),default);
        void Mostrar(string mensagem)
        {
            var a=Valores();
            saldo.Text=$"Mana {reserva.Estado.Mana:0}/{a.ManaMaxima}    ·    Stamina {reserva.Estado.Stamina:0}/{a.StaminaMaxima}";
            aviso.Text=mensagem;
        }
        void Gastar(float stamina,float mana)
        {
            var resultado=reserva.Tentar(stamina,mana,()=>true);
            Mostrar(resultado==Falta.Nenhuma?"Custo aplicado":resultado+" insuficiente");
        }
        for(int i=0;i<3;i++)
        {
            int slot=i;
            var b=acoes[i]=new Button();
            Botao(b);
            caixa.AddChild(b);
            b.Pressed+=()=>Gastar(ArteAtual(slot).Stamina,ArteAtual(slot).Mana);
            caixa.AddChild(detalhes[i]=Texto("",16,Cinza));
        }
        var rodape=new HBoxContainer();
        caixa.AddChild(rodape);
        var esquiva=new Button{Text="Esquiva"};
        var cheio=new Button{Text="Repor recursos"};
        foreach(var b in new[]{esquiva,cheio}){Botao(b);rodape.AddChild(b);}
        caixa.AddChild(aviso);
        esquiva.Pressed+=()=>Gastar(Recursos.CustoEsquiva,0);
        cheio.Pressed+=()=>{reserva.Restaurar(Valores());Mostrar("Reservas cheias");};
        void Atualizar()
        {
            var a=Valores();
            int n=nivel.GetSelectedId();
            var m=ModeloArma.Catalogo[arma.Selected];
            float dano=m.Disparo is {} p?p.Dano*(m.Classe==Classe.Mago?a.Magico:a.Fisico):m.Perfil.Dano*a.Fisico;
            string xp=n==Progressao.Limite?"Teto":$"{Progressao.Custo(n)} XP para subir";
            resumo.Text=$"{xp}    ·    {Progressao.Premio(n)} XP por vitória\nVida {a.VidaMaxima:0}    ·    Ataque básico {dano:0.##}\nCascardo de mesmo nível    ·    {BalanceamentoCombate.DanoRegional(n)*a.DanoRecebido:0.##} recebido";
            for(int i=0;i<3;i++)
            {
                var h=ArteAtual(i);
                bool ok=h.Aceita(Equipamento.Inicial(m.Classe).Direita,m.Classe==Classe.Paladino);
                acoes[i].Disabled=!ok;
                acoes[i].Text=$"{h.Nome}   ·   G{h.Grau(n)}   ·   {h.Mana} mana";
                detalhes[i].Text=PainelArtes.Efeito(h,n)+"\n"+(ok?PainelArtes.Proximo(h,n):"Arma incompatível");
            }
            reserva.Restaurar(a);
            Mostrar("Valores base   ·   Arco com carga plena");
        }
        void EscolherClasse()
        {
            arma.Select(Array.FindIndex(ModeloArma.Catalogo,m=>m.Classe==ClasseAtual()));
            Atualizar();
        }
        classe.ItemSelected+=_=>EscolherClasse();
        nivel.ItemSelected+=_=>Atualizar();
        arma.ItemSelected+=_=>Atualizar();
        EscolherClasse();
    }
}
