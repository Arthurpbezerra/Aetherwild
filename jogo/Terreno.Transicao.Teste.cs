using Godot;
using System;
using System.Linq;
using System.Threading.Tasks;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private async void ValidarTransicao()
    {
        SetPhysicsProcess(false);
        SetProcessUnhandledInput(false);
        try
        {
            const string pasta="res://testes/etapa-24u/";
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            terceira=false;
            Posicionar(399,737,0);
            var olho=camera.Position+Vector3.Up*17;
            var frente=new Vector3(0,-.31f,1);
            camera.LookAtFromPosition(olho,olho+frente);
            var hash=Mundo.Hash();
            int quadros=0;
            async Task Quadro()
            {
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                Verificar(++quadros<240,"Prazo");
                Verificar(!visuais.Keys.Any(lotes.ContainsKey),"Duplicação");
                for(int x=0;x<32;x++)
                for(int y=0;y<32;y++)
                {
                    var c=new Cubetuzas.WorldGen.Chunk(x,y);
                    Verificar((residentes!.GetPixel(x,y).R>0)==(lotes.ContainsKey(c)||visuais.ContainsKey(c)),"Máscara");
                }
            }
            void Foto(string nome)
            {
                using var img=GetViewport().GetTexture().GetImage();
                Verificar(img.SavePng(pasta+nome+".png")==Error.Ok,"Captura");
            }
            do{await Quadro();}while(filaVista.Count+gerandoVista.Count+Fluxo.Pendentes>0);
            Foto("antes");
            var originais=nos.ToArray();
            var origem=Fluxo.Origem;
            foreach(int x in new[]{400,399})
            {
                var cobertos=lotes.Keys.Concat(visuais.Keys).ToArray();
                Fluxo.Planejar(new V(x+.5f,737.5f,0),Remover);
                Verificar(Fluxo.Pendentes>0,"Travessia");
                camera.LookAtFromPosition(olho,olho+new Vector3(0,-.31f,-1));
                await Quadro();
                Foto("inversao"+x);
                camera.LookAtFromPosition(olho,olho+frente);
                do
                {
                    await Quadro();
                    Verificar(cobertos.All(c=>lotes.ContainsKey(c)||visuais.ContainsKey(c)),"Cobertura");
                }while(Fluxo.Pendentes>0);
                Foto("final"+x);
                GD.Print($"PASS x={x} janela={Fluxo.Origem} cobertura={cobertos.Length}");
            }
            Verificar(Fluxo.Origem==origem && Mundo.Hash()==hash && Fluxo.Residentes==16,"Retorno");
            Verificar(originais.All(p=>nos[p.Key]==p.Value),"Reuso das malhas");
            GD.Print($"PASS inversões, máscara e reuso de {originais.Length} malhas em {quadros} quadros");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
