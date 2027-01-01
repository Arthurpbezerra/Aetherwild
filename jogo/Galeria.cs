using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Cubetuzas.WorldGen;
using Raca=Cubetuzas.Figuras.Especie;

[Tool]
public partial class Galeria : Node3D
{
    private int comparar=0;
    [Export(PropertyHint.Enum,"Estilos,Espécies,Jogador e morador,Três vistas,Só jogador,Só morador")]
    public int Comparar { get=>comparar; set { comparar=value; Agendar(); } }

    private int vista=0;
    [Export(PropertyHint.Enum,"Frente,Perfil,Costas,Três quartos")]
    public int Vista { get=>vista; set { vista=value; Agendar(); } }

    private int especie=0;
    [Export(PropertyHint.Enum,"Humano,Elfo,Anão")]
    public int Especie { get=>especie; set { especie=value; Agendar(); } }

    private int estilo=1;
    [Export(PropertyHint.Enum,"Masculino,Feminino")]
    public int Estilo { get=>estilo; set { estilo=value; Agendar(); } }

    private int corpo=0;
    [Export(PropertyHint.Enum,"Regular,Robusto,Esbelto")]
    public int Corpo { get=>corpo; set { corpo=value; Agendar(); } }

    private int penteado=2;
    [Export(PropertyHint.Enum,"Raspado,Franja,Longo,Coque,Coque alto,Rabo alto,Trança lateral,Tranças curtas,Médio")]
    public int Penteado { get=>penteado; set { penteado=value; Agendar(); } }

    private int roupa=0;
    [Export(PropertyHint.Enum,"Túnica,Faixa,Couro,Manto,Placas,Gala")]
    public int Roupa { get=>roupa; set { roupa=value; Agendar(); } }

    private int elmo=0;
    [Export(PropertyHint.Enum,"Nenhum,Leve,Médio,Pesado,Místico")]
    public int Elmo { get=>elmo; set { elmo=value; Agendar(); } }

    private int armadura=0;
    [Export(PropertyHint.Enum,"Nenhuma,Leve,Média,Pesada,Mística")]
    public int Armadura { get=>armadura; set { armadura=value; Agendar(); } }

    private int morador=1;
    [Export(PropertyHint.Enum,"Nara,Lia do Vale,Cora do Vale,Tami do Vale,Nilo do Vale,Ravi Pedraverde,Nilo Pedraverde")]
    public int Morador { get=>morador; set { morador=value; Agendar(); } }

    [ExportToolButton("Atualizar")]
    public Callable Atualizar=>Callable.From(Agendar);

    private bool pendente;
    public override void _EnterTree()=>Agendar();

    private void Agendar()
    {
        if(!Engine.IsEditorHint() || !IsInsideTree() || pendente)return;
        pendente=true;
        Callable.From(Recriar).CallDeferred();
    }

    private void Recriar()
    {
        pendente=false;
        if(!Engine.IsEditorHint() || !IsInsideTree())return;
        ulong inicio=Time.GetTicksUsec();
        var novo=new Node3D{Name="PreviaTemporaria"};
        try { Montar(novo); }
        catch { novo.Free(); throw; }
        var antigo=GetNodeOrNull<Node3D>("PreviaTemporaria");
        if(antigo!=null && antigo.Owner==null)
        {
            RemoveChild(antigo);
            antigo.QueueFree();
        }
        // Sem Owner, os modelos não são serializados na cena.
        AddChild(novo,false,InternalMode.Back);
        GD.Print($"Galeria · {novo.GetChildCount()} modelos · montagem {(Time.GetTicksUsec()-inicio)/1000.0:F1} ms");
    }

    private (string,ModeloD) Visitante()
    {
        if(Morador==0)return ("Nara",Terreno.VisualNara());
        // Pontos de referência da seed 42, sem gerar o continente.
        var (x,y,setor,indice,oficio)=Morador switch {
            1=>(389,710,0,10,Oficio.Costura),
            2=>(405,710,0,8,Oficio.Cultivo),
            3=>(389,694,0,11,Oficio.Guia),
            4=>(405,694,0,9,Oficio.Carpintaria),
            5=>(374,883,1,7,Oficio.Guia),
            _=>(374,895,1,9,Oficio.Carpintaria)};
        var ficha=Habitante.Identidade(new Relevo(42),42,x,y,setor,indice,
            setor==0?"Vila Cedro":"Alta Pedra",oficio);
        return (ficha.Nome,ficha.Montar());
    }

    internal void Montar(Node3D grupo)
    {
        var visual=Aparencia.Inicial(0,(EstiloVisual)Estilo) with {
            Especie=(Raca)Especie,Corpo=(CorpoVisual)Corpo,Corte=(Corte)Penteado,
            Roupa=(RoupaVisual)Roupa,Barba=BarbaVisual.Nenhuma};
        float angulo=Vista switch {1=>90,2=>180,3=>35,_=>0};
        void Exibir(string nome,ModeloD modelo,float coluna,float giro,bool jogador=true)
        {
            var avatar=new Avatar(visual:modelo);
            var raiz=avatar.Raiz;
            grupo.AddChild(raiz,true);
            if(jogador)
            {
                var tipo=(EstiloArmadura)Armadura;
                avatar.TrocarTraje(new Traje((EstiloArmadura)Elmo,tipo,tipo,tipo,tipo,false));
            }
            raiz.Position=new(coluna*2.45f,0,0);
            raiz.RotationDegrees=new(0,giro,0);
            raiz.AddChild(new Label3D{Text=nome,Position=new(0,3.7f,0),PixelSize=.008f,
                FontSize=36,OutlineSize=8,Billboard=BaseMaterial3D.BillboardModeEnum.Enabled});
        }
        string estiloNome=Estilo==1?"Feminino":"Masculino";
        switch(Comparar)
        {
            case 0:
                Exibir(estiloNome,visual.Montar(),-.5f,angulo);
                Exibir(Estilo==1?"Masculino":"Feminino",(visual with {Estilo=(EstiloVisual)(1-Estilo)}).Montar(),.5f,angulo);
                break;
            case 1:
                string[] nomes=["Humano","Elfo","Anão"];
                for(int i=0;i<3;i++)Exibir(nomes[i],(visual with {Especie=(Raca)i}).Montar(),i-1,angulo);
                break;
            case 2: case 5:
                if(Comparar==2)Exibir(estiloNome,visual.Montar(),-.5f,angulo);
                var (nome,modelo)=Visitante();
                Exibir(nome,modelo,Comparar==2?.5f:0,angulo,false);
                break;
            case 3:
                Exibir("Frente",visual.Montar(),-1,0);
                Exibir("Perfil",visual.Montar(),0,90);
                Exibir("Costas",visual.Montar(),1,180);
                break;
            default: Exibir(estiloNome,visual.Montar(),0,angulo); break;
        }
    }
}
