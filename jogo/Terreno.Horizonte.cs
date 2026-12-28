using Godot;
using System;
using System.Diagnostics;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;

public partial class Terreno
{
    private static readonly int[] alcancesVista=[192,320,512,768];
    private int vistaAtual=1;
    private Node3D? horizonte;
    private Image? residentes;
    private ImageTexture? texturaResidentes;
    private bool mudouJanela;

    private void PrepararHorizonte()
    {
        if(vila==null)return;
        long t=Stopwatch.GetTimestamp();
        const int lado=Escalas.Mapa, passo=Escalas.BlocosPorCelula;
        const int n=lado*passo/Escalas.Secao;
        residentes=Image.CreateEmpty(n,n,false,Image.Format.R8);
        residentes.Fill(Colors.Black);
        texturaResidentes=ImageTexture.CreateFromImage(residentes);
        var fundo=new ShaderMaterial{Shader=GD.Load<Shader>("res://Horizonte.gdshader")};
        fundo.SetShaderParameter("instalados",texturaResidentes);
        var niveis=vila.NiveisAgua();
        var relevo=new RelevoDistante(vila,niveis);
        horizonte=new Node3D();
        AddChild(horizonte);
        var setor=new Malha();
        int faces=0;
        for(int y=0;y<lado*passo;y+=RelevoDistante.Setor)
        for(int x=0;x<lado*passo;x+=RelevoDistante.Setor)
        {
            relevo.Construir(x,y,Cores,setor);
            if(setor.Faces==0)continue;
            faces+=setor.Faces;
            horizonte.AddChild(new MeshInstance3D{Mesh=MalhaGodot.Upload(setor),
                MaterialOverride=fundo,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        }
        var lamina=AguaDistante.Construir(niveis,lado*passo,Cores[Liquido.Id]);
        var distante=new ShaderMaterial{Shader=agua.Shader};
        distante.SetShaderParameter("distante",true);
        distante.SetShaderParameter("instalados",texturaResidentes);
        if(lamina.Faces>0)paisagem.AddChild(new MeshInstance3D{Mesh=MalhaGodot.Upload(lamina),
            MaterialOverride=distante,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        GD.Print($"Água distante {lamina.Faces} faces");
        MontarPaisagem();
        ConfigurarVista();
        GD.Print($"Horizonte {faces} faces, carga={Stopwatch.GetElapsedTime(t).TotalMilliseconds:F2} ms");
    }

    private void ConfigurarVista()
    {
        int alcance=alcancesVista[vistaAtual];
        materialLod.SetShaderParameter("limites",limitesLod[vistaAtual]);
        focoVista=centroLod=Vector2.Inf;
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
        if(horizonte.Visible)AtualizarDetalhe();
        if(mudouJanela)
        {
            texturaResidentes!.Update(residentes!);
            mudouJanela=false;
        }
        if(!horizonte.Visible)return;
        var p=camera.Position;
        FiltrarSetores(new Vector2(p.X,p.Z));
    }
}
