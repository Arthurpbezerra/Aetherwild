using Godot;
using System;
using System.Linq;
using Cubetuzas.Figuras;

public partial class Laboratorio
{
    private async void ValidarPorte()
    {
        try
        {
            Pausar(true);
            string dir=ProjectSettings.GlobalizePath("res://testes/etapa-18c.2/");
            System.IO.Directory.CreateDirectory(dir);
            async System.Threading.Tasks.Task Foto(string nome)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Exigir(img.SavePng(dir+nome+".png")==Error.Ok,"Imagem");
            }
            ritmo.Select(0);
            foreach(var c in Enum.GetValues<Classe>())
            {
                classe.Select(1+(int)c);
                modelo.Select((int)c);
                modo.Select(4);
                Montar();
                var marcadores=new[]{atual.EmpunhaduraD,atual.EmpunhaduraE};
                var itens=marcadores.Where(m=>m.GetChildCount()>0).Select(m=>(m,no:m.GetChild<Node3D>(0),m.Transform)).ToArray();
                Exigir(itens.Length==(c is Classe.Paladino or Classe.Ladino?2:1),"Conjunto");
                foreach(int direcao in new[]{1,-1})
                for(int i=0;i<240;i++)
                {
                    int q=direcao==1?i:239-i;
                    vista.Select(q==90?3:1);
                    Mostrar(q/240f);
                    float t=atual.Natacao.Peso;
                    Exigir(atual.Costas.GetChildCount()==(t>=.5f?itens.Length:0),"Quantidade nas costas");
                    foreach(var (m,no,original) in itens)
                    {
                        Exigir(no.GetParent()==(t>=.5f?atual.Costas:m),"Item perdido");
                        if(t==0) Exigir(no.Transform==Transform3D.Identity && original.IsEqualApprox(m.Transform),"Retorno");
                    }
                    if(direcao==1 && q is 90 or 125) await Foto($"{c}-agua-{q}");
                }
                foreach(int modoId in new[]{0,1,2,3,5})
                {
                    modo.Select(modoId);
                    vista.Select(1);
                    for(int i=0;i<120;i++)
                    {
                        Mostrar(i/120f);
                        foreach(var (m,no,_) in itens)
                            Exigir(no.GetParent()==m && no.Transform==Transform3D.Identity,"Soltou o cabo");
                        if(i==42 && modoId is 1 or 3) await Foto($"{c}-terra-{modoId}");
                    }
                }
                GD.Print($"PASS {c} terra, salto, água, ida e volta");
            }
            GetTree().Quit();
        }
        catch(Exception e) {GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
