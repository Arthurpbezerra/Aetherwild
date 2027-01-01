using Godot;
using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

internal sealed class CascardoVisual
{
    internal readonly Node3D Raiz=new(){Name="Cascardo"};
    private readonly MeshInstance3D casco=new();
    private readonly MeshInstance3D[] coxas=new MeshInstance3D[6],tibias=new MeshInstance3D[6],presas=new MeshInstance3D[2];
    private readonly StandardMaterial3D aviso=new(){VertexColorUseAsAlbedo=true,
        EmissionEnabled=true,Emission=new Color("FF4620"),EmissionEnergyMultiplier=.75f};
    private Casco? atual;

    // O cache de recursos do Godot compartilha as malhas entre membros do bando.
    private static ArrayMesh Peca(string nome)=>GD.Load<ArrayMesh>($"res://Assets/Cascardos/{nome}.vox")
        ?? throw new System.InvalidOperationException("Reimporte Cascardos/"+nome+".vox");

    internal CascardoVisual()
    {
        Raiz.AddChild(casco);
        for(int i=0;i<6;i++)
        {
            var junta=new Node3D();
            Raiz.AddChild(junta);
            junta.AddChild(coxas[i]=new());
            junta.AddChild(tibias[i]=new());
            if(i<2)
            {
                presas[i]=new(){Mesh=Peca("Presa"),Scale=new(i==0?-1:1,1,1)};
                casco.AddChild(presas[i]);
            }
        }
        Montar(Casco.Folha);
    }

    private void Montar(Casco tipo)
    {
        if(atual==tipo)return;
        atual=tipo;
        var coxa=Peca(tipo+"Coxa");
        var tibia=Peca(tipo+"Tibia");
        casco.Mesh=Peca(tipo.ToString());
        for(int i=0;i<6;i++)
        {
            coxas[i].Mesh=coxa;
            tibias[i].Mesh=tibia;
            var junta=coxas[i].GetParent<Node3D>();
            int lado=i<3?-1:1;
            int par=i%3-1;
            junta.Position=new(lado*(tipo==Casco.Corredor?.21f:.29f),0,par*.32f);
            junta.Rotation=new(0,(lado<0?Mathf.Pi:0)-lado*par*.51f,0);
        }
        Pose(0,0,0,0,0);
    }

    internal void Posar(Cascardo h,bool efeitos=true)
    {
        Montar(h.Variante);
        Raiz.Position=MalhaGodot.World(h.Posicao);
        Raiz.Rotation=new(0,Mathf.Atan2(h.Frente.X,-h.Frente.Y),0);
        float queda=h.Vida.Vivo?0:Mathf.Clamp(h.Tempo*2,0,1);
        bool alerta=h.Acao==AcaoInseto.Preparo;
        float carga=alerta?Mathf.Clamp(h.Tempo/h.Antecipacao,0,1):0;
        float golpe=h.Acao==AcaoInseto.Golpe?Mathf.Sin(Mathf.Pi*h.Tempo/Cascardo.Janela):0;
        bool marcha=h.Acao is AcaoInseto.Patrulha or AcaoInseto.Perseguicao or AcaoInseto.Retorno;
        float passo=marcha?Mathf.Sin(h.Tempo*(h.Acao==AcaoInseto.Patrulha?9:h.Variante==Casco.Corredor?28:21)):0;
        casco.MaterialOverride=alerta || efeitos && h.Impacto>0?aviso:null;
        aviso.Emission=alerta?new Color("FF4620"):Colors.White;
        Pose(passo,carga,golpe,queda,efeitos?h.Impacto:0);
    }

    private void Pose(float passo,float carga,float golpe,float queda,float impacto)
    {
        float baseY=atual==Casco.Corredor?.39f:.29f;
        casco.Position=new(0,baseY+.035f*Mathf.Abs(passo)-.12f*carga-.16f*queda,.08f*golpe-.09f*carga);
        casco.Rotation=new(-.18f*carga+.19f*golpe-impacto,0,queda*1.45f);
        for(int i=0;i<2;i++)
        {
            int lado=i*2-1;
            presas[i].Position=new(lado*(.18f+.06f*carga),-.03f,.79f);
            presas[i].Rotation=new(0,lado*(.5f*carga-.35f*golpe),0);
        }
        // Alternância em tripés. A tíbia alonga até o piso local durante o apoio.
        for(int i=0;i<6;i++)
        {
            float fase=i%2==0?passo:-passo;
            float pe=.115f*Mathf.Max(0,fase)+.06f*queda;
            float joelho=baseY+.28f-.12f*carga+.55f*pe-.22f*queda;
            float z=.1f*fase;
            coxas[i].Position=new(.17f,joelho-.22f,z*.5f);
            coxas[i].Rotation=new(0,-fase*.25f,pe);
            tibias[i].Position=new(.43f,pe,z);
            tibias[i].Scale=new(1,(joelho-pe+.045f)*16/9,1);
        }
    }
}
