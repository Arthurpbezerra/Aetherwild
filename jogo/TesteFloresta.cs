using Godot;
using System;
using System.Diagnostics;
using System.Linq;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;

public partial class TesteFloresta : Node
{
    static void Exigir(bool ok,string erro)
    {
        if(!ok) throw new Exception(erro);
    }

    static void Medir(Floresta f)
    {
        var lote=f.Raizes(0,0,255,255).Take(100).ToArray();
        Exigir(lote.Length==100,"Lote incompleto");
        foreach(int n in new[]{1,10,100})
        {
            var tempos=new double[6];
            for(int i=0;i<6;i++)
            {
                long t=Stopwatch.GetTimestamp();
                int segmentos=0,visitas=0,escritos=0;
                for(int k=0;k<n;k++)
                {
                    var a=f.Criar(lote[k]);
                    segmentos+=a.Segmentos;
                    visitas+=a.Visitados;
                    escritos+=a.Blocos.Count;
                }
                tempos[i]=Stopwatch.GetElapsedTime(t).TotalMilliseconds;
                GD.Print($"n={n} #{i} segmentos={segmentos} visitas={visitas} blocos={escritos} ms={tempos[i]:F3}");
            }
            GD.Print($"n={n} mediana={tempos.Skip(1).Order().ElementAt(2):F3}");
        }
    }

    static void Dados()
    {
        Exigir(Floresta.Valido(8,12,false,3) && !Floresta.Valido(7,12,false,3) &&
            !Floresta.Valido(-1,12,false,3) && !Floresta.Valido(8,11,false,3) &&
            !Floresta.Valido(8,12,true,3) && !Floresta.Valido(8,12,false,4),"Filtros");
        Medir(new Floresta(42));
        foreach(int seed in new[]{42,73})
        {
            var f=new Floresta(seed);
            var pontos=f.Raizes(0,0,127,127).ToArray();
            Exigir(pontos.Select(r=>r.X%14).Distinct().Count()>=5 &&
                pontos.Select(r=>r.Y%14).Distinct().Count()>=5,"Grade");
            foreach(var r in pontos)
                Exigir(f.Criar(r).Blocos.Keys.All(p=>p.x>=0 && p.y>=0),"Limite físico");
            var baseUnica=Janela.Gerar(new Relevo(seed));
            int escritos=0;
            var camada=f.Recorte(0,0,127,127);
            foreach(var ((x,y,z),id) in camada)
                if(baseUnica.Ler(x,y,z)==0) { baseUnica.Editar(x,y,z,id); escritos++; }
            foreach(byte id in new byte[]{69,71,72}) Exigir(camada.ContainsValue(id),"Detalhes");
            var inversa=new Secoes();
            var nova=new Floresta(seed);
            for(int i=15;i>=0;i--)
            {
                var resultado=Fluxo.GerarComCamada(new Chunk(i%4,i/4),1,seed,Terreno.Cores,nova);
                foreach(var parte in resultado.Partes) inversa.Instalar(parte.Chave,parte.Grade);
            }
            Exigir(inversa.Hash()==baseUnica.Hash(),"Recorte divergente");
            GD.Print($"seed={seed} raízes={pontos.Length} "+string.Join(" ",pontos.GroupBy(r=>r.Tipo.Tipo).Select(g=>$"{g.Key}={g.Count()}"))+
                $" escritos={escritos} hash={inversa.Hash()}");
        }
        GD.Print($"PASS floresta pico={Process.GetCurrentProcess().PeakWorkingSet64}");
    }

    public override async void _Ready()
    {
        try
        {
            if(OS.GetCmdlineUserArgs().Contains("--teste")) Dados();
            else
            {
                var cena=GD.Load<PackedScene>("res://Terreno.tscn").Instantiate<Terreno>();
                cena.Historico=true; cena.Automatico=true;
                AddChild(cena);
                foreach(var (vista,nome) in new[]{(0,"panorama"),(1,"topo"),(-1,"exploracao")})
                {
                    cena.Mostrar(vista);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var img=GetViewport().GetTexture().GetImage();
                    Exigir(img.SavePng($"res://testes/etapa-10/{nome}.png")==Error.Ok,nome);
                    GD.Print($"PASS {nome}");
                }
            }
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
