using Godot;
using System.IO;
using V=System.Numerics.Vector3;

namespace Cubetuzas.Voxels;

internal static class MalhaVox
{
    internal static ArrayMesh Criar(LeitorVox modelo,int escala)
    {
        if(escala is not (8 or 16)) throw new InvalidDataException("Escolha 8 ou 16 voxels por bloco.");
        var g=modelo.Grade;
        var original=Mesher.Build(g,modelo.Cores);
        var m=CompactadorVox.Compactar(original);
        var origem=new V(g.Width*.5f,g.Depth*.5f,0);
        float piso=float.MaxValue;
        foreach(var v in m.Vertices) piso=System.Math.Min(piso,v.Position.Z);
        origem.Z=piso;
        for(int i=0;i<m.Vertices.Count;i++)
        {
            var v=m.Vertices[i];
            m.Vertices[i]=v with {Position=(v.Position-origem)/escala};
        }
        var recurso=MalhaGodot.Upload(m);
        recurso.SurfaceSetMaterial(0,new StandardMaterial3D{
            VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded});
        recurso.SetMeta("grade",new Vector3I(g.Width,g.Depth,g.Height));
        recurso.SetMeta("escala",escala);
        recurso.SetMeta("ocupados",modelo.Quantidade);
        recurso.SetMeta("faces",m.Faces);
        recurso.SetMeta("faces_originais",original.Faces);
        return recurso;
    }
}
