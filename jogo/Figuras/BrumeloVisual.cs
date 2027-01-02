using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

namespace Cubetuzas.Figuras;

internal sealed class BrumeloVisual
{
    internal readonly Node3D Raiz=new(){Name="Brumelo",Scale=Vector3.One*(.082f*Escalas.PorteBrumelo)};
    private readonly Node3D dorso,cabeca,cauda,lenco;
    private readonly Node3D[] patas=new Node3D[4],orelhas=new Node3D[2];

    internal readonly EspeciePet Especie;
    internal BrumeloVisual(EspeciePet especie=EspeciePet.Brumelo)
    {
        Especie=especie;
        Raiz.Name=especie.ToString();
        bool lua=especie==EspeciePet.Luneco;
        V[] paleta=[V.Zero,new(.56f,.18f,.09f),new(.95f,.39f,.09f),new(1,.68f,.22f),
            new(1,.89f,.66f),new(.15f,.08f,.13f),new(.08f,.39f,.39f),new(.23f,.83f,.64f),V.One];
        if(lua)paleta=[V.Zero,new(.15f,.13f,.33f),new(.32f,.34f,.73f),new(.60f,.64f,.96f),
            new(.93f,.94f,1),new(.06f,.05f,.18f),new(.12f,.60f,.73f),new(1,.72f,.22f),V.One];
        var material=new StandardMaterial3D{VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
        Node3D Parte(Node3D pai,Vector3 centro,params (int x,int y,int z,int l,int h,int p,byte cor)[] blocos)
        {
            var grade=new Grade(32);
            foreach(var b in blocos)
            for(int x=b.x;x<b.x+b.l;x++)
            for(int y=b.y;y<b.y+b.h;y++)
            for(int z=b.z;z<b.z+b.p;z++) grade[x+16,15-z,y+8]=b.cor;
            var pivo=new Node3D{Position=centro};
            pai.AddChild(pivo);
            pivo.AddChild(new MeshInstance3D{Position=new(-16,-8,16),MaterialOverride=material,
                Mesh=MalhaGodot.Upload(Mesher.Build(grade,paleta))});
            return pivo;
        }
        Raiz.AddChild(new MeshInstance3D{
            Mesh=new CylinderMesh{TopRadius=5.6f,BottomRadius=5.6f,Height=.04f,RadialSegments=12},
            Position=Vector3.Up*.06f,
            MaterialOverride=new StandardMaterial3D{ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency=BaseMaterial3D.TransparencyEnum.Alpha,AlbedoColor=new Color("17213157")}
        });
        dorso=Parte(Raiz,new(0,6,0),(-5,-2,-6,10,5,11,2),(-4,-3,-5,8,2,9,4),
            (-4,3,-5,8,1,8,3),(-3,3,-4,6,1,2,1),(-3,3,-1,6,1,1,1));
        cabeca=Parte(dorso,new(0,3,4),(-5,-3,-3,10,7,7,2),(-4,4,-2,8,1,5,3),
            (-4,-3,4,8,2,1,4),(-2,-3,5,4,3,2,4),(-1,-1,6,2,1,2,5),
            (-4,-1,4,2,3,1,5),(2,-1,4,2,3,1,5),(-4,1,4,1,1,1,8),(2,1,4,1,1,1,8),
            (-1,2,4,2,2,1,4),(-5,-2,4,1,1,1,3),(4,-2,4,1,1,1,3));
        if(lua)Parte(cabeca,new(0,2,4),(-2,0,0,4,1,1,7),(-2,1,0,1,1,1,7),(1,1,0,1,1,1,7));
        lenco=Parte(dorso,new(0,0,1),(-6,-2,-1,12,6,2,6),(-5,4,-1,10,1,2,7),
            (-2,4,-3,4,1,2,7),(-1,4,-4,2,1,1,3));
        lenco.Visible=false;
        cauda=lua?Parte(dorso,new(0,1,-5),(-2,-1,-3,4,4,4,3),(-1,0,-4,2,3,2,4),
            (-1,3,-3,2,1,2,8)):Parte(dorso,new(0,0,-5),(-1,-1,-3,2,3,4,1),(-2,0,-6,4,4,4,2),
            (-2,3,-7,4,3,4,3),(-1,6,-7,2,2,3,4));
        for(int i=0;i<2;i++)
        {
            int s=i*2-1;
            if(lua)
            {
                // Orelha de lebre com borda clara, interior dourado e ponta escalonada.
                orelhas[i]=Parte(cabeca,new(s*3,3,0),(-1,0,-1,2,3,2,1),(-2,2,-1,4,5,2,2),
                    (-1,6,-1,2,3,2,3),(-1,3,1,2,4,1,7),(-1,7,1,2,1,1,4));
                Parte(cabeca,new(4*s,0,3),(-1,-2,0,2,1,2,4),(-1,-1,1,2,1,1,6));
                Parte(dorso,new(4*s,0,-3),(-2,-2,-2,4,5,4,2),(-1,2,-1,2,2,2,3));
            }
            else orelhas[i]=Parte(cabeca,new(s*3,4,0),(-2,0,-1,4,3,2,6),(-1,3,-1,2,2,2,7),(-1,1,1,2,2,1,7));
            for(int j=0;j<2;j++)
                patas[i*2+j]=Parte(Raiz,new(s*3,0,j*7-4),(-1,0,-1,2,5,3,1),(-1,0,-1,2,2,4,5));
        }
    }

    internal Node3D Retrato(bool amigo)
    {
        lenco.Visible=amigo;
        Raiz.RotationDegrees=new(0,28,0);
        return Raiz;
    }

    internal void Atualizar(Brumelo b,float dt)
    {
        lenco.Visible=b.Amigo;
        Raiz.Position=MalhaGodot.World(b.Posicao);
        float alvo=Mathf.Atan2(b.Frente.X,-b.Frente.Y);
        Raiz.Rotation=new(0,dt==0?alvo:Mathf.RotateToward(Raiz.Rotation.Y,alvo,dt*7),0);
        float tempo=b.Tempo,onda=Mathf.Sin(tempo*3);
        bool alerta=b.Estado==Comportamento.Alerta;
        float passo=b.Estado is Comportamento.Passeio or Comportamento.Fuga?Mathf.Sin(b.Percurso*6):0;
        bool lua=Especie==EspeciePet.Luneco;
        float salto=lua?Mathf.Max(0,passo):0;
        dorso.Position=new(0,6+.16f*onda+.4f*Mathf.Abs(passo)+salto,0);
        cabeca.Rotation=new(alerta?-.19f:.05f*onda,.12f*Mathf.Sin(tempo*2),0);
        cauda.Rotation=new(.10f*onda,.34f*Mathf.Sin(tempo*4),0);
        for(int i=0;i<2;i++) orelhas[i].Rotation=new(0,0,(1-2*i)*(alerta?.08f:.44f+.08f*onda));
        for(int i=0;i<4;i++)
        {
            float fase=lua?(i%2==0?-passo:passo):(i is 0 or 3?passo:-passo);
            patas[i].Position=new(i<2?-3:3,Mathf.Max(0,fase)+salto,i%2*7-4+fase*1.3f);
        }
    }
}
