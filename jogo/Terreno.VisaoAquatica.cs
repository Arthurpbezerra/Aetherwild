using Godot;
using Cubetuzas.Voxels;

public partial class Terreno
{
    private readonly ColorRect filtroAgua=new() { MouseFilter=Control.MouseFilterEnum.Ignore,Visible=false };
    private float misturaAgua,mergulhoCamera;

    private void PrepararVisao()
    {
        filtroAgua.Material=new ShaderMaterial { Shader=GD.Load<Shader>("res://VisaoAquatica.gdshader") };
        camada.AddChild(filtroAgua);
        filtroAgua.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
    }

    private bool CameraNaAgua()
    {
        var p=camera.Position;
        return Mundo.Ler(Mathf.FloorToInt(p.X),Mathf.FloorToInt(-p.Z),Mathf.FloorToInt(p.Y))==Liquido.Id;
    }

    private void AtualizarVisao(float dt,bool imediato=false)
    {
        float alvo=vista<0 && CameraNaAgua()?1:0;
        float valor=imediato?alvo:Mathf.MoveToward(misturaAgua,alvo,dt*6);
        if(valor==misturaAgua) return;
        misturaAgua=valor;
        filtroAgua.Visible=valor>0;
        filtroAgua.Color=new Color(1,1,1,valor);
        atmosfera.FogDensity=Mathf.Lerp(.0035f,.095f,valor);
        atmosfera.FogLightColor=new Color("bde2ed").Lerp(new Color("166982"),valor);
        atmosfera.FogSkyAffect=Mathf.Lerp(.16f,1,valor);
        atmosfera.AmbientLightColor=new Color("d8ebff").Lerp(new Color("83d7ec"),valor);
    }
}
