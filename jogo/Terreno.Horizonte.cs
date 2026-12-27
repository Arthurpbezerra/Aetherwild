using Godot;
using System;
using System.Diagnostics;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;

public partial class Terreno
{
    private static readonly int[] alcancesVista=[192,320,512,768];
    private int vistaAtual=1;
    private MeshInstance3D? horizonte;
    private Image? residentes;
    private ImageTexture? texturaResidentes;
    private bool mudouJanela;

    private void PrepararHorizonte()
    {
        if(vila==null)return;
        long t=Stopwatch.GetTimestamp();
        const int lado=Escalas.Mapa, passo=Escalas.BlocosPorCelula;
        using var mapa=Image.CreateEmpty(lado+1,lado+1,false,Image.Format.Rgba8);
        for(int y=0;y<=lado;y++)
        for(int x=0;x<=lado;x++)
        {
            var c=vila.Amostrar(Math.Min(x*passo,lado*passo-1),Math.Min(y*passo,lado*passo-1));
            var cor=Cores[c.Agua>=0?Liquido.Id:c.Superficie];
            mapa.SetPixel(x,y,new Color(cor.X,cor.Y,cor.Z,(Math.Max(c.Topo,c.Agua)+1)/255f));
        }
        const int n=lado*passo/Escalas.Secao;
        residentes=Image.CreateEmpty(n,n,false,Image.Format.R8);
        residentes.Fill(Colors.Black);
        texturaResidentes=ImageTexture.CreateFromImage(residentes);
        var fundo=new ShaderMaterial{Shader=GD.Load<Shader>("res://Horizonte.gdshader")};
        fundo.SetShaderParameter("mapa",ImageTexture.CreateFromImage(mapa));
        fundo.SetShaderParameter("instalados",texturaResidentes);
        horizonte=new MeshInstance3D{MaterialOverride=fundo,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            ExtraCullMargin=Escalas.Altura};
        AddChild(horizonte);
        MontarPaisagem();
        ConfigurarVista();
        GD.Print($"Horizonte {mapa.GetDataSize()+residentes.GetDataSize()} bytes de mapas, carga={Stopwatch.GetElapsedTime(t).TotalMilliseconds:F2} ms");
    }

    private readonly PlaneMesh?[] planosVista=new PlaneMesh?[4];
    private void ConfigurarVista()
    {
        int alcance=alcancesVista[vistaAtual];
        materialLod.SetShaderParameter("limites",limitesLod[vistaAtual]);
        int largura=2*(alcance+12);
        centroLod=Vector2.Inf;
        horizonte!.Mesh=planosVista[vistaAtual]??=new PlaneMesh{Size=new Vector2(largura,largura),
            SubdivideWidth=largura/4-1,SubdivideDepth=largura/4-1};
        atmosfera.FogDepthBegin=32;
        atmosfera.FogDepthEnd=alcance;
        atmosfera.FogDepthCurve=.72f;
        Nevoa(misturaAgua);
        if(vista<0)camera.Far=alcance+8;
    }

    private void Nevoa(float aguaAtual)
    {
        bool terrestre=horizonte!=null && aguaAtual==0;
        atmosfera.FogMode=terrestre?Godot.Environment.FogModeEnum.Depth:Godot.Environment.FogModeEnum.Exponential;
        atmosfera.FogDensity=terrestre?1:Mathf.Lerp(.0035f,.095f,aguaAtual);
    }

    private void MarcarJanela(Chunk c,bool ativo)
    {
        if(residentes==null)return;
        residentes.SetPixel(c.X,c.Y,ativo?Colors.White:Colors.Black);
        mudouJanela=true;
    }

    private void AtualizarHorizonte()
    {
        if(horizonte==null)return;
        if(mudouJanela)
        {
            texturaResidentes!.Update(residentes!);
            mudouJanela=false;
        }
        if(!horizonte.Visible)return;
        var p=camera.Position;
        FiltrarSetores(new Vector2(p.X,p.Z));
        var centro=new Vector3(Mathf.Round(p.X/4)*4,0,Mathf.Round(p.Z/4)*4);
        if(horizonte.Position!=centro)horizonte.Position=centro;
    }
}
