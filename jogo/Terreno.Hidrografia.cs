using Godot;
using System;
using System.Linq;
using System.Collections.Generic;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;
using static Cubetuzas.WorldGen.Aguas;

public partial class Terreno
{
    internal static void ValidarRede(TerrenoContinental fonte,int seed)
    {
        const int n=Escalas.Secao;
        foreach(var fim in new[]{(36,36),(25,38),(34,24),(22,25)})
        {
            var p=(X:31,Y:31);
            foreach(var q in Linha(p,fim).Skip(1))
            {
                Verificar(Math.Abs(q.X-p.X)+Math.Abs(q.Y-p.Y)==1,"Diagonal desconectada");
                p=q;
            }
            Verificar(p==fim,"Diagonal incompleta");
        }

        int emendas=0,quedas=0,saidas=0;
        Canal[] rota=[];
        foreach(var c in fonte.Rios.Canais)
        {
            var a=Centro(c.De);
            var b=Fim(c);
            var anterior=fonte.Amostrar(a.X,a.Y);
            Verificar(anterior.Agua==(int)c.Nivel && anterior.Topo<anterior.Agua,"Cota do canal");
            foreach(var p in Linha(a,b).Skip(1))
            {
                var atual=fonte.Amostrar(p.X,p.Y);
                Verificar(atual.Agua<=anterior.Agua && atual.Agua>Math.Max(atual.Topo,anterior.Topo),
                    $"Fenda ou subida em {p}");
                if(atual.Agua<anterior.Agua) quedas++;
                anterior=atual;
            }
            if(a.X/n!=b.X/n || a.Y/n!=b.Y/n) emendas++;
            if(c.Afluentes!=0 || c.SaidaDeLago || c.Largura>=2) continue;
            var caminho=fonte.Rios.Trajeto(c.De).ToArray();
            if(caminho[^1].Para>=0 && caminho.Length>rota.Length &&
               caminho.Any(v=>Centro(v.De).X/n!=Fim(v).X/n || Centro(v.De).Y/n!=Fim(v).Y/n))
                rota=caminho;
        }
        foreach(var b in fonte.Lagos.Bacias)
        {
            if(fonte.Rios[b.Saida]==null) continue;
            foreach(var p in Linha(Centro(b.MargemInterna),Centro(b.Saida)))
                Verificar(fonte.Amostrar(p.X,p.Y).Agua==(int)b.Nivel,"Extravasor interrompido");
            saidas++;
        }

        int mar=0,lago=0;
        for(int i=0;i<fonte.Lagos.Ids.Length;i++)
        {
            bool oceano=fonte.Litoral.Dados[i]==Zona.Oceano;
            float? nivel=oceano ? Escalas.Mar : fonte.Lagos.Superficie(i);
            if(nivel==null) continue;
            var p=Centro(i);
            for(int y=-1;y<=2;y++)
            for(int x=-1;x<=2;x++)
            {
                var c=fonte.Amostrar(p.X+x,p.Y+y);
                Verificar(c.Agua==(int)nivel && c.Topo<c.Agua,"Bacia ou oceano incompleto");
                if(oceano) mar++; else lago++;
            }
        }
        Verificar(rota.Length>0 && emendas>0 && quedas>0,"Sem percurso de referência");
        GD.Print($"PASS seed={seed} diagonais=4 canais={fonte.Rios.Canais.Length} emendas={emendas} quedas={quedas} mar={mar} lago={lago} saídas={saidas}");

        // Seguir os voxels efetivamente escritos em cada chunk, inclusive nas quedas.
        var mundo=new Secoes();
        var vistos=new HashSet<Chunk>();
        var ultimo=Centro(rota[0].De);
        int passos=0;
        foreach(var trecho in rota)
        foreach(var p in Linha(Centro(trecho.De),Fim(trecho)))
        {
            var chave=new Chunk(p.X/n,p.Y/n);
            if(vistos.Add(chave))
            {
                var r=Fluxo.GerarFonte(chave,0,seed,Cores,fonte);
                foreach(var parte in r.Partes) mundo.Instalar(parte.Chave,parte.Grade);
            }
            var c=fonte.Amostrar(p.X,p.Y);
            Verificar(mundo.Ler(p.X,p.Y,c.Topo)==c.Superficie &&
                mundo.Ler(p.X,p.Y,c.Agua+1)==0,"Perfil da rota");
            for(int z=c.Topo+1;z<=c.Agua;z++)
                Verificar(mundo.Ler(p.X,p.Y,z)==Liquido.Id,"Volume incompleto");
            if(p!=ultimo)
            {
                Verificar(mundo.Ler(ultimo.X,ultimo.Y,c.Agua)==Liquido.Id,"Sem face compartilhada");
                passos++;
            }
            ultimo=p;
        }
        int foz=rota[^1].Para;
        Verificar(vistos.Count>1 && (fonte.Lagos.Ids[foz]>=0 || fonte.Litoral.Dados[foz]==Zona.Oceano),"Foz inválida");
        GD.Print($"PASS nascente={Centro(rota[0].De)} largura={rota[0].Largura:F2} passos={passos} chunks={vistos.Count} foz={ultimo} {fonte.Biomas.Dados[foz].Tipo}");
    }
}
