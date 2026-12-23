using Godot;
using System;
using System.Linq;

public partial class LaboratorioVox
{
    private async void TestarArquitetura()
    {
        try
        {
            string dir=ProjectSettings.GlobalizePath(PastaTeste("res://testes/etapa-24e/catalogo/"));
            System.IO.Directory.CreateDirectory(dir);
            int total=0;
            foreach(string nome in caminhos.Where(p=>p.StartsWith("res://Assets/Architecture/",StringComparison.Ordinal)))
            {
                Selecionar(caminhos.IndexOf(nome));
                if(modelo.Mesh==null || modelo.Mesh.GetSurfaceCount()!=1 ||
                    colisao.Shape is not BoxShape3D forma || forma.Size!=modelo.Mesh.GetAabb().Size)
                    throw new Exception("Volume de referência "+nome);
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                if(img.SavePng(dir+System.IO.Path.GetFileNameWithoutExtension(nome)+".png")!=Error.Ok)
                    throw new Exception("Captura "+nome);
                GD.Print($"{nome} {dados.Text}");
                total++;
            }
            if(total<14)throw new Exception("Catálogo incompleto");
            GD.Print($"PASS catálogo {total}");
            using var tecla=new InputEventKey{Keycode=Key.A,Pressed=true};
            _Input(tecla);
        }
        catch(Exception ex){GD.PushError(ex.ToString());GetTree().Quit(1);}
    }
}
