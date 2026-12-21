using System;
using System.Linq;
using Godot;
using Cubetuzas.WorldGen;

public partial class TesteTerreno : Node
{
    private static void Conferir(int seed)
    {
        var fonte=new Relevo(seed);
        var normal=Janela.Gerar(fonte);
        var inversa=Janela.Gerar(new Relevo(seed),true);
        int min=Escalas.Altura, max=-1, diferentes=0;
        var outra=new Relevo(seed+1);
        for (int y=0;y<Escalas.Janela;y++)
        for (int x=0;x<Escalas.Janela;x++)
        {
            var c=fonte.Amostrar(x,y);
            if (c.Topo!=outra.Amostrar(x,y).Topo) diferentes++;
            min=Math.Min(min,c.Topo);
            max=Math.Max(max,c.Topo);
            for (int z=0;z<Escalas.Altura;z++)
            {
                byte id=normal.Ler(x,y,z);
                if (id!=inversa.Ler(x,y,z) || id!=c.Material(z) || (z<=c.Topo)!=(id!=0))
                    throw new Exception($"Divergência em {x},{y},{z}");
            }
        }
        if (min<0 || max>=Escalas.Altura || min==max || diferentes==0) throw new Exception("Relevo inválido");
        GD.Print($"PASS seed={seed} z={min}..{max} ordem inversa idêntica, {diferentes} alturas distintas com seed+1");
    }

    public override async void _Ready()
    {
        try
        {
            if (OS.GetCmdlineUserArgs().Contains("--teste"))
            {
                foreach (int seed in new[]{0,1,42}) Conferir(seed);
                GD.Print("PASS dados 4x4");
            }
            else
            {
                var scene=GD.Load<PackedScene>("res://Terreno.tscn");
                var dir=ProjectSettings.GlobalizePath("res://testes/etapa-3/");
                System.IO.Directory.CreateDirectory(dir);
                for (int i=0;i<6;i++)
                {
                    var terrain=scene.Instantiate<Terreno>();
                    terrain.Historico=true; terrain.Automatico=true;
                    AddChild(terrain);
                    if (i==0)
                    {
                        int index=0;
                        foreach (var name in new[]{"panorama","topo","lateral"})
                        {
                            terrain.Mostrar(index++);
                            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                            using var image=GetViewport().GetTexture().GetImage();
                            if (image.GetPixel(0,0)==image.GetPixel(image.GetWidth()/2,image.GetHeight()/2) ||
                                image.SavePng(dir+name+".png")!=Error.Ok) throw new Exception(name);
                            GD.Print($"PASS {name} {image.GetSize()}");
                        }
                    }
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    terrain.Free();
                }
                using var process=System.Diagnostics.Process.GetCurrentProcess();
                GD.Print($"PASS capturas e série, pico parcial {process.PeakWorkingSet64} bytes");
            }
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError(error.ToString());
            GetTree().Quit(1);
        }
    }
}
