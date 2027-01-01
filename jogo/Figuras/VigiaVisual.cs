using Godot;
using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

internal sealed class VigiaVisual
{
    internal readonly Node3D Raiz=new();
    private readonly Node3D corpo=new(),busto=new(),aviso=new();
    private readonly Node3D[] pernas=new Node3D[2],bracos=new Node3D[2],cristais=new Node3D[3];
    private readonly StandardMaterial3D gema=new(){ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
    private readonly Color cor;
    private readonly bool elite;

    private static MeshInstance3D Peca(Node3D pai,string nome,Vector3 pos)
    {
        var m=new MeshInstance3D{Mesh=GD.Load<ArrayMesh>($"res://Assets/Vigias/{nome}.vox")
            ??throw new System.InvalidOperationException("Reimporte "+nome),Position=pos};
        pai.AddChild(m);
        return m;
    }

    internal VigiaVisual(Papel tipo,bool elite)
    {
        this.elite=elite;
        Raiz.AddChild(corpo);
        Raiz.AddChild(aviso);
        corpo.AddChild(busto);
        cor=new Color(tipo switch {Papel.Arqueiro=>"8CFF73",Papel.Bastiao=>"FFB751",
            Papel.Conjurador=>"ED93FF",Papel.Espreitador=>"FF6559",_=>"40FFED"});
        float largura=tipo switch {Papel.Bastiao=>1.24f,Papel.Espreitador=>.88f,_=>1};
        Peca(busto,"Placa",Vector3.Zero).Scale=new(largura,1,1);
        Peca(busto,tipo.ToString(),new(0,-.22f,0));
        Peca(busto,"Elmo",new(0,.65f,0));
        Peca(busto,"Visor",new(0,.73f,.322f)).MaterialOverride=gema;
        if(elite)Peca(busto,"Coroa",new(0,1.26f,0));
        for(int i=0;i<2;i++)
        {
            int lado=2*i-1;
            pernas[i]=Peca(corpo,"Bota",new(lado*.18f,0,0));
            bracos[i]=new(){Position=new(lado*.47f*largura,.54f,0)};
            busto.AddChild(bracos[i]);
            Peca(bracos[i],elite?"BracoElite":"Braco",new(0,-.64f,0));
        }
        var luz=new StandardMaterial3D{AlbedoColor=new Color("FF7438"),ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
        switch(tipo)
        {
            case Papel.Sentinela:
                Peca(bracos[0],"Espada",new(0,-.65f,-.13f)).RotationDegrees=new(90,0,0);
                break;
            case Papel.Bastiao:
                Peca(bracos[1],"Escudo",new(-.46f,-1,.37f));
                break;
            case Papel.Arqueiro:
                Peca(bracos[0],"Arco",new(0,-.56f,.52f));
                Peca(aviso,"Flecha",Vector3.Zero).MaterialOverride=luz;
                break;
            case Papel.Conjurador:
                for(int i=0;i<3;i++)cristais[i]=Peca(busto,"Cristal",Vector3.Zero);
                aviso.AddChild(new MeshInstance3D{Mesh=new TorusMesh{InnerRadius=Cascardo.RaioMagia-.15f,
                    OuterRadius=Cascardo.RaioMagia,Material=luz}});
                break;
            case Papel.Espreitador:
                foreach(var b in bracos)Peca(b,"Adaga",new(0,-.6f,0)).RotationDegrees=new(86,0,0);
                aviso.AddChild(new MeshInstance3D{Position=new(0,0,3.4f),Mesh=new PlaneMesh{
                    Size=new(.32f,6.8f),Material=luz}});
                break;
        }
        aviso.Hide();
    }

    internal void Posar(Cascardo h)
    {
        bool prepara=h.Acao==AcaoInseto.Preparo,ataca=h.Acao==AcaoInseto.Golpe;
        float carga=prepara?Mathf.Clamp(h.Tempo/h.Preparo,0,1):0;
        float golpe=ataca?Mathf.Sin(Mathf.Pi*h.Tempo/h.DuracaoGolpe):0;
        float marcha=h.Acao is AcaoInseto.Patrulha or AcaoInseto.Perseguicao or AcaoInseto.Retorno?Mathf.Sin(h.Tempo*14):0;
        bool mago=h.Tipo==Papel.Conjurador,agil=h.Tipo==Papel.Espreitador;
        float tempo=Time.GetTicksMsec()*.002f+h.Id;
        corpo.Position=MalhaGodot.World(h.Posicao);
        corpo.Rotation=new(0,Mathf.Atan2(h.Frente.X,-h.Frente.Y),h.Vida.Vivo?0:h.Tempo*3);
        corpo.Scale=Vector3.One*(elite?1.09f:1);
        busto.Position=new(0,mago?.78f+.06f*Mathf.Sin(tempo):agil?.46f:.57f,0);
        busto.Rotation=new((agil?.34f:0)-.16f*carga+.21f*golpe,0,0);
        for(int i=0;i<2;i++)
        {
            float passo=(2*i-1)*marcha;
            pernas[i].Visible=!mago;
            pernas[i].Position=new((2*i-1)*(agil?.24f:.18f),.08f*Mathf.Max(0,passo),.16f*passo);
            float giro=h.Tipo switch {
                Papel.Sentinela when i==0=>-1.12f*carga+.52f*golpe,
                Papel.Arqueiro=>i==0?0:-.4f-.8f*carga,
                Papel.Conjurador=>-.8f-1.45f*carga,
                Papel.Bastiao when i==1=>-.1f-.43f*golpe,
                Papel.Espreitador=>-.26f-(i==0?carga:golpe),
                _=>.25f*passo};
            bracos[i].Rotation=new(giro,0,(2*i-1)*(mago?.85f:agil?.37f:.08f));
        }
        if(mago)for(int i=0;i<3;i++)
        {
            float a=tempo+Mathf.Tau*i/3;
            cristais[i].Position=new(.88f*Mathf.Cos(a),.76f+.17f*Mathf.Sin(a*2)+.57f*carga,.72f*Mathf.Sin(a));
        }
        gema.AlbedoColor=prepara?new Color("FF4222"):h.Impacto>0?Colors.White:cor;
        aviso.Visible=false;
        if(mago && (prepara || ataca))
        {
            aviso.Visible=true;
            aviso.Position=MalhaGodot.World(h.Marca)+Vector3.Up*.09f;
        }
        if(h.Tipo==Papel.Arqueiro && ataca)
        {
            aviso.Visible=true;
            aviso.Position=MalhaGodot.World(h.Flecha);
            aviso.Rotation=new(0,corpo.Rotation.Y,0);
        }
        if(agil && prepara)
        {
            aviso.Visible=true;
            aviso.Position=corpo.Position+Vector3.Up*.08f;
            aviso.Rotation=new(0,corpo.Rotation.Y,0);
        }
    }
}
