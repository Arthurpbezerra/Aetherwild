using System;
using System.IO;

using System.Text.Json;
using System.Text.Json.Nodes;

namespace Cubetuzas.Exploracao;

// O catálogo é reconstruído do disco. Cada instantâneo contém as duas partes
// da mesma transação para que um prêmio não seja salvo sem a missão correspondente.
internal static class Perfis
{
    private static bool Global(string campo)=>campo is
        "Id" or "Nome" or "Visual" or "Classe" or "Equipado" or "Frutas" or "Ervas" or
        "VidaJogador" or "Experiencia" or "Investidos" or "Reservas" or "Itens" or
        "KitRecebido" or "MostruarioArmas" or "KitArmaduras" or "OcultarElmo" or "Vinculos";

    private static readonly JsonSerializerOptions Opcoes=new(){
        IncludeFields=true,UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow
    };

    internal static void Escrever(Stream destino,JsonElement partida,Viagens? viagens=null)
    {
        var perfil=new JsonObject();
        var local=new JsonObject();
        foreach(var campo in partida.EnumerateObject())
            (Global(campo.Name)?perfil:local).Add(campo.Name,JsonNode.Parse(campo.Value.GetRawText()));
        if(local["Comercio"] is JsonObject loja)
        {
            perfil["Moedas"]=loja["Moedas"]?.DeepClone();
            loja.Remove("Moedas");
        }
        var envelope=new JsonObject{["VersaoPerfil"]=viagens==null?1:2,["Personagem"]=perfil,["Local"]=local};
        if(viagens!=null)envelope["Viagens"]=JsonSerializer.SerializeToNode(viagens,Opcoes);
        JsonSerializer.Serialize(destino,envelope);
    }

    internal static JsonDocument Abrir(Stream arquivo,out Viagens? viagens)
    {
        viagens=null;
        var doc=JsonDocument.Parse(arquivo);
        var raiz=doc.RootElement;
        if(raiz.ValueKind!=JsonValueKind.Object || !raiz.TryGetProperty("VersaoPerfil",out var v))return doc;
        using(doc)
        {
            if(v.GetRawText()=="2" && raiz.TryGetProperty("Viagens",out var rotas))
                viagens=rotas.Deserialize<Viagens>(Opcoes)??throw new InvalidDataException("Viagens ausentes.");
            else if(v.GetRawText()!="1" || raiz.TryGetProperty("Viagens",out _))
                throw new InvalidDataException("Versão de perfil incompatível.");
            if( !raiz.TryGetProperty("Personagem",out var perfil) ||
                !raiz.TryGetProperty("Local",out var local) || perfil.ValueKind!=JsonValueKind.Object ||
                local.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("Perfil incompatível.");
            var dados=new JsonObject();
            foreach(var campo in local.EnumerateObject())
            {
                if(Global(campo.Name))throw new InvalidDataException("Campo local inválido.");
                dados.Add(campo.Name,JsonNode.Parse(campo.Value.GetRawText()));
            }
            foreach(var campo in perfil.EnumerateObject())
            {
                if(campo.Name=="Moedas" && dados["Comercio"] is JsonObject loja)
                    loja.Add("Moedas",JsonNode.Parse(campo.Value.GetRawText()));
                else if(Global(campo.Name))dados.Add(campo.Name,JsonNode.Parse(campo.Value.GetRawText()));
                else throw new InvalidDataException("Campo de personagem inválido.");
            }
            return JsonDocument.Parse(dados.ToJsonString());
        }
    }

    internal static void Publicar(string temp,string caminho,bool substituir)
    {
        if(substituir)File.Replace(temp,caminho,caminho+".bak");
        else
        {
            File.Move(temp,caminho);
            File.Copy(caminho,caminho+".bak");
        }
    }

    internal static void Importar(string pasta,string legado)
    {
        Directory.CreateDirectory(pasta);
        if(!File.Exists(legado))return;
        var id=Partida.Ler(legado)!.Id;
        string alvo=Path.Combine(pasta,id.ToString("N")+".perfil");
        if(File.Exists(alvo)||File.Exists(alvo+".bak"))return;
        string temp=alvo+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            using(var doc=JsonDocument.Parse(File.ReadAllBytes(legado)))
            using(var fluxo=new FileStream(temp,FileMode.CreateNew,FileAccess.Write))
            {
                Escrever(fluxo,doc.RootElement);
                fluxo.Flush(true);
            }
            if(Partida.Ler(temp)?.Id!=id)throw new InvalidDataException("Importação incompleta.");
            Publicar(temp,alvo,false);
        }
        finally {File.Delete(temp);}
    }

    internal static Partida Conferir(string caminho,bool reserva=false)
    {
        var dados=Partida.Ler(reserva?caminho+".bak":caminho);
        if(dados==null || Path.GetFileNameWithoutExtension(caminho)!=dados.Id.ToString("N"))
            throw new InvalidDataException("Identidade de partida inválida.");
        return dados;
    }

    internal static void Recuperar(string caminho)
    {
        var id=Conferir(caminho,true).Id;
        string temp=caminho+"."+Guid.NewGuid().ToString("N");
        try
        {
            File.Copy(caminho+".bak",temp);
            if(Partida.Ler(temp)?.Id!=id)throw new InvalidDataException("Cópia inválida.");
            if(File.Exists(caminho))File.Replace(temp,caminho,temp+".danificado");
            else File.Move(temp,caminho);
        }
        finally {File.Delete(temp);}
    }
}
