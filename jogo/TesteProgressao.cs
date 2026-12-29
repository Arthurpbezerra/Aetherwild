using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Nodes;
using Cubetuzas.Exploracao;
using Godot;
using V=System.Numerics.Vector3;

public partial class TesteProgressao : Node
{
    private static void Exigir(bool passou,string caso)
    {
        if(!passou)throw new InvalidOperationException(caso);
    }

    public override void _Ready()
    {
        string pasta=ProjectSettings.GlobalizePath("res://.godot/");
        string caminho=Path.Combine(pasta,$"teste31-{Guid.NewGuid():N}.json");
        try
        {
            var xp=new Progressao();
            xp.Receber(240);
            Exigir(xp.Nivel==3 && xp.Parcial==15,"Excedente");
            xp.Receber(int.MaxValue);
            Exigir(xp.Maximo && xp.Total==Progressao.Teto && xp.Receber(1)==0,"Limite");
            var prazos=new Dictionary<int,double>();
            var h=new Cascardo(V.Zero,V.UnitX){Id=3,Nivel=2};
            h.Receber(Cascardo.Maxima);
            Exigir(Progressao.PremioDerrota(h,prazos,10)==30 &&
                Progressao.PremioDerrota(h,prazos,11)==0 && prazos[3]==130,"Derrota duplicada");
            var teste=new Cascardo(V.Zero,V.UnitX);
            teste.Receber(Cascardo.Maxima);
            Exigir(Progressao.PremioDerrota(teste,prazos,10)==0,"Arena");
            Exigir(!Progressao.PodeVoltar(.1,V.Zero,V.UnitX*30) &&
                !Progressao.PodeVoltar(0,V.Zero,V.UnitX*17) &&
                Progressao.PodeVoltar(0,V.Zero,V.UnitX*18),"Retorno");
            var baseJson=JsonNode.Parse(File.ReadAllText(ProjectSettings.GlobalizePath(
                "res://testes/etapa-23/partida.json")))!.AsObject();
            for(int v=1;v<=3;v++)
            {
                baseJson["Formato"]=v;
                if(v>=2){baseJson["VidaJogador"]=73.5; baseJson["VidaCascardo"]=90;}
                if(v==3)baseJson["Grupos"]=new JsonArray(new JsonObject{["Id"]=3,["Vida"]=0});
                File.WriteAllText(caminho,baseJson.ToJsonString());
                var antiga=Partida.Ler(caminho)!;
                Exigir(antiga.Pet!=null && antiga.Experiencia==0,"Missão anterior");
                File.Delete(caminho);
                antiga.Gravar(caminho,null);
                var nova=Partida.Ler(caminho)!;
                Exigir(nova.Formato==4 && nova.Pet==antiga.Pet && nova.Id==antiga.Id &&
                    nova.VidaJogador==antiga.VidaJogador && nova.Experiencia==0 &&
                    (v!=3 || nova.Grupos![0].Restante==Progressao.Intervalo),"Migração v"+v);
                var atual=nova with {Experiencia=240,Grupos=[new(3,0,48.25),new(4,72.5f)]};
                atual.Gravar(caminho,atual.Id);
                var lida=Partida.Ler(caminho)!;
                Exigir(lida.Experiencia==240 && lida.Grupos![0].Restante==48.25 &&
                    lida.Grupos[1].Vida==72.5f,"Retomada");
            }
            GD.Print("PASS F.1: XP, teto, duplicação, arena, retorno, v1/v2/v3 para v4 e retomada");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
        finally{File.Delete(caminho);}
    }
}
