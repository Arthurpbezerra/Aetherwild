using Godot;
using Cubetuzas.WorldGen;
using System;
using System.Linq;
using System.Threading.Tasks;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private (int x,int y,int h) EmendaAgua(int tipo)
    {
        var mapa=Continente!;
        int melhor=-1;
        (int,int,int) ponto=default;
        for(int x=128;x<960;x+=32)
        for(int y=80;y<940;y++)
        {
            int i=y/4*256+x/4;
            int classe=mapa.Litoral.Dados[i]==Zona.Oceano?2:mapa.Lagos.Ids[i]>=0?1:0;
            if(classe!=tipo)continue;
            int h=vila!.Amostrar(x,y).Agua;
            if(h<0 || vila.Amostrar(x-1,y).Agua!=h)continue;
            if(tipo==1 && vegetacao!.Raizes(x-7,y-7,x+18,y+7).Any())continue;
            if(tipo==2 && vila.Amostrar(x+24,y).Agua>=0)continue;
            int pontos=0;
            for(int a=-6;a<=6;a++)
            for(int b=-6;b<=6;b++)
                if(vila.Amostrar(x+a,y+b).Agua==h)pontos++;
            if(pontos>melhor){melhor=pontos;ponto=(x,y,h);}
            if(pontos==169)return ponto;
        }
        Verificar(melhor>0,"Fronteira de água "+tipo);
        return ponto;
    }

    private async void ValidarPaisagem()
    {
        // Comparar diretamente a água do horizonte com a local, como na 24q.
        ensaioSemFaixa=true;
        SetPhysicsProcess(false);
        SetProcessUnhandledInput(false);
        try
        {
            string pasta=Ensaio24v?Pasta24v:OS.GetCmdlineUserArgs().Contains("--24rs")?"res://testes/etapa-24rs/":"res://testes/etapa-24pq/";
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            SetProcess(false);
            foreach(var filho in camada.GetChildren())
                if(filho is CanvasItem ui && filho!=estudo)ui.Hide();
            Personagem.Raiz.Hide();
            void Janela(float x,float y)
            {
                Fluxo.Planejar(new V(x,y,0),Remover);
                Fluxo.Inicializar(Instalar);
                Verificar(Fluxo.Residentes==16,"Janela");
            }
            async Task<Color> Foto(string nome,Vector3 olho,Vector3 alvo)
            {
                camera.LookAtFromPosition(olho,alvo);
                AtualizarHorizonte();
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Verificar(img.SavePng(pasta+nome+".png")==Error.Ok,"Imagem");
                Color soma=new(0,0,0,0);
                // Manter a amostra dentro do canal, sem a copa na borda do lago.
                const int r=4;
                for(int i=-r;i<r;i++)
                for(int j=-r;j<r;j++)soma+=img.GetPixel(img.GetWidth()/2+i,img.GetHeight()/2+j);
                return soma/(4f*r*r);
            }
            Verificar(!Povoado.FaixasLod(new(){[4]=112}).Any(),"Marcador isolado");
            var faixas=Povoado.FaixasLod(new(){[1]=100,[2]=100,[5]=103,[6]=112}).ToArray();
            Verificar(faixas.Length==2 && faixas[0].Altura==2 && faixas[1].Base==5,"Vão");
            foreach(var (u,v,lado) in vila!.Portas)
            {
                var p=vila.Celula(u,v);
                var porta=Povoado.FaixasLod(vila.Blocos(p.X,p.Y)!).ToArray();
                Verificar(porta.Length>0 && porta[0].Base==vila.Z+5,"Verga");
            }
            GD.Print("PASS marcadores, intervalos e cinco vergas");
            var centro=MalhaGodot.World(vila.Ponto(0,0));
            foreach(int perfil in new[]{1,3})
            {
                UsarGraficos(niveisGraficos[perfil]);
                Janela(centro.X,-centro.Z+84);
                await Foto("frente"+perfil,centro+new Vector3(0,13,84),centro+Vector3.Up*4);
                if(perfil==3)
                {
                    await Foto("lado",centro+new Vector3(63,24,21),centro);
                    await Foto("acima",centro+new Vector3(0,54,8),centro);
                }
            }
            var niveis=vila.NiveisAgua();
            var teste=AguaDistante.Construir(new byte[]{3,3,0,2,0,1,0,0,0,0,0,0,0,0,0,0},4,V.One);
            Verificar(teste.Faces==4 && teste.Vertices[0].Position.Z==4,"Faixas, seco e queda");
            foreach(int tipo in new[]{0,1,2})
            {
                var (x,y,h)=EmendaAgua(tipo);
                var alvo=new Vector3(x+.5f,h+1,-y-.5f);
                var olho=alvo+(tipo==1?new Vector3(49,73,0):new Vector3(-49,tipo==2?12:27,0));
                Janela(x-49,y);
                var antes=await Foto("agua"+tipo+"-a",olho,alvo);
                Verificar(residentes!.GetPixel(x/32,y/32).R==0 && niveis[y*1024+x]==h,"Lâmina distante");
                Janela(x-47,y);
                var depois=await Foto("agua"+tipo+"-b",olho,alvo);
                GD.Print($"centro {tipo} {antes.ToHtml(false)} -> {depois.ToHtml(false)}");
                Verificar(antes.B>antes.R && depois.B>depois.R,"Água visível");
                var diferenca=antes-depois;
                Verificar(Math.Max(Math.Abs(diferenca.R),Math.Max(Math.Abs(diferenca.G),Math.Abs(diferenca.B)))<.10f,"Continuidade da cor");
                Verificar(residentes.GetPixel(x/32,y/32).R==1 && Mundo.Ler(x,y,h)==77,"Lâmina próxima");
                GD.Print($"PASS água {tipo} emenda={x},{y} nível={h}");
            }
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
