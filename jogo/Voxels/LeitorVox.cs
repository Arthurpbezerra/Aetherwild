using System;
using System.Buffers.Binary;
using System.IO;
using System.Numerics;
using System.Text;

namespace Cubetuzas.Voxels;

// Um modelo local estático. A origem da cena do editor não desloca o pivô.
internal sealed record LeitorVox(Grade Grade,Vector3[] Cores,int Quantidade)
{
    internal const int LimiteBytes=16*1024*1024;
    private static int Inteiro(ReadOnlySpan<byte> dados)=>BinaryPrimitives.ReadInt32LittleEndian(dados);
    private static Vector3[] Padrao()
    {
        var cores=new Vector3[256];
        int i=1;
        for(int r=5;r>=0;r--)
        for(int g=5;g>=0;g--)
        for(int b=5;b>=0;b--)
            if(r+g+b>0) cores[i++]=new Vector3(r,g,b)/5;
        foreach(var eixo in new[]{Vector3.UnitX,Vector3.UnitY,Vector3.UnitZ,Vector3.One})
        foreach(int v in new[]{238,221,187,170,136,119,85,68,34,17}) cores[i++]=eixo*(v/255f);
        return cores;
    }

    internal static LeitorVox Ler(ReadOnlySpan<byte> dados)
    {
        if(dados.Length>LimiteBytes) throw new InvalidDataException("Arquivo maior que 16 MiB.");
        if(dados.Length<20 || !dados[..4].SequenceEqual("VOX "u8))
            throw new InvalidDataException("Cabeçalho VOX ausente ou truncado.");
        int versao=Inteiro(dados[4..]);
        if(versao is not (150 or 200)) throw new InvalidDataException($"Versão VOX {versao} incompatível.");
        if(!dados[8..12].SequenceEqual("MAIN"u8) || Inteiro(dados[12..])!=0 || Inteiro(dados[16..])!=dados.Length-20)
            throw new InvalidDataException("MAIN inválido ou arquivo truncado.");
        Grade? grade=null;
        Vector3[]? cores=null;
        int qtd=0;
        dados=dados[20..];
        while(!dados.IsEmpty)
        {
            if(dados.Length<12) throw new InvalidDataException("Cabeçalho de seção truncado.");
            string id=Encoding.ASCII.GetString(dados[..4]);
            int tam=Inteiro(dados[4..]),filhos=Inteiro(dados[8..]);
            if(tam<0 || tam>dados.Length-12 || filhos!=0)
                throw new InvalidDataException($"Seção {id} inválida, aninhada ou truncada.");
            var p=dados.Slice(12,tam);
            dados=dados[(12+tam)..];
            switch(id)
            {
                case "PACK":
                    if(tam!=4 || Inteiro(p)!=1) throw new InvalidDataException("Exporte um único modelo estático.");
                    break;
                case "SIZE":
                    if(grade!=null || tam!=12) throw new InvalidDataException("Esperado um único SIZE de 12 bytes.");
                    int x=Inteiro(p),y=Inteiro(p[4..]),z=Inteiro(p[8..]);
                    if(x is <1 or >256 || y is <1 or >256 || z is <1 or >256 || x*y*z>2097152)
                        throw new InvalidDataException("Volume fora dos limites de 256 por eixo ou 2.097.152 células.");
                    grade=new Grade(x,y,z);
                    break;
                case "XYZI":
                    if(grade==null || qtd!=0 || tam<4) throw new InvalidDataException("XYZI fora de ordem ou repetido.");
                    qtd=Inteiro(p);
                    if(qtd is <1 or >65536 || tam!=4+4*qtd)
                        throw new InvalidDataException("XYZI inválido. Use de 1 a 65.536 voxels ocupados.");
                    for(int i=4;i<tam;i+=4)
                    {
                        byte a=p[i],b=p[i+1],c=p[i+2],cor=p[i+3];
                        if(a>=grade.Width || b>=grade.Depth || c>=grade.Height || cor==0 || grade[a,b,c]!=0)
                            throw new InvalidDataException($"Voxel {i/4} fora do volume, duplicado ou de cor zero.");
                        grade[a,b,c]=cor;
                    }
                    break;
                case "RGBA":
                    if(tam!=1024 || cores!=null) throw new InvalidDataException("Paleta RGBA inválida ou repetida.");
                    cores=new Vector3[256];
                    for(int i=0;i<255;i++) cores[i+1]=new Vector3(p[4*i],p[4*i+1],p[4*i+2])/255;
                    break;
            }
        }
        if(grade==null || qtd==0) throw new InvalidDataException("Faltam SIZE ou XYZI.");
        return new(grade,cores??Padrao(),qtd);
    }
}
