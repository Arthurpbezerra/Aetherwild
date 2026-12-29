using Godot;
using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

// Amostras do fio em coordenadas do mundo. Nunca alimenta a colisão.
internal sealed class Rastro
{
    private readonly ImmediateMesh fita=new();
    private readonly StandardMaterial3D tinta=new(){
        ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
        Transparency=BaseMaterial3D.TransparencyEnum.Alpha,
        VertexColorUseAsAlbedo=true,CullMode=BaseMaterial3D.CullModeEnum.Disabled};
    private readonly (Lamina Fio,float Tempo)[] pontos=new (Lamina,float)[32];
    private int n;
    private bool mudou;
    internal Rastro(Node3D pai)=>pai.AddChild(new MeshInstance3D{Mesh=fita,
        CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
    internal void Limpar()
    {
        if(n>0)fita.ClearSurfaces();
        n=0;
        mudou=false;
    }
    internal void Amostrar(Lamina fio,float tempo)
    {
        if(n>0 && tempo<pontos[n-1].Tempo)Limpar();
        if(n>0 && tempo==pontos[n-1].Tempo)return;
        int inicio=n==pontos.Length?1:0;
        while(inicio<n && tempo-pontos[inicio].Tempo>.075f)inicio++;
        if(inicio>0)
        {
            n-=inicio;
            System.Array.Copy(pontos,inicio,pontos,0,n);
        }
        pontos[n++]=(fio,tempo);
        mudou=true;
    }
    internal void Desenhar(float alpha)
    {
        if(!mudou)return;
        mudou=false;
        fita.ClearSurfaces();
        if(n<2)return;
        fita.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip,tinta);
        for(int i=0;i<n;i++)
        {
            var f=pontos[i].Fio;
            fita.SurfaceSetColor(new Color(.4f,.85f,1,0));
            fita.SurfaceAddVertex(MalhaGodot.World(f.Base));
            fita.SurfaceSetColor(new Color(.85f,.98f,1,alpha*i/(n-1)));
            fita.SurfaceAddVertex(MalhaGodot.World(f.Ponta));
        }
        fita.SurfaceEnd();
    }
}
