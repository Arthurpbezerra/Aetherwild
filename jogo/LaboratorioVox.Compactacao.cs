using System;
using System.Collections.Generic;
using Godot;
using Cubetuzas.Voxels;

public partial class LaboratorioVox
{
    internal static string PastaTeste(string pasta)=>Array.IndexOf(OS.GetCmdlineUserArgs(),"--24g")>=0
        ?pasta.Replace("res://testes/etapa-","res://testes/etapa-24g/",StringComparison.Ordinal):pasta;

    private async void TestarCompactacao()
    {
        try
        {
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath("res://testes/etapa-24g/"));
            int antes=0,depois=0;
            var fotos=new HashSet<string>();
            var arquivos=new List<string>(caminhos);
            foreach(var nome in caminhos)
            {
                string par=nome[..^4]+"_Picked.vox";
                if(ResourceLoader.Exists(par))arquivos.Add(par);
            }
            for(int i=0;i<arquivos.Count;i++)
            {
                var caminho=arquivos[i];
                if(i<caminhos.Count)Selecionar(i);
                var m=i<caminhos.Count?(ArrayMesh)modelo.Mesh:GD.Load<ArrayMesh>(caminho);
                var modeloFonte=LeitorVox.Ler(FileAccess.GetFileAsBytes(caminho));
                var fonte=Mesher.Build(modeloFonte.Grade,modeloFonte.Cores);
                var compacta=CompactadorVox.Compactar(fonte);
                ConferirSuperficie(fonte,compacta);
                if(m.SurfaceGetArrayIndexLen(0)!=compacta.Indices.Count ||
                    m.GetMeta("faces_originais").AsInt32()!=fonte.Faces)
                    throw new InvalidOperationException("Reimporte "+caminho);
                antes+=fonte.Faces;
                depois+=compacta.Faces;
                GD.Print($"{caminho} faces={fonte.Faces} compactas={compacta.Faces}");
                string familia=caminho.Split('/')[3];
                if(fotos.Add(familia))
                {
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var img=GetViewport().GetTexture().GetImage();
                    if(img.SavePng($"res://testes/etapa-24g/{familia}.png")!=Error.Ok)
                        throw new InvalidOperationException("Captura");
                }
            }
            if(depois>=antes || fotos.Count<4)throw new InvalidOperationException("Catálogo incompleto");
            GD.Print($"PASS {arquivos.Count} modelos, faces={antes} compactas={depois}");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }

    private static void ConferirSuperficie(Malha original,Malha compacta)
    {
        // Reexpandir cada retângulo em faces unitárias e conferir inclusive a cor nos quatro cantos.
        var faces=new Dictionary<Vertex,int>();
        for(int i=0;i<original.Vertices.Count;i+=4)faces.Add(original.Vertices[i],i);
        var pontos=compacta.Vertices;
        for(int i=0;i<pontos.Count;i+=4)
        {
            var a=pontos[i];
            var u=pontos[i+1].Position-a.Position;
            var v=pontos[i+3].Position-a.Position;
            int w=(int)u.Length(),h=(int)v.Length();
            for(int y=0;y<h;y++)
            for(int x=0;x<w;x++)
            {
                var p=a with {Position=a.Position+u/w*x+v/h*y};
                if(!faces.Remove(p,out int j))throw new InvalidOperationException("Sobreposição ou normal");
                for(int k=0;k<4;k++)
                    if(original.Vertices[j+k].Color!=pontos[i+k].Color)
                        throw new InvalidOperationException("Cor ou oclusão");
            }
        }
        if(faces.Count!=0)throw new InvalidOperationException("Superfície incompleta");
    }
}
