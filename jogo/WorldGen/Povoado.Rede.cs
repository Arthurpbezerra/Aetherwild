using System;
using System.Collections.Generic;
using System.Linq;
using P = (int X,int Y);

namespace Cubetuzas.WorldGen;

internal record Assentamento(string Nome,string Tipo,P Centro,int Piso,int Casas);
internal record Estrada(P[] Eixo,int[] Alturas,bool[] Ponte);

internal sealed partial class Povoado
{
    private const int Limite=Escalas.Mapa*Escalas.BlocosPorCelula;
    private readonly P? centroLocal;
    internal readonly List<Assentamento> Nucleos=[];
    internal readonly List<Estrada> Estradas=[];

    // Planta temporária com eixos locais alinhados ao mundo. Mantém intactos os marcos de Nara.
    private Povoado(Povoado origem,Assentamento lugar)
    {
        baseMundo=origem.baseMundo;
        sorte=origem.sorte;
        Nome=lugar.Nome;
        centroLocal=lugar.Centro;
        Dy=1;
        Z=lugar.Piso;
    }

    private static int Dist2(P a,P b)=>(a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y);

    private void PlanejarRede()
    {
        Nucleos.Add(new(Nome,"Vilarejo",Celula(0,0),Z,Portas.Count));
        var portas=new List<(P Ponto,P Saida,int Altura)>();
        foreach(int s in new[]{-1,1})
            portas.Add((Celula(s*17,0),Celula(s*26,0),Z));
        string[] nomes=["Alta Pedra","Vale da Lua","Pouso do Junco","Foz Serena","Morro do Sol","Três Ventos"];
        int[] casas=[12,6,2,6,2,2];
        for(int i=0;i<casas.Length;i++)
        {
            int n=casas[i], raio=n==12?30:n==6?16:7;
            var candidatos=new List<(P Ponto,int Z,double Custo)>();
            for(int j=0;j<(n==12?2200:560);j++)
            {
                P p=(40+(int)(sorte.Value(i,j,951)*(Limite-80)),40+(int)(sorte.Value(i,j,952)*(Limite-80)));
                if(Ruinas.Exists(r=>Dist2(p,(r.X,r.Y))<58*58) || Dist2(p,baseMundo.Inicio)<90*90)continue;
                int d=Nucleos.Min(a=>Dist2(a.Centro,p));
                if(d<145*145 || d>500*500)continue;
                var c=baseMundo.Amostrar(p.X,p.Y);
                if(c.Agua>=0 || c.Superficie<86 || c.Topo+12>=Escalas.Altura)continue;
                int baixo=c.Topo,alto=c.Topo;
                bool seco=true;
                for(int x=-14;x<=14;x+=7)
                for(int y=-raio;y<=raio;y+=raio)
                {
                    var t=baseMundo.Amostrar(p.X+x,p.Y+y);
                    baixo=Math.Min(baixo,t.Topo);
                    alto=Math.Max(alto,t.Topo);
                    seco &= t.Agua<0;
                }
                if(!seco || alto-baixo>20 || alto+12>=Escalas.Altura)continue;
                int margem=0;
                foreach(var (dx,dy) in new P[]{(32,0),(-32,0),(0,raio+16),(0,-raio-16)})
                    if(baseMundo.Amostrar(p.X+dx,p.Y+dy).Agua>=0)margem=1;
                candidatos.Add((p,(alto+baixo)/2,alto-baixo+Math.Sqrt(d)/55-3*margem+
                    (c.Superficie is 88 or 89?0:2)));
            }
            foreach(var (p,h,_) in candidatos.OrderBy(t=>t.Custo).Take(32))
            {
                if(!LoteLivre(p,h,raio))continue;
                var lugar=new Assentamento(nomes[i],n==12?"Cidade":n==6?"Vilarejo":"Acampamento",p,h,n);
                var acessos=new List<(P Ponto,P Saida,int Altura)>();
                foreach(int s in new[]{-1,1})
                    acessos.Add(((p.X,p.Y+s*raio),(p.X,p.Y+s*(raio+6)),h));
                bool ligado=false;
                foreach(var par in (from a in portas from b in acessos orderby Dist2(a.Saida,b.Saida) select (a,b)))
                {
                    var (a,b)=par;
                    var linha=Aguas.Linha(a.Ponto,a.Saida).Concat(Aguas.Linha(a.Saida,b.Saida).Skip(1))
                        .Concat(Aguas.Linha(b.Saida,b.Ponto).Skip(1)).ToArray();
                    if(!Ligar(linha,a.Altura,h,p,raio))continue;
                    portas.Remove(a);
                    acessos.Remove(b);
                    portas.AddRange(acessos);
                    ligado=true;
                    break;
                }
                if(!ligado)continue;
                Nucleos.Add(lugar);
                var local=new Povoado(this,lugar);
                local.MontarLote(n,raio);
                foreach(var (k,v) in local.pisos)pisos[k]=v;
                foreach(var (k,v) in local.estruturas)estruturas.Add(k,v);
                foreach(var (k,v) in local.modelos)
                    if(modelos.TryGetValue(k,out var lista))lista.AddRange(v);else modelos.Add(k,v);
                break;
            }
        }
    }

    private bool LoteLivre(P p,int h,int raio)
    {
        for(int x=p.X-16;x<=p.X+16;x++)
        for(int y=p.Y-raio-2;y<=p.Y+raio+2;y++)
        {
            if(Reservado(x,y))return false;
            var c=baseMundo.Amostrar(x,y);
            if(c.Agua>=0 || Math.Abs(c.Topo-h)>12)return false;
        }
        return true;
    }

    private void MontarLote(int n,int raio)
    {
        for(int u=-16;u<=16;u++)
        for(int v=-raio-2;v<=raio+2;v++)
        {
            var p=Celula(u,v);
            var c=baseMundo.Amostrar(p.X,p.Y);
            int borda=Math.Max(Math.Abs(u)-13,Math.Abs(v)-raio);
            bool rua=Math.Abs(u)<=1 || Math.Abs(v)<=1 && Math.Abs(u)<=5;
            int h=rua?Z:Z+(c.Topo-Z)*Math.Max(0,borda)/4;
            pisos[p]=new(h,rua?(byte)(96+(Math.Abs(u)==1?1:0)):c.Superficie,c.Rocha);
        }
        for(int j=0;j<n/2;j++)
        foreach(int s in new[]{-1,1})
        {
            int v=10*j-5*(n/2-1);
            Casa(s*5,v,s,3,7,(j+s)%3==0?106:104);
            for(int z=1;z<=3;z++)Por(s*3,v+3,z,z==1?98:100);
            Adicionar("Lantern_Amber",1,Ponto(s*3,v+3)+3*System.Numerics.Vector3.UnitZ,0);
        }
    }

    private bool Ligar(P[] eixo,int inicio,int fim,P centro,int raio)
    {
        int total=eixo.Length;
        if(total>790 || eixo.Distinct().Count()!=total)return false;
        var z=new int[total];
        var ponte=new bool[total];
        int molhado=0;
        var niveis=baseMundo.NiveisAgua;
        for(int i=0;i<total;i++)
        {
            var (x,y)=eixo[i];
            if(x<2 || y<2 || x>=Limite-2 || y>=Limite-2 ||
                (i<total-4 && Math.Abs(x-centro.X)<=17 && Math.Abs(y-centro.Y)<=raio+3) ||
                Ruinas.Exists(r=>Dist2((r.X,r.Y),(x,y))<18*18) || Dist2((x,y),baseMundo.Inicio)<22*22)return false;
            var c=baseMundo.Amostrar(x,y);
            int agua=c.Agua;
            for(int u=-1;u<=1;u++)
            for(int v=-1;v<=1;v++)
            {
                if((i>6 && Reservado(x+u,y+v)) || Blocos(x+u,y+v)!=null)return false;
                agua=Math.Max(agua,(int)niveis[(y+v)*Limite+x+u]);
            }
            ponte[i]=agua>0;
            molhado=ponte[i]?molhado+1:0;
            if(molhado>48 || c.Topo<0)return false;
            z[i]=i<3?inicio:i>=total-3?fim:Math.Max(c.Topo,agua+1);
            if(z[i]<=agua)return false;
        }
        // Eleva só o necessário para garantir degraus de até um bloco em ambos os sentidos.
        for(int i=1;i<total;i++)z[i]=Math.Max(z[i],z[i-1]-1);
        for(int i=total-2;i>=0;i--)z[i]=Math.Max(z[i],z[i+1]-1);
        if(z[0]!=inicio || z[^1]!=fim)return false;
        // Os três últimos blocos também pertencem ao patamar do lote.
        for(int i=total-3;i<total;i++)z[i]=fim;
        for(int i=total-4;i>=0 && z[i]>z[i+1]+1;i--)
        {
            if(ponte[i])return false;
            z[i]=z[i+1]+1;
        }
        if(z[0]!=inicio)return false;
        var faixa=new Dictionary<P,int>();
        for(int i=0;i<total;i++)
        for(int u=-1;u<=1;u++)
        for(int v=-1;v<=1;v++)faixa.TryAdd((eixo[i].X+u,eixo[i].Y+v),i);
        for(int i=0;i<total;i++)faixa[eixo[i]]=i;
        foreach(var (p,i) in faixa)
        {
            var c=baseMundo.Amostrar(p.X,p.Y);
            if(c.Agua>=0)
            {
                pisos[p]=c;
                var blocos=estruturas[p]=new();
                blocos[z[i]]=(byte)(101+i%2);
                if(i%6==0 && p!=eixo[i])
                    for(int k=c.Topo+1;k<z[i];k++)blocos[k]=100;
            }
            else pisos[p]=new(z[i],ponte[i]?(byte)102:(byte)(p==eixo[i]?96:97),c.Rocha);
        }
        Estradas.Add(new(eixo,z,ponte));
        return true;
    }
}
