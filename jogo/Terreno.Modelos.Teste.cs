using Cubetuzas.WorldGen;
using Cubetuzas.Exploracao;
using Cubetuzas.Voxels;
using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class Terreno
{
    partial void MedirObjetos(ref double total,ref double maximo,bool reiniciar)
    {
        if(reiniciar)maiorEnvioObjetosMs=0;
        total=envioObjetosMs;
        maximo=maiorEnvioObjetosMs;
    }

    partial void ConferirLotes(ref int quantidade,ref int grupos)
    {
        var itens=lotes.Values.SelectMany(x=>x.Itens).ToArray();
        quantidade=itens.Length;
        grupos=0;
        foreach(var lote in lotes.Values)
        {
            var esperados=lote.Itens.GroupBy(Arquivo).ToDictionary(g=>modelosVox[g.Key],g=>g.Count());
            foreach(var grupo in lote.No.GetChildren().OfType<MultiMeshInstance3D>())
            {
                grupos++;
                Verificar(esperados.Remove((ArrayMesh)grupo.Multimesh.Mesh,out int n) &&
                    n==grupo.Multimesh.InstanceCount,"Instâncias duplicadas ou ausentes");
            }
            Verificar(esperados.Count==0,"Grupo ausente");
        }
        Verificar(lotes.Count==Fluxo.Residentes && itens.Distinct().Count()==quantidade &&
            lotes.All(par=>par.Value.Itens.All(i=>i.Dono==par.Key)),"Lotes ou emendas");
    }

    private static void ConferirVento()
    {
        // Duas folhas adjacentes, com apoio rígido só na seção esquerda.
        foreach(int origem in new[]{0,2})
        {
            byte Amostra(int x,int y,int z)
            {
                if(y!=0)return 0;
                if(z==1 && x+origem is 1 or 2)return 15;
                return (byte)(z==0 && x+origem==1?1:0);
            }
            var grade=new Grade(2,2,2,Amostra);
            grade[origem==0?1:0,0,1]=15;
            if(origem==0)grade[1,0,0]=1;
            var malha=Mesher.Build(grade,Cores);
            var pesos=Copa.Mascara(grade,malha)!;
            int livres=0,fixos=0;
            for(int i=0;i<malha.Vertices.Count;i++)
            {
                var p=malha.Vertices[i].Position;
                if(p.X+origem!=2)continue;
                Verificar((pesos[i]==255)==(p.Z==2),"Vento na fronteira");
                if(pesos[i]==255)livres++;else fixos++;
            }
            Verificar(livres>0 && fixos>0,"Apoio e copa");
        }
        GD.Print("PASS vento em seções vizinhas e apoio fixo");
    }

    private void ConferirColheita()
    {
        ConferirVento();
        int n=0,grupos=0;
        ConferirLotes(ref n,ref grupos);
        var fonte=Bolsa.Fontes.Single(x=>x.Tipo==Recurso.Fruta);
        var lote=lotes[new Chunk(fonte.X/Escalas.Secao,fonte.Y/Escalas.Secao)];
        var alvo=lote.Itens.Single(item=>OrigemColeta(item)==fonte);
        var caminho=Arquivo(alvo);
        Verificar(caminho.EndsWith("_Picked.vox") && lote.No.GetChildren().OfType<MultiMeshInstance3D>()
            .Any(no=>no.Multimesh.Mesh==modelosVox[caminho] && no.MaterialOverride==plantas),"Visual colhido");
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
