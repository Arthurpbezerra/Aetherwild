using Godot;
using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

internal sealed class GuardiaoVisual
{
    internal readonly Node3D Raiz=new();
    private readonly Node3D corpo=new(),busto=new();
    private readonly Node3D[] bracos=new Node3D[2],pes=new Node3D[2];
    private readonly MeshInstance3D[] aneis=new MeshInstance3D[7],faixas=new MeshInstance3D[7];
    private readonly Node3D[] brotos=new Node3D[7];
    private readonly MeshInstance3D[] pedras=new MeshInstance3D[24],lascas=new MeshInstance3D[7];
    private readonly ImmediateMesh energia=new();
    private readonly StandardMaterial3D brilho=new(){ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
        VertexColorUseAsAlbedo=true,CullMode=BaseMaterial3D.CullModeEnum.Disabled,
        Transparency=BaseMaterial3D.TransparencyEnum.Alpha};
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
        Raiz.AddChild(new MeshInstance3D{Mesh=energia,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        for(int i=0;i<pedras.Length;i++)pedras[i]=Peca(Raiz,"Dedo",Vector3.Zero);
        var aro=new TorusMesh{InnerRadius=.965f,OuterRadius=1,Material=sinal,Rings=64,RingSegments=6};
        for(int i=0;i<aneis.Length;i++)
        {
            lascas[i]=Peca(Raiz,"Joia",Vector3.Zero,sinal);
            aneis[i]=new MeshInstance3D{Mesh=aro};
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
        for(int i=0;i<faixas.Length;i++)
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
        bool exposto=h.NucleoExposto;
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
        var tom=new Color(emFuria?"FF902D":"36F3DB");
        sinal.AlbedoColor=sinal.Emission=tom.Lerp(Colors.White,ativo?.35f:.14f*u);
        energia.ClearSurfaces();
        foreach(var m in pedras)m.Hide();
        foreach(var m in lascas)m.Hide();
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
        // Uma superfície transitória para arcos, marcas no chão e rastros.
        energia.SurfaceBegin(Mesh.PrimitiveType.Triangles,brilho);
        void V(Vector3 ponto,float alpha)
        {
            energia.SurfaceSetColor(new Color(tom,alpha));
            energia.SurfaceAddVertex(ponto);
        }
        void Fita(Vector3 a,Vector3 b,float raio,float alpha)
        {
            var n=(b-a).Cross(Vector3.Up).Normalized()*raio;
            V(a-n,alpha);V(b-n,alpha);V(a+n,alpha);
            V(a+n,alpha);V(b-n,alpha);V(b+n,alpha);
        }
        void Arco(Vector3 centro,float raio,float inicio,float span,float altura,float alpha)
        {
            centro+=Vector3.Up*altura;
            for(int j=0;j<48;j++)
            {
                var a=Vector3.Back.Rotated(Vector3.Up,inicio+span*j/48);
                var b=Vector3.Back.Rotated(Vector3.Up,inicio+span*(j+1)/48);
                float peso=alpha*(1-j/54f);
                Fita(centro+a*raio,centro+b*raio,.17f,peso);
                V(centro,0);V(centro+a*raio,peso*.5f);V(centro+b*raio,peso*.5f);
            }
        }
        Vector3 frente=MalhaGodot.World(h.Frente);
        float pulso=.25f+.55f*u;
        switch(ataque)
        {
            case InvestidaRaiz.Ruptura:
                float raio=ativo?h.Onda:1.4f+u;
                Anel(0,p,raio);
                Arco(p,raio,0,Mathf.Tau,.15f,.9f);
                for(int i=0;i<16;i++)
                {
                    var dir=Vector3.Right.Rotated(Vector3.Up,i*Mathf.Tau/16);
                    var a=p+Vector3.Up*.06f+dir*Mathf.Max(0,raio-4);
                    for(int j=1;j<=5;j++)
                    {
                        var b=p+Vector3.Up*.06f+dir.Rotated(Vector3.Up,.035f*Mathf.Sin(i*7+j*3))*
                            Mathf.Max(0,raio-4+j*.8f);
                        Fita(a,b,.06f,j*.17f);
                        a=b;
                    }
                }
                break;
            case InvestidaRaiz.Esmagamento:
                var centro=MalhaGodot.World(h.Marca);
                Anel(0,centro,Cascardo.Esmagamento);
                Arco(centro,Cascardo.Esmagamento*(ativo?Mathf.Sqrt(t):u),0,Mathf.Tau,.12f,ativo?1-t:pulso);
                if(ativo)for(int j=0;j<pedras.Length;j++)
                {
                    var m=pedras[j];
                    var dir=Vector3.Right.Rotated(Vector3.Up,j*2.4f);
                    m.Position=centro+dir*(.45f+Mathf.Sqrt(t)*(2+j%4))+
                        Vector3.Up*(4*t*(1-t)*(1+j%5*.45f));
                    m.Scale=Vector3.One*(.65f+j%3*.32f)*(1-t*t);
                    m.Rotation=new(j+t*7,j*2,t*5);
                    m.Show();
                }
                break;
            case InvestidaRaiz.Varredura:
                Anel(0,p,Cascardo.Varredura);
                Arco(p,Cascardo.Varredura, yaw+(ativo?t*6.28f:-u),ativo?-4.7f:Mathf.Tau,
                    ativo?.84f:.1f,ativo?1:pulso);
                break;
            case InvestidaRaiz.Investida:
                if(alerta && h.AlcanceCarga>0)Linha(0,frente,h.AlcanceCarga,2*Cascardo.RaioCarga);
                var origem=MalhaGodot.World(h.PartidaCarga)+Vector3.Up*.13f;
                for(int i=-1;i<=1;i++)
                {
                    var a=origem+frente.Cross(Vector3.Up)*i*1.32f;
                    Fita(a,a+frente*(ativo?h.Percorrido:h.AlcanceCarga*u),.14f,ativo?1-t:pulso);
                }
                break;
            case InvestidaRaiz.Estilhacos:
                for(int i=-h.Pares;i<=h.Pares;i++)
                {
                    var dir=MalhaGodot.World(h.Estilhaco(i));
                    if(alerta)Linha(i+3,dir,26,2*Cascardo.LarguraEstilhaco);
                    var ponta=p+Vector3.Up*.85f+dir*(ativo?h.Voo:1.3f);
                    var m=lascas[i+3];
                    m.Position=ponta;
                    m.Rotation=new(Mathf.Pi/2,Mathf.Atan2(dir.X,dir.Z),0);
                    m.Scale=new(1.5f,2,1.5f);
                    m.Show();
                    Fita(ponta-dir*(ativo?3:.6f),ponta,.16f,.87f);
                }
                break;
            case InvestidaRaiz.Raizes:
                for(int i=0;i<h.TotalRaizes;i++)
                {
                    var alvo=MalhaGodot.World(h.Raiz(i));
                    Anel(i,alvo,Cascardo.RaioRaiz);
                    Arco(alvo,Cascardo.RaioRaiz,0,Mathf.Tau,.11f,ativo?1-t:pulso);
                    if(!ativo)continue;
                    brotos[i].Position=alvo;
                    brotos[i].Scale=new(1.25f,.12f+1.4f*bater,1.25f);
                    brotos[i].Show();
                }
                break;
        }
        energia.SurfaceEnd();
    }
}
