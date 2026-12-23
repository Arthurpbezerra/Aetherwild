using Godot;
using System;
using System.Linq;
using Cubetuzas.Voxels;

public partial class LaboratorioVox
{
    private async void Testar()
    {
        try
        {
            static void Exigir(bool ok,string msg)
            {
                if(!ok) throw new InvalidOperationException(msg);
            }
            void Tecla(Key k)
            {
                using var tecla=new InputEventKey{Keycode=k,Pressed=true};
                _Input(tecla);
            }
            string dir=ProjectSettings.GlobalizePath(PastaTeste(Array.IndexOf(OS.GetCmdlineUserArgs(),"--regressao-24d")>=0
                ?"res://testes/etapa-24d/24b/":"res://testes/etapa-24b/"));
            System.IO.Directory.CreateDirectory(dir);
            async System.Threading.Tasks.Task Foto(string nome)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Exigir(img.SavePng(dir+nome+".png")==Error.Ok,"Captura");
            }
            var barco="res://Assets/Controles/Barco.vox";
            Selecionar(caminhos.IndexOf(barco));
            byte[] bytes=FileAccess.GetFileAsBytes(barco);
            var fonte=LeitorVox.Ler(bytes);
            var m=(ArrayMesh)modelo.Mesh;
            GD.Print($"Barco: {dados.Text} {medida.Text}");
            Exigir(m.GetMeta("ocupados").AsInt32()==fonte.Quantidade && fonte.Quantidade is 1387 or 1388,"Reimportação");
            Exigir(m.GetMeta("escala").AsInt32()==16 && m.GetSurfaceCount()==1,"Escala");
            var b=m.GetAabb();
            Exigir(b.Position.Y==0 && b.Size.IsEqualApprox(new(28/16f,25/16f,12/16f)),"Dimensões ou apoio");
            var v=m.SurfaceGetArrays(0);
            var pontos=v[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var cores=v[(int)Mesh.ArrayType.Color].AsColorArray();
            Exigir(pontos.Where((p,i)=>p.Y==25/16f && p.X<-.25f && p.Z>=0 &&
                cores[i].R>.95f && cores[i].G<.36f && cores[i].B<.36f).Any(),"Bandeira vermelha em X negativo");
            await Foto("barco");
            Tecla(Key.C);
            Exigir(contorno.Visible && colisao.Shape is BoxShape3D caixaTeste && caixaTeste.Size==b.Size &&
                colisao.Position==b.GetCenter(),"Caixa");
            float tamanho=camera.Size;
            using var roda=new InputEventMouseButton{ButtonIndex=MouseButton.WheelUp,Pressed=true};
            _Input(roda);
            using var clique=new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true,Position=new(400,300)};
            _Input(clique);
            using var mover=new InputEventMouseMotion{Relative=new(120,25)};
            _Input(mover);
            Exigir(giro<0 && camera.Size<tamanho,"Arraste e zoom");
            await Foto("colisao");
            Tecla(Key.Space);
            Tecla(Key.G);
            Tecla(Key.C);
            Tecla(Key.Right);
            Exigir(!contorno.Visible && !grade.Visible && camera.Size>0 && zoom==1,"Controles");
            Selecionar(caminhos.IndexOf("res://Assets/Controles/Foguete.vox"));
            Exigir(modelo.Mesh.GetMeta("escala").AsInt32()==8 && modelo.Mesh.GetAabb().Size.Y==3.5f,"Escala 8");
            Tecla(Key.G);
            await Foto("foguete");
            int total=caminhos.Count;
            Tecla(Key.R);
            Tecla(Key.R);
            Exigir(total==caminhos.Count && caminhos.Distinct().Count()==total && modelo.Mesh.GetSurfaceCount()==1,"Duplicação");
            var tempos=new double[30];
            for(int i=0;i<tempos.Length;i++)
            {
                long t=System.Diagnostics.Stopwatch.GetTimestamp();
                using var recurso=MalhaVox.Criar(LeitorVox.Ler(bytes),16);
                tempos[i]=System.Diagnostics.Stopwatch.GetElapsedTime(t).TotalMilliseconds;
            }
            Array.Sort(tempos);
            GD.Print($"Conversão em memória x30 mediana={tempos[15]:F3} ms p95={tempos[28]:F3} ms");
            var semPaleta=bytes[..^1036];
            System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(semPaleta.AsSpan(16),semPaleta.Length-20);
            Exigir(LeitorVox.Ler(semPaleta).Cores[1]==System.Numerics.Vector3.One,"Paleta padrão");
            var duplicado=bytes.Concat(bytes[20..44]).ToArray();
            System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(duplicado.AsSpan(16),duplicado.Length-20);
            var truncado=bytes[..^1];
            var versao=(byte[])bytes.Clone();versao[4]=42;
            var invalido=(byte[])bytes.Clone();invalido[60]=255;
            foreach(var caso in new[]{truncado,versao,invalido,duplicado})
            {
                try{LeitorVox.Ler(caso);throw new InvalidOperationException("Entrada inválida aceita");}
                catch(System.IO.InvalidDataException e){GD.Print("Recusado: "+e.Message);}
            }
            GD.Print("PASS importação, orientação, cor, apoio, seleção, zoom, giro, régua, colisão e atualização");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
