using System;
using System.Diagnostics;
using Cubetuzas.Exploracao;
using Cubetuzas.WorldGen;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private Entrada? confirmarRuina;
    private ulong limiteRuina;
    private int acertosRuina,esquivasRuina,facesRuina;
    private double picoRuina,segundosRuina;

    private bool ComandoTentativa(Key tecla)
    {
        if(tecla==Key.Escape){confirmarRuina=null;return false;}
        if(tecla is not (Key.R or Key.Enter or Key.KpEnter))return false;
        var porta=Portal();
        if(porta==null || !PodeSaquear){confirmarRuina=null;return false;}
        if(tecla==Key.R)
        {
            if(!DentroRuina && !expedicoes.Visitada(porta.Id))
            {
                AvisoPartida("Primeira visita · use E para entrar");
                return true;
            }
            confirmarRuina=porta;
            limiteRuina=Time.GetTicksMsec()+6000;
            AvisoPartida("Reiniciar salas e inimigos? Enter confirma · Esc cancela. Saque pendente vai à entrada.");
            duracao=6;
            return true;
        }
        if(confirmarRuina!=porta || Time.GetTicksMsec()>limiteRuina)return false;
        confirmarRuina=null;
        if(!Jogador.NoChao || esquiva.Ativa || viagem!=null || gravacao!=null)
        {
            AvisoPartida("Aguarde em solo firme e confirme novamente.");
            return true;
        }
        if(DentroRuina)SairRuina();
        EntrarRuina(porta,true);
        return true;
    }

    private void RetornarAoSalao()
    {
        var planta=expedicoes.Atual!;
        PrepararTravessia();
        LimparChefe();
        foreach(var v in vigias.Values)v.Raiz.QueueFree();
        vigias.Clear();
        SairArena();
        inimigos.AddRange(Cascardo.Guarnicao(planta,NivelRuina(entradaAtual!),expedicoes.Mortos,inimigos));
        Jogador=new Corpo(Mundo,planta.Inicio){Hostis=inimigos};
        animal?.RestaurarVinculo(planta.Inicio+V.UnitX*2);
        MontarAltar();
        FinalizarTravessia(0,"Salão de entrada");
    }

    private void MedirRuina(string evento,long inicio,int entrada,int tentativa)
    {
        if(!OS.IsDebugBuild())return;
        double custo=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
        GD.Print($"H.6 {evento} seed={Semente} entrada={entrada} tentativa={tentativa} transição={custo:F1}ms "+
            $"classe={ClasseAtiva} nível={progressao.Nivel} golpesRecebidos={acertosRuina} esquivas={esquivasRuina} faces={facesRuina} "+
            $"sessão={segundosRuina:F1}s picoQuadro={picoRuina:F1}ms RSS={System.Environment.WorkingSet/1048576d:F1}MiB "+
            $"GPU={RenderingServer.GetVideoAdapterName()} perfil={string.Join('/',ValoresGraficos())}");
    }
}
