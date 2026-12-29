using Godot;
using System;
using System.Linq;
using System.Threading.Tasks;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private async void ValidarCor()
    {
        SetPhysicsProcess(false);
        SetProcessUnhandledInput(false);
        try
        {
            const string pasta="res://testes/etapa-24m/";
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            void Alternar()
            {
                bool antigo=brilhoAtivo;
                using var tecla=new InputEventKey{Keycode=Key.B,Pressed=true};
                GetViewport().PushInput(tecla,true);
                Verificar(brilhoAtivo!=antigo && estilo==1,"Tecla B");
                tecla.Pressed=false;
                GetViewport().PushInput(tecla,true);
            }
            Alternar();
            Alternar();
            leitura.Hide();
            SetProcess(false);
            Verificar(estudo!.GetIndex()==0 && ajuda.GetIndex()>0,"Ordem da interface");
            async Task<Image> Foto(string nome)
            {
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                var img=GetViewport().GetTexture().GetImage();
                Verificar(img.SavePng(pasta+nome+".png")==Error.Ok,"Captura");
                return img;
            }
            async Task Par(string nome)
            {
                AtualizarHorizonte();
                AtualizarContato();
                var pose=camera.GlobalTransform;
                Previa(0);
                using var original=await Foto(nome+"-A");
                Previa(1);
                using var final=await Foto(nome+"-B");
                Verificar(pose==camera.GlobalTransform && final.GetWidth()==1152,"Câmera fixa");
                int claros=0,brancos=0,vermelhos=0;
                for(int y=100;y<700;y+=2)
                for(int x=0;x<1152;x+=2)
                {
                    var c=final.GetPixel(x,y);
                    if(c.Luminance>.9f)claros++;
                    if(c.R==1 && c.G==1 && c.B==1)brancos++;
                    if(c.R>.6f && c.R-c.G>.25f && c.R-c.B>.25f)vermelhos++;
                }
                GD.Print($"PASS {nome} claros={claros} brancos={brancos} vermelhos={vermelhos}");
                if(nome!="lanterna")return;
                Alternar();
                leitura.Hide();
                using var sem=await Foto("lanterna-sem-brilho");
                int mudaram=0;
                for(int y=230;y<538;y++)
                for(int x=422;x<730;x++)
                    if(Math.Abs(final.GetPixel(x,y).R-sem.GetPixel(x,y).R)>.01f)mudaram++;
                GD.Print($"Brilho lanterna pixels={mudaram}");
                Verificar(mudaram>0 && mudaram<308*308,"Brilho localizado");
                Alternar();
                leitura.Hide();
            }
            void Fixar(int x,int y,float giro,float inclinacao,bool externo)
            {
                terceira=externo;
                Posicionar(x,y,giro);
                pitch=inclinacao;
                AtualizarCamera();
            }
            Fixar(397,737,Mathf.Pi/2,-.22f,true);
            yaw+=Mathf.Pi;
            AtualizarCamera();
            await Par("rosto");
            terceira=false;
            AtualizarCamera();
            var olho=Jogador.Posicao+V.UnitZ*Cubetuzas.Exploracao.Corpo.Olhos;
            var fruta=lotes.Values.SelectMany(l=>l.Itens).Where(i=>i.Tipo=="Bush_Berry")
                .OrderBy(i=>V.Distance(i.Posicao,olho)).First().Posicao+V.UnitZ*1.3f;
            var delta=fruta-olho;
            var pos=fruta-V.Normalize(new V(delta.X,delta.Y,0))*Mathf.Sqrt(16-.55f*.55f)+V.UnitZ*.55f;
            camera.LookAtFromPosition(MalhaGodot.World(pos),MalhaGodot.World(fruta));
            await Par("fruta");
            var quarto=vila!.Celula(-11,-8);
            Fixar(quarto.X,quarto.Y,Mathf.Pi+.72f,-.33f,false);
            await Par("interior");
            var luz=MalhaGodot.World(vila.Ponto(5,5))+Vector3.Up*4.57f;
            var praca=MalhaGodot.World(vila.Ponto(0,0));
            camera.LookAtFromPosition(luz+(praca-luz).Normalized()*2.7f+Vector3.Up*2.1f,luz);
            await Par("lanterna");
            Fixar(527,737,-Mathf.Pi/2,-.19f,true);
            await Par("bosque");
            var (x,y,dx,dy,_)=RioDeTeste();
            Fixar(x,y,Mathf.Atan2(-dx,dy),-.13f,false);
            camera.Position=new Vector3(x+.5f,Continente!.Amostrar(x,y).Agua-1,-y-.5f);
            AtualizarVisao(0,true);
            Verificar(misturaAgua==1 && filtroAgua.Visible,"Mergulho");
            await Par("mergulho");
            GD.Print("PASS B, interface e filtro aquático");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
