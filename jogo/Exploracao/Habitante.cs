using System;
using System.Collections.Generic;
using System.Numerics;
using Cubetuzas.Figuras;
using Cubetuzas.WorldGen;

namespace Cubetuzas.Exploracao;

internal enum Oficio { Cultivo, Carpintaria, Costura, Guia, Taverna, Feira, Forja }

internal enum PerfilLocal { Masculino, Feminino }

internal sealed record FichaLocal(string Id,string Nome,string Lugar,Oficio Trabalho,Aparencia Visual,
    PerfilLocal Perfil,PenteadoLocal Penteado)
{
    internal ModeloD Montar()
    {
        var modelo=Visual.Montar();
        modelo.Mochila=Trabalho==Oficio.Guia;
        modelo.Morador=true;
        modelo.Penteado=Penteado;
        if(Perfil==PerfilLocal.Feminino)
        {
            string cor=Visual.Especie switch {
                Especie.Silvane=>"397445", Especie.Brumor=>"A63836", _=>"128892"};
            modelo.Paleta=modelo.Paleta with {Tunica=new(cor)};
        }
        return modelo;
    }

    internal string Profissao=>Trabalho switch {
        Oficio.Cultivo=>"Horticultura",Oficio.Carpintaria=>"Carpintaria",Oficio.Costura=>"Alfaiataria",
        Oficio.Guia=>"Guia",Oficio.Taverna=>"Taverna",Oficio.Feira=>"Feirante",_=>"Ferraria"};
}

// Os quatro pontos são centros de células livres. A volta refaz o caminho de ida.
internal sealed class Habitante
{
    internal readonly FichaLocal Ficha;
    internal readonly Vector3[] Caminho;
    internal Vector3 Posicao {get;private set;}
    internal bool Conversando=>conversa>0;
    private readonly float velocidade;
    private float espera,conversa;
    private int destino=1,sentido=1,visitas;
    // A ordem faz parte da identidade dos moradores dos mundos já existentes.
    private static readonly (string Nome,PerfilLocal Perfil)[] Nomes=[
        ("Iri",PerfilLocal.Feminino),("Bento",PerfilLocal.Masculino),
        ("Maíra",PerfilLocal.Feminino),("Téo",PerfilLocal.Masculino),
        ("Zuri",PerfilLocal.Feminino),("Lino",PerfilLocal.Masculino),
        ("Dália",PerfilLocal.Feminino),("Ravi",PerfilLocal.Masculino),
        ("Cora",PerfilLocal.Feminino),("Nilo",PerfilLocal.Masculino),
        ("Lia",PerfilLocal.Feminino),("Tami",PerfilLocal.Feminino)];
    private static readonly string[] Familias=["do Vale","Pedraverde","das Águas","do Cedro","Luar","Ventura","de Sal","do Brejo"];

    private Habitante(FichaLocal ficha,Vector3[] caminho,int fase)
    {
        Ficha=ficha;
        Caminho=caminho;
        velocidade=1.55f+fase%5*.14f;
        Posicao=caminho[0];
        espera=2+fase%6;
        Avancar(fase%32);
    }

    internal static FichaLocal Identidade(Relevo sorte,int seed,int x,int y,int setor,int indice,string lugar,Oficio trabalho)
    {
        var (primeiro,perfil)=Nomes[indice];
        int Escolha(uint chave,int quantidade)=>(int)(sorte.Value(x,y,chave)*quantidade)%quantidade;
        var roupa=trabalho switch {
            Oficio.Forja=>RoupaVisual.Couro,Oficio.Feira=>RoupaVisual.Gala,
            Oficio.Taverna=>RoupaVisual.Manto,Oficio.Guia or Oficio.Cultivo=>RoupaVisual.Faixa,
            _=>RoupaVisual.Tunica};
        var visual=new Aparencia((Especie)Escolha(974,3),(CorpoVisual)Escolha(975,2),
            (Corte)Escolha(976,4),(BarbaVisual)Escolha(977,3),Escolha(978,4),Escolha(979,6),
            Escolha(980,4),roupa,(Olhar)Escolha(981,2));
        string nome=primeiro+" "+Familias[setor%Familias.Length];
        var penteado=PenteadoLocal.Original;
        if(perfil==PerfilLocal.Feminino)
        {
            penteado=visual.Especie switch {
                Especie.Silvane=>PenteadoLocal.TrancaLateral,
                Especie.Brumor=>PenteadoLocal.TrancasCurtas,
                _=>Escolha(983,3)==0?PenteadoLocal.RaboAlto:PenteadoLocal.CoqueAlto};
            visual=visual with {
                Estilo=EstiloVisual.Feminino,
                Corpo=visual.Especie==Especie.Brumor?CorpoVisual.Robusto:CorpoVisual.Regular,
                Barba=BarbaVisual.Nenhuma, Olhar=Olhar.Aberto,
                Corte=penteado==PenteadoLocal.CoqueAlto?Corte.Coque:Corte.Franja,
                Roupa=visual.Especie switch {
                    Especie.Silvane=>RoupaVisual.Faixa,Especie.Brumor=>RoupaVisual.Couro,
                    _=>RoupaVisual.Tunica}};
        }
        return new FichaLocal($"{seed}/{x}/{y}",nome,lugar,trabalho,visual,perfil,penteado);
    }

    internal static IEnumerable<Habitante> Gerar(Povoado vila,int seed)
    {
        var sorte=new Relevo(seed);
        for(int setor=0;setor<vila.Nucleos.Count;setor++)
        {
            var local=vila.Nucleos[setor];
            int ordem=0;
            int inicio=(int)(sorte.Value(local.Centro.X,local.Centro.Y,973)*Nomes.Length);
            Habitante Criar(Vector3 porta,Vector3 dentro,Vector3 rua,Vector3 passeio,Uso uso)
            {
                int x=(int)porta.X,y=(int)porta.Y;
                int Escolha(uint chave,int quantidade)=>(int)(sorte.Value(x,y,chave)*quantidade)%quantidade;
                var trabalho=uso switch {
                    Uso.Taverna=>Oficio.Taverna,Uso.Mercado=>Oficio.Feira,Uso.Ferraria=>Oficio.Forja,
                    _=>(Oficio)((ordem+inicio)%4)};
                var ficha=Identidade(sorte,seed,x,y,setor,(inicio+ordem++)%Nomes.Length,local.Nome,trabalho);
                return new(ficha,[dentro,porta,rua,passeio],Escolha(982,320));
            }
            if(setor==0)
            {
                foreach(var (u,v,lado) in vila.Portas)
                {
                    if(lado==0)continue; // A casa azul continua reservada a Nara.
                    yield return Criar(vila.Ponto(u,v),vila.Ponto(u+lado*3,v),
                        vila.Ponto(lado*2,v),vila.Ponto(lado*2,v-Math.Sign(v)*5),Uso.Moradia);
                }
                continue;
            }
            foreach(var e in vila.Edificios)
            {
                if(e.Nucleo!=local.Nome)continue;
                var porta=new Vector3(e.Porta.X+.5f,e.Porta.Y+.5f,e.Piso+1);
                var rua=new Vector3(local.Centro.X+.5f+e.Lado,porta.Y,porta.Z);
                int rumo=e.Porta.Y>local.Centro.Y?-1:1;
                yield return Criar(porta,porta+Vector3.UnitX*e.Lado*3,rua,rua+Vector3.UnitY*rumo*3,e.Uso);
            }
        }
    }

    internal void Avancar(float dt)
    {
        if(conversa>0){conversa=Math.Max(0,conversa-dt);return;}
        while(dt>0)
        {
            float pausa=Math.Min(dt,espera);
            espera-=pausa;
            dt-=pausa;
            var delta=Caminho[destino]-Posicao;
            float tempo=delta.Length()/velocidade;
            if(dt<tempo){Posicao+=delta*(dt/tempo);return;}
            dt-=tempo;
            Posicao=Caminho[destino];
            if(destino==3){sentido=-1;espera=Ficha.Trabalho==Oficio.Guia?9:4;}
            if(destino==0){sentido=1;espera=Ficha.Trabalho is Oficio.Forja or Oficio.Taverna or Oficio.Feira?16:8;}
            destino+=sentido;
        }
    }

    internal string Conversar(bool pet,bool fruta)
    {
        conversa=5;
        bool fora=Vector3.DistanceSquared(Posicao,Caminho[2])<=16;
        if(visitas++%2==1)
        {
            if(pet)return "Seu Brumelo parece à vontade por aqui!";
            if(fruta)return "O Brumelo gosta dessas frutas. Ofereça uma com G.";
            return $"Você está em {Ficha.Lugar}. Abra M para se orientar.";
        }
        return Ficha.Trabalho switch {
            Oficio.Forja=>fora?"Minha forja é a casa com chaminé.":"Repare na brasa. É hora de aquecer o ferro.",
            Oficio.Feira=>fora?"Procure meu toldo na praça.":"Separei as frutas maduras na frente da banca.",
            Oficio.Taverna=>fora?"Siga a placa da caneca até a taverna.":"Escolha uma mesa. Acabei de limpar o balcão.",
            Oficio.Cultivo=>pet?"Que belo Brumelo! Ele gosta de fruta fresca.":"Os arbustos dão frutos. Use F para colher.",
            Oficio.Carpintaria=>fora?"Olhe como as vigas sustentam os beirais.":"Esta mesa saiu da minha oficina.",
            Oficio.Costura=>"Costuro capas para quem viaja pelas estradas.",
            _=>$"Aqui é {Ficha.Lugar}. Marque seu destino no mapa."
        };
    }
}
