using Godot;
using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

internal sealed class TiroVisual
{
    private readonly Node3D suporte;
    private readonly bool arco;
    private readonly int estilo;
    private readonly Node3D carga;
    private readonly Node3D[] corda=new Node3D[2];
    internal const float Unidade=.43f;
    internal static readonly Vector3 EscalaArco=new(.50f,.65f,.50f);
    internal static int Altura(int estilo)=>12+estilo;
    internal static int Curva(int estilo)=>8+estilo;
    internal static int Gema(int estilo)=>20+estilo*2;
    internal Vector3 Origem=>suporte.ToGlobal(arco?Vector3.Up*.65f:Vector3.Up*(Gema(estilo)*Unidade));

    private static MeshInstance3D Caixa(Node3D pai,Vector3 pos,Vector3 tamanho,string cor)
    {
        var bloco=new MeshInstance3D{Position=pos,Mesh=new BoxMesh{Size=tamanho},
            MaterialOverride=new StandardMaterial3D{AlbedoColor=new Color(cor),ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded}};
        pai.AddChild(bloco);
        return bloco;
    }

    // +Z é a trajetória. O modelo em voo e a flecha encaixada compartilham a mesma forma.
    internal static Node3D Criar(bool arco,int estilo,bool voo=false)
    {
        var no=new Node3D();
        string cor=estilo switch {1=>"FF813F",2=>"77FFE4",_=>"52CBFF"};
        if(arco)
        {
            Caixa(no,new(0,0,.48f),new(.035f,.035f,.96f),"E2B678");
            Caixa(no,new(0,0,.96f),new(.092f,.092f,.14f),"CEE9F0");
            Caixa(no,new(0,0,.08f),new(.045f,.13f,.15f),cor);
        }
        else
        {
            Caixa(no,Vector3.Zero,new(.23f,.23f,.23f),cor).Rotation=new(.6f,.75f,.4f);
            Caixa(no,Vector3.Zero,new(.09f,.09f,.35f),"FFFADF");
        }
        if(arco && voo)foreach(Node3D parte in no.GetChildren())parte.Position-=Vector3.Back*1.03f;
        return no;
    }

    internal TiroVisual(Node3D pai,bool flecha,int modelo)
    {
        suporte=pai;
        arco=flecha;
        estilo=modelo;
        carga=Criar(arco,estilo);
        suporte.AddChild(carga);
        if(arco)for(int i=0;i<2;i++)corda[i]=Caixa(pai,Vector3.Zero,new(.1f,1,.1f),"FFF1C8");
        Atualizar(-1);
    }

    internal static float Peso(PerfilDisparo perfil,float t)=>t<0?0:
        Mathf.SmoothStep(0,1,Mathf.Clamp(Mathf.Min(t/perfil.Preparo,(perfil.Ciclo-t)/perfil.Retorno),0,1));

    internal float Puxada(float t)
    {
        var p=BalanceamentoCombate.Arco;
        float carga=Mathf.Clamp((t-p.Preparo)/p.Sustentacao,0,1);
        return (Curva(estilo)+.5f)*EscalaArco.X+(3.2f+2.4f*carga)*Peso(p,t)*Mathf.Clamp((p.Soltura+.07f-t)/.07f,0,1);
    }

    internal Transform3D Punho(bool direita,float t,float angulo,float escala=1)
    {
        var eixo=new Basis(Vector3.Right,-angulo);
        if(!arco)return new(eixo*new Basis(Vector3.Right,1.11f),new Vector3(-4,2,6));
        var mao=new Vector3(-1,4,0)+eixo*new Vector3(0,0,11);
        if(direita)return new(eixo*new Basis(Vector3.Up,Mathf.Pi/2),mao);
        return new(eixo,mao+eixo*new Vector3(0,.65f,-Puxada(t))*escala);
    }

    private Node3D[]? extras;
    internal void Atualizar(float t,Arte? arte=null)
    {
        var p=arco?BalanceamentoCombate.Arco:BalanceamentoCombate.Cajado;
        carga.Visible=t>=0 && t<p.Soltura;
        carga.Scale=Vector3.One*(1f/(float)Escalas.VoxelFigura)*(arco?1:.25f+.75f*Peso(p,t));
        if(!arco){carga.Position=Vector3.Up*(Gema(estilo)*Unidade);return;}
        var centro=new Vector3(Puxada(t),.65f,0);
        if(arte==Arte.Leque && extras==null)
        {
            extras=[Criar(true,estilo),Criar(true,estilo)];
            foreach(var seta in extras)suporte.AddChild(seta);
        }
        if(extras!=null)for(int i=0;i<2;i++)
        {
            var seta=extras[i];
            seta.Visible=arte==Arte.Leque && carga.Visible;
            seta.Scale=carga.Scale;
            seta.Position=centro;
            seta.Rotation=new(0,-Mathf.Pi/2,(i==0?-1:1)*.14f);
        }
        carga.Position=centro;
        carga.Rotation=new(0,-Mathf.Pi/2,0);
        for(int i=0;i<2;i++)
        {
            var ponta=new Vector3((Curva(estilo)+.5f)*EscalaArco.X,(i==0?-1:1)*(Altura(estilo)-.5f)*EscalaArco.Y,0);
            var d=ponta-centro;
            corda[i].Position=(ponta+centro)*.5f;
            corda[i].Scale=new(1,d.Length(),1);
            corda[i].Rotation=new(0,0,Mathf.Atan2(-d.X,d.Y));
        }
    }
}
