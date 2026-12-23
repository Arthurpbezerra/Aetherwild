using Godot;
using System;

public partial class Terreno
{
    private readonly DirectionalLight3D sol=new()
    {
        RotationDegrees=new(-54,-32,0),LightColor=new Color("fff0ce"),LightEnergy=.7f
    };
    private static readonly int[] alcances=[0,24,48];
    private int alcanceSol;
    private bool luzVibrante;
    private Color ambienteBase=new("d8ebff");

    private void PrepararSol()
    {
        AddChild(sol);
        var args=OS.GetCmdlineUserArgs();
        luzVibrante=!Historico && !Mostruario && Array.IndexOf(args,"--validar-24h")<0;
        if(!luzVibrante)return;
        ambienteBase=new Color("cedfff");
        atmosfera.AmbientLightColor=ambienteBase;
        atmosfera.AmbientLightEnergy=.78f;
        sol.RotationDegrees=new(-48,-35,0);
        sol.LightColor=new Color("ffe6ba");
        sol.LightEnergy=.39f;
        sol.DirectionalShadowMode=DirectionalLight3D.ShadowMode.Parallel2Splits;
        sol.DirectionalShadowSplit1=.32f;
        sol.DirectionalShadowBlendSplits=true;
        sol.DirectionalShadowFadeStart=.82f;
        sol.ShadowBias=.12f;
        sol.ShadowNormalBias=1.45f;
        sol.ShadowOpacity=.88f;
        Sombras(Array.IndexOf(args,"--sem-sombras")>=0?0:Array.IndexOf(args,"--sol-48")>=0?2:1);
    }

    private void Sombras(int indice)
    {
        alcanceSol=indice;
        sol.ShadowEnabled=indice!=0;
        if(indice!=0)sol.DirectionalShadowMaxDistance=alcances[indice];
        GD.Print($"Sol B · sombras {alcances[indice]} blocos");
    }

    // Apenas as instâncias da exploração recebem o sol. Preserva os laboratórios.
    private void IluminarFigura(Node raiz)
    {
        if(!luzVibrante)return;
        foreach(var filho in raiz.GetChildren())
        {
            if(filho is MeshInstance3D mesh)
            {
                if(mesh.Mesh is CylinderMesh)mesh.Hide();
                else if(mesh.MaterialOverride is StandardMaterial3D {VertexColorUseAsAlbedo:true})
                    mesh.MaterialOverride=material;
            }
            IluminarFigura(filho);
        }
    }
}
