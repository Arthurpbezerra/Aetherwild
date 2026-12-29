using System;
using Godot;

public partial class Terreno
{
    // Medir o intervalo entre chamadas de _Process sem limitar a taxa de renderização.
    private Label? nitidez;
    private ulong tickAnterior,fisicaAnterior;
    private int amostras,repeticoes;
    private double acumuladoMs,piorMs;

    private void AlternarDiagnostico()
    {
        if(nitidez==null)
        {
            nitidez=new Label{Visible=false,MouseFilter=Control.MouseFilterEnum.Ignore,
                HorizontalAlignment=HorizontalAlignment.Right};
            nitidez.AddThemeConstantOverride("outline_size",5);
            nitidez.AddThemeFontSizeOverride("font_size",15);
            camada.AddChild(nitidez);
        }
        nitidez.Visible=!nitidez.Visible;
        tickAnterior=0;
    }

    private void AtualizarDiagnostico()
    {
        if(nitidez is not {Visible:true})return;
        if(!PodeExaminar || menuGrafico is {Visible:true})
        {
            nitidez.Text="";
            tickAnterior=0;
            return;
        }
        ulong agora=Godot.Time.GetTicksUsec();
        ulong fisica=Engine.GetPhysicsFrames();
        if(tickAnterior!=0)
        {
            double ms=(agora-tickAnterior)*.001;
            acumuladoMs+=ms;
            piorMs=Math.Max(piorMs,ms);
            amostras++;
            if(fisica==fisicaAnterior)repeticoes++;
        }
        if(tickAnterior==0 || acumuladoMs>=1000)
        {
            var tela=GetViewport().GetVisibleRect().Size;
            var fps=amostras>0?$"{1000*amostras/acumuladoMs:0} FPS   ·   pico {piorMs:0.0} ms   ·   sem passo físico {repeticoes}/{amostras}":"Medindo…";
            nitidez.Position=new Vector2(0,44);
            nitidez.Size=new Vector2(tela.X-16,80);
            nitidez.Text=$"N   {tela.X:0} × {tela.Y:0}   ·   VSync {DisplayServer.WindowGetVsyncMode()}   ·   Física {Engine.PhysicsTicksPerSecond} Hz\n"+
                $"AA {alternativas[0][(int)GetViewport().Msaa3D]}   ·   B  Brilho {(estilo!=0 && brilhoAtivo?"ligado":"desligado")}\n{fps}";
            amostras=repeticoes=0;
            acumuladoMs=piorMs=0;
        }
        tickAnterior=agora;
        fisicaAnterior=fisica;
    }
}
