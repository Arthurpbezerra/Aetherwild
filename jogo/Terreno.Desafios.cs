using Cubetuzas.Figuras;
using System;
using System.Collections.Generic;
using Cubetuzas.Exploracao;
using Cubetuzas.WorldGen;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private sealed record AcaoRuina(Marco Marco,V Ponto,Node3D Modelo,string Texto);
    private readonly List<AcaoRuina> mecanismos=new();
    private readonly List<(Runa Placa,StandardMaterial3D Luz,Node3D Espinhos)> runas=new();

    private AcaoRuina? FocoMecanismo()
    {
        if(!DentroRuina || !PodeSaquear)return null;
        foreach(var a in mecanismos)
            if(!(a.Modelo==altar && VitoriaRaiz && FocoSaque() is Achado) &&
                a.Texto.Length>0 && a.Modelo.Visible && V.DistanceSquared(a.Ponto,Jogador.Posicao)<6.25f &&
                Interacao.CaminhoLivre(Mundo,Jogador.Posicao+V.UnitZ,a.Ponto+V.UnitZ))
                return a.Marco==Marco.Portao && !expedicoes.Desafios.Feito(Marco.Chave)
                    ?a with {Texto="Portão de jade · busque a chave no saguão"}:a;
        return null;
    }

    private bool UsarMecanismo()
    {
        if(FocoMecanismo() is not {} a)return false;
        if(a.Modelo==altar)return UsarAltar();
        if(!expedicoes.Desafios.Ativar(a.Marco))
        {
            AvisoPartida(a.Texto);
            return true;
        }
        foreach(var item in mecanismos)
            if(item.Marco==a.Marco)item.Modelo.Hide();
        SomDe(Som.Defesa);
        AvisoPartida(a.Marco switch {
            Marco.Chave=>"Chave de jade · siga o mosaico turquesa",
            Marco.Alavanca=>"Passagem das folhas aberta · vença a elite",
            _=>"Arena aberta · derrote o guardião da coroa"});
        return true;
    }

    private void MontarDesafios(Ruinas mapa)
    {
        var d=expedicoes.Desafios;
        // Depois de extrair a malha estática, só a colisão dos vãos muda.
        d.Instalar();
        static StandardMaterial3D Material(string cor,bool brilho=false)=>new(){
            AlbedoColor=new(cor),EmissionEnabled=brilho,Emission=new(cor),EmissionEnergyMultiplier=.65f};
        var pedra=Material("263751");
        var bronze=Material("D18B39");
        var jade=Material("56FFDB",true);
        var folha=Material("A9EF58",true);
        Node3D Base(V p)
        {
            var n=new Node3D{Position=MalhaGodot.World(p)};
            saloes!.AddChild(n);
            return n;
        }
        static void Bloco(Node3D pai,Vector3 p,Vector3 tamanho,Material material,float angulo=0)
        {
            pai.AddChild(new MeshInstance3D{Position=p,Rotation=new(0,0,angulo),
                Mesh=new BoxMesh{Size=tamanho,Material=material}});
        }
        static void Legenda(Node3D pai,string texto,float altura)
        {
            pai.AddChild(new Label3D{Text=texto,Position=Vector3.Up*altura,FontSize=32,OutlineSize=6,
                PixelSize=.0045f,Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,
                VisibilityRangeEnd=14,Modulate=new("FFDF91")});
        }
        void Pedestal(Node3D n)
        {
            Bloco(n,new(0,.13f,0),new(.82f,.21f,.82f),pedra);
            Bloco(n,new(0,.43f,0),new(.53f,.46f,.53f),pedra);
            Bloco(n,new(0,.67f,0),new(.7f,.1f,.7f),bronze);
        }
        if(!d.Feito(Marco.Chave))
        {
            var n=Base(d.Chave);
            Pedestal(n);
            Bloco(n,new(0,1.21f,0),new(.1f,.64f,.1f),jade);
            Bloco(n,new(.085f,.96f,0),new(.23f,.1f,.11f),jade);
            Bloco(n,new(0,1.58f,0),new(.39f,.39f,.16f),bronze,.785f);
            Bloco(n,new(0,1.58f,0),new(.23f,.23f,.19f),jade,.785f);
            Legenda(n,"Chave de jade",2.2f);
            mecanismos.Add(new(Marco.Chave,d.Chave,n,"[E]   Recolher chave de jade"));
        }
        if(!d.Feito(Marco.Alavanca))
        {
            var n=Base(d.Alavanca);
            Pedestal(n);
            Bloco(n,new(0,.79f,0),new(.45f,.22f,.27f),pedra);
            Bloco(n,new(.16f,1.02f,0),new(.1f,.65f,.1f),bronze,-.55f);
            Bloco(n,new(.32f,1.28f,0),new(.23f,.23f,.38f),folha);
            Legenda(n,"Alavanca das folhas",1.84f);
            mecanismos.Add(new(Marco.Alavanca,d.Alavanca,n,"[E]   Acionar alavanca das folhas"));
        }
        void Grade(Passagem porta,bool segredo)
        {
            if(d.Feito(porta.Abertura))return;
            var n=Base(porta.Centro);
            var cor=segredo?folha:jade;
            n.Rotation=new(0,Mathf.Atan2(-porta.Rumo.X,porta.Rumo.Y),0);
            Bloco(n,new(0,3,0),new(2.99f,5.98f,.54f),pedra);
            for(int i=-3;i<=3;i++)
            {
                Bloco(n,new(i*.43f,3,.33f),new(.10f,5.98f,.13f),bronze);
                Bloco(n,new(i*.43f,4.8f-.19f*Math.Abs(i),.41f),new(.17f,.17f,.07f),cor,.785f);
            }
            foreach(float y in new[]{.25f,.5f,3.6f,5.5f})
                Bloco(n,new(0,y,.42f),new(2.98f,.13f,.13f),bronze);
            Bloco(n,new(0,2,.46f),new(1.22f,1.22f,.17f),bronze,.785f);
            Bloco(n,new(0,2,.56f),new(1.02f,1.02f,.08f),pedra,.785f);
            Bloco(n,new(0,2.15f,.64f),new(.38f,.38f,.12f),cor,.785f);
            Bloco(n,new(0,1.82f,.64f),new(.13f,.42f,.11f),cor);
            if(segredo){
                var placa=new Node3D{Position=new(0,0,.75f)};
                n.AddChild(placa);
                Legenda(placa,"Selo das folhas · alavanca na sala anterior",3.2f);
            }
            // A grade secreta só responde à alavanca. A dica local não consome E.
            mecanismos.Add(new(porta.Abertura,porta.Frente,n,segredo?"":"[E]   Abrir portão da arena"));
        }
        Grade(d.Arena,false);
        Grade(d.Secreta,true);
        for(int i=2;i<=4;i++)
        {
            var sala=mapa.Salas[i];
            var centro=sala.Centro;
            var n=Base(centro);
            var cor=Material("E68A39",true);
            var espinhos=new Node3D();
            n.AddChild(espinhos);
            for(int k=0;k<16;k++)
            {
                float a=k*Mathf.Tau/16;
                var pos=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
                Bloco(n,pos*Runa.Raio+Vector3.Up*.055f,new(.26f,.04f,.26f),cor);
                Bloco(espinhos,pos*1.23f+Vector3.Up*.36f,new(.14f,.72f,.14f),cor);
            }
            espinhos.Hide();
            Bloco(n,new(0,.06f,0),new(.65f,.04f,.65f),cor,.785f);
            runas.Add((new Runa(centro),cor,espinhos));
        }
    }

    private void AvancarRunas(float dt)
    {
        foreach(var (placa,luz,espinhos) in runas)
        {
            float antes=placa.Tempo;
            bool dano=placa.Avancar(Jogador.Posicao,dt);
            if(antes==0 && placa.Tempo>0)
            {
                SomDe(Som.Alerta);
                AvisoPartida("Runa armada · saia do círculo ou pule");
                duracao=Runa.Alerta;
            }
            espinhos.Visible=placa.Tempo< -2.75f;
            luz.EmissionEnergyMultiplier=placa.Tempo>0?1+Mathf.Sin(placa.Tempo*22)*.65f:.4f;
            luz.AlbedoColor=luz.Emission=placa.Tempo>0 || espinhos.Visible?new Color("FF3022"):
                placa.Tempo<0?new Color("493D45"):new Color("E68A39");
            if(!dano || esquiva.Protegido || habilidades.Barreira>0)continue;
            semDano=curando=0;
            float hp=vidaJogador.Atual;
            bool caiu=vidaJogador.Ferir(2*BalanceamentoCombate.DanoRegional(NivelRuina(entradaAtual!))*atributos.DanoRecebido);
            Resposta(Som.Acerto,Jogador.Posicao+V.UnitZ,.7f,"Runa",hp-vidaJogador.Atual);
            if(caiu){Renascer();return;}
        }
    }
}
