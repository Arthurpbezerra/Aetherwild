using System;
using System.Collections.Generic;
using System.Numerics;

namespace Cubetuzas.WorldGen;

// Pivô no centro da base. Rotação ao redor da vertical, em radianos.
internal readonly record struct ObjetoVox(string Tipo,int Variante,Vector3 Posicao,float Giro,float Escala=1)
{
    internal Chunk Dono=>new((int)Posicao.X/Escalas.Secao,(int)Posicao.Y/Escalas.Secao);
}

internal sealed partial class Povoado
{
    private readonly Dictionary<Chunk,List<ObjetoVox>> modelos=new();
    internal IReadOnlyList<ObjetoVox> Modelos(Chunk c)=>modelos.TryGetValue(c,out var lista)?lista:Array.Empty<ObjetoVox>();

    internal IEnumerable<(int X,int Y,Dictionary<int,byte> Blocos)> ColunasLod()
    {
        foreach(var (p,coluna) in estruturas)yield return (p.Item1,p.Item2,coluna);
    }

    // Uma coluna pode ter peitoril, vão, verga e um marcador de cobertura.
    // Agrupar só intervalos contíguos do mesmo material.
    internal static IEnumerable<(int Base,int Altura,byte Id)> FaixasLod(Dictionary<int,byte> coluna)
    {
        var alturas=new List<int>(coluna.Keys);
        alturas.Sort();
        for(int i=0;i<alturas.Count;)
        {
            int inicio=alturas[i++];
            byte id=coluna[inicio];
            if(id==112)continue;
            int fim=inicio;
            while(i<alturas.Count && alturas[i]==fim+1 && coluna[alturas[i]]==id)
                fim=alturas[i++];
            yield return (inicio,fim-inicio+1,id);
        }
    }

    internal IEnumerable<ObjetoVox> TelhadosLod()
    {
        foreach(var lista in modelos.Values)
        foreach(var item in lista)
            if(item.Tipo is "Roof_Tile" or "Roof_Ridge")yield return item;
    }

    private void Adicionar(string nome,int variante,Vector3 p,float angulo)
    {
        var item=new ObjetoVox(nome,variante,p,angulo);
        if(!modelos.TryGetValue(item.Dono,out var lista))modelos[item.Dono]=lista=new();
        lista.Add(item);
    }

    private void MontarCasa(int u,int v,int lado,int r,int fundo,int cor,Action<int,int,int,int> bloco,Uso uso)
    {
        var frente=lado==0?new Vector3(Dx,Dy,0):new Vector3(lado*Dy,-lado*Dx,0);
        var direita=new Vector3(frente.Y,-frente.X,0);
        float giro=MathF.Atan2(-frente.X,frente.Y);
        var porta=Ponto(u,v);
        int acabamento=sorte.Value((int)porta.X,(int)porta.Y,506)<.5?1:2;
        const float quarto=MathF.PI/2;
        void P(string tipo,int variante,float x,float y,float h=0,float a=0)=>
            Adicionar(tipo,variante,porta+x*direita+y*frente+h*Vector3.UnitZ,giro+a);
        // 112 é ocupação lógica sem face própria. A malha vem do catálogo.
        void Ocupar(int x,int y,int altura)
        {
            for(int h=1;h<=altura;h++) bloco(x,y,h,112);
        }
        foreach(int s in new[]{-1,1})
        {
            // A rua transversal passa a dois blocos da entrada de Nara.
            int abre=lado==0?1:-1;
            if(uso!=Uso.Mercado)
            {
                P("Door_Oak",cor,s*1.6875f,abre*1.25f,0,s*abre*quarto);
                Ocupar(s*2,abre,4);
                Ocupar(s*2,2*abre,4);
                P("Window_Oak",acabamento,s*(r-1),-.25f,1);
            }
            P("Window_Oak",1,s*(r-1),fundo+.25f,1,MathF.PI);
            foreach(int y in new[]{3,4})P("Window_Oak",1,s*(r+.25f),y,1,s*quarto);
            if(centroLocal!=null || lado!=0 && (v>0 || s!=lado))continue;
            int recuo=lado==0?-4:-3;
            P("Fence_Oak",acabamento,s*3,recuo);
            Ocupar(s*3,recuo,1);
            Ocupar(s*4,recuo,1);
            P("Lantern_Amber",cor,s*3.8125f,recuo,1.375f);
        }
        if(uso==Uso.Mercado)P("Toldo",cor,0,-1.5f,3.25f);
        else P("Lantern_Amber",cor,0,-.875f,4);
        if(centroLocal==null && (lado==0 || v<0))
        {
            int x=lado==0?-3:lado*3;
            int y=lado==0?-1:-4;
            P("Sign_Road",lado==0?2:1,x,y);
            Ocupar(x,y,2);
        }
        // Fileiras de dois blocos. A cumeeira cobre o eixo central.
        for(float y=-.5f;y<fundo+1;y+=2)
        {
            for(int i=0;i<=r;i++)
            foreach(int s in new[]{-1,1})
                P("Roof_Tile",cor,s*(r+1-i),y,4.125f+i,s<0?0:MathF.PI);
            P("Roof_Ridge",cor,0,y,5.125f+r);
        }
        for(int x=-r;x<=r;x++)
        {
            int altura=5+r-Math.Abs(x);
            for(int y=0;y<=fundo;y++)
            {
                if(y==0 || y==fundo)
                    for(int h=6;h<=altura;h++)bloco(x,y,h,x==0 || h==7?100:103);
                bloco(x,y,altura+1,112);
            }
        }
        // O corredor x=0 permanece livre entre a soleira e o centro do salão.
        switch(uso)
        {
            case Uso.Taverna:
                P("Caneca",1,2,-.75f,4.12f);
                for(int x=-2;x<=2;x++)bloco(x,5,1,101);
                foreach(int s in new[]{-1,1})
                {
                    P("Tonel",1,2*s,6);
                    Ocupar(2*s,6,1);
                    P("Table_Wood",acabamento,1.8f*s,3,0,quarto);
                    for(int y=2;y<=4;y++)Ocupar(2*s,y,1);
                    P("Chair_Wood",acabamento,2*s,1,0,MathF.PI);
                    Ocupar(2*s,1,1);
                    P("Lantern_Amber",1,s*2,5,1);
                }
                return;
            case Uso.Mercado:
                foreach(int s in new[]{-1,1})
                {
                    P("Frutas",1,s*2,-1);
                    Ocupar(s*2,-1,1);
                    P("Bookshelf_Wood",acabamento,1.5f*s,fundo-1);
                    Ocupar(s,fundo-1,2);
                    Ocupar(2*s,fundo-1,2);
                    for(int y=2;y<=4;y++)
                    {
                        bloco(2*s,y,1,101);
                        P(y==3?"Tonel":"Frutas",1,s*2,y,1);
                        bloco(2*s,y,2,112);
                    }
                }
                return;
            case Uso.Ferraria:
                P("Forja",1,.5f,6);
                for(int x=0;x<=1;x++)Ocupar(x,6,3);
                P("Bigorna",1,-1,3);
                Ocupar(-1,3,1);
                P("Tonel",1,-2,5);
                Ocupar(-2,5,1);
                P("Table_Wood",2,1.75f,3,0,quarto);
                for(int y=2;y<=4;y++)Ocupar(2,y,1);
                // Chaminé na água externa do telhado, também presente no LOD.
                for(int z=1;z<=10;z++)bloco(2,6,z,z==10?98:99);
                return;
        }
        if(lado==0)
        {
            // O balcão de atendimento permanece sob responsabilidade da vila.
            for(int x=-3;x<=3;x++)bloco(x,5,1,101);
            foreach(int s in new[]{-1,1})
            {
                P("Lantern_Amber",2,s*3,5,1);
                P("Bookshelf_Wood",acabamento,s*2.5f,fundo-1);
                Ocupar(s*2,fundo-1,2);Ocupar(s*3,fundo-1,2);
            }
        }
        else
        {
            P("Bed_Wood",acabamento,1.5f-r,fundo-2);
            for(int x=1-r;x<=2-r;x++)for(int y=fundo-3;y<fundo;y++)Ocupar(x,y,1);
            P("Bookshelf_Wood",acabamento,r-1.5f,fundo-1);
            Ocupar(r-1,fundo-1,2);Ocupar(r-2,fundo-1,2);
        }
        P("Table_Wood",acabamento,r-1.25f,2,0,quarto);
        for(int y=1;y<=3;y++)Ocupar(r-1,y,1);
        P("Chair_Wood",acabamento,r-1,4);
        Ocupar(r-1,4,2);
    }
}
