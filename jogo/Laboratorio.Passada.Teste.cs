using System;
using Godot;
using System.Linq;
using Cubetuzas.Figuras;

public partial class Laboratorio
{
    private async void MedirPassada()
    {
        try
        {
            Pausar(true);
            const string pasta="res://testes/etapa-24w/";
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            foreach(int kit in new[]{0,1+(int)Classe.Paladino})
            foreach(int ritmoTeste in new[]{0,1})
            for(int i=0;i<Aparencia.Modelos.Count;i++)
            {
                classe.Select(kit);
                modelo.Select(i);
                modo.Select(ritmoTeste);
                Montar();
                GD.Print($"kit={kit} modelo={Aparencia.Modelos[i].Nome} passos/s={2*Frequencia:F3}");
                var leitura=MedirCiclo(Corrida);
                if(leitura.folga<=0)
                    GD.Print($"ALERTA manga/punho {modelo.Text} esquerda={leitura.esquerda} fase={leitura.faseMinima:F4}");
                if(i!=0 || kit==0)continue;
                // Com a classe selecionada, a coluna esquerda usa o mesmo ciclo sem itens.
                foreach(int lado in new[]{1,2})
                foreach(float ponto in new[]{0f,.25f,leitura.faseMinima}.Distinct())
                {
                    vista.Select(lado);
                    Mostrar(ponto);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var img=GetViewport().GetTexture().GetImage();
                    Exigir(img.SavePng(pasta+$"lab-{ritmoTeste}-{lado}-{(int)Math.Round(240*ponto)}.png")==Error.Ok,"Imagem");
                }
            }
            GD.Print("PASS apoio em 24 ciclos de 240 amostras. Folgas registradas separadamente.");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
