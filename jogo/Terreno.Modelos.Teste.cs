using Cubetuzas.WorldGen;
using Cubetuzas.Exploracao;
using Cubetuzas.Voxels;
using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class Terreno
{
    private void ConferirColheita()
    {
        var fonte=Bolsa.Fontes.Single(x=>x.Tipo==Recurso.Fruta);
        var lote=lotes[new Chunk(fonte.X/Escalas.Secao,fonte.Y/Escalas.Secao)];
        var alvo=lote.Itens.Single(item=>OrigemColeta(item)==fonte);
        var caminho=Arquivo(alvo);
        Verificar(caminho.EndsWith("_Picked.vox") && lote.No.GetChildren().OfType<MultiMeshInstance3D>()
            .Any(no=>no.Multimesh.Mesh==modelosVox[caminho]),"Visual colhido");
    }

    private static void ConferirObjetos(int seed,TerrenoContinental mapa,Povoado a,Povoado b)
    {
        var centro=a.Ponto(0,0);
        var chaves=new List<Chunk>();
        for(int i=0;i<4;i++)
        for(int j=0;j<4;j++)chaves.Add(new(Fluxo.Base(centro.X)+i,Fluxo.Base(centro.Y)+j));
        Dictionary<Chunk,List<ObjetoVox>> Gerar(Povoado plano)
        {
            var floresta=new Floresta(seed,continente:mapa){Vila=plano};
            var lista=new Dictionary<Chunk,List<ObjetoVox>>();
            var mundo=new Secoes();
            foreach(var c in chaves)
            {
                var r=Fluxo.GerarFonte(c,0,seed,Cores,plano,floresta);
                foreach(var p in r.Partes)mundo.Instalar(p.Chave,p.Grade);
                Verificar(r.Modelos.All(m=>m.Dono==c),"Objeto sem dono");
                lista.Add(c,r.Modelos);
            }
            foreach(var (u,v,lado) in plano.Portas)
            for(int i=-3;i<=3;i++)
            {
                var p=plano.Ponto(u+lado*i,v+(lado==0?i:0));
                Verificar(new Corpo(mundo,p).NoChao,"Passagem sem piso");
            }
            return lista;
        }
        var original=Gerar(a);
        chaves.Reverse();
        var inversa=Gerar(b);
        foreach(var c in chaves)Verificar(original[c].SequenceEqual(inversa[c]),"Variante divergente");
        var todos=original.Values.SelectMany(lista=>lista).ToArray();
        Verificar(todos.Distinct().Count()==todos.Length && todos.Count(x=>x.Tipo=="Bed_Wood")==4 &&
            todos.Count(x=>x.Tipo=="Door_Oak")==10,"Pivôs ou mobiliário");
        GD.Print($"PASS seed {seed} 16 chunks nas duas ordens, {todos.Length} objetos, 5 entradas");
    }
}
