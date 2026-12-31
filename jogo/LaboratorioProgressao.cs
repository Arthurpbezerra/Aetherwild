using System;
using System.Linq;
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
        coluna.AddChild(Texto("Laboratório de progressão    /    G.6",25,Ouro));
        var abas=new TabContainer{CustomMinimumSize=new(940,0)};
        coluna.AddChild(abas);
        var comparar=new VBoxContainer{Name="Equipamentos"};
        var loot=new VBoxContainer{Name="Saque"};
        var custos=new VBoxContainer{Name="Habilidades"};
        abas.AddChild(comparar);
        abas.AddChild(loot);
        abas.AddChild(custos);
        Comparar(comparar);
        Simular(loot);
        coluna=custos;
        coluna.AddChild(Texto("Simulação isolada   ·   Sem pontos distribuídos   ·   Clique na habilidade para testar o custo",16,Cinza));
        var lados=new HBoxContainer();
        coluna.AddChild(lados);
        lados.AddThemeConstantOverride("separation",16);
        Montar(lados,1);
        Montar(lados,10);
    }

    private static SpinBox Numero(Control pai,string titulo,int valor,int min,int max)
    {
        pai.AddChild(Texto(titulo,17,Cinza));
        var campo=new SpinBox{MinValue=min,MaxValue=max,Value=valor,CustomMinimumSize=new(132,36)};
        pai.AddChild(campo);
        return campo;
    }

    private static OptionButton Lista(Control pai,string[] itens,int indice=0)
    {
        var lista=new OptionButton{SizeFlagsHorizontal=SizeFlags.ExpandFill};
        foreach(var item in itens)lista.AddItem(item);
        lista.Select(indice);
        Botao(lista);
        pai.AddChild(lista);
        return lista;
    }

    private static void Comparar(VBoxContainer tela)
    {
        var comum=new HBoxContainer();
        tela.AddChild(comum);
        var seed=Numero(comum,"Seed dos bônus",42,int.MinValue,int.MaxValue);
        var alvo=Numero(comum,"   Cascardo · nível",10,1,Progressao.Limite);
        var lados=new HBoxContainer();
        tela.AddChild(lados);
        foreach(int lado in new[]{0,1})
        {
            var painel=new VBoxContainer{CustomMinimumSize=new(450,0)};
            Quadro(lados,painel);
            var topo=new HBoxContainer();
            painel.AddChild(topo);
            var classe=Lista(topo,Enum.GetNames<Classe>());
            var nivel=Numero(topo,"Nv.",10,1,Progressao.Limite);
            var arma=Lista(painel,ModeloArma.Catalogo.Select(m=>m.Nome).ToArray());
            var linha=new HBoxContainer();
            painel.AddChild(linha);
            var grau=Lista(linha,Enum.GetNames<Raridade>(),lado*2);
            var item=Numero(linha,"Arma nv.",10,1,Progressao.Limite);
            var protecao=new HBoxContainer();
            painel.AddChild(protecao);
            var traje=Lista(protecao,["Sem traje","Folha","Cedro","Ferro","Lume"],lado*2);
            var colar=new CheckBox{Text="Colar Aurora"};
            protecao.AddChild(colar);
            var dps=Texto("",21,Verde);
            var ficha=Texto("",17);
            var bonus=Texto("",16,Ouro);
            bonus.AutowrapMode=TextServer.AutowrapMode.WordSmart;
            painel.AddChild(dps);
            painel.AddChild(ficha);
            painel.AddChild(bonus);
            void Atualizar()
            {
                var modelo=ModeloArma.Catalogo[arma.Selected];
                var m=Comparacao.Medir((Classe)classe.Selected,(int)nivel.Value,modelo,(int)item.Value,
                    (Raridade)grau.Selected,(EstiloArmadura)traje.Selected,colar.ButtonPressed,(int)alvo.Value,(int)seed.Value);
                dps.Text=$"{m.Dps:0.00} dano/s   ·   {1/m.Ciclo:0.00} ataques/s";
                ficha.Text=$"Normal {m.Normal:0.00}   ·   Crítico {m.Critico:0.00} ({100*m.Perfil.Chance:0.#}%)\n"+
                    $"Vida {m.Ficha.VidaMaxima:0}   ·   Defesa {m.Ficha.Defesa}   ·   Ciclo {m.Ciclo:0.000}s\n"+
                    $"Recebe {m.Recebido:0.00}   ·   Cai no golpe {m.Golpes}\n"+
                    $"Mana {m.Ficha.ManaMaxima}   ·   Stamina {m.Ficha.StaminaMaxima}";
                bonus.Text=(modelo.Classe==Classe.Paladino?"Espada A + escudo":modelo.Classe==Classe.Ladino?"Par de adagas":"Arma")+
                    (m.Bonus.Length>0?" · "+m.Bonus:" · Sem bônus");
            }
            classe.ItemSelected+=i=>{arma.Select(Array.FindIndex(ModeloArma.Catalogo,m=>m.Classe==(Classe)i));Atualizar();};
            foreach(var lista in new[]{arma,grau,traje})lista.ItemSelected+=_=>Atualizar();
            foreach(var campo in new[]{nivel,item,alvo,seed})campo.ValueChanged+=_=>Atualizar();
            colar.Toggled+=_=>Atualizar();
            Atualizar();
        }
        tela.AddChild(Texto("Ataques básicos contínuos, arco cheio, sem extras, guarda ou pontos investidos. Trajes do kit.",16,Cinza));
    }

    private static void Simular(VBoxContainer tela)
    {
        var topo=new HBoxContainer();
        tela.AddChild(topo);
        var origem=Lista(topo,["Cascardo","Baú"]);
        var regiao=Lista(topo,["Faixa 1","Faixa 2","Faixa 3"]);
        var seed=Numero(topo,"Seed",42,int.MinValue,int.MaxValue);
        var n=Numero(topo,"Amostra",10000,1,1000000);
        var rodar=new Button{Text="Simular"};
        Botao(rodar,true);
        topo.AddChild(rodar);
        var titulo=Texto("",18,Ouro);
        tela.AddChild(titulo);
        var grade=new GridContainer{Columns=5};
        Quadro(tela,grade);
        foreach(string cab in new[]{"Raridade","Previsto","Observado","Quantidade","Desvio (p.p.)"})
            grade.AddChild(new Label{Text=cab,CustomMinimumSize=new(175,36)});
        var linhas=new Label[6,5];
        for(int i=0;i<6;i++)
        for(int j=0;j<5;j++)grade.AddChild(linhas[i,j]=Texto("",18,j==2?Verde:Claro));
        void Rodar()
        {
            var tabela=Saque.Tabela(origem.Selected==1,regiao.Selected+1);
            int total=(int)n.Value;
            var contagem=tabela.Simular((int)seed.Value,total);
            var pesos=tabela.Pesos;
            titulo.Text=$"{origem.Text} · {regiao.Text} · Seed {seed.Value:0} · {total} tentativas";
            for(int i=0;i<6;i++)
            {
                double previsto=100d*pesos[i]/pesos.Sum(),real=100d*contagem[i]/total;
                linhas[i,0].Text=i==0?"Sem item":((Raridade)(i-1)).ToString();
                linhas[i,1].Text=$"{previsto:0.00}%";
                linhas[i,2].Text=$"{real:0.00}%";
                linhas[i,3].Text=contagem[i].ToString();
                linhas[i,4].Text=$"{real-previsto:+0.00;-0.00;0.00}";
            }
        }
        rodar.Pressed+=Rodar;
        Rodar();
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
