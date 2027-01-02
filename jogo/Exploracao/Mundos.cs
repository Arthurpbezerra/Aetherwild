using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using Cubetuzas.WorldGen;

namespace Cubetuzas.Exploracao;

internal readonly record struct MundoSalvo(Guid Id,int Semente,int Gerador)
{
    internal static bool Interpretar(string texto,out int valor)
    {
        // Aceita também o conteúdo de Copiar dados, apenas na versão compatível.
        var partes=texto.Trim().Split(" · gerador ",StringSplitOptions.None);
        return int.TryParse(partes[0],NumberStyles.Integer,CultureInfo.InvariantCulture,out valor) &&
            (partes.Length==1 || partes.Length==2 && partes[1]==Partida.VersaoGerador.ToString(CultureInfo.InvariantCulture));
    }

    internal Vector3 ValidarInicio()
    {
        if(Gerador!=Partida.VersaoGerador)throw new InvalidDataException("Versão do gerador indisponível.");
        var mapa=new TerrenoContinental(Semente);
        var vila=new Povoado(mapa,Semente);
        var (x,y)=mapa.Inicio;
        int topo=vila.Amostrar(x,y).Topo, anterior=topo;
        // Seguir o eixo da estrada até a borda da praça, antes da fonte.
        for(int i=0;i<=vila.Distancia-3;i++)
        {
            var (a,b)=vila.Celula(0,i-vila.Distancia);
            var c=vila.Amostrar(a,b);
            if(a<1 || b<1 || a>=Escalas.Mapa*Escalas.BlocosPorCelula-1 ||
                b>=Escalas.Mapa*Escalas.BlocosPorCelula-1 || c.Topo<0 || c.Topo+3>=Escalas.Altura ||
                c.Agua>=c.Topo || Math.Abs(c.Topo-anterior)>1 ||
                vila.Blocos(a,b)?.Keys.Any(z=>z>c.Topo && z<=c.Topo+2)==true)
                throw new InvalidDataException($"Semente {Semente} sem acesso seguro à vila. Escolha outra.");
            anterior=c.Topo;
        }
        return new(x+.5f,y+.5f,topo+1);
    }
}

// Nunca guardar uma segunda cópia da mochila, dos atributos ou do saldo.
internal sealed record ProgressoLocal(MundoSalvo Mundo,Vector3 Posicao,float Yaw,float Pitch,bool Terceira,
    Fonte[] Colhidas,bool Encontrou,Vector3? Pet,bool FalouComNara,float VidaCascardo,EstadoBando[] Grupos,
    EstadoSaque Saques,EstadoMapa Mapa,EstadoRuinas Ruinas,Banca[] Bancas,PedidoLocal Pedido)
{
    internal static ProgressoLocal Capturar(Partida p)=>new(p.Mundo,p.Posicao,p.Yaw,p.Pitch,p.Terceira,
        p.Colhidas,p.Encontrou,p.Pet,p.FalouComNara,p.VidaCascardo,p.Grupos??[],p.Saques??new(0,[],[]),
        p.Mapa??new Cartografia().Capturar(),p.Ruinas??new(-1,[]),p.Comercio?.Bancas??[],p.Pedido);

    internal static ProgressoLocal Novo(MundoSalvo m,Vector3 inicio)=>new(m,inicio,MathF.PI/2,0,true,
        [],false,null,false,Cascardo.Maxima,[],new(0,[],[]),new Cartografia().Capturar(),new(-1,[]),[],default);

    internal Partida Aplicar(Partida p)=>p with {
        Semente=Mundo.Semente,Gerador=Mundo.Gerador,Posicao=Posicao,Yaw=Yaw,Pitch=Pitch,Terceira=Terceira,
        Colhidas=Colhidas,Encontrou=Encontrou || p.Pet.HasValue,Pet=p.Pet.HasValue?Pet??Posicao:null,
        FalouComNara=FalouComNara,VidaCascardo=VidaCascardo,Grupos=Grupos,Saques=Saques,Mapa=Mapa,
        Ruinas=Ruinas,Comercio=new(p.Comercio?.Moedas??Inventario.SaldoInicial,Bancas),Pedido=Pedido
    };
}

internal sealed record Viagens(Guid Atual,ProgressoLocal[] Outros);
