using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal sealed record Partida(int Formato,int Gerador,Guid Id,int Semente,Vector3 Posicao,
    float Yaw,float Pitch,bool Terceira,string Nome,Aparencia? Visual,Classe? Classe,
    Equipamento? Equipado,int Frutas,int Ervas,Fonte[] Colhidas,bool Encontrou,Vector3? Pet,bool FalouComNara=false,
    float VidaJogador=Vida.MaximaJogador,float VidaCascardo=Cascardo.Maxima,EstadoBando[]? Grupos=null,int Experiencia=0,Pontos Investidos=default,EstadoRecursos? Reservas=null,
    Exemplar[]? Itens=null,bool KitRecebido=false,bool MostruarioArmas=false,
    bool KitArmaduras=false,bool OcultarElmo=false,EstadoSaque? Saques=null,EstadoMapa? Mapa=null,EstadoRuinas? Ruinas=null,Economia? Comercio=null,Companheiros Vinculos=default,PedidoLocal Pedido=default)
{
    internal const int Versao=18,VersaoGerador=7;
    private const int Lado=Escalas.Mapa*Escalas.BlocosPorCelula;
    private static readonly JsonSerializerOptions Opcoes=new()
    {
        IncludeFields=true,WriteIndented=true,
        UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,
        Converters={new JsonStringEnumConverter(allowIntegerValues:false)},
        TypeInfoResolver=new DefaultJsonTypeInfoResolver
        {
            Modifiers={info=>{
                if(info.Kind==JsonTypeInfoKind.Object && Nullable.GetUnderlyingType(info.Type)==null)
                    foreach(var campo in info.Properties) campo.IsRequired=!(info.Type==typeof(Aparencia) && campo.Name is nameof(Aparencia.Estilo) or nameof(Aparencia.PaletaComum)) && campo.Name is not (nameof(Visita.Tentativa) or nameof(Achado.Resgate) or nameof(Visita.Marcos) or nameof(Visita.Mortos) or nameof(Pedido) or nameof(Vinculos) or nameof(Comercio) or nameof(Ruinas) or nameof(Mapa) or nameof(Saques) or nameof(FalouComNara) or nameof(VidaJogador) or nameof(VidaCascardo) or nameof(Grupos) or nameof(Experiencia) or nameof(Investidos) or nameof(Reservas) or nameof(Itens) or nameof(KitArmaduras) or nameof(OcultarElmo) or nameof(MostruarioArmas) or nameof(KitRecebido) or nameof(Exemplar.Celula) or nameof(EstadoBando.Restante));
            }}
        }
    };

    private static bool Dentro(Vector3 p)=>p.X>=0 && p.Y>=0 && p.X<Lado && p.Y<Lado &&
        p.Z>=0 && p.Z<Escalas.Altura+16;

    [JsonIgnore] internal Viagens? Viagens {get;init;}
    [JsonIgnore] internal MundoSalvo Mundo=>new(Viagens?.Atual??Id,Semente,Gerador);

    internal Partida Viajar(MundoSalvo destino)
    {
        if(destino==Mundo)return this;
        if(Formato!=Versao || Gerador!=VersaoGerador)
            throw new InvalidDataException("Continue e salve a partida antiga antes de viajar.");
        var outros=Viagens?.Outros??[];
        var proximo=outros.SingleOrDefault(l=>l.Mundo.Id==destino.Id) ??
            ProgressoLocal.Novo(destino,destino.ValidarInicio());
        if(proximo.Mundo!=destino)throw new InvalidDataException("Mundo incompatível.");
        var viagem=new Viagens(destino.Id,[..outros.Where(l=>l.Mundo.Id!=destino.Id),ProgressoLocal.Capturar(this)]);
        var dados=proximo.Aplicar(this) with {Viagens=viagem};
        dados.Validar();
        return dados;
    }

    private void Validar()
    {
        var outros=Viagens?.Outros??[];
        if(Viagens is {Outros:null} || Mundo.Id==Guid.Empty || outros.Any(l=>l==null || l.Mundo.Id==Guid.Empty ||
            l.Mundo.Gerador!=VersaoGerador || l.Colhidas==null || l.Bancas==null || l.Grupos==null ||
            l.Mapa==null || l.Ruinas==null || l.Saques==null) ||
            outros.Select(l=>l.Mundo.Id).Append(Mundo.Id).Distinct().Count()!=outros.Length+1)
            throw new InvalidDataException("Catálogo de mundos inválido.");
        if(Colhidas==null)throw new InvalidDataException("Coletas ausentes.");
        var fontes=outros.SelectMany(l=>l.Colhidas).Concat(Colhidas);
        if(fontes.Count(f=>f.Tipo==Recurso.Fruta)<Frutas+(Pet.HasValue?1:0) ||
           fontes.Count(f=>f.Tipo==Recurso.Erva)<Ervas+(Vinculos.LunecoDomado?1:0))
            throw new InvalidDataException("Inventário sem coletas correspondentes.");
        ValidarLocal();
        foreach(var local in outros)local.Aplicar(this).ValidarLocal();
    }

    private void ValidarLocal()
    {
        if(Formato is not (1 or 2 or 3 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 14 or 15 or 16 or 17 or Versao) || Gerador is not (1 or 2 or 3 or 4 or 5 or 6 or VersaoGerador))
            throw new InvalidDataException("Versão de partida ou gerador incompatível.");
        if(Experiencia<0 || Experiencia>Progressao.Teto || Formato<4 && Experiencia!=0)
            throw new InvalidDataException("Experiência fora dos limites.");
        if(Formato>=3 && Grupos==null || Grupos!=null &&
           (Grupos.Any(g=>(uint)g.Id>=Bandos.Setores*Bandos.Setores*3 || !Vida.Valida(g.Vida,Cascardo.Maxima,true) ||
                g.Restante is double r && (!double.IsFinite(r) || r<0 || r>Progressao.Intervalo || g.Vida>0 || Formato<4) ||
                Formato>=4 && g.Vida==0 && g.Restante==null) ||
            Grupos.DistinctBy(g=>g.Id).Count()!=Grupos.Length))
            throw new InvalidDataException("Dados de encontro inválidos.");
        var xp=new Progressao();
        xp.Receber(Experiencia);
        if((Classe.HasValue && !Enum.IsDefined(Classe.Value)) || !Investidos.Validos(xp.Nivel) || Formato<5 && Investidos!=default)
            throw new InvalidDataException("Distribuição de atributos inválida.");
        if(Itens==null || Acervo.Validar(Itens,true)!=Equipado)
            throw new InvalidDataException("Acervo ausente ou divergente do equipamento.");
        var ficha=Armaduras.Aplicar(Atributos.Calcular(Classe,xp.Nivel,Investidos),Itens);
        if(Mapa!=null)Cartografia.Validar(Mapa);
        Vinculos.Validar(Pet.HasValue);
        if(!Enum.IsDefined(Pedido) || Pedido!=PedidoLocal.Disponivel &&
            (Formato<18 || !FalouComNara || Pet==null || Comercio==null))
            throw new InvalidDataException("Pedido da vila incompatível.");
        if(Comercio!=null)Inventario.ValidarEconomia(Comercio,Itens,Semente);
        var posse=Comercio==null?Itens:Itens.Concat(Comercio.Bancas.SelectMany(b=>b.Pecas)).ToArray();
        if(Saques!=null)Saque.Validar(Saques,posse);
        if(Ruinas!=null)Expedicoes.Validar(Ruinas,posse,Saques);
        if((Formato>=6)!=Reservas.HasValue || Reservas is {} saldo && !saldo.Valido(ficha))
            throw new InvalidDataException("Recursos inválidos.");
        float maxima=Formato<5?Vida.MaximaJogador:ficha.VidaMaxima;
        if(!Vida.Valida(VidaJogador,maxima,false) || !Vida.Valida(VidaCascardo,Cascardo.Maxima,true))
            throw new InvalidDataException("Vida fora dos limites.");
        if(Id==Guid.Empty || Nome==null || !Dentro(Posicao) || !float.IsFinite(Yaw) || Math.Abs(Pitch)>1.56f ||
            Pet is {} pet && (!Encontrou || !Dentro(pet)) ||
            Visual==null != (Classe==null) || Formato<8 && Classe.HasValue!=Equipado.HasValue ||
            Classe is {} c && (!Enum.IsDefined(c) || string.IsNullOrWhiteSpace(Nome)) ||
            Equipado is {} e && (!Enum.IsDefined(e.Direita) || e.Esquerda is {} esq && !Enum.IsDefined(esq)))
            throw new InvalidDataException("Personagem ou posição inválidos.");
        if(Visual is {} a && (!Aparencia.Paletas.TryGetValue(a.Especie,out var p) || !Enum.IsDefined(a.Corpo) || !Enum.IsDefined(a.Estilo) ||
            !Enum.IsDefined(a.Corte) || !Enum.IsDefined(a.Barba) || !Enum.IsDefined(a.Olhar) || !Enum.IsDefined(a.Roupa) ||
            (uint)a.Pele>=p.Peles.Length || (uint)a.Cabelo>=p.Cabelos.Length || (uint)a.Olhos>=p.Olhos.Length))
            throw new InvalidDataException("Aparência inválida.");
        if(Colhidas==null || Frutas is <0 or >Inventario.Limite || Ervas is <0 or >Inventario.Limite ||
            Colhidas.Distinct().Count()!=Colhidas.Length ||
            Colhidas.Any(f=>(uint)f.X>=Lado || (uint)f.Y>=Lado || (uint)f.Z>=Escalas.Altura || !Enum.IsDefined(f.Tipo)))
            throw new InvalidDataException("Inventário inválido.");
    }

    internal static Partida? Ler(string caminho)
    {
        try
        {
            using var arquivo=File.OpenRead(caminho);
            using var json=Perfis.Abrir(arquivo,out var viagens);
            var raiz=json.RootElement;
            if(raiz.ValueKind!=JsonValueKind.Object ||
                !raiz.TryGetProperty("Formato",out var formato) || !raiz.TryGetProperty("Gerador",out var gerador) ||
                formato.ValueKind!=JsonValueKind.Number || gerador.ValueKind!=JsonValueKind.Number ||
                !formato.TryGetInt32(out int f) || !gerador.TryGetInt32(out int g) || f is not (1 or 2 or 3 or 4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 14 or 15 or 16 or 17 or Versao) || g is not (1 or 2 or 3 or 4 or 5 or 6 or VersaoGerador) ||
                (f>=18)!=raiz.TryGetProperty(nameof(Pedido),out _) ||
                (f>=17)!=raiz.TryGetProperty(nameof(Vinculos),out var vinculos) || f>=17 && vinculos.ValueKind!=JsonValueKind.Object ||
                (f>=16)!=raiz.TryGetProperty(nameof(Comercio),out var comercio) || f>=16 && comercio.ValueKind!=JsonValueKind.Object ||
                f>=15 && raiz.TryGetProperty(nameof(Visual),out var visual) && visual.ValueKind==JsonValueKind.Object &&
                    !visual.TryGetProperty(nameof(Aparencia.Estilo),out _) ||
                (f>=2)!=raiz.TryGetProperty(nameof(VidaJogador),out _) ||
                (f>=3)!=raiz.TryGetProperty(nameof(Grupos),out _) ||
                (f>=4)!=raiz.TryGetProperty(nameof(Experiencia),out _) ||
                (f>=5)!=raiz.TryGetProperty(nameof(Investidos),out _) ||
                (f>=13)!=raiz.TryGetProperty(nameof(Ruinas),out var ruinas) || f>=13 && ruinas.ValueKind!=JsonValueKind.Object ||
                (f>=12)!=raiz.TryGetProperty(nameof(Mapa),out var mapa) || f>=12 && mapa.ValueKind!=JsonValueKind.Object ||
                (f>=11)!=raiz.TryGetProperty(nameof(Saques),out var saque) || f>=11 && saque.ValueKind!=JsonValueKind.Object ||
                (f>=10)!=raiz.TryGetProperty(nameof(KitArmaduras),out _) ||
                (f>=10)!=raiz.TryGetProperty(nameof(OcultarElmo),out _) ||
                (f>=9)!=raiz.TryGetProperty(nameof(MostruarioArmas),out _) ||
                (f>=8)!=raiz.TryGetProperty(nameof(KitRecebido),out _) ||
                (f>=7)!=raiz.TryGetProperty(nameof(Itens),out _) ||
                (f>=6)!=raiz.TryGetProperty(nameof(Reservas),out _) ||
                (f>=2)!=raiz.TryGetProperty(nameof(VidaCascardo),out _) ||
                g>=2 && !raiz.TryGetProperty(nameof(FalouComNara),out _))
                throw new InvalidDataException("Versão de partida ou gerador incompatível.");
            var dados=raiz.Deserialize<Partida>(Opcoes)??throw new InvalidDataException("Partida vazia.");
            if(dados.Formato<7)
                dados=dados with {Itens=Acervo.Inicial(dados.Equipado,dados.Id)};
            if(f<8 && dados.Itens is {} antigos)
            {
                int posicao=0;
                foreach(var item in antigos)
                    if(item==null || item.Celula!=null)throw new InvalidDataException("Item legado inválido.");
                dados=dados with {Itens=antigos.Select(i=>i.Local==LocalItem.Mochila?
                    i with {Celula=posicao++}:i).ToArray()};
            }
            dados=dados with {Viagens=viagens};
            dados.Validar();
            return dados;
        }
        catch(FileNotFoundException) {return null;}
        catch(JsonException ex) {throw new InvalidDataException("Arquivo de partida inválido.",ex);}
    }

    internal void Gravar(string caminho,Guid? anterior)
    {
        Validar();
        if(Ler(caminho)?.Id!=anterior) throw new IOException("A partida mudou no disco.");
        string temp=caminho+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            using(var arquivo=new FileStream(temp,FileMode.CreateNew,FileAccess.Write))
            {
                var xp=new Progressao();
                xp.Receber(Experiencia);
                var saldo=Reservas??EstadoRecursos.Cheio(Atributos.Calcular(Classe,xp.Nivel,Investidos));
                var atual=this with {Formato=Versao,Comercio=Comercio??new(Inventario.SaldoInicial,[]),Ruinas=Ruinas??new(-1,[]),Mapa=Mapa??new Cartografia().Capturar(),Saques=Saques??new(0,[],[]),Reservas=saldo,Grupos=Grupos?.Select(g=>
                    g.Vida==0 && g.Restante==null?g with {Restante=Progressao.Intervalo}:g).ToArray()??[]};
                if(caminho.EndsWith(".perfil")) Perfis.Escrever(arquivo,JsonSerializer.SerializeToElement(atual,Opcoes),Viagens);
                else JsonSerializer.Serialize(arquivo,atual,Opcoes);
                arquivo.Flush(true);
            }
            if(Ler(temp)?.Id!=Id) throw new IOException("Falha ao verificar gravação.");
            if(anterior.HasValue && Ler(caminho) is {} antiga &&
                (antiga.Gerador<VersaoGerador || antiga.Formato<Versao))
                File.Copy(caminho,caminho+"."+Guid.NewGuid().ToString("N")+$".v{antiga.Formato}.bak",false);
            if(caminho.EndsWith(".perfil")) Perfis.Publicar(temp,caminho,anterior.HasValue);
            else File.Move(temp,caminho,anterior.HasValue);
        }
        finally {File.Delete(temp);}
    }
}
