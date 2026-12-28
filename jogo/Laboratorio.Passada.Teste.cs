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
            bool agil=OS.GetCmdlineUserArgs().Contains("--validar-24x.1");
            bool ensaio=agil || OS.GetCmdlineUserArgs().Contains("--validar-24x");
            string pasta=agil?"res://testes/etapa-24x.1/":ensaio?"res://testes/etapa-24x/":"res://testes/etapa-24w/";
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            int alertas=0;
            foreach(var opcao in agil?new[]{VariantePassada.Atual,VariantePassada.Agil}:Enum.GetValues<VariantePassada>().Take(ensaio?3:1))
            foreach(int kit in new[]{0,1+(int)Classe.Paladino})
            foreach(int ritmoTeste in new[]{0,1})
            for(int i=0;i<Aparencia.Modelos.Count;i++)
            {
                if(variante!=opcao)trocar.EmitSignal(BaseButton.SignalName.Pressed);
                Exigir(variante==opcao,"Alternância");
                classe.Select(kit);
                modelo.Select(i);
                modo.Select(ritmoTeste);
                Montar();
                GD.Print($"opcao={opcao} kit={kit} modelo={Aparencia.Modelos[i].Nome} passos/s={2*Frequencia:F3}");
                var leitura=MedirCiclo(Corrida);
                if(leitura.folga<=0)
                    GD.Print($"ALERTA manga/punho {modelo.Text} esquerda={leitura.esquerda} fase={leitura.faseMinima:F4}");
                if(leitura.folga<=0 && Comparando && (!agil || Corrida))alertas++;
                if(Comparando)
                {
                    Mostrar(0);
                    AvancarTempo(.1f);
                    Exigir((agil?Math.Abs(faseReferencia-fase)<.0001f:faseReferencia>fase) && !anterior.CaminhadaAnterior,"Ritmo de referência");
                    if(agil)
                    {
                        float picoA=0,picoD=0;
                        for(int j=0;j<240;j++)
                        {
                            anterior.Amostrar(j/240f,Corrida);
                            atual.Amostrar(j/240f,Corrida);
                            float alcance(Avatar a)=>Math.Abs(a.Movimento.Pe(false).Z);
                            picoA=Math.Max(picoA,alcance(anterior));
                            picoD=Math.Max(picoD,alcance(atual));
                            if(!Corrida)
                            {
                                foreach(var osso in Enum.GetValues<Osso>())
                                    Exigir(atual[osso].Transform.IsEqualApprox(anterior[osso].Transform),"Caminhada "+osso);
                            }
                        }
                        float angulo=Mathf.RadToDeg(atual[Osso.Peito].Basis.Y.AngleTo(Vector3.Up));
                        GD.Print($"Alcance A={picoA:F3} D={picoD:F3} tronco={angulo:F2}");
                        Exigir(picoD<=picoA+.001f && (!Corrida || Math.Abs(angulo-25)<.01f),"Postura e alcance");
                    }
                }
                if(i!=0 || kit==0 || (agil && !Comparando))continue;
                // Na comparação B/C, a coluna esquerda usa A com o mesmo kit.
                foreach(int lado in new[]{1,2})
                foreach(float ponto in (agil && Corrida && lado==1?new[]{0f,.25f,.375f}:ensaio?new[]{0f,lado==1?.25f:.5f}:new[]{0f,.25f,leitura.faseMinima}).Distinct())
                {
                    vista.Select(lado);
                    Mostrar(ponto);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var img=GetViewport().GetTexture().GetImage();
                    Exigir(img.SavePng(pasta+(ensaio?opcao+"-":"")+$"lab-{ritmoTeste}-{lado}-{(int)Math.Round(240*ponto)}.png")==Error.Ok,"Imagem");
                }
            }
            GD.Print($"PASS apoio em {(agil?48:ensaio?72:24)} ciclos de 240 amostras. Alertas das variantes em teste={alertas}");
            Exigir(alertas==0,"Manga nas variantes");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
