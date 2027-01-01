using Godot;
using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

internal sealed class GuardiaoVisual
{
    internal readonly Node3D Raiz=new();
    private readonly Node3D corpo=new(),busto=new();
    private readonly Node3D[] bracos=new Node3D[2],pes=new Node3D[2];
    private readonly MeshInstance3D[] aneis=new MeshInstance3D[3],faixas=new MeshInstance3D[5];
    private readonly Node3D[] brotos=new Node3D[3];
    private readonly StandardMaterial3D cristal=Tinta("52FFBD",true),nucleo=Tinta("FFF081",true),
        sinal=Tinta("FF9C36",true);
    private static StandardMaterial3D Tinta(string hex,bool luz=false)=>new(){
        AlbedoColor=new(hex),EmissionEnabled=luz,Emission=new(hex),EmissionEnergyMultiplier=.7f};
    private static Node3D Articular(Node3D pai,Vector3 ponto)
    {
        var n=new Node3D{Position=ponto};
        pai.AddChild(n);
        return n;
    }
    private readonly Node3D[] raizes=new Node3D[2],cotovelos=new Node3D[2],dedos=new Node3D[8];
    private readonly MeshInstance3D[] placas=new MeshInstance3D[5];
    private readonly ArrayMesh[,] formas=new ArrayMesh[5,2];
    private bool emFuria;
    private float abertura;
    private static ArrayMesh Modelo(string nome)=>GD.Load<ArrayMesh>($"res://Assets/Guardiao/{nome}.vox")
        ??throw new System.InvalidOperationException("Reimporte Guardiao/"+nome);
    private static MeshInstance3D Peca(Node3D pai,string nome,Vector3 ponto,Material? luz=null)
    {
        var m=new MeshInstance3D{Mesh=Modelo(nome),Position=ponto,MaterialOverride=luz};
        pai.AddChild(m);
        return m;
    }

    private void Alternavel(int i,Node3D pai,string nome,Vector3 ponto)
    {
        placas[i]=Peca(pai,nome,ponto);
        formas[i,0]=(ArrayMesh)placas[i].Mesh;
        formas[i,1]=Modelo(nome+"Furia");
    }

    internal GuardiaoVisual()
    {
        Raiz.AddChild(corpo);
        corpo.AddChild(busto);
        busto.Position=Vector3.Up*1.28f;
        Alternavel(0,busto,"Tronco",new(0,-.22f,0));
        Peca(busto,"Mascara",new(0,1.01f,.08f));
        Peca(busto,"Olhos",new(0,1.41f,.56f),cristal);
        Peca(busto,"Joia",new(0,1.79f,.54f),cristal);
        Peca(busto,"Moldura",new(0,.015f,.65f));
        Peca(busto,"Coracao",new(0,.14f,.73f),nucleo);
        for(int i=0;i<2;i++)
        {
            int s=i*2-1;
            // Espelhamento no eixo local. Os pivôs continuam em coordenadas do busto.
            Alternavel(i+1,busto,"Galho",new(.28f*s,1.22f,-.21f));
            placas[i+1].Scale=new(s,1,1);
            raizes[i]=Peca(busto,"Raiz",new(.54f*s,-.17f,.85f));
            raizes[i].Scale=new(s,1,1);
            var a=bracos[i]=Articular(busto,new(s*1.07f,1,0));
            Peca(a,"Braco",new(0,-.91f,0));
            Peca(a,"Ombreira",new(0,-.29f,0)).Scale=new(s,1,1);
            var e=cotovelos[i]=Articular(a,new(0,-.79f,0));
            Alternavel(3+i,e,"Punho",new(0,-.83f,.12f));
            placas[3+i].Scale=new(s,1,1);
            for(int j=0;j<4;j++)
            {
                var junta=dedos[i*4+j]=Articular(e,j==3?new(-s*.34f,-.48f,.28f):new(s*(j-1)*.215f,-.73f,.26f));
                Peca(junta,"Dedo",new(0,-.41f,0));
            }
            pes[i]=Articular(corpo,new(s*.48f,0,0));
            Peca(pes[i],"Perna",Vector3.Zero).Scale=new(s,1,1);
        }
        // Marcas independentes do esqueleto, nas mesmas coordenadas usadas pelo dano.
        for(int i=0;i<3;i++)
        {
            aneis[i]=new MeshInstance3D{Mesh=new TorusMesh{InnerRadius=.91f,OuterRadius=1,Material=sinal}};
            Raiz.AddChild(aneis[i]);
            var raiz=brotos[i]=Articular(Raiz,Vector3.Zero);
            for(int j=0;j<6;j++)
            {
                var ramo=Articular(raiz,Vector3.Zero);
                ramo.Rotation=new(0,j*Mathf.Tau/6,0);
                Peca(ramo,"Espinho",new(0,0,.94f));
            }
        }
        var faixa=new PlaneMesh{Size=Vector2.One,Material=sinal};
        for(int i=0;i<5;i++)
        {
            faixas[i]=new MeshInstance3D{Mesh=faixa};
            Raiz.AddChild(faixas[i]);
        }
    }

    internal void Posar(Cascardo h)
    {
        var p=MalhaGodot.World(h.Posicao);
        float yaw=Mathf.Atan2(h.Frente.X,-h.Frente.Y);
        bool alerta=h.Acao==AcaoInseto.Preparo,ativo=h.Acao==AcaoInseto.Golpe;
        float u=alerta?Mathf.Clamp(h.Tempo/h.Preparo,0,1):0;
        float t=ativo?Mathf.Clamp(h.Tempo/h.DuracaoGolpe,0,1):0;
        bool exposto=h.Acao==AcaoInseto.Recuperacao;
        float volta=exposto?Mathf.Sin(Mathf.Pi*Mathf.Clamp(h.Tempo/h.PausaRaiz,0,1)):0;
        if(emFuria!=h.Furioso)
        {
            emFuria=h.Furioso;
            for(int i=0;i<placas.Length;i++)placas[i].Mesh=formas[i,emFuria?1:0];
        }
        abertura=Mathf.MoveToward(abertura,exposto?1:emFuria?.57f:0,(float)Raiz.GetProcessDeltaTime()*6);
        float queda=h.Vida.Vivo?0:Mathf.Min(1,h.Tempo/.8f);
        float passo=h.Acao==AcaoInseto.Perseguicao?Mathf.Sin(h.Tempo*9):0;
        var ataque=h.AcaoRaiz;
        bool giro=ataque==InvestidaRaiz.Varredura;
        float bater=ativo?Mathf.Sin(Mathf.Pi*t):0;
        corpo.Position=p-Vector3.Up*(queda*1.2f);
        corpo.Rotation=new(0,yaw,queda*1.45f);
        busto.Rotation=new(.18f*volta+.36f*bater-.17f*u,giro?(ativo?Mathf.Lerp(-1.3f,1.3f,t):-1.3f*u):0,0);
        for(int i=0;i<2;i++)
        {
            int s=i*2-1;
            raizes[i].Position=new(s*(.54f+.32f*abertura),-.17f,.85f-.12f*abertura);
            cotovelos[i].Rotation=new(-.24f-.42f*u-.22f*volta,0,-s*.16f);
            for(int j=0;j<4;j++)
                dedos[i*4+j].Rotation=new(-.24f-.86f*u-.4f*bater,0,s*(j==3?-.81f:(j-1)*.14f*abertura));
            pes[i].Position=new(s*.48f,.17f*Mathf.Max(0,s*passo),s*.31f*passo);
            float armar=ataque switch {InvestidaRaiz.Esmagamento=>2.65f,InvestidaRaiz.Ruptura=>2.25f,
                InvestidaRaiz.Raizes=>1.85f,InvestidaRaiz.Estilhacos=>1.48f,_=>.55f};
            float ang=ativo?Mathf.Lerp(armar,ataque==InvestidaRaiz.Investida?1.4f:.35f,Mathf.Min(1,t*4)):u*armar;
            bracos[i].Rotation=new(-ang+s*.23f*passo,0,s*(.11f+(giro?1.36f:ataque==InvestidaRaiz.Raizes?.8f:.27f)*(ativo?1-t:u)));
        }
        cristal.AlbedoColor=cristal.Emission=h.Impacto>0?Colors.White:new Color(h.Furioso?"FF683B":"43FFBF");
        nucleo.AlbedoColor=nucleo.Emission=new Color(exposto?"FFF6BF":emFuria?"FF9516":"19CCA2");
        sinal.AlbedoColor=sinal.Emission=new Color(ativo?"FF4523":"FFB13F");
        foreach(var m in aneis)m.Hide();
        foreach(var m in faixas)m.Hide();
        foreach(var m in brotos)m.Hide();
        if(!alerta && !ativo)return;
        void Anel(int i,Vector3 centro,float r)
        {
            var m=aneis[i];
            m.Position=centro+Vector3.Up*.085f;
            m.Scale=new(Mathf.Max(.05f,r),1,Mathf.Max(.05f,r));
            m.Show();
        }
        void Linha(int i,Vector3 dir,float alcance,float largura)
        {
            var m=faixas[i];
            m.Position=p+dir*alcance*.5f+Vector3.Up*.08f;
            m.Rotation=new(0,Mathf.Atan2(dir.X,dir.Z),0);
            m.Scale=new(largura,1,alcance);
            m.Show();
        }
        switch(ataque)
        {
            case InvestidaRaiz.Ruptura:Anel(0,p,ativo?h.Onda:1.4f+u);break;
            case InvestidaRaiz.Esmagamento:Anel(0,MalhaGodot.World(h.Marca),2.45f);break;
            case InvestidaRaiz.Varredura:Anel(0,p,4.3f);break;
            case InvestidaRaiz.Investida:
                if(alerta)Linha(0,MalhaGodot.World(h.Frente),h.AlcanceCarga,2.8f);
                break;
            case InvestidaRaiz.Estilhacos:
                for(int i=-h.Pares;i<=h.Pares;i++)Linha(i+2,MalhaGodot.World(h.Estilhaco(i)),17,1.1f);
                break;
            case InvestidaRaiz.Raizes:
                for(int i=0;i<3;i++)
                {
                    var alvo=MalhaGodot.World(h.Raiz(i));
                    Anel(i,alvo,1.35f);
                    if(!ativo)continue;
                    brotos[i].Position=alvo;
                    brotos[i].Scale=new(1,.05f+bater,1);
                    brotos[i].Show();
                }
                break;
        }
    }
}
