using Godot;
using System;
using System.IO;
using System.Linq;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;

public partial class Terreno
{
    private async void ValidarRetomada()
    {
        SetPhysicsProcess(false);
        try
        {
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Capturar(true);
            if(OS.GetCmdlineUserArgs().Contains("--incompativel-23"))
            {
                var original=File.ReadAllBytes(arquivoPartida);
                SalvarPartida();
                SalvarPartida();
                Verificar(erroPartida!=null && original.SequenceEqual(File.ReadAllBytes(arquivoPartida)),"Arquivo sobrescrito");
                GD.Print("PASS arquivo preservado: "+erroPartida);
                GetTree().Quit();
                return;
            }
            var t=System.Diagnostics.Stopwatch.GetTimestamp();
            var dados=Partida.Ler(arquivoPartida)!;
            GD.Print($"Releitura {System.Diagnostics.Stopwatch.GetElapsedTime(t).TotalMilliseconds:F2} ms");
            Verificar(erroPartida==null && dados.Id==partidaId && Semente==dados.Semente &&
                Jogador.Posicao==dados.Posicao && terceira==dados.Terceira,"Posição ou semente");
            Verificar(NomeJogador=="Lia da Serra" && VisualInicial==(Aparencia.Modelos[3].Visual with {Pele=1,Olhar=Olhar.Estreito}) &&
                ClasseInicial==Classe.Ladino,"Aparência editada ou classe");
            Verificar(Equipado==new Equipamento(ItemInicial.Adaga,ItemInicial.Adaga) &&
                Bolsa.Quantidade(ItemInicial.Adaga)==2 && !Bolsa.Iniciar(Classe.Ladino) &&
                Personagem.EmpunhaduraD.GetChildCount()==1 && Personagem.EmpunhaduraE.GetChildCount()==1,"Concessão");
            Verificar(encontrou && animal?.Amigo==true && animal.Posicao==dados.Pet,"Vínculo");
            Verificar(Bolsa.Quantidade(Recurso.Fruta)==0 && Bolsa.Quantidade(Recurso.Erva)==1 &&
                !Bolsa.Colher(dados.Colhidas.Single(f=>f.Tipo==Recurso.Fruta)),"Coleta duplicada");
            AbrirBolsa(true);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var img=GetViewport().GetTexture().GetImage();
            Verificar(img.SavePng(ProjectSettings.GlobalizePath("res://testes/etapa-23/retomada.png"))==Error.Ok,"Imagem");
            GD.Print($"PASS F5 {NomeJogador}, Mago editado, Ladino, adagas, recursos, fontes e pet em {Jogador.Posicao}");
            GetTree().Quit();
        }
        catch(Exception ex) {GD.PushError(ex.ToString());GetTree().Quit(1);}
    }
}
