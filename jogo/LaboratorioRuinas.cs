using System;
using System.Collections.Generic;
using System.Linq;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Cubetuzas.WorldGen;
using Godot;

// Simulação em memória. Nenhum Terreno ou arquivo de partida é carregado.
public partial class LaboratorioRuinas : Control
{
    private readonly SpinBox seed=new(){MinValue=int.MinValue,MaxValue=int.MaxValue,Value=42};
    private readonly SpinBox porta=new(){MaxValue=15};
    private readonly SpinBox nivel=new(){MinValue=1,MaxValue=20,Value=1};
    private readonly Label resumo=new(),resultado=new();
    private readonly List<Cascardo> grupo=[];
    private Expedicoes visita=new();
    private Ruinas planta=null!;
    private Cascardo chefe=null!;
    private int chave,lv;

    public override void _Ready()
    {
        var barra=new HBoxContainer{Position=new(22,18)};
        AddChild(barra);
        void Campo(string nome,SpinBox valor)
        {
            barra.AddChild(new Label{Text="   "+nome+" "});
            barra.AddChild(valor);
        }
        Campo("Seed",seed);
        Campo("Entrada",porta);
        Campo("Nível",nivel);
        void Botao(string nome,Action acao)
        {
            var b=new Button{Text=nome};
            barra.AddChild(b);
            b.Pressed+=acao;
        }
        Botao("Gerar",Gerar);
        Botao("Simular vitória",Vencer);
        AddChild(resumo);
        AddChild(resultado);
        resultado.Position=new(24,62);
        resultado.Modulate=new Color("ffd889");
        Resized+=QueueRedraw;
        if(!OS.GetCmdlineUserArgs().Contains("--validar-48")){Gerar();return;}
        try
        {
            foreach(int n in new[]{1,10,20})
            {
                nivel.Value=n;
                Gerar();
                Vencer();
                GD.Print(resumo.Text.Replace("\n"," / ")+" "+resultado.Text);
            }
            GD.Print("PASS H.6 laboratório isolado");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }

    private void Gerar()
    {
        chave=(int)seed.Value;
        lv=(int)nivel.Value;
        planta=new Ruinas(chave,(int)porta.Value);
        visita=new();
        visita.Iniciar(planta);
        visita.Desafios.Instalar();
        grupo.Clear();
        grupo.AddRange(Cascardo.Guarnicao(planta,lv,0,grupo));
        chefe=Cascardo.Invocar(planta,lv,grupo);
        resultado.Text=$"Ruínas da Floresta   /   Seed {chave}   ·   Entrada {planta.Entrada}   ·   Nível {lv}   ·   Simulação isolada";
        resumo.Text=$"PLANTA CONECTADA   ·   {planta.Salas.Length} salas\n{grupo.Count} vigias   ·   {grupo.Count(h=>h.Elite)} elites\n{chefe.Nome}   ·   {chefe.Vida.Maxima} PV\n\nDPS BÁSICO    /    Nv. 1  ·  10  ·  20\n";
        foreach(var c in Enum.GetValues<Classe>())
        {
            var m=ModeloArma.Catalogo.First(a=>a.Classe==c);
            float Dps(int n)=>Comparacao.Medir(c,n,m,n,Raridade.Comum,EstiloArmadura.Medio,false,n,42).Dps;
            resumo.Text+=$"\n{c}    {Dps(1):F1}   ·   {Dps(10):F1}   ·   {Dps(20):F1}";
        }
        resumo.Text+="\n\nArma comum · traje médio\nAlvo neutro · sem habilidades\n\nOs números indicam vigias por sala.\nGerar restaura a simulação.";
        QueueRedraw();
    }

    private void Vencer()
    {
        if(!chefe.Vida.Vivo)return;
        foreach(var m in new[]{Marco.Chave,Marco.Portao,Marco.Alavanca})visita.Desafios.Ativar(m);
        foreach(var h in grupo.Append(chefe))
        {
            h.Receber(100000);
            if(!visita.Vencer(h,chave,2))throw new InvalidOperationException(h.Nome);
        }
        var premio=visita.Tesouro.Pendentes.Last().Item;
        if(premio.Modelo!=ModeloArma.Seiva.Chave || visita.Vencer(chefe,chave,2))
            throw new InvalidOperationException("Prêmio do chefe");
        visita.Tesouro.Abrir(chave,new Bau(planta.Entrada,planta.Tesouro.Centro,2,lv));
        var cofre=new Bau(planta.Entrada+32,visita.Desafios.Arena.Destino.Centro,2,lv,true);
        if(!visita.Tesouro.Abrir(chave,cofre) || visita.Tesouro.Abrir(chave,cofre))
            throw new InvalidOperationException("Baú de relíquias");
        resultado.Text=$"Vitória   ·   Seiva Ancestral Nv. {lv}   ·   {visita.Tesouro.Pendentes.Count} itens · Relíquia {visita.Tesouro.Pendentes.Last().Item.Raridade}   ·   Região de saque 2";
        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero,Size),new Color("111922"));
        if(planta==null)return;
        float lado=Math.Max(120,Math.Min(Size.X-370,Size.Y-120));
        resumo.Position=new(lado+42,110);
        Vector2 P(Sala s)=>new Vector2(20,100)+new Vector2(s.X,Ruinas.Lado-s.Y)*(lado/Ruinas.Lado);
        foreach(var s in planta.Salas.Skip(1))DrawLine(P(s),P(planta.Salas[s.Pai]),new Color("927653"),6);
        for(int i=0;i<planta.Salas.Length;i++)
        {
            var s=planta.Salas[i];
            int n=grupo.Count(h=>h.Id/2==i && h.Vida.Vivo);
            string nome=s.Tipo switch {TipoSala.Salao=>"Ala",TipoSala.Saguao=>"Saguão",_=>s.Tipo.ToString()};
            var cor=s.Tipo switch {TipoSala.Arena=>"973d4f",TipoSala.Tesouro=>"906426",TipoSala.Segredo=>"67497f",_=>"24575b"};
            DrawRect(new Rect2(P(s)-new Vector2(39,20),new Vector2(78,40)),new Color(cor));
            DrawString(ThemeDB.FallbackFont,P(s)+new Vector2(-39,5),nome+(n>0?$" {n}":""),HorizontalAlignment.Center,78,13);
        }
    }
}
