using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;

public partial class Terreno
{
    private static void Verificar(bool ok,string mensagem)
    {
        if(!ok) throw new InvalidOperationException(mensagem);
    }

    private void ValidarJanela(string nome)
    {
        var fonte=Continente!;
        var origem=Fluxo.Origem;
        var inversa=new Secoes();
        var superficies=new HashSet<byte>();
        int facesAgua=0,molhadas=0,margens=0,costa=0,canais=0,min=160,max=0;
        const int n=Escalas.Secao;
        for(int k=15;k>=0;k--)
        {
            var chave=new Chunk(origem.X+k%4,origem.Y+k/4);
            var r=Fluxo.GerarFonte(chave,0,Semente,Cores,vila,vegetacao);
            foreach(var parte in r.Partes)
            {
                inversa.Instalar(parte.Chave,parte.Grade);
                facesAgua+=parte.Agua.Faces;
            }
            for(int y=-1;y<=n;y++)
            for(int x=-1;x<=n;x++)
            {
                int gx=chave.X*n+x,gy=chave.Y*n+y;
                if(!Mundo.Residente(gx,gy)) continue;
                var c=vila!.Amostrar(gx,gy);
                if((uint)x<n && (uint)y<n && vila.Reservado(gx,gy))
                {
                    Verificar(Mundo.Ler(gx,gy,c.Topo)==c.Superficie,"Piso da vila");
                    continue;
                }
                if((uint)x<n && (uint)y<n)
                {
                    int original=(int)fonte.Altura(gx,gy);
                    Verificar(Mundo.Ler(gx,gy,c.Topo)==c.Superficie &&
                        Mundo.Ler(gx,gy,Math.Max(c.Topo,c.Agua)+1) is 0 or (>=12 and <=73),"Altura ou material");
                    if(c.Agua>=0)
                    {
                        molhadas++;
                        Verificar(c.Topo<=original && c.Topo<c.Agua,"Leito");
                        for(int z=c.Topo+1;z<=c.Agua;z++)
                            Verificar(Mundo.Ler(gx,gy,z)==Liquido.Id,"Volume de água");
                    }
                    else Verificar(c.Topo==original,"Relevo seco alterado");
                    min=Math.Min(min,c.Topo);
                    max=Math.Max(max,c.Topo);
                    superficies.Add(c.Superficie);
                    if(fonte.Biomas.Dados[gy/4*Escalas.Mapa+gx/4].Tipo==Bioma.Rio) canais++;
                    if(fonte.Litoral[gx/4,gy/4]==Zona.Costa)
                    {
                        costa++;
                        Verificar(c.Superficie is >=78 and <=83,"Cor costeira");
                    }
                    continue;
                }
                // Comparar o halo do chunk regenerado com o miolo instalado do vizinho.
                foreach(var parte in r.Partes)
                for(int z=0;z<n;z++)
                {
                    int gz=parte.Chave.Z*n+z;
                    Verificar(parte.Grade[x,y,z]==Mundo.Ler(gx,gy,gz),"Emenda de material");
                }
                margens++;
            }
        }
        Verificar(facesAgua>=molhadas && molhadas>0,"Superfície ausente");
        Verificar(Mundo.Hash()==inversa.Hash() && margens>0 && max>min && superficies.Count>=2,"Janela divergente");
        Verificar(Jogador.NoChao && Jogador.Posicao.Z==1+fonte.Amostrar((int)Jogador.Posicao.X,(int)Jogador.Posicao.Y).Topo,"Apoio");
        if(nome=="B") Verificar(costa>0 && canais>0,"Recorte sem costa ou canal no mapa");
        GD.Print($"PASS {nome} origem={origem} pés={Jogador.Posicao} alturas={min}..{max} cores={superficies.Count} molhadas={molhadas} facesAgua={facesAgua} margens={margens} costa={costa} canal2D={canais} hash={Mundo.Hash()}");
    }

    private async void ValidarContinente()
    {
        try
        {
            async Task Foto(string nome)
            {
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Verificar(img.SavePng($"res://testes/etapa-16c/{nome}.png")==Error.Ok,"Captura");
            }
            void Tecla(Key k)
            {
                using var e=new InputEventKey{Keycode=k,Pressed=true,AltPressed=k is Key.Key1 or Key.Key2 or Key.Key3};
                _UnhandledKeyInput(e);
            }
            SetPhysicsProcess(false);
            await Foto("inicio");
            ValidarRede(Continente!,Semente);
            ValidarJanela("A");
            var inicio=Jogador.Posicao;
            Tecla(Key.Key1);
            await Foto("janela-A");
            Tecla(Key.Key4);
            Tecla(Key.M);
            await Foto("mapa");
            Verificar(atlas!=null,"Abrir mapa");
            using var esquerda=new InputEventKey{Keycode=Key.Left,Pressed=true};
            using var direita=new InputEventKey{Keycode=Key.Right,Pressed=true};
            atlas!._UnhandledKeyInput(esquerda);
            await Foto("altitude");
            atlas._UnhandledKeyInput(direita);
            await ToSignal(GetTree().CreateTimer(2),SceneTreeTimer.SignalName.Timeout);
            Verificar(atlas.NoInicio && Jogador.Posicao==inicio,"Mapa avançou sozinho");
            Tecla(Key.M);
            Tecla(Key.Key5);
            await Foto("costa");
            ValidarJanela("B");
            Tecla(Key.Key1);
            await Foto("janela-B");
            Tecla(Key.Key4);
            Tecla(Key.Key6);
            Verificar(Jogador.NoChao && Continente!.MargemRio() is { } margem &&
                (int)Jogador.Posicao.X==margem.X && (int)Jogador.Posicao.Y==margem.Y,"Margem do rio");
            await Foto("rio");
            Tecla(Key.Key2);
            await Foto("rio-superior");
            Tecla(Key.Key4);
            Reiniciar();
            Verificar(Jogador.Posicao==inicio && Jogador.NoChao,"Retorno");
            await ValidarBosque(Foto);
            GD.Print("PASS mapa manual, ida e volta, colisão");
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
