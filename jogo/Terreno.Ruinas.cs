using System;
using System.Linq;
using System.Collections.Generic;
using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private readonly Expedicoes expedicoes=new();
    private Entrada? entradaAtual;
    private bool DentroRuina=>entradaAtual!=null;
    private Secoes? exterior;
    private Brumelo? petExterior;
    private V treinoExterior;
    private readonly List<Node3D> ocultos=new();
    private Node3D? saloes;
    private readonly Godot.Environment ambienteRuina=new()
    {
        BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new Color("101824"),
        AmbientLightSource=Godot.Environment.AmbientSource.Color,AmbientLightColor=new Color("CEDEFF"),
        AmbientLightEnergy=.78f,FogEnabled=true,FogDensity=.012f,FogLightColor=new Color("294460")
    };

    private Entrada? Portal()
    {
        if(!PodeExaminar || vila==null || arena!=MundoAberto)return null;
        if(expedicoes.Atual is {} planta)
            return V.DistanceSquared(Jogador.Posicao,planta.Saida)<6.25f?entradaAtual:null;
        foreach(var r in vila.Ruinas)
            if(V.DistanceSquared(Jogador.Posicao,r.Frente)<14 &&
                Interacao.CaminhoLivre(Mundo,Jogador.Posicao+V.UnitZ,r.Frente+V.UnitZ))return r;
        return null;
    }

    private bool UsarPortal()
    {
        if(Portal() is not {} r)return false;
        if(esquiva.Ativa || viagem!=null || !Jogador.NoChao){AvisoPartida("Pare em solo firme junto ao portão.");return true;}
        if(DentroRuina)SairRuina();
        else if(!expedicoes.Compativel(r.Id))AvisoPartida("Planta antiga · R para iniciar nova tentativa");
        else EntrarRuina(r);
        return true;
    }

    private void RetomarRuina(EstadoRuinas? estado)
    {
        expedicoes.Restaurar(estado);
        if(estado==null || estado.Ativa<0 || vila==null || erroPartida!=null)return;
        var r=vila.Ruinas.FirstOrDefault(r=>r.Id==estado.Ativa);
        if(r!=null && expedicoes.Visitada(r.Id) && expedicoes.Compativel(r.Id))EntrarRuina(r);
        else AvisoPartida("Planta alterada · retorno seguro ao exterior");
    }

    private void PrepararTravessia()
    {
        confirmarRuina=null;
        PararCorte();
        LimparTiros();
        esquiva.Reiniciar();
        salto=false;
        rampa=0;
        foreach(var s in sinais.Values)s.Raiz.QueueFree();
        sinais.Clear();
        revisarSaque=0;
    }

    private void EntrarRuina(Entrada r,bool nova=false)
    {
        long inicio=System.Diagnostics.Stopwatch.GetTimestamp();
        segundosRuina=picoRuina=0;
        acertosRuina=esquivasRuina=facesRuina=0;
        var planta=new Ruinas(Semente,r.Id);
        var corpo=new Corpo(planta.Mundo,planta.Inicio);
        PrepararTravessia();
        SairArena();
        entradaAtual=r;
        if(nova)expedicoes.NovaTentativa(planta);
        expedicoes.Iniciar(planta);
        corpo.Hostis=inimigos;
        inimigos.AddRange(Cascardo.Guarnicao(planta,NivelRuina(r),expedicoes.Mortos,inimigos));
        exterior=Mundo;
        DispensarVisitante();
        petExterior=animal;
        treinoExterior=alvoTreino;
        alvoTreino=new(-500,-500,0);
        Mundo=planta.Mundo;
        Jogador=corpo;
        foreach(var filho in GetChildren())
            if(filho is Node3D n && n!=camera && n!=Personagem.Raiz && n!=figuraAnimal?.Raiz &&
                n.Visible && !n.IsQueuedForDeletion())
            {
                ocultos.Add(n);
                n.Hide();
            }
        if(guia!=null)guia.Hide();
        animal=null;
        figuraAnimal?.Raiz.Hide();
        if(petExterior?.Amigo==true)
        {
            var p=planta.Inicio+V.UnitX*2;
            animal=new Brumelo(Mundo,p,p);
            animal.RestaurarVinculo(p);
        }
        saloes=new Node3D{Name="RuinasDaFloresta"};
        AddChild(saloes);
        var pedra=new ShaderMaterial{Shader=GD.Load<Shader>("res://Cantaria.gdshader")};
        foreach(var (chave,malha) in Mundo.Atualizar(Cores,paralelo:true))
        {
            if(malha.Faces==0)continue;
            facesRuina+=malha.Faces;
            var no=MalhaSecao(chave,malha,new Malha(),null);
            no.MaterialOverride=pedra;
            saloes.AddChild(no);
        }
        DecorarRuina(planta);
        MontarDesafios(planta);
        MontarAltar();
        foreach(var sala in planta.Salas)
        {
            var cor=sala.Tipo switch {
                TipoSala.Arena=>"DE7DF8",TipoSala.Tesouro or TipoSala.Entrada=>"FFBD62",
                TipoSala.Segredo=>"A4F58A",_=>"58DFDD"};
            saloes.AddChild(new OmniLight3D{Position=MalhaGodot.World(sala.Centro+V.UnitZ*(sala.Tipo==TipoSala.Saguao?7:4)),
                OmniRange=sala.Raio*1.7f+3,OmniAttenuation=.65f,LightColor=new(cor),LightEnergy=4.1f});
        }
        saloes.AddChild(new OmniLight3D{Name="Lanterna",OmniRange=8,LightEnergy=1.8f,LightColor=new("FFE5B5")});
        camera.Environment=ambienteRuina;
        FinalizarTravessia(0,r.Nome+$" · Tentativa {expedicoes.Tentativa} · M abre a planta");
        MedirRuina("entrada",inicio,r.Id,expedicoes.Tentativa);
    }

    private void SairRuina()
    {
        long inicio=System.Diagnostics.Stopwatch.GetTimestamp();
        var r=entradaAtual!;
        PrepararTravessia();
        SairArena();
        expedicoes.Sair();
        entradaAtual=null;
        LimparChefe();
        vigias.Clear();
        mecanismos.Clear();
        runas.Clear();
        saloes!.Hide();
        saloes.QueueFree();
        saloes=null;
        foreach(var n in ocultos)if(GodotObject.IsInstanceValid(n))n.Show();
        ocultos.Clear();
        Mundo=exterior!;
        exterior=null;
        alvoTreino=treinoExterior;
        animal=petExterior;
        petExterior=null;
        Jogador=new Corpo(Mundo,r.Frente){Morador=Casa,Boneco=alvoTreino,Hostis=inimigos};
        if(animal?.Amigo==true)animal.RestaurarVinculo(r.Frente+V.UnitX);
        camera.Environment=atmosfera;
        FinalizarTravessia(Mathf.Pi,"Exterior · "+r.Nome);
        MedirRuina("saída",inicio,r.Id,expedicoes.Tentativa);
    }

    private void FinalizarTravessia(float angulo,string aviso)
    {
        yaw=angulo;
        pitch=-.28f;
        Personagem.Reiniciar(yaw+Mathf.Pi);
        Personagem.Raiz.Position=MalhaGodot.World(Jogador.Posicao);
        orbita.Reiniciar(Jogador.Posicao.Z);
        AvancarBrumelo(0);
        AtualizarCamera();
        Cartografar();
        AvisoPartida(aviso);
        var fade=new ColorRect{Color=new Color("0A1220"),MouseFilter=Control.MouseFilterEnum.Ignore};
        camada.AddChild(fade);
        fade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var tween=fade.CreateTween();
        tween.TweenProperty(fade,"modulate:a",0,.28);
        tween.TweenCallback(Callable.From(fade.QueueFree));
    }
}
