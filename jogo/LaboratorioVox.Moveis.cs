using Cubetuzas.Exploracao;
using Cubetuzas.Voxels;
using Godot;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using D=System.Numerics.Vector2;

public partial class LaboratorioVox
{
    private static void ConferirPassagem()
    {
        // Casa de raio 3 e fundo 7, parede frontal em y=4 e fundo em y=11.
        var mundo=new Secoes();
        mundo.Adicionar(new Secao(0,0,0),g=>{
            for(int x=0;x<16;x++)
            for(int y=0;y<16;y++)
            {
                g[x,y,0]=1;
                if(x<4 || x>10 || y<4 || y>11) continue;
                if(x is 4 or 10 || y==11 || y==4 && Math.Abs(x-7)>1)
                    for(int z=1;z<=5;z++)g[x,y,z]=1;
                if(x is 5 or 6 && y>=8 && y<=10)g[x,y,1]=1;
                if(x is 8 or 9 && y==6)g[x,y,1]=1;
                if(x==9 && y==6)g[x,y,2]=1;
                if(x==9 && y==7)g[x,y,1]=1;
            }
        });
        var jogador=new Corpo(mundo,new(7.5f,2.5f,1));
        foreach(int sentido in new[]{1,-1})
        {
            for(int i=0;i<105;i++)
            {
                jogador.Avancar(D.UnitY*sentido,false,1f/60);
                if(!jogador.NoChao || jogador.Posicao.Z!=1) throw new Exception("Saiu do piso");
            }
            float destino=sentido==1?9.5f:2.5f;
            if(Math.Abs(jogador.Posicao.Y-destino)>.02f)throw new Exception("Passagem bloqueada");
            GD.Print($"Casa 5 × 6 com cama 2 × 3, pés {jogador.Posicao}");
        }
    }

    private async void TestarMoveis()
    {
        try
        {
            string dir=ProjectSettings.GlobalizePath(PastaTeste(Array.IndexOf(OS.GetCmdlineUserArgs(),"--regressao-24d")>=0
                ?"res://testes/etapa-24d/24c/":"res://testes/etapa-24c/"));
            System.IO.Directory.CreateDirectory(dir);
            async Task Foto(string nome)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                if(img.SavePng(dir+nome+".png")!=Error.Ok)throw new Exception(nome);
            }
            comparar.ButtonPressed=true;
            foreach(var (tipo,x,y,z) in new[]{("Bed",32,48,20),("Chair",16,16,28),("Table",36,22,19),("Bookshelf",32,14,40)})
            for(int v=1;v<=2;v++)
            {
                string id=$"{tipo}_Wood_0{v}";
                int i=caminhos.IndexOf("res://Assets/Furniture/"+id+".vox");
                if(i<0) throw new Exception("Ausente "+id);
                long inicio=Stopwatch.GetTimestamp();
                Selecionar(i);
                var tempo=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
                var mesh=modelo.Mesh;
                var tamanho=new Vector3(x,z,y)/16;
                var fisico=tamanho*new Vector3(1,tipo is "Bed" or "Bookshelf"?.8f:.75f,1);
                if(mesh==null || mesh.GetSurfaceCount()!=1 || !figura.Raiz.Visible ||
                    mesh.GetMeta("grade").AsVector3I()!=new Vector3I(x,y,z) ||
                    mesh.GetMeta("escala").AsInt32()!=16 || mesh.GetAabb().Size!=tamanho ||
                    mesh.GetAabb().Position!=new Vector3(-tamanho.X/2,0,-tamanho.Z/2) ||
                    colisao.Shape is not BoxShape3D caixaTeste || caixaTeste.Size!=fisico ||
                    colisao.Position!=new Vector3(0,fisico.Y/2,0)) throw new Exception("Escala, apoio ou colisão "+id);
                GD.Print($"{id} {dados.Text} caixa={fisico} seleção={tempo:F2} ms");
                await Foto(id);
                if(v==1)
                {
                    caixa.ButtonPressed=true;
                    await Foto(tipo+"_caixa");
                    caixa.ButtonPressed=false;
                }
            }
            ConferirPassagem();
            GD.Print("PASS oito volumes, escala, piso, caixas, passagem e retorno");
            GetTree().Quit();
        }
        catch(Exception ex){GD.PushError(ex.ToString());GetTree().Quit(1);}
    }
}
