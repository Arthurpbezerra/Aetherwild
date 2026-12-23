using Godot;
using Cubetuzas.Exploracao;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

public partial class LaboratorioVox
{
    private async void TestarNatureza()
    {
        try
        {
            string dir=ProjectSettings.GlobalizePath(PastaTeste("res://testes/etapa-24d/"));
            System.IO.Directory.CreateDirectory(dir);
            void Tecla(Key k)
            {
                using var tecla=new InputEventKey{Keycode=k,Pressed=true};
                _Input(tecla);
            }
            async Task<int> Foto(string nome,bool medir=false)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                if(img.SavePng(dir+nome+".png")!=Error.Ok)throw new Exception(nome);
                int total=0;
                if(medir)
                {
                    for(int x=img.GetWidth()/2-150;x<img.GetWidth()/2+150;x++)
                    for(int y=img.GetHeight()/2-135;y<img.GetHeight()/2+135;y++)
                    {
                        Color c=img.GetPixel(x,y);
                        if(c.R>.45f && c.R>c.G*1.5f && c.R>c.B*1.5f)total++;
                    }
                }
                return total;
            }
            var tempos=new List<double>();
            foreach(string prefixo in new[]{"Bush_Berry","Herb_Sprig","Flower_Meadow","Mushroom_Grove","Rock_Field"})
            for(int v=1;v<=2;v++)
            {
                string id=$"{prefixo}_0{v}";
                int indice=caminhos.IndexOf("res://Assets/Nature/"+id+".vox");
                if(indice<0)throw new Exception("Ausente "+id);
                var t=Stopwatch.GetTimestamp();
                Selecionar(indice);
                tempos.Add(Stopwatch.GetElapsedTime(t).TotalMilliseconds);
                bool fruta=prefixo=="Bush_Berry",recurso=fruta || prefixo=="Herb_Sprig";
                if(!natureza.Visible || disponivel==null || disponivel.GetAabb().Position.Y!=0 ||
                    disponivel.GetMeta("escala").AsInt32()!=8 || coleta.Visible!=recurso ||
                    (alternativo!=null)!=recurso || especie.Text.Length==0) throw new Exception("Apoio ou identificação "+id);
                GD.Print($"{id} {especie.Text} {dados.Text} seleção={tempos[^1]:F2} ms");
                await Foto(id);
                if(!recurso)
                {
                    Tecla(Key.F);
                    if(modelo.Mesh!=disponivel) throw new Exception("Coleta indevida");
                    continue;
                }
                Tecla(Key.V);
                if(!Mathf.IsEqualApprox(camera.Position.DistanceTo(alvo),Interacao.Alcance))throw new Exception("Distância");
                int antes=await Foto(id+"_alcance",fruta);
                var pos=camera.Transform;
                var forma=colisao.Shape;
                Tecla(Key.F);
                int depois=await Foto(id+"_colhido",fruta);
                if(fruta)GD.Print($"Pixels vermelhos ou laranja a {Interacao.Alcance} blocos {antes} → {depois}");
                if(modelo.Mesh!=alternativo || modelo.Mesh!.GetAabb().Position.Y!=0 || forma!=colisao.Shape ||
                    camera.Transform!=pos || fruta && (antes<100 || depois>=antes/2))
                    throw new Exception("Leitura da coleta "+id);
                Tecla(Key.F);
                Tecla(Key.V);
                if(modelo.Mesh!=disponivel || camera.Projection!=Camera3D.ProjectionType.Orthogonal)
                    throw new Exception("Restaurar "+id);
            }
            if(caminhos.Any(n=>n.EndsWith("_Picked.vox"))) throw new Exception("Estado duplicado no catálogo");
            Tecla(Key.R);
            GD.Print($"PASS dez modelos, quatro estados de coleta, escala, apoio e identificação. Média={tempos.Average():F2} ms.");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
