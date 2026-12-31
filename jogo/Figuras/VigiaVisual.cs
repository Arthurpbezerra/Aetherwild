using Godot;
using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

// Autômatos de pedra com núcleo exposto e insígnias de cada ala.
internal sealed class VigiaVisual
{
    internal readonly Node3D Raiz=new();
    private readonly Node3D corpo=new(), arma=new(), aviso=new();
    private readonly Node3D[] pernas=new Node3D[2];
    private readonly StandardMaterial3D gema=new(){ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
    private readonly Color cor;

    internal VigiaVisual(Papel tipo,bool elite)
    {
        Raiz.AddChild(corpo);
        Raiz.AddChild(aviso);
        corpo.AddChild(arma);
        cor=new Color(tipo switch {Papel.Arqueiro=>"8CFF73",Papel.Bastiao=>"FFB751",
            Papel.Conjurador=>"ED93FF",Papel.Espreitador=>"FF6559",_=>"40FFED"});
        var pedra=new StandardMaterial3D{AlbedoColor=new Color("435777")};
        var junta=new StandardMaterial3D{AlbedoColor=new Color("1B233C")};
        var ouro=new StandardMaterial3D{AlbedoColor=new Color("D99C4C")};
        var luz=new StandardMaterial3D{AlbedoColor=new Color("FF7438"),ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
        Node3D P(Node3D pai,Vector3 centro,Vector3 tamanho,Material material,float angulo=0)
        {
            var no=new MeshInstance3D{Position=centro,Rotation=new(0,0,angulo),Mesh=new BoxMesh{Size=tamanho,Material=material}};
            pai.AddChild(no);
            return no;
        }
        bool tanque=tipo==Papel.Bastiao;
        P(corpo,new(0,.77f,0),new(tanque?.83f:.57f,.59f,.48f),pedra);
        P(corpo,new(0,.55f,0),new(.63f,.1f,.53f),ouro);
        P(corpo,new(0,.85f,.25f),new(.26f,.26f,.09f),ouro,.785f);
        P(corpo,new(0,.85f,.31f),new(.16f,.16f,.06f),gema,.785f);
        P(corpo,new(0,1.28f,0),new(.56f,.47f,.54f),junta);
        P(corpo,new(0,1.45f,0),new(.64f,.18f,.61f),pedra);
        P(corpo,new(0,1.28f,.28f),new(.4f,.07f,.05f),gema);
        for(int i=0;i<2;i++)
        {
            int s=i*2-1;
            pernas[i]=P(corpo,new(s*.19f,.24f,0),new(.25f,.38f,.28f),junta);
            P(pernas[i],new(0,-.13f,.04f),new(.31f,.2f,.4f),pedra);
            P(corpo,new(s*(tanque?.54f:.39f),1,0),new(tanque?.45f:.23f,.28f,.49f),ouro);
            P(corpo,new(s*.43f,.8f,.19f),new(.2f,.27f,.23f),junta);
            if(tipo==Papel.Espreitador)
            {
                P(corpo,new(s*.28f,1.55f,-.13f),new(.12f,.44f,.19f),ouro,-s*.48f);
                P(arma,new(s*.45f,-.16f,.45f),new(.1f,.17f,.82f),gema);
            }
        }
        if(elite)
        {
            float topo=tipo==Papel.Bastiao?1.57f:1.54f;
            P(corpo,new(0,topo,0),new(.68f,.09f,.62f),ouro);
            for(int i=-1;i<=1;i++)
                P(corpo,new(i*.22f,topo+.1f,.25f),new(.12f,i==0?.32f:.19f,.12f),i==0?gema:ouro);
        }
        switch(tipo)
        {
            case Papel.Bastiao:
                P(arma,new(0,0,.29f),new(1.12f,1.14f,.17f),ouro);
                P(arma,new(0,0,.4f),new(.98f,1,.13f),pedra);
                P(arma,new(0,0,.49f),new(.45f,.45f,.1f),gema,.785f);
                break;
            case Papel.Sentinela:
                P(arma,new(-.5f,0,.14f),new(.09f,1.85f,.09f),ouro);
                P(arma,new(-.5f,.89f,.14f),new(.19f,.35f,.18f),gema);
                P(corpo,new(0,1.6f,0),new(.12f,.18f,.45f),gema);
                break;
            case Papel.Arqueiro:
                for(int i=-3;i<=3;i++)P(arma,new(-.3f,i*.2f,.47f-.04f*i*i),new(.1f,.23f,.14f),ouro);
                P(arma,new(-.3f,0,.1f),new(.025f,1.2f,.025f),gema);
                P(corpo,new(.22f,1.15f,-.36f),new(.26f,.95f,.26f),ouro,-.4f);
                P(aviso,Vector3.Zero,new(.085f,.085f,.9f),luz);
                break;
            case Papel.Conjurador:
                for(int i=0;i<5;i++)P(corpo,new(0,1.55f+i*.09f,0),new(.83f-.14f*i,.1f,.83f-.14f*i),i==1?ouro:junta);
                P(arma,new(0,0,.4f),new(.32f,.32f,.32f),gema,.785f);
                aviso.AddChild(new MeshInstance3D{Mesh=new TorusMesh{InnerRadius=2.04f,OuterRadius=2.2f,Material=luz}});
                break;
            case Papel.Espreitador:
                P(aviso,new(0,0,3.4f),new(.28f,.045f,6.8f),luz);
                break;
        }
    }

    internal void Posar(Cascardo h)
    {
        corpo.Position=MalhaGodot.World(h.Posicao);
        bool prepara=h.Acao==AcaoInseto.Preparo,ataca=h.Acao==AcaoInseto.Golpe;
        float carga=prepara?h.Tempo/h.Preparo:0;
        float golpe=ataca?Mathf.Sin(Mathf.Pi*h.Tempo/h.DuracaoGolpe):0;
        float marcha=h.Acao is AcaoInseto.Patrulha or AcaoInseto.Perseguicao or AcaoInseto.Retorno?Mathf.Sin(h.Tempo*12):0;
        float baixo=h.Tipo==Papel.Espreitador?.3f:0;
        corpo.Rotation=new(baixo-.18f*carga+.25f*golpe,Mathf.Atan2(h.Frente.X,-h.Frente.Y),h.Vida.Vivo?0:h.Tempo*3);
        for(int i=0;i<2;i++)pernas[i].Position=new((2*i-1)*.19f,.24f,(2*i-1)*.14f*marcha);
        gema.AlbedoColor=h.Impacto>0?Colors.White:prepara?new Color("FF4222"):cor;
        arma.Position=new(0,.82f+carga*(h.Tipo==Papel.Conjurador?1.44f:.16f),.29f+.39f*golpe);
        arma.Rotation=new(h.Tipo==Papel.Sentinela?1.48f*golpe-.42f*carga:0,0,0);
        aviso.Visible=false;
        if(h.Tipo==Papel.Conjurador && (prepara || ataca))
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
        if(h.Tipo==Papel.Espreitador && prepara)
        {
            aviso.Visible=true;
            aviso.Position=corpo.Position+Vector3.Up*.08f;
            aviso.Rotation=new(0,corpo.Rotation.Y,0);
        }
    }
}
