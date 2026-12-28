using System;
using System.Numerics;
using System.Threading.Tasks;
using Cubetuzas.Voxels;

namespace Cubetuzas.WorldGen;

// O recorte em setores limita o desenho. Vizinhos são sempre lidos na grade global.
internal sealed class RelevoDistante
{
    internal const int Setor=128;
    private const int Lado=Escalas.Mapa*Escalas.BlocosPorCelula;
    private readonly (int Z,byte Id)[] topo=new (int,byte)[Lado*Lado];

    internal RelevoDistante(Povoado vila,byte[] agua)
    {
        Parallel.For(0,Lado,new ParallelOptions{MaxDegreeOfParallelism=4},y=>
        {
            for(int x=0;x<Lado;x++)
            {
                int k=y*Lado+x;
                if(agua[k]>0)topo[k]=(agua[k]+1,0);
                else
                {
                    var c=vila.Amostrar(x,y);
                    topo[k]=(c.Topo+1,c.Superficie);
                }
            }
        });
    }

    internal void Construir(int ox,int oy,Vector3[] cores,Malha m)
    {
        m.Vertices.Clear();
        m.Indices.Clear();
        void Face(Vector3 a,Vector3 u,Vector3 v,Vector3 normal,int id)
        {
            var cor=cores[id];
            int i=m.Vertices.Count;
            m.Vertices.Add(new(a,normal,cor));
            m.Vertices.Add(new(a+u,normal,cor));
            m.Vertices.Add(new(a+u+v,normal,cor));
            m.Vertices.Add(new(a+v,normal,cor));
            m.Indices.AddRange([i,i+2,i+1,i,i+3,i+2]);
        }
        // Unir faixas sem interpolar material ou altura entre colunas.
        Span<int> fim=new int[Setor];
        for(int y=oy;y<oy+Setor;y++)
        for(int x=ox;x<ox+Setor;)
        {
            if(fim[x-ox]>y){x++;continue;}
            int inicio=x;
            var c=topo[y*Lado+x++];
            while(x<ox+Setor && fim[x-ox]<=y && topo[y*Lado+x]==c)x++;
            if(c.Id==0)continue;
            int fimY=y+1;
            while(fimY<oy+Setor)
            {
                int i=inicio;
                while(i<x && fim[i-ox]<=y && topo[fimY*Lado+i]==c)i++;
                if(i<x)break;
                fimY++;
            }
            fim.Slice(inicio-ox,x-inicio).Fill(fimY);
            Face(new(inicio,y,c.Z),new(x-inicio,0,0),new(0,fimY-y,0),Vector3.UnitZ,c.Id);
        }
        void Paredes(bool eixoX,int sinal)
        {
            int deslocamento=sinal*(eixoX?1:Lado);
            var n=(eixoX?Vector3.UnitX:Vector3.UnitY)*sinal;
            var tangente=Vector3.Cross(Vector3.UnitZ,n);
            for(int i=0;i<Setor;i++)
            {
                int fixo=(eixoX?ox:oy)+i;
                if(fixo+sinal<0 || fixo+sinal>=Lado)continue;
                int passo=eixoX?Lado:1;
                int origem=eixoX?oy*Lado+fixo:fixo*Lado+ox;
                for(int j=0;j<Setor;)
                {
                    int k=origem+j*passo;
                    int inicio=j++;
                    var c=topo[k];
                    var viz=topo[k+deslocamento];
                    if(c.Z<=viz.Z || (c.Id==0 && viz.Id==0))continue;
                    while(j<Setor && topo[origem+j*passo]==c && topo[origem+j*passo+deslocamento]==viz)j++;
                    int lateral=(eixoX?oy:ox)+((eixoX?sinal:-sinal)>0?inicio:j);
                    int borda=fixo+(sinal>0?1:0);
                    Face(new(eixoX?borda:lateral,eixoX?lateral:borda,viz.Z),
                        tangente*(j-inicio),new(0,0,c.Z-viz.Z),n,c.Id==0?Liquido.Id:c.Id);
                }
            }
        }
        Paredes(true,1); Paredes(true,-1);
        Paredes(false,1); Paredes(false,-1);
    }
}
