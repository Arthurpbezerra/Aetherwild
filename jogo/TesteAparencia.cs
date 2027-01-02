using Godot;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Cubetuzas.Figuras;
using Cubetuzas.WorldGen;

public partial class TesteAparencia : Node3D
{
    private Node3D grupo=null!;
    private readonly Camera3D camera=new(){Projection=Camera3D.ProjectionType.Orthogonal,Position=new(0,0,4)};
    private int pagina=6;
    private bool teste;
    private const float U=(float)Escalas.VoxelFigura;
    private static void Exigir(bool ok,string motivo)
    {
        if(!ok) throw new InvalidOperationException(motivo);
    }

    private void Exibir(int indice)
    {
        grupo?.Free();
        grupo=new Node3D();
        AddChild(grupo);
        pagina=indice;
        bool cores=pagina==6;
        camera.Size=(cores?104:144)*U;
        var especie=(Especie)(pagina/2);
        var corpo=(CorpoVisual)(pagina%2);
        void Texto(string texto,float x,float y,int tamanho)
        {
            grupo.AddChild(new Label3D{Text=texto,Position=new(x*U,y*U,2),FontSize=tamanho,
                PixelSize=camera.Size/768,OutlineSize=0,Modulate=new Color("DEE8F4")});
        }
        Texto(cores?"18a    /    Modelos de aparência":$"{especie}    /    {corpo}     ·     Nenhuma                         Curta                         Cheia",0,cores?46:69,19);
        for(int i=0;i<(cores?12:24);i++)
        {
            int coluna=i%6,linha=i/6;
            var a=cores?Aparencia.Modelos[coluna].Visual:
                new Aparencia(especie,corpo,(Corte)linha,(BarbaVisual)(coluna/2),0,0,0,RoupaVisual.Tunica);
            var modelo=a.Montar();
            modelo.TonsDeCinza=!cores;
            if(!cores) modelo.Mochila=false;
            bool perfil=cores?linha==1:coluna%2==1;
            var figura=perfil?(Node3D)grupo.GetNode<Node3D>("Frente"+(cores?coluna:i-1)).Duplicate():
                new Avatar(visual:modelo).Raiz;
            figura.Name=(perfil?"Perfil":"Frente")+i;
            grupo.AddChild(figura);
            figura.RotationDegrees=new(0,perfil?-90:0,0);
            figura.Position=cores?new Vector3((coluna-2.5f)*25,linha==0?6:-35,0)*U:
                new Vector3((coluna-2.5f)*33+7,34-linha*33,0)*U;
            if(cores && linha==0) Texto(Aparencia.Modelos[coluna].Nome,(coluna-2.5f)*25,1,17);
            if(!cores && coluna==0) Texto(a.Corte.ToString(),-98,47-linha*33,14);
        }
        Texto("←   Anterior          ·          "+(pagina+1)+" / 7          ·          Próxima   →",0,cores?-46:-69,15);
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if(teste || e is not InputEventKey {Pressed:true,Echo:false} k) return;
        if(k.Keycode is Key.Left or Key.Right) Exibir((pagina+(k.Keycode==Key.Left?6:1))%7);
    }

    private static void ValidarPecas()
    {
        foreach(var p in Aparencia.Paletas.Values)
            Exigir(p.Peles.Distinct().Count()>=4 && p.Cabelos.Distinct().Count()>=6 &&
                p.Olhos.Distinct().Count()>=4,"Paleta insuficiente");
        Exigir(Aparencia.Modelos.Select(m=>m.Visual.Roupa).Distinct().Count()==6,"Trajes");
        foreach(var especie in Enum.GetValues<Especie>())
        foreach(var corte in Enum.GetValues<Corte>())
        {
            var a=Aparencia.Modelos[0].Visual with {Especie=especie,Corte=corte};
            a.Montar().Criar(conferir:(g,cores)=>{
                Exigir(g[27,22,33]!=0 && g[36,22,33]!=0,"Olhos");
                if(corte==Corte.Raspado) Exigir(g[32,40,40]==0,"Recorte oco");
                if(especie==Especie.Silvane) Exigir(g[47,31,39]!=0 && g[16,31,39]!=0 && g[49,31,46]==0,"Ponta da orelha");
            }).Free();
        }
        GD.Print("PASS paletas, vestuário, olhos, orelhas e recorte");
    }

    private async Task Capturar()
    {
        var dir=ProjectSettings.GlobalizePath("res://testes/etapa-18a/");
        System.IO.Directory.CreateDirectory(dir);
        var perfis=new HashSet<string>();
        for(int k=0;k<7;k++)
        {
            long inicio=Stopwatch.GetTimestamp();
            Exibir(k);
            double ms=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var img=GetViewport().GetTexture().GetImage();
            Exigir(img.GetWidth()==1152 && img.GetHeight()==768,"Usar 1152×768");
            if(k<6)
            for(int j=0;j<4;j++)
            for(int i=0;i<6;i++)
            {
                int x0=576+(int)(((i-2.5)*33+7)*768/144),y0=384-(int)((34-j*33)*768f/144);
                using var recorte=img.GetRegion(new Rect2I(x0-72,y0-167,144,168));
                if(i%2==1)
                {
                    // Comparar contornos sem considerar a cor dos materiais.
                    var pixels=recorte.GetData();
                    int passo=recorte.GetFormat()==Image.Format.Rgba8?4:3;
                    var mascara=new byte[pixels.Length/passo];
                    for(int p=0;p<mascara.Length;p++)
                        if(pixels[p*passo]!=pixels[0]) mascara[p]=1;
                    Exigir(mascara.Sum(v=>(int)v)>1000 && perfis.Add(Convert.ToHexString(
                        System.Security.Cryptography.SHA256.HashData(mascara))),$"Perfil repetido ou vazio {k} {j} {i}");
                }
            }
            string nome=k==6?"modelos":$"{(Especie)(k/2)}-{(CorpoVisual)(k%2)}";
            Exigir(img.SavePng(dir+nome+".png")==Error.Ok,nome);
            GD.Print(FormattableString.Invariant($"{nome} montagemMs={ms:F2}"));
        }
        using var processo=Process.GetCurrentProcess();
        GD.Print($"PASS perfis={perfis.Count} vistas=144 modelos=6 pico={processo.PeakWorkingSet64}");
    }

    public override async void _Ready()
    {
        try
        {
            AddChild(camera);
            camera.Environment=new Godot.Environment{BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new("162338")};
            teste=OS.GetCmdlineUserArgs().Contains("--teste");
            if(!teste) { Exibir(6); return; }
            ValidarPecas();
            await Capturar();
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
