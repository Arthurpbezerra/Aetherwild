using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cubetuzas.Exploracao;
using Cubetuzas.Voxels;
using Cubetuzas.WorldGen;
using P=(int X,int Y);

public partial class Terreno
{
    private async Task ValidarBosque(Func<string,Task> foto)
    {
        var f=Continente!;
        var mata=vegetacao!;
        int x0=Fluxo.Origem.X*32,y0=Fluxo.Origem.Y*32;
        var todas=mata.Raizes(0,0,1023,1023).ToArray();
        foreach(var r in todas)
        {
            var a=f.Biomas.Dados[r.Y/4*Escalas.Mapa+r.X/4];
            var c=f.Amostrar(r.X,r.Y);
            Verificar(c.Agua<0 && c.Topo+1==r.Z && a.Densidade>0 &&
                a.Tipo is not (Bioma.Deserto or Bioma.Neve or Bioma.Montanha) &&
                !(a.Tipo==Bioma.Taiga && r.Tipo.Tipo==TipoArvore.Carvalho) &&
                !(a.Tipo==Bioma.Selva && r.Tipo.Tipo==TipoArvore.Pinheiro),"Espécie incompatível");
        }
        var locais=mata.Raizes(x0,y0,x0+127,y0+127).ToArray();
        var arvores=locais.Select(mata.Criar).ToArray();
        var ids=mata.Recorte(x0,y0,x0+127,y0+127).Values;
        GD.Print($"raízes={todas.Length} locais={locais.Length} pedras={ids.Count(v=>v==70)} tufos={ids.Count(v=>v==71)} arbustos={ids.Count(v=>v==73)}");
        Verificar(ids.Contains((byte)70) && ids.Contains((byte)71) && ids.Contains((byte)73) &&
            arvores.Select(a=>a.Tom).Distinct().Count()>1,"Diversidade");
        var carvalhos=locais.Where(r=>r.Tipo.Tipo==TipoArvore.Carvalho).ToArray();
        var altura=carvalhos.Max(r=>mata.Criar(r).Altura);
        Verificar(altura>6*Corpo.Altura,"Escala");

        // Caminhos de quatro direções dentro da janela montada, sem saltos.
        P inicio=((int)Jogador.Posicao.X,(int)Jogador.Posicao.Y);
        var piso=new Dictionary<P,int>();
        var grama=new HashSet<byte>();
        for(int x=x0+1;x<x0+127;x++)
        for(int y=y0+1;y<y0+127;y++)
        {
            var c=f.Amostrar(x,y);
            if(c.Agua>=0) continue;
            if(c.Superficie>=86) grama.Add(c.Superficie);
            int z=c.Topo+1;
            if(!Enumerable.Range(z,3).Any(h=>Liquido.Bloqueia(Mundo.Ler(x,y,h)))) piso[(x,y)]=z;
        }
        Verificar(grama.Count>1,"Grama uniforme");
        var anterior=new Dictionary<P,P>{{inicio,inicio}};
        var fila=new Queue<P>();
        fila.Enqueue(inicio);
        P? praia=null;
        while(fila.TryDequeue(out var p))
        {
            foreach(P q in new P[]{(p.X+1,p.Y),(p.X-1,p.Y),(p.X,p.Y+1),(p.X,p.Y-1)})
            {
                if(!piso.TryGetValue(q,out int z))
                {
                    if(f.Amostrar(q.X,q.Y).Agua>=0) praia??=p;
                    continue;
                }
                if(Math.Abs(z-piso[p])<=1 && anterior.TryAdd(q,p)) fila.Enqueue(q);
            }
        }
        Verificar(praia.HasValue,"Margem inacessível");
        var alto=anterior.Keys.MaxBy(p=>piso[p]);
        var (arvore,bosque)=(from r in carvalhos from p in anterior.Keys
            let d=Math.Pow(p.X-r.X,2)+Math.Pow(p.Y-r.Y,2)
            where d>=36 && d<=81 orderby piso[p] select (r,p)).First();
        List<P> Voltar(P p)
        {
            var caminho=new List<P>();
            for(;p!=inicio;p=anterior[p]) caminho.Add(p);
            caminho.Add(inicio);
            return caminho;
        }
        var margem=praia!.Value;
        var trajeto=Voltar(bosque).Concat(Voltar(margem).AsEnumerable().Reverse().Skip(1))
            .Concat(Voltar(margem).Skip(1)).Concat(Voltar(alto).AsEnumerable().Reverse().Skip(1));
        var corpo=new Corpo(Mundo,new(bosque.X+.5f,bosque.Y+.5f,piso[bosque]));
        int passos=0;
        foreach(var p in trajeto)
        {
            for(int i=0;i<40;i++)
            {
                var delta=new System.Numerics.Vector2(p.X+.5f-corpo.Posicao.X,p.Y+.5f-corpo.Posicao.Y);
                if(delta.Length()<.001f && corpo.NoChao) break;
                corpo.Avancar(delta*15,false,1f/60);
            }
            Verificar(corpo.NoChao && (int)corpo.Posicao.X==p.X && (int)corpo.Posicao.Y==p.Y &&
                corpo.Posicao.Z==piso[p],$"Caminhada {p} em {corpo.Posicao}");
            passos++;
        }
        GD.Print($"PASS caminhada pontos={passos} bosque={piso[bosque]} praia={piso[margem]} mirante={piso[alto]} gramas={grama.Count} figura={Corpo.Altura} carvalho={altura}");
        Posicionar(bosque.X,bosque.Y,Mathf.Atan2(bosque.X-arvore.X,arvore.Y-bosque.Y));
        pitch=-.12f;
        AtualizarCamera();
        await foto("bosque");
        Posicionar(margem.X,margem.Y,Mathf.Pi/2);
        await foto("praia");
        Posicionar(alto.X,alto.Y,Mathf.Atan2(alto.X-margem.X,margem.Y-alto.Y));
        await foto("mirante");
    }
}
