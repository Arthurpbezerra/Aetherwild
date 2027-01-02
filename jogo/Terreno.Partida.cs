using Godot;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Cubetuzas.Exploracao;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    internal bool Desenvolvedor {get;set;}
    internal bool UsaPerfil {get;set;}
    internal Partida? Selecionada {get;set;}
    private bool voltarAoMenu,primeiraGravacao;
    internal MundoSalvo? MundoInicial {get;set;}
    private Viagens? viagens;
    private bool restaurarCompanheiro;
    private Guid partidaId=Guid.NewGuid();
    private string arquivoPartida="";
    private string? erroPartida;
    private Guid? confirmarTroca;
    private ulong ate;
    private static bool Teste23=>OS.GetCmdlineUserArgs().Any(x=>x is "--gravar-23" or "--carregar-23" or "--incompativel-23");

    private const string Pasta24v="res://testes/etapa-24v/";
    private static bool Ensaio24v=>OS.GetCmdlineUserArgs().Contains("--24v");
    private static string Pasta24f=>Ensaio24v?Pasta24v:OS.GetCmdlineUserArgs().Contains("--24t")?"res://testes/etapa-24t/":OS.GetCmdlineUserArgs().Contains("--24rs")?"res://testes/etapa-24rs/":OS.GetCmdlineUserArgs().Contains("--24pq")?"res://testes/etapa-24pq/vila/":OS.GetCmdlineUserArgs().Contains("--24o")?"res://testes/etapa-24o/":OS.GetCmdlineUserArgs().Contains("--24k")?"res://testes/etapa-24k/":OS.GetCmdlineUserArgs().Contains("--24g")
        ?"res://testes/etapa-24g/regressao/":"res://testes/etapa-24f/";
    private static bool Ensaio24f=>OS.GetCmdlineUserArgs().Contains("--24f");
    private static bool Continuar24f=>OS.GetCmdlineUserArgs().Contains("--continuar-24f");

    private Partida? AbrirPartida()
    {
        var args=OS.GetCmdlineUserArgs();
        if(UsaPerfil)
        {
            partidaId=Selecionada?.Id??partidaId;
            arquivoPartida=Path.Combine(Inicio.Pasta,partidaId.ToString("N")+".perfil");
            if(Selecionada==null)
            {
                if(MundoInicial is {} destino)viagens=new(destino.Id,[]);
                return null;
            }
        }
        else if(Ensaio24f)
        {
            string pasta=ProjectSettings.GlobalizePath(Pasta24f);
            Directory.CreateDirectory(pasta);
            bool pet=args.Contains("--legado-24");
            arquivoPartida=pasta+(pet?"pet":args.Contains("--validar-22")?"coleta":"vila")+".json";
            if(pet && !Continuar24f)
                File.Copy(ProjectSettings.GlobalizePath("res://testes/etapa-24/legado.json"),arquivoPartida,true);
            else if(!args.Contains("--retomar-24") && !Continuar24f)return null;
        }
        else if(args.Contains("--validar-24") || args.Contains("--retomar-24"))
        {
            arquivoPartida=ProjectSettings.GlobalizePath("res://testes/etapa-24/partida.json");
            if(args.Contains("--legado-24"))
            {
                arquivoPartida=ProjectSettings.GlobalizePath("res://testes/etapa-24/legado.json");
                if(args.Contains("--validar-24"))
                    File.Copy(ProjectSettings.GlobalizePath("res://testes/etapa-23/partida.json"),arquivoPartida,true);
            }
            else if(args.Contains("--validar-24")) return null;
        }
        else if(Automatico || Historico || Mostruario || (!Teste23 && args.Any(x=>x.StartsWith("--validar-") || x=="--teste")))
            return null;
        else if(Teste23)arquivoPartida=ProjectSettings.GlobalizePath("res://testes/etapa-23/partida.json");
        else if(Desenvolvedor)arquivoPartida=ProjectSettings.GlobalizePath("user://treino-j3.json");
        else return null; // F6 e ensaios avulsos não gravam no perfil nem no arquivo legado.
        if(args.Contains("--incompativel-23"))
            arquivoPartida=ProjectSettings.GlobalizePath("res://testes/etapa-23/incompativel.json");
        if(GetParent()!=GetTree().Root) return null;
        try
        {
            var dados=Selecionada??Partida.Ler(arquivoPartida);
            Selecionada=null;
            if(dados==null) return null;
            Semente=dados.Semente;
            partidaId=dados.Id;
            viagens=dados.Viagens;
            restaurarCompanheiro=dados.Pet.HasValue;
            VisualInicial=dados.Visual;
            NomeJogador=dados.Nome;
            ClasseInicial=dados.Classe;
            Bolsa.Restaurar(dados);
            return dados;
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            erroPartida=ex is InvalidDataException?ex.Message:"Falha ao abrir partida.";
            return null;
        }
    }

    private void RestaurarPartida(Partida dados)
    {
        restaurarCompanheiro=false;
        var p=dados.Posicao;
        falouComNara=dados.FalouComNara;
        V Ajustar(V pos)
        {
            if(dados.Gerador==Partida.VersaoGerador || vila==null) return pos;
            if(dados.Gerador is 2 or 3 or 4 or 5 or 6)
            {
                try { _=new Corpo(Mundo,pos); return pos; }
                catch(ArgumentException){return vila.Ponto(0,0);}
            }
            for(int x=(int)(pos.X-Corpo.Raio);x<=pos.X+Corpo.Raio;x++)
            for(int y=(int)(pos.Y-Corpo.Raio);y<=pos.Y+Corpo.Raio;y++)
                if(vila.Reservado(x,y)) return vila.Ponto(0,0);
            return pos;
        }
        if(dados.Gerador==1)p=Ajustar(p);
        Fluxo.Planejar(p,Remover);
        Fluxo.Inicializar(Instalar);
        if(dados.Gerador is 2 or 3 or 4 or 5 or 6 && Ajustar(p) is var segura && segura!=p)
        {
            p=segura;
            Fluxo.Planejar(p,Remover);
            Fluxo.Inicializar(Instalar);
        }
        try
        {
            Jogador=new Corpo(Mundo,p){Morador=Casa};
            if(dados.Pet is {} pet)
            {
                if(animal==null) throw new ArgumentException();
                // Um pet deixado em região descarregada volta a se reagrupar com o jogador.
                animal.RestaurarVinculo(V.DistanceSquared(pet,p)<32*32 && Ajustar(pet)==pet?pet:p);
            }
        }
        catch(ArgumentException)
        {
            erroPartida="Posição incompatível com o terreno.";
            Reiniciar();
            return;
        }
        vinculos=dados.Vinculos;
        encontrou=dados.Encontrou;
        yaw=dados.Yaw;
        pitch=dados.Pitch;
        terceira=dados.Terceira;
        Personagem.Reiniciar(yaw+Mathf.Pi);
        Personagem.Raiz.Position=MalhaGodot.World(p);
        orbita.Reiniciar(p.Z);
        AvancarBrumelo(0);
        AtualizarCamera();
        AtualizarVisao(0,true);
    }

    private Partida CapturarPartida()=>new(Partida.Versao,Partida.VersaoGerador,partidaId,
        Semente,entradaAtual?.Frente??Jogador.Posicao,yaw,pitch,terceira,NomeJogador,VisualInicial,ClasseInicial,Equipado,
        Bolsa.Quantidade(Recurso.Fruta),Bolsa.Quantidade(Recurso.Erva),Bolsa.Fontes,encontrou,
        animal is {Amigo:true}?entradaAtual?.Frente??animal.Posicao:null,falouComNara,vidaJogador.Atual,hostil?.Vida.Atual??Cascardo.Maxima,EstadosGrupos(),progressao.Total,investidos,recursos.Estado,Bolsa.CapturarItens(),Bolsa.KitRecebido,Bolsa.MostruarioArmas,Bolsa.KitArmaduras,Bolsa.OcultarElmo,saque.Capturar(),carta.Capturar(),expedicoes.Capturar(),Bolsa.CapturarEconomia(),vinculos,Bolsa.Pedido){Viagens=viagens};

    private void AvisoPartida(string texto)
    {
        if(BolsaAberta) { avisoBolsa.Text=texto; return; }
        leitura.Text=texto;
        duracao=4;
        AtualizarInteracao(0);
    }

    private Task<Guid?>? gravacao;

    private void SalvarPartida()
    {
        if(gravacao!=null) return;
        if(BolsaAberta && previaPontos!=investidos)
        {
            AvisoPartida("Confirme os pontos ou desfaça a prévia antes de salvar.");
            return;
        }
        if(arquivoPartida=="") return;
        if(erroPartida!=null) {AvisoPartida("Gravação bloqueada. Arquivo preservado.");return;}

        var dados=CapturarPartida();
        var caminho=arquivoPartida;
        var autorizado=Time.GetTicksMsec()<=ate?confirmarTroca:null;
        confirmarTroca=null;
        AvisoPartida("Salvando…");
        // A thread de trabalho só acessa dados copiados e o sistema de arquivos.
        gravacao=Task.Run<Guid?>(()=>{
            var anterior=Partida.Ler(caminho);
            if(anterior!=null && anterior.Id!=dados.Id && autorizado!=anterior.Id) return anterior.Id;
            dados.Gravar(caminho,anterior?.Id);
            return null;
        });
    }

    private void FinalizarGravacao(bool saindo=false)
    {
        if(gravacao==null || (!saindo && !gravacao.IsCompleted)) return;
        try
        {
            confirmarTroca=gravacao.GetAwaiter().GetResult();
            if(saindo) return;
            if(voltarAoMenu && confirmarTroca==null)
            {
                Callable.From(()=>GetTree().ChangeSceneToFile("res://Inicio.tscn")).CallDeferred();
                return;
            }
            ate=Time.GetTicksMsec()+4000;
            AvisoPartida(confirmarTroca.HasValue
                ?"Substituir outra partida? Pressione P de novo."
                :primeiraGravacao?"WASD  Andar   ·   Shift  Correr   ·   F1  Controles   ·   Tab  Missão"
                :Desenvolvedor?"Treino salvo separadamente.":"Partida salva.");
        }
        catch(Exception ex)
        {
            GD.Print("Salvamento recusado: "+ex.Message);
            if(!saindo) AvisoPartida(ex is InvalidDataException?ex.Message:"Não foi possível gravar a partida.");
        }
        finally {gravacao=null; voltarAoMenu=primeiraGravacao=false;}
    }
}
