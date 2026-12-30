using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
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
            var mochila=new Inventario();
            Exigir(!mochila.Pilhas().Any(),"Mochila vazia");
            mochila.Colher(new Fonte(1,2,3,Recurso.Fruta));
            mochila.Colher(new Fonte(2,2,3,Recurso.Fruta));
            Exigir(mochila.Pilhas().Single().Quantidade==2,"Agrupar frutas");
            mochila.Consumir(Recurso.Fruta,2);
            Exigir(!mochila.Pilhas().Any(),"Remover pilha zerada");
            mochila.Iniciar(Classe.Ladino);
            Exigir(mochila.Pilhas().Single().Quantidade==2,"Par de adagas");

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
            var pontos=new Pontos().Investir(Atributo.Forca,2).Investir(Atributo.Vitalidade,2);
            Exigir(pontos.Livres(2)==0 && pontos.Investir(Atributo.Destreza,2)==pontos &&
                !new Pontos(-1,0,0,0,0).Validos(2) && !new Pontos(int.MaxValue,1,0,0,0).Validos(2),"Saldo");
            var mago=Atributos.Calcular(Classe.Mago,2,pontos);
            var forte=Atributos.Calcular(Classe.Guerreiro,2,pontos);
            Exigir(mago.Magico>forte.Magico && forte.Fisico>mago.Fisico &&
                mago.ManaMaxima>forte.ManaMaxima && mago.Ritmo>forte.Ritmo,"Classes");
            foreach(var classe in Enum.GetValues<Classe>())
            {
                var iniciais=Atributos.Calcular(classe,1,default).Valores;
                var atuais=Atributos.Calcular(classe,2,default).Valores;
                Exigir(atuais.Livres(2)==iniciais.Livres(1),"Crescimento automático");
            }
            float? referencia=null;
            foreach(int indice in new[]{0,1})
            {
                var avatar=new Avatar(visual:Aparencia.Modelos[indice].Visual.Montar());
                try
                {
                    var espada=Equipamento.Inicial(Classe.Aventureiro);
                    espada.Vestir(avatar);
                    float inicial=avatar.Perfil.Dano*forte.Fisico;
                    referencia??=inicial;
                    Equipamento.Inicial(Classe.Guerreiro).Vestir(avatar);
                    espada.Vestir(avatar);
                    Exigir(referencia==inicial && inicial==avatar.Perfil.Dano*forte.Fisico,"Aparência e reequipamento");
                }
                finally{avatar.Raiz.Free();}
            }
            var vida=new Vida(100);
            vida.Ferir(4.375f);
            vida.AjustarMaxima(forte.VidaMaxima);
            vida.AjustarMaxima(forte.VidaMaxima);
            Exigir(vida.Atual==forte.VidaMaxima-4.375f,"Vida decimal sem empilhamento");
            var arma=BalanceamentoCombate.Espada;
            var ritmo=arma.Calcular(AjusteGolpe.Padrao,mago.Ritmo);
            Exigir(ritmo.Duracao<arma.Calcular(AjusteGolpe.Padrao).Duracao &&
                arma.Calcular(AjusteGolpe.Padrao,mago.Ritmo)==ritmo,"Ritmo");
            var recursos=new Recursos();
            recursos.Restaurar(mago);
            var cheio=recursos.Estado;
            recursos.Avancar(12,true);
            Exigir(recursos.Estado==cheio,"Corrida livre");
            var defesa=new Esquiva();
            var corte=new CorteEspada();
            Falta Rolar()=>recursos.Tentar(Recursos.CustoEsquiva,0,
                ()=>defesa.Iniciar(System.Numerics.Vector2.UnitX,false,true,corte));
            Exigir(Rolar()==Falta.Nenhuma && Rolar()==Falta.Recusada &&
                recursos.Estado.Stamina==cheio.Stamina-Recursos.CustoEsquiva,"Cobrança única");
            Exigir(recursos.Tentar(1,cheio.Mana+1,()=>true)==Falta.Mana &&
                recursos.Estado.Stamina==cheio.Stamina-Recursos.CustoEsquiva,"Reserva atômica");
            recursos.Tentar(0,30,()=>true);
            recursos.Hostilidade();
            recursos.Avancar(1,true);
            Exigir(recursos.Estado.Stamina==cheio.Stamina-35 && recursos.Estado.Mana==cheio.Mana-30,"Custos");
            for(int i=0;i<8 && recursos.PodeCorrer;i++){recursos.Hostilidade();recursos.Avancar(1,true);}
            Exigir(!recursos.PodeCorrer && recursos.Estado.Stamina==0 && Rolar()==Falta.Stamina,"Exaustão");
            var exausto=recursos.Estado;
            recursos.Avancar(2,true);
            Exigir(recursos.PodeCorrer && recursos.EmCombate && recursos.Estado.Mana==cheio.Mana,"Regeneração");
            recursos.Avancar(5,false);
            Exigir(!recursos.EmCombate,"Fim da hostilidade");
            recursos.Restaurar(mago);
            Exigir(recursos.Estado==cheio,"Renascimento");
            for(int v=1;v<=5;v++)
            {
                baseJson["Formato"]=v;
                if(v>=2){baseJson["VidaJogador"]=73.5; baseJson["VidaCascardo"]=90;}
                if(v==3)baseJson["Grupos"]=new JsonArray(new JsonObject{["Id"]=3,["Vida"]=0});
                if(v==4)
                {
                    baseJson["Experiencia"]=240;
                    baseJson["Grupos"]=new JsonArray(new JsonObject{["Id"]=3,["Vida"]=0,["Restante"]=12.25});
                }
                if(v==5)baseJson["Investidos"]=System.Text.Json.JsonSerializer.SerializeToNode(default(Pontos));
                int xpAnterior=v>=4?240:0;
                File.WriteAllText(caminho,baseJson.ToJsonString());
                var antiga=Partida.Ler(caminho)!;
                Exigir(antiga.Pet!=null && antiga.Experiencia==xpAnterior,"Missão anterior");
                File.Delete(caminho);
                antiga.Gravar(caminho,null);
                var nova=Partida.Ler(caminho)!;
                Exigir(nova.Formato==Partida.Versao && nova.Pet==antiga.Pet && nova.Id==antiga.Id &&
                    nova.VidaJogador==antiga.VidaJogador && nova.Experiencia==xpAnterior && nova.Investidos==default &&
                    nova.Reservas==EstadoRecursos.Cheio(Atributos.Calcular(nova.Classe,v>=4?3:1,default)) &&
                    (v<4 || nova.Grupos![0].Restante==12.25) &&
                    (v!=3 || nova.Grupos![0].Restante==Progressao.Intervalo),"Migração v"+v);
                var atual=nova with {Reservas=exausto with {Mana=50},Experiencia=240,Investidos=pontos,VidaJogador=105.625f,Grupos=[new(3,0,48.25),new(4,72.5f)]};
                atual.Gravar(caminho,atual.Id);
                var lida=Partida.Ler(caminho)!;
                var relida=Partida.Ler(caminho)!;
                Exigir(lida.Reservas==atual.Reservas && lida.Investidos==pontos && relida.VidaJogador==105.625f &&
                    Atributos.Calcular(lida.Classe,3,lida.Investidos)==Atributos.Calcular(relida.Classe,3,relida.Investidos),"Save v6");
                try
                {
                    (lida with {Investidos=new Pontos(5,0,0,0,0)}).Gravar(caminho,lida.Id);
                    throw new InvalidOperationException("Aceitou gasto acima do saldo");
                }
                catch(InvalidDataException){}
                Exigir(lida.Experiencia==240 && lida.Grupos![0].Restante==48.25 &&
                    lida.Grupos[1].Vida==72.5f,"Retomada");
            }
            GD.Print("PASS F.1/F.2/F.3: recursos, reservas, exaustão, regeneração, experiência, seis classes, saldo, ritmo, vida, v1–v5 para v6, retomada e rejeição de gasto inválido");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
        finally{File.Delete(caminho);}
    }
}
