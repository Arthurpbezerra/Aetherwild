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
    private static MeshInstance3D Peça(Node3D pai,Vector3 p,Vector3 tamanho,Material cor,float giro=0)
    {
        var m=new MeshInstance3D{Position=p,Rotation=new(0,0,giro),Mesh=new BoxMesh{Material=cor,Size=tamanho}};
        pai.AddChild(m);
        return m;
    }

    internal GuardiaoVisual()
    {
        var casca=Tinta("623827");var madeira=Tinta("A66032");var musgo=Tinta("458754");
        var pedra=Tinta("475269");var borda=Tinta("8993A0");var ouro=Tinta("F2AB48");
        Raiz.AddChild(corpo);
        corpo.AddChild(busto);
        busto.Position=Vector3.Up*1.28f;
        Peça(busto,new(0,.45f,0),new(1.52f,1.36f,1.21f),casca);
        Peça(busto,new(0,1.07f,0),new(1.9f,.47f,1.38f),pedra);
        Peça(busto,new(0,1.5f,0),new(1.18f,.85f,1.19f),madeira);
        Peça(busto,new(0,1.95f,0),new(1.37f,.24f,1.28f),musgo);
        Peça(busto,new(0,1.46f,.63f),new(1.2f,.25f,.14f),casca);
        Peça(busto,new(0,.49f,.74f),new(.83f,.83f,.27f),ouro,.785f);
        Peça(busto,new(0,.49f,.9f),new(.65f,.65f,.17f),nucleo,.785f);
        Peça(busto,new(0,2.12f,.47f),new(.46f,.55f,.51f),cristal,.785f);
        for(int i=0;i<2;i++)
        {
            int s=i*2-1;
            Peça(busto,new(.29f*s,1.46f,.72f),new(.31f,.13f,.09f),cristal,.14f*s);
            for(int j=0;j<4;j++)
            {
                Peça(busto,new(s*(.54f+j*.19f),1.8f+.19f*j,-.22f),new(.24f,.41f,.33f),j==3?cristal:casca);
                Peça(busto,new(s*(.64f-.1f*j),.15f*j,.66f),new(.16f,.32f,.23f),madeira,.35f*s);
            }
            var a=bracos[i]=Articular(busto,new(s*1.07f,1,0));
            Peça(a,new(0,-.62f,0),new(.48f,1.41f,.51f),madeira);
            Peça(a,new(0,0,0),new(.87f,.68f,1.07f),pedra);
            Peça(a,new(0,.36f,0),new(.83f,.18f,.97f),musgo);
            Peça(a,new(0,-1.19f,.13f),new(.78f,.78f,.88f),pedra);
            Peça(a,new(0,-.88f,.13f),new(.83f,.15f,.93f),ouro);
            Peça(a,new(0,-1.25f,.59f),new(.31f,.31f,.1f),cristal,.785f);
            var pe=pes[i]=Articular(corpo,new(s*.48f,0,0));
            Peça(pe,new(0,.79f,0),new(.61f,1.32f,.73f),casca);
            Peça(pe,new(0,.41f,0),new(.76f,.55f,.86f),pedra);
            Peça(pe,new(0,.64f,0),new(.79f,.1f,.91f),borda);
            for(int j=-1;j<=1;j++)
            {
                Peça(pe,new(j*.27f,.17f,.26f),new(.24f,.32f,1.13f-.12f*Mathf.Abs(j)),madeira);
                Peça(a,new(j*.24f,-1.66f,.21f),new(.21f,.31f,.6f),borda);
            }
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
                for(int k=0;k<4;k++)
                    Peça(ramo,new(0,.23f+.42f*k,.95f-.13f*k),new(.36f-.055f*k,.47f,.34f),k==3?cristal:madeira);
            }
        }
        for(int i=0;i<5;i++)faixas[i]=Peça(Raiz,Vector3.Zero,Vector3.One,sinal);
    }

    internal void Posar(Cascardo h)
    {
        var p=MalhaGodot.World(h.Posicao);
        float yaw=Mathf.Atan2(h.Frente.X,-h.Frente.Y);
        bool alerta=h.Acao==AcaoInseto.Preparo,ativo=h.Acao==AcaoInseto.Golpe;
        float u=alerta?Mathf.Clamp(h.Tempo/h.Preparo,0,1):0;
        float t=ativo?Mathf.Clamp(h.Tempo/h.DuracaoGolpe,0,1):0;
        float volta=h.Acao==AcaoInseto.Recuperacao?Mathf.Min(1,h.Tempo*4):0;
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
            pes[i].Position=new(s*.48f,.17f*Mathf.Max(0,s*passo),s*.31f*passo);
            float armar=ataque switch {InvestidaRaiz.Esmagamento=>2.65f,InvestidaRaiz.Ruptura=>2.25f,
                InvestidaRaiz.Raizes=>1.85f,InvestidaRaiz.Estilhacos=>1.48f,_=>.55f};
            float ang=ativo?Mathf.Lerp(armar,ataque==InvestidaRaiz.Investida?1.4f:.35f,Mathf.Min(1,t*4)):u*armar;
            bracos[i].Rotation=new(-ang+s*.23f*passo,0,s*(.11f+(giro?1.36f:ataque==InvestidaRaiz.Raizes?.8f:.27f)*(ativo?1-t:u)));
        }
        cristal.AlbedoColor=cristal.Emission=h.Impacto>0?Colors.White:new Color(h.Furioso?"FF683B":"43FFBF");
        nucleo.AlbedoColor=nucleo.Emission=new Color(volta>0?"FFF592":"603827");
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
            m.Scale=new(largura,ativo?.36f:.05f,alcance);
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
