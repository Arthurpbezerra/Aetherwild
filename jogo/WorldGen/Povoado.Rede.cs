using System;
using System.Collections.Generic;
using System.Linq;
using P = (int X,int Y);

namespace Cubetuzas.WorldGen;

internal record Assentamento(string Nome,string Tipo,P Centro,int Piso,int Casas);
internal enum Uso { Moradia, Taverna, Mercado, Ferraria }
internal record Edificio(string Nucleo,Uso Uso,P Porta,int Lado,int Piso);
internal record Estrada(P[] Eixo,int[] Alturas,bool[] Ponte);

internal sealed partial class Povoado
{
    private const int Limite=Escalas.Mapa*Escalas.BlocosPorCelula;
    private readonly P? centroLocal;
    internal readonly List<Assentamento> Nucleos=[];
    internal readonly List<Edificio> Edificios=[];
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
                // Reserva original mantém as mesmas decisões de rota e localização.
                for(int x=-16;x<=16;x++)
                for(int y=-raio-2;y<=raio+2;y++)
                    pisos.TryAdd((p.X+x,p.Y+y),baseMundo.Amostrar(p.X+x,p.Y+y));
                break;
            }
        }
        var eixos=Estradas.SelectMany(e=>e.Eixo).ToHashSet();
        foreach(var lugar in Nucleos.Skip(1))
        {
            int n=lugar.Casas, raio=n==12?30:n==6?16:7;
            var local=new Povoado(this,lugar);
            local.MontarLote(n,raio,this);
            Edificios.AddRange(local.Edificios);
            foreach(var (k,v) in local.pisos)
                if(!eixos.Contains(k))pisos[k]=v;
            foreach(var (k,v) in local.estruturas)estruturas.Add(k,v);
            foreach(var (k,v) in local.modelos)
                if(modelos.TryGetValue(k,out var lista))lista.AddRange(v);else modelos.Add(k,v);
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

    private void MontarLote(int n,int raio,Povoado rede)
    {
        // Não avançar sobre margens, vias ou outros lotes. O eixo antigo continua ligado.
        bool Livre(int u,int v)
        {
            if(Math.Abs(u)<=16 && Math.Abs(v)<=raio+2)return true;
            var p=Celula(u,v);
            var c=baseMundo.Amostrar(p.X,p.Y);
            return c.Topo>=0 && c.Agua<0 && Math.Abs(c.Topo-Z)<=16 && !rede.Reservado(p.X,p.Y);
        }
        int passo=10, recuo=6;
        if(n>2)
        {
            // Privilegiar a largura da praça, depois o espaço entre os telhados.
            for(int largura=11;largura>=8;largura--)
            {
                for(int intervalo=16;intervalo>=10;intervalo-=2)
                {
                    int ponta=intervalo*(n/2-1)/2;
                    if(ponta>raio)continue;
                    bool cabe=true;
                    for(int u=largura;u<=largura+7 && cabe;u++)
                    for(int v=-ponta-3;v<=ponta+3;v++)
                        if(!Livre(u,v) || !Livre(-u,v)){cabe=false;break;}
                    if(!cabe)continue;
                    passo=intervalo;
                    recuo=largura;
                    break;
                }
                if(recuo==largura)break;
            }
        }
        int metade=passo/2, praca=n==6?metade:0;
        int extremo=metade*(n/2-1);
        int larguraLote=n==2?16:recuo+11;
        int comprimento=Math.Max(raio,extremo+5);
        int bioma=baseMundo.Amostrar(centroLocal!.Value.X,centroLocal.Value.Y).Superficie/2;
        bool frio=bioma==46, quente=bioma is 45 or 47;
        for(int u=-larguraLote;u<=larguraLote;u++)
        for(int v=-comprimento-2;v<=comprimento+2;v++)
        {
            var p=Celula(u,v);
            var c=baseMundo.Amostrar(p.X,p.Y);
            if(!Livre(u,v))continue;
            int borda=Math.Max(Math.Abs(u)-(recuo+7),Math.Abs(v)-comprimento);
            int dv=Math.Abs(v-praca);
            bool largo=n>2 && Math.Abs(u)<recuo && dv<=metade+1;
            int transversal=Math.Abs(v+extremo)%passo;
            int via=n==2?1:3;
            bool rua=Math.Abs(u)<=via || Math.Abs(u)<=recuo && (transversal<=1 || transversal==passo-1);
            int h=rua?Z:Z+(c.Topo-Z)*Math.Max(0,borda)/4;
            int cor=largo?(Math.Abs(u)+dv==metade || dv==metade+1 || Math.Abs(u)==recuo-1?97:98+((u+v)&1)):
                rua?(frio?98:96)+(Math.Abs(u)==via?1:0):c.Superficie;
            pisos[p]=new(h,(byte)cor,c.Rocha);
        }
        for(int j=0;j<n/2;j++)
        foreach(int s in new[]{-1,1})
        {
            int v=passo*j-extremo;
            Uso uso=((v-praca)/metade,s) switch
            {
                (-1,-1) when n>2=>Uso.Taverna,
                (-1,1) when n>2=>Uso.Mercado,
                (1,1) when n>2=>Uso.Ferraria,
                _=>Uso.Moradia
            };
            int u=s*(n==2?5:recuo);
            int telha=uso switch {
                Uso.Mercado=>quente?104:106, Uso.Ferraria=>106, Uso.Taverna=>104,
                _=>frio || !quente && (j+s)%3==0?106:104};
            int parede=frio?99:quente?102:103;
            Casa(u,v,s,3,7,telha,uso,parede);
            Edificios.Add(new(Nome,uso,Celula(u,v),s,Z));
            if(Math.Abs(v-praca)==metade)continue;
            int poste=s*(n==2?3:recuo-3);
            for(int z=1;z<=3;z++)Por(poste,v+3,z,z==1?98:100);
            Adicionar("Lantern_Amber",1,Ponto(poste,v+3)+3*System.Numerics.Vector3.UnitZ,0);
        }
        if(n==2)return;
        // Praça lateral para manter os três blocos do eixo livres.
        int fonte=-recuo+3;
        Adicionar("Fonte",1,Ponto(fonte,praca)+new System.Numerics.Vector3(.5f,.5f,0),0);
        for(int u=fonte;u<=fonte+1;u++)
        for(int v=praca;v<=praca+1;v++)
        for(int z=1;z<=2;z++)Por(u,v,z,112);
        foreach(int s in new[]{-1,1})
        {
            int poste=(recuo-2)*s;
            for(int z=1;z<=3;z++)Por(poste,praca-3,z,z==1?99:100);
            Adicionar("Lantern_Amber",2,Ponto(poste,praca-3)+3*System.Numerics.Vector3.UnitZ,0);
            Adicionar("Flower_Meadow",quente?2:1,Ponto(poste,praca-2),0);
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
