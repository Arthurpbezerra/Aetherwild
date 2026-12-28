using System;
using Godot;
using Cubetuzas.Figuras;
using D=System.Numerics.Vector2;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private async void MedirPassada()
    {
        SetPhysicsProcess(false);
        SetProcessUnhandledInput(false);
        try
        {
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            const string pasta="res://testes/etapa-24w/";
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            var plano=vila!;
            var inicio=plano.Celula(0,-13);
            var rumo=new D(plano.Dx,plano.Dy);
            GD.Print($"Pista {inicio} direção={rumo} 60 Hz, trecho estabilizado de 8 blocos");
            foreach(bool equipado in new[]{false,true})
            foreach(var (nome,visual) in Aparencia.Modelos)
            {
                Personagem.Raiz.Free();
                Personagem=new Avatar(visual:visual.Montar(),iluminado:true);
                if(equipado)Equipamento.Inicial(Classe.Paladino).Vestir(Personagem);
                IluminarFigura(Personagem.Raiz);
                AddChild(Personagem.Raiz);
                foreach(bool correr in new[]{false,true})
                {
                    Posicionar(inicio.X,inicio.Y,Mathf.Atan2(-rumo.X,rumo.Y));
                    var p=Personagem.Movimento;
                    float z=Jogador.Posicao.Z;
                    float alvo=correr?8:4;
                    int arranque=0,pose=0;
                    for(int i=1;i<=24;i++)
                    {
                        var antes=Jogador.Posicao;
                        Mover(rumo,false,PassoTeste,correr);
                        Verificar(Jogador.NoChao && Jogador.Posicao.Z==z,"Pista de arranque");
                        if(arranque==0 && V.Distance(antes,Jogador.Posicao)*60>=alvo-.003f)arranque=i;
                        if(pose==0 && p.Peso==1)pose=i;
                    }
                    Verificar(arranque>0 && pose>0,"Estabilização");
                    var a=Jogador.Posicao;
                    float ciclos=0;
                    int frames=correr?60:120;
                    for(int i=0;i<frames;i++)
                    {
                        float fase=p.Fase;
                        Mover(rumo,false,PassoTeste,correr);
                        ciclos+=Mathf.PosMod(p.Fase-fase,1);
                        Verificar(Jogador.Posicao.Z==z && Jogador.NoChao && !Jogador.Nadando,"Piso plano");
                        if(nome=="Aventureiro" && i==29)
                        {
                            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                            using var img=GetViewport().GetTexture().GetImage();
                            Verificar(img.SavePng(pasta+$"mundo-{equipado}-{correr}.png")==Error.Ok,"Foto");
                        }
                    }
                    var b=Jogador.Posicao;
                    float distancia=V.Distance(a,b),tempo=frames*PassoTeste;
                    int repouso=0;
                    for(int i=1;i<=20;i++)
                    {
                        Mover(D.Zero,false,PassoTeste);
                        Verificar(Jogador.Posicao==b,"Deslocamento após soltar");
                        if(repouso==0 && p.Peso==0)repouso=i;
                    }
                    Verificar(repouso>0 && Math.Abs(distancia-8)<.005f && ciclos>0,"Trecho");
                    GD.Print(FormattableString.Invariant($"{nome} kit={equipado} corrida={correr} d={distancia:F4} t={tempo:F2} v={distancia/tempo:F4} passos/s={2*ciclos/tempo:F3} ciclo={distancia/ciclos:F4} arranque={arranque} pose={pose} repouso={repouso}"));
                }
            }
            GD.Print("PASS 24 percursos planos e parada sem deslocamento");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
