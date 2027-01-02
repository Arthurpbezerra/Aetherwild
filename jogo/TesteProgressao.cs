using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using Cubetuzas.Exploracao;
using Cubetuzas.WorldGen;
using Cubetuzas.Figuras;
using Godot;
using V=System.Numerics.Vector3;

public partial class TesteProgressao : Node
{
    private static void Exigir(bool passou,string caso)
    {
        if(!passou)throw new InvalidOperationException(caso);
    }

    // Mesma subdivisão do F5, com alvos independentes em piso plano.
    private static void ValidarContato(Avatar a,ModeloArma modelo)
    {
        a.Ligacao=default;
        a.TempoCorte=-1;
        a.Reiniciar(0);
        var combo=new Combo();
        var corte=new CorteEspada();
        var alvos=new V[]{new(0,-.8f,0),new(0,-1.5f,0),new(-.4f,-2,0),new(.4f,-2,0)};
        for(int i=0;i<4;i++)
        {
            Exigir(combo.Solicitar(corte,a.Arma!.Value,a.Escudo,a.Dupla,AjusteGolpe.Padrao,false),"Repetir");
            var r=a.RitmoGolpe=corte.Ritmo;
            a.GolpeEsquerdo=combo.Esquerda;
            float dt=1f/60;
            dt/=Math.Clamp((int)MathF.Ceiling(12*dt/(r.Fim-r.Inicio)),1,32);
            var contatos=new bool[alvos.Length*2];
            while(corte.EmCurso)
            {
                float antes=corte.Tempo;
                var de=a.Fio();
                corte.Avancar(dt);
                combo.Animar(r,corte.Tempo,dt,true);
                a.Ligacao=combo.Ligacao;
                a.TempoCorte=corte.EmCurso?corte.Tempo:-1;
                a.Avancar(V.Zero,true,dt,0,false,0,0);
                if(antes>=r.Fim || corte.Tempo<r.Inicio)continue;
                var para=a.Fio();
                for(int k=0;k<contatos.Length;k++)
                    contatos[k]|=corte.Atingir(antes,de,para,V.UnitZ,V.UnitZ,alvos[k/2],
                        (_,_,z)=>z<0,k%2==1,arma:a.Arma,consultar:true);
            }
            for(int k=0;k<contatos.Length;k++)
                Exigir(contatos[k],$"Contato {modelo.Nome} golpe {i+1} alvo {alvos[k/2]} inseto {k%2}");
        }
        a.Ligacao=default;
    }

    private static void ValidarLaboratorio()
    {
        foreach(int nivel in new[]{1,10,20})
        {
            foreach(var arma in ModeloArma.Catalogo)
            {
                Comparacao Medir(Raridade grau)=>Comparacao.Medir(arma.Classe,nivel,arma,nivel,grau,EstiloArmadura.Medio,false,nivel,42);
                var comum=Medir(Raridade.Comum);
                var raro=Medir(Raridade.Raro);
                var lendario=Medir(Raridade.Lendario);
                Exigir(raro==Medir(Raridade.Raro) && raro.Ciclo>0 && raro.Golpes>0 &&
                    comum.Dps<=raro.Dps && raro.Dps<=lendario.Dps && raro.Critico>raro.Normal,"Comparação "+arma.Chave);
                if(arma.Chave is "espada.A" or "adaga.agulhas")
                    GD.Print($"G6 {arma.Chave} nv{nivel} DPS comum/raro/lendário {comum.Dps:F2}/{raro.Dps:F2}/{lendario.Dps:F2} golpes {raro.Golpes}");
            }
        }
        var adagas=BalanceamentoCombate.Adagas;
        var ciclo=adagas.Calcular(AjusteGolpe.Padrao,1,true).Duracao;
        Exigir(Math.Abs(adagas.Dano-5.4f)<.001f && Math.Abs(adagas.DanoHabilidade-3.6f)<.001f &&
            Math.Abs(adagas.Dano/ciclo-18.23f)<.01f,"Estocada e base independente das artes");
        var sismo=Habilidade.Buscar(Classe.Guerreiro,0)!;
        Exigir(sismo.Mana==35 && sismo.Alcance==3.5f && sismo.Potencia(1)==1.4f,"Golpe sísmico");
        var par=Armas.Criar("adaga.agulhas",10,Raridade.Incomum,0,new Random(42)) with {Bonus=[new(BonusItem.Critico,6)]};
        var outra=par with {Id=Guid.NewGuid(),Bonus=[new(BonusItem.Critico,4)]};
        Exigir(Armas.Calcular(par,outra)==Armas.Calcular(outra,par) &&
            Math.Abs(Armas.Calcular(par,outra).Chance-.23f)<.0001f,"Retorno decrescente simétrico");
        foreach(bool bau in new[]{false,true})
        for(int faixa=1;faixa<=3;faixa++)
        {
            var t=Saque.Tabela(bau,faixa);
            var amostra=t.Simular(42,10000);
            Exigir(amostra.SequenceEqual(t.Simular(42,10000)) && amostra.Sum()==10000 && t.Pesos.Sum()==100 &&
                amostra.Zip(t.Pesos).All(par=>par.Second==0?par.First==0:Math.Abs(par.First-100*par.Second)<250),"Tabela de saque");
            GD.Print($"G6 {(bau?"Baú":"Cascardo")} {faixa} {string.Join("/",amostra)}");
        }
    }

    private static void ValidarArco()
    {
        var tiro=new Disparo();
        var arco=BalanceamentoCombate.Arco;
        tiro.PuxarArco();
        tiro.Avancar(arco,true,.6f);
        tiro.SoltarArco();
        Exigir(tiro.Avancar(arco,false,.01f),"Primeira flecha");
        tiro.PuxarArco();
        Exigir(tiro.Tempo==0 && tiro.Carga==0,"Nova puxada imediata");
        tiro.Avancar(arco,true,.08f);
        tiro.SoltarArco();
        tiro.PuxarArco();
        Exigir(tiro.Avancar(arco,true,.24f),"Soltura curta preservada");
        Exigir(!tiro.Avancar(arco,true,.5f) && tiro.Carga>0,"Puxada reservada");
        Exigir(!tiro.Avancar(arco,true,2) && tiro.Carga==1,"Sem repetição automática");
        tiro.SoltarArco();
        Exigir(tiro.Avancar(arco,false,.01f) && !tiro.Avancar(arco,false,1) && !tiro.Ativo,"Uma flecha por soltura");
    }

    private static void ValidarGuardiao(Ruinas mapa,Expedicoes visita,Inventario cheia)
    {
        var grupo=new List<Cascardo>();
        var h=Cascardo.Invocar(mapa,2,grupo);
        grupo.Add(h);
        var visto=new HashSet<InvestidaRaiz>();
        var golpes=new HashSet<InvestidaRaiz>();
        bool pulou=false;
        for(int i=0;i<1600;i++)
        {
            var p=h.Posicao+V.UnitY*1.8f;
            if(h.Acao==AcaoInseto.Golpe && h.AcaoRaiz==InvestidaRaiz.Ruptura)
            {
                p.Z+=1;
                pulou=true;
            }
            if(h.Avancar(mapa.Mundo,p,1f/60))
                Exigir(visto.Contains(h.AcaoRaiz) && golpes.Add(h.AcaoRaiz),"Golpe único após aviso");
            if(h.Acao==AcaoInseto.Preparo)visto.Add(h.AcaoRaiz);
            if(visto.Count==6 && h.NucleoExposto)break;
        }
        Exigir(visto.Count==6 && golpes.Count==5 && pulou && !golpes.Contains(InvestidaRaiz.Ruptura),"Seis ações e salto");
        foreach(bool furia in new[]{false,true})
        {
            var longe=Cascardo.Invocar(mapa,2,grupo);
            if(furia)longe.Receber(longe.Vida.Maxima*.51f);
            var alvo=longe.Posicao+V.UnitX*8;
            float x=longe.Posicao.X;
            for(int i=0;i<140 && longe.Acao!=AcaoInseto.Preparo;i++)
                longe.Avancar(mapa.Mundo,alvo,1f/60);
            Exigir(longe.Acao==AcaoInseto.Preparo && (furia?
                longe.AcaoRaiz==InvestidaRaiz.Raizes && longe.TotalRaizes==7:
                longe.AcaoRaiz==InvestidaRaiz.Investida && longe.AlcanceCarga==16 && longe.Posicao.X==x),
                "Resposta do Guardião ao recuo");
            var frente=longe.Frente;
            longe.Avancar(mapa.Mundo,alvo+V.UnitY*2,1f/60);
            Exigir(longe.Frente==frente,"Direção fixa após aviso");
        }
        GD.Print("PASS H.7.3 seis golpes, resposta a distância e direção anunciada");
        var peito=h.Posicao+V.UnitZ*1.6f;
        var origem=peito+h.Frente*2;
        var fio=new Lamina(origem,peito);
        var corte=new CorteEspada();
        corte.Iniciar(RitmoCorte.Leve);
        corte.Avancar(corte.Ritmo.Fim);
        bool Toque()=>corte.Atingir(0,fio,fio,origem,origem,h.Posicao,(_,_,_)=>false,true,h.Id,ItemInicial.Espada,false,h);
        Exigir(Toque() && !Toque() && h.PontoFraco(corte.Contato),"Núcleo sem duplicação");
        var alto=h.Posicao+V.UnitZ*3.15f;
        var contato=Projetil.Rastrear(mapa.Mundo,alto+V.UnitX*4,alto,V.Zero,grupo,out var ponto,out var vitima);
        Exigir(contato==ContatoTiro.Cascardo && vitima==h && h.PontoFraco(ponto),"Coroa à distância");
        h.Receber(h.Vida.Maxima*.5f);
        Exigir(!h.Furioso,"Limiar de fase");
        h.Receber(1);
        Exigir(h.Furioso && h.Acao==AcaoInseto.Recuperacao,"Transição de fase");
        // Exercitar até a derrota por contatos sucessivos, sem depender da câmera.
        while(h.Vida.Vivo)
        {
            var tiro=Projetil.Rastrear(mapa.Mundo,alto+V.UnitX*4,alto,V.Zero,grupo,out var pontoTiro,out _);
            Exigir(tiro==ContatoTiro.Cascardo && h.PontoFraco(pontoTiro),"Repetição da flecha");
            h.Receber(BalanceamentoCombate.Arco.Dano*1.8f);
        }
        var corpo=Cascardo.Invocar(mapa,2,grupo);
        var inicio=corpo.Posicao+V.UnitZ*1.2f;
        var lamina=new Lamina(inicio+V.UnitY*2,inicio);
        var espada=new CorteEspada();
        while(corpo.Vida.Vivo)
        {
            Exigir(espada.Iniciar(RitmoCorte.Leve),"Iniciar espada");
            int acertos=0;
            while(espada.EmCurso)
            {
                float anterior=espada.Tempo;
                espada.Avancar(1f/60);
                if(espada.Atingir(anterior,lamina,lamina,lamina.Base,lamina.Base,corpo.Posicao,(_,_,_)=>false,
                    true,corpo.Id,ItemInicial.Espada,false,corpo))acertos++;
            }
            Exigir(acertos==1,"Contato de espada");
            corpo.Receber(BalanceamentoCombate.Espada.Dano);
        }
        Exigir(visita.Vencer(h,42,2) && !visita.Vencer(h,42,2),"Vitória única");
        var premio=visita.Tesouro.Pendentes.Last();
        Exigir(Armas.Efeito(premio.Item)==Lenda.Seiva && !visita.Tesouro.Recolher(premio,cheia),"Arma exclusiva pendente");
    }

    private static void ValidarCascardos()
    {
        var mundo=new Cubetuzas.Voxels.Secoes();
        var piso=new Cubetuzas.Voxels.Grade(32);
        mundo.Instalar(new(0,0,0),piso);
        for(int x=0;x<32;x++)
        for(int y=0;y<32;y++)piso[x,y,0]=1;
        var perseguidor=new Cascardo(new V(5,8,1),V.UnitX){Id=0};
        perseguidor.Avancar(mundo,new(10,8,1),1f/60);
        for(int i=0;i<90;i++)perseguidor.Avancar(mundo,new(22,8,1),1f/60,false);
        Exigir(perseguidor.Acao==AcaoInseto.Perseguicao && perseguidor.Posicao.X>13,"Perseguição além do posto");
        for(int i=0;i<60;i++)perseguidor.Avancar(mundo,new(23,8,1),1f/60,false,true);
        Exigir(perseguidor.Acao==AcaoInseto.Perseguicao,"Memória breve");
        for(int i=0;i<180;i++)perseguidor.Avancar(mundo,new(23,8,1),1f/60,false,true);
        Exigir(perseguidor.Acao==AcaoInseto.Retorno,"Perder alvo oculto");
        GD.Print("PASS I.6 perseguição, memória e retorno");
        var visual=new CascardoVisual();
        try
        {
            foreach(var tipo in Enum.GetValues<Casco>())
            foreach(int hz in new[]{30,60,120})
            foreach(string resposta in new[]{"parado","recuo","lado","parede"})
            {
                var h=new Cascardo(new V(8,8,1),V.UnitX){Id=0,Variante=tipo};
                var alvo=new V(12,8,1);
                bool aviso=false;
                int acertos=0;
                for(int i=0;i<2*hz;i++)
                {
                    if(h.Acao==AcaoInseto.Preparo)aviso=true;
                    if(aviso)
                    {
                        if(resposta=="recuo")alvo.X+=Corpo.Caminhada/hz;
                        if(resposta=="lado")alvo.Y+=Corpo.Caminhada/hz;
                        if(resposta=="parede")piso[11,8,1]=piso[11,8,2]=1;
                    }
                    if(h.Avancar(mundo,alvo,1f/hz))acertos++;
                    if(h.Acao==AcaoInseto.Recuperacao)break;
                }
                visual.Posar(h);
                Exigir(aviso && acertos==(resposta is "lado" or "parede"?0:1) &&
                    (resposta!="parede" || h.Posicao.X<11),$"{tipo} {hz} Hz {resposta} {acertos}");
                piso[11,8,1]=piso[11,8,2]=0;
            }
        }
        finally {visual.Raiz.Free();}
        GD.Print("PASS H.7.1 três modelos e 36 cenários de investida");
    }

    private static void ValidarRuinas(Partida partida,string caminho)
    {
        partida.Gravar(caminho,partida.Id);
        var legado=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        legado.Remove("Pedido");
        legado.Remove("Vinculos");
        legado.Remove("Comercio");
        legado["Formato"]=12;
        legado.Remove("Ruinas");
        File.WriteAllText(caminho,legado.ToJsonString());
        Exigir(Partida.Ler(caminho)!.Ruinas==null,"Migração v12");
        var mapa=new Ruinas(42,9);
        Exigir(mapa.Salas.SequenceEqual(new Ruinas(42,9).Salas) &&
            !mapa.Salas.SequenceEqual(new Ruinas(43,9).Salas),"Planta por seed");
        for(int i=0;i<12;i++)
        {
            var planta=new Ruinas(42+i,i);
            Exigir(planta.Salas.Length is >=8 and <=12 && planta.Salas[1].Tipo==TipoSala.Saguao && planta.Salas.Count(s=>s.Pai==1)==3 && planta.Validar() &&
                planta.Salas.Count(s=>s.Tipo==TipoSala.Arena)==1 && Brumelo.Livre(planta.Mundo,planta.Inicio+V.UnitX*2),"Planta");
            var portas=new Mecanismos(planta,Marco.Nenhum);
            portas.Instalar();
            bool Livre(Passagem p)=>Interacao.CaminhoLivre(planta.Mundo,p.Frente+V.UnitZ,p.Centro+p.Rumo+V.UnitZ);
            foreach(var porta in new[]{portas.Arena,portas.Secreta})
            for(int u=-Ruinas.Vao;u<=Ruinas.Vao;u++)
            {
                var lateral=V.Cross(porta.Rumo,V.UnitZ)*u;
                Exigir(!Interacao.CaminhoLivre(planta.Mundo,porta.Frente+lateral+V.UnitZ,
                    porta.Centro+lateral+porta.Rumo+V.UnitZ),"Portão sem brecha lateral");
            }
            Exigir(!Livre(portas.Arena) && !Livre(portas.Secreta) && !portas.Ativar(Marco.Portao),"Trancas");
            Exigir(portas.Ativar(Marco.Chave) && portas.Ativar(Marco.Portao) && Livre(portas.Arena) &&
                !Livre(portas.Secreta),"Arena sem abrir o segredo");
            Exigir(portas.Ativar(Marco.Alavanca) && Livre(portas.Secreta),"Alavanca");
            foreach(var b in planta.Salas.Skip(1))
            foreach(bool volta in new[]{false,true})
            {
                var a=planta.Salas[b.Pai];
                var origem=volta?b:a;
                var destino=volta?a:b;
                var corpo=new Corpo(planta.Mundo,origem.Centro);
                var rumo=System.Numerics.Vector2.Normalize(new(destino.X-origem.X,destino.Y-origem.Y));
                for(int t=0;t<Ruinas.Passo*6;t++)corpo.Avancar(rumo,false,1f/30);
                Exigir(V.Distance(corpo.Posicao,destino.Centro)<.2f,"Travessia nos dois sentidos");
            }
        }
        var visitas=new Expedicoes();
        visitas.Iniciar(mapa);
        visitas.Revelar(1);
        var runa=new Runa(V.Zero);
        Exigir(!runa.Avancar(V.Zero,.2f) && !runa.Avancar(V.UnitX*3,1) &&
            !runa.Avancar(V.Zero,3.1f) && runa.Avancar(V.Zero,1.2f),"Aviso, evasão e rearme");
        visitas.Desafios.Instalar();
        visitas.Desafios.Ativar(Marco.Chave);
        (partida with {Ruinas=visitas.Capturar()}).Gravar(caminho,partida.Id);
        visitas.Sair();
        visitas.Restaurar(Partida.Ler(caminho)!.Ruinas);
        visitas.Iniciar(mapa);
        visitas.Desafios.Instalar();
        Exigir(visitas.Desafios.Estado==Marco.Chave && visitas.Desafios.Ativar(Marco.Portao),"Retomar com chave");
        var grupo=new List<Cascardo>();
        grupo.AddRange(Cascardo.Guarnicao(mapa,2,0,grupo));
        Exigir(grupo.Select(h=>h.Tipo).Distinct().Count()==5,"Cinco papéis");
        var amostra=Cascardo.Guarnicao(mapa,2,0,new()).ToList();
        var arqueiro=amostra.First(h=>h.Tipo==Papel.Arqueiro);
        var movel=arqueiro.Posto-V.UnitX*6;
        for(int i=0;i<20 && arqueiro.Acao!=AcaoInseto.Preparo;i++)
        {
            movel+=V.UnitY*.04f;
            arqueiro.Avancar(mapa.Mundo,movel,1f/60);
        }
        var previsto=arqueiro.Marca;
        arqueiro.Avancar(mapa.Mundo,movel-V.UnitY,1f/60);
        Exigir(previsto.Y>movel.Y && previsto==arqueiro.Marca,"Antecipação sem perseguir a esquiva");
        foreach(var bastiao in amostra.Where(h=>h.Tipo==Papel.Bastiao))
            Exigir(bastiao.Defesa(bastiao.Posto+V.UnitY)<.3f && bastiao.Defesa(bastiao.Posto+V.UnitX)==1,
                "Guarda frontal");
        var agil=amostra.First(h=>h.Tipo==Papel.Espreitador);
        agil.Avancar(mapa.Mundo,agil.Posto+V.UnitX*4,1f/60);
        Exigir(Math.Abs(agil.Posicao.Y-agil.Posto.Y)>.01f,"Flanco do espreitador");
        foreach(var h in grupo.DistinctBy(h=>h.Tipo))
        {
            var alvo=h.Posto+V.UnitY*(h.Tipo is Papel.Conjurador or Papel.Arqueiro?6:1.4f);
            bool avisou=false, acertou=false;
            for(int t=0;t<200;t++)
            {
                bool dano=h.Avancar(mapa.Mundo,alvo,1f/60);
                if(dano)Exigir(avisou,"Aviso anterior ao dano");
                avisou|=h.Acao==AcaoInseto.Preparo;
                acertou|=dano;
            }
            Exigir(acertou,"Contato "+h.Nome);
            foreach(bool elite in new[]{false,true})
            {
                var figura=new VigiaVisual(h.Tipo,elite);
                figura.Posar(h);
                figura.Raiz.Free();
            }
        }
        GD.Print("PASS H.7.2 modelos, avisos, contato, antecipação, guarda e flanco");
        var vencido=grupo[0];
        vencido.Receber(1000);
        Exigir(visitas.Vencer(vencido,42,2) && !visitas.Vencer(vencido,42,2),"Recompensa única");
        visitas.Tesouro.Abrir(42,new Bau(9,mapa.Tesouro.Centro,2,5));
        var guarda=grupo.Single(h=>h.Id==visitas.Desafios.IdVigia(visitas.Desafios.Arena));
        guarda.Receber(10000);
        Exigir(guarda.Elite && visitas.Vencer(guarda,42,2),"Guarda da arena");
        var especial=new Bau(41,visitas.Desafios.Arena.Destino.Centro,2,5,true);
        Exigir(visitas.Tesouro.Abrir(42,especial),"Relíquia");
        var cheia=new Inventario();
        var premio=visitas.Tesouro.Pendentes.Last();
        for(int i=0;i<Inventario.Capacidade;i++)cheia.GuardarSaque(premio.Item with {Id=Guid.NewGuid()});
        Exigir(!visitas.Tesouro.Recolher(premio,cheia),"Preservar relíquia");
        ValidarGuardiao(mapa,visitas,cheia);
        (partida with {Ruinas=visitas.Capturar()}).Gravar(caminho,partida.Id);
        var salva=Partida.Ler(caminho)!;
        var v13=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        v13.Remove("Pedido");
        v13.Remove("Vinculos");
        v13.Remove("Comercio");
        v13["Formato"]=13;
        foreach(var visita in v13["Ruinas"]!["Visitas"]!.AsArray())
        {
            visita!["Versao"]=2;
            visita.AsObject().Remove("Tentativa");
            foreach(var item in visita["Bau"]!["Pendentes"]!.AsArray())item!.AsObject().Remove("Resgate");
        }
        File.WriteAllText(caminho,v13.ToJsonString());
        salva=Partida.Ler(caminho)!;
        Exigir(salva.Ruinas!.Visitas.All(v=>v.Tentativa==1 && v.Bau.Pendentes.All(a=>!a.Resgate)),"Migração v13");
        var retomar=new Expedicoes();
        retomar.Restaurar(salva.Ruinas);
        retomar.Iniciar(new Ruinas(42,salva.Ruinas!.Ativa));
        Exigir(retomar.Reveladas==3 && retomar.Tesouro.Pendentes.Count==visitas.Tesouro.Pendentes.Count && !Cascardo.Guarnicao(mapa,2,retomar.Mortos,grupo).Any(h=>h.Id==vencido.Id) && salva.Pet==partida.Pet,"Retomada interna");
        Exigir(retomar.Tesouro.Pendentes.All(a=>a.Resgate && a.Ponto==mapa.Inicio+V.UnitX*3) &&
            retomar.Tesouro.Pendentes.Select(a=>a.Item.Id).SequenceEqual(visitas.Tesouro.Pendentes.Select(a=>a.Item.Id)),
            "Migração de saque da planta 2");
        retomar.Sair();
        retomar.Iniciar(mapa);
        Exigir(retomar.Reveladas==3 && retomar.Tesouro.Aberto(9),"Reentrada");
        var guardiao=Cascardo.Invocar(mapa,2,grupo);
        var seiva=retomar.Tesouro.Pendentes.Single(a=>a.Item.Modelo==ModeloArma.Seiva.Chave);
        var livre=new Inventario();
        Exigir((retomar.Mortos&(1<<guardiao.Id))!=0 && retomar.Tesouro.Recolher(seiva,livre) &&
            !retomar.Tesouro.Recolher(seiva,livre),"Vitória persistente e coleta única");
        Exigir(retomar.Desafios.Estado==(Marco.Chave|Marco.Portao) && !retomar.Tesouro.Abrir(42,especial) &&
            retomar.Tesouro.Pendentes.Any(a=>a.Item.Id==premio.Item.Id),"Retomar sem duplicar relíquia");
        var pendentes=retomar.Tesouro.Pendentes.Select(a=>a.Item.Id).ToArray();
        retomar.Sair();
        var anterior=retomar.Capturar();
        retomar.Restaurar(new(-1,anterior.Visitas.Select(v=>v with {Versao=1}).ToArray()));
        Exigir(!retomar.Compativel(mapa.Entrada) && retomar.Ativa==-1,"Saída segura de planta antiga");
        retomar.NovaTentativa(mapa);
        retomar.Iniciar(mapa);
        Exigir(retomar.Tentativa==2 && retomar.Reveladas==1 && retomar.Mortos==0 &&
            retomar.Desafios.Estado==Marco.Nenhum && !retomar.Tesouro.Aberto(9),"Reinício isolado");
        guardiao.Receber(10000);
        Exigir(retomar.Vencer(guardiao,42,2) && !retomar.Vencer(guardiao,42,2),"Nova vitória única");
        (partida with {Ruinas=retomar.Capturar()}).Gravar(caminho,partida.Id);
        retomar.Restaurar(Partida.Ler(caminho)!.Ruinas);
        retomar.Iniciar(mapa);
        Exigir(retomar.Tentativa==2 && pendentes.SequenceEqual(retomar.Tesouro.Pendentes.Where(a=>a.Resgate).Select(a=>a.Item.Id))
            && retomar.Tesouro.Pendentes.Count==pendentes.Length+1,"Resgate preservado");
        foreach(float velocidade in new[]{Corpo.Caminhada,Corpo.Corrida})
        {
            var passo=new PassoDefensivo(false,velocidade);
            Exigir(Math.Abs(passo.Percurso(.001f)*1000-velocidade)<.1f &&
                Math.Abs((4-passo.Percurso(passo.Fim-.001f))*1000-velocidade)<.1f &&
                passo.Percurso(1)==4,"Rolamento contínuo");
        }
        partida.Gravar(caminho,partida.Id);
    }

    private static void ValidarPerfis(string legado)
    {
        string pasta=legado+".perfis";
        var original=File.ReadAllBytes(legado);
        try
        {
            Perfis.Importar(pasta,legado);
            string a=Directory.GetFiles(pasta,"*.perfil").Single();
            var perfil=Perfis.Conferir(a);
            var outro=perfil with {Id=Guid.NewGuid()};
            string b=Path.Combine(pasta,outro.Id.ToString("N")+".perfil");
            outro.Gravar(b,null);
            var intacto=File.ReadAllBytes(b);
            (perfil with {Nome="Alterado"}).Gravar(a,perfil.Id);
            Perfis.Importar(pasta,legado);
            Exigir(Directory.GetFiles(pasta,"*.perfil").Length==2 && Perfis.Conferir(a).Nome=="Alterado","Importação única");
            File.WriteAllText(a,"{");
            try {Perfis.Conferir(a);throw new Exception("Corrupção ignorada");}
            catch(InvalidDataException){}
            Perfis.Recuperar(a);
            var volta=Perfis.Conferir(a);
            Exigir(volta.Nome==perfil.Nome && volta.Experiencia==perfil.Experiencia &&
                volta.Comercio?.Moedas==perfil.Comercio?.Moedas && volta.Itens!.SequenceEqual(perfil.Itens!) &&
                File.ReadAllBytes(b).SequenceEqual(intacto) && File.ReadAllBytes(legado).SequenceEqual(original),"Recuperação isolada");
            GD.Print("PASS J.1 perfis e recuperação");
            Exigir(MundoSalvo.Interpretar("0",out int zero) && zero==0 &&
                !MundoSalvo.Interpretar("",out _) && !MundoSalvo.Interpretar("2147483648",out _),"Semente inteira");
            var destino=new MundoSalvo(Guid.NewGuid(),42,Partida.VersaoGerador);
            // As amostras de migração usam geradores anteriores. Simular a gravação após a retomada.
            volta=volta with {Gerador=Partida.VersaoGerador};
            volta.Gravar(a,perfil.Id);
            (outro with {Gerador=Partida.VersaoGerador}).Gravar(b,outro.Id);
            var marco=new PinMapa(Guid.NewGuid(),400,700,"Origem");
            volta=volta with {Mapa=volta.Mapa! with {Pins=[marco]},Saques=new(0,[0],[]),
                Comercio=new(30,[new Banca($"{volta.Semente}/teste",[])]),
                Ruinas=new(-1,[new Visita(0,Ruinas.Versao,1,new(0,[],[]))])};
            var vilaA=new Povoado(new TerrenoContinental(42),42);
            var vilaB=new Povoado(new TerrenoContinental(42),42);
            Exigir(vilaA.Nome==vilaB.Nome && vilaA.Ponto(0,0)==vilaB.Ponto(0,0) &&
                vilaA.Ruinas.SequenceEqual(vilaB.Ruinas),"Vila e ruínas da seed 42");
            var viagem=volta.Viajar(destino);
            Exigir(viagem.Mapa!.Pins.Length==0 && viagem.Saques!.Abertos.Length==0 &&
                viagem.Comercio!.Bancas.Length==0 && viagem.Ruinas!.Visitas.Length==0,"Novo mundo sem progresso local");
            Exigir(viagem.Posicao==destino.ValidarInicio() && viagem.Mundo!=volta.Mundo,"Recriar geografia");
            viagem.Gravar(a,perfil.Id);
            var lida=Perfis.Conferir(a);
            Exigir(lida.Mundo==destino && lida.Itens!.SequenceEqual(volta.Itens!) &&
                lida.KitRecebido==volta.KitRecebido && lida.Comercio?.Moedas==volta.Comercio?.Moedas,"Viagem sem duplicação");
            var segunda=lida.Viajar(new MundoSalvo(Guid.NewGuid(),0,Partida.VersaoGerador));
            segunda.Gravar(a,perfil.Id);
            var retorno=Perfis.Conferir(a).Viajar(volta.Mundo);
            retorno.Gravar(a,perfil.Id);
            var final=Perfis.Conferir(a);
            Exigir(final.Mundo==volta.Mundo && final.Posicao==volta.Posicao && final.Viagens!.Outros.Length==2 &&
                final.Mapa!.Pins.Single()==marco && final.Ruinas!.Visitas.Single().Entrada==0 &&
                final.Comercio!.Bancas.Length==1 && final.Saques!.Abertos.Single()==0 &&
                final.Itens!.SequenceEqual(volta.Itens!) && final.Mapa!.Visitado.SequenceEqual(volta.Mapa!.Visitado),"Ida e volta");
            var visita=Perfis.Conferir(b).Viajar(destino);
            visita.Gravar(b,outro.Id);
            Exigir(Perfis.Conferir(b).Mundo==destino && Perfis.Conferir(a).Mundo==volta.Mundo,"Mundo compartilhado");
            GD.Print("PASS J.2 viagens e isolamento");
        }
        finally
        {
            if(Directory.Exists(pasta))
            {
                foreach(var arquivo in Directory.GetFiles(pasta))File.Delete(arquivo);
                Directory.Delete(pasta);
            }
        }
    }

    private static void ValidarCompanheiros(Partida p,string caminho)
    {
        var anterior=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        anterior["Formato"]=16;
        anterior.Remove("Pedido");
        anterior.Remove("Vinculos");
        File.WriteAllText(caminho,anterior.ToJsonString());
        var origem=Partida.Ler(caminho)!;
        Exigir(origem.Pet!=null && origem.Vinculos==default && origem.Vinculos.Alternar()==default,"Brumelo v16");
        var mundo=new Cubetuzas.Voxels.Secoes();
        mundo.Adicionar(new(0,0,0),g=>{
            for(int x=0;x<32;x++)
            for(int y=0;y<32;y++)
            {
                g[x,y,1]=1;
                if(x==14)g[x,y,2]=g[x,y,3]=g[x,y,4]=1;
            }
        });
        V jogador=new(6.5f,6.5f,2);
        var lua=Brumelo.Atrair(mundo,jogador,V.UnitX)!;
        var inv=new Inventario();
        inv.Restaurar(origem);
        var fonte=new Fonte(5,4,3,Recurso.Erva);
        Exigir(inv.Colher(fonte) && !lua.Alimentar(jogador,inv),"Não alimentar à distância");
        var perto=lua.Posicao-V.UnitX*2;
        Exigir(lua.Alimentar(perto,inv) && !lua.Alimentar(perto,inv) &&
            inv.Quantidade(Recurso.Erva)==p.Ervas,"Consumo único de erva");
        V destino=new(17.5f,6.5f,2);
        for(int i=0;i<200;i++)
        {
            lua.Avancar(destino,1f/60);
            Exigir(lua.Posicao.X<14,"Parede sólida");
            lua.Reagrupar(destino);
            if(lua.Posicao.X>15)break;
        }
        Exigir(lua.Posicao.X>15 && Brumelo.Livre(mundo,lua.Posicao),"Reagrupar em piso seco");
        var dupla=new Companheiros(EspeciePet.Luneco,true,0,0).Avancar(145).Alternar().Avancar(46).Alternar();
        Exigir(dupla.Nivel==2 && dupla.TrilhaBrumelo==46 && dupla.Avancar(900).Nivel==5,"Trilhas independentes");
        (p with {Vinculos=dupla,Colhidas=inv.Fontes}).Gravar(caminho,p.Id);
        var volta=Partida.Ler(caminho)!;
        Exigir(volta.Vinculos==dupla && volta.Pet==origem.Pet,"Retomada dos vínculos");
        var legado17=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        legado17.Remove("Pedido");
        legado17["Formato"]=17;
        File.WriteAllText(caminho,legado17.ToJsonString());
        var vila=Partida.Ler(caminho)!;
        inv.Restaurar(vila);
        inv.AceitarVisita();
        int inicial=inv.Moedas;
        Exigir(!inv.ConcluirVisita(false) && inv.Moedas==inicial,"Companheiro em reserva");
        (volta with {FalouComNara=true,Pedido=inv.Pedido}).Gravar(caminho,p.Id);
        inv.Restaurar(Partida.Ler(caminho)!);
        var ativo=dupla.Alternar();
        Exigir(inv.ConcluirVisita(ativo.Ativo==EspeciePet.Brumelo),"Pedido retomado");
        var vendedor=Habitante.Identidade(new Relevo(p.Semente),p.Semente,405,694,0,9,"Vila Cedro",Oficio.Carpintaria);
        var arco=inv.Estoque(vendedor)[0];
        inv.Negociar(vendedor,arco.Id,true);
        (volta with {FalouComNara=true,Pedido=inv.Pedido,Vinculos=ativo,
            Itens=inv.CapturarItens(),Comercio=inv.CapturarEconomia()}).Gravar(caminho,p.Id);
        var fim=Partida.Ler(caminho)!;
        inv.Restaurar(fim);
        inv.AceitarVisita();
        Exigir(fim.Vinculos==ativo && fim.Pet==p.Pet && !inv.ConcluirVisita(true) &&
            inv.Pecas.Count(i=>i.Id==arco.Id)==1 && inv.Moedas==inicial+Inventario.PremioVisita-Inventario.Preco(arco),
            "Entrega única e compra com pet");
        GD.Print("PASS I.6 v17, missão, recompensa única, compra e companheiro");
        p.Gravar(caminho,p.Id);
        GD.Print("PASS I.5 migração v16, domesticação, parede, troca, níveis e retomada");
    }

    private static void ValidarComercio(Partida p,string caminho)
    {
        var antigo=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        antigo.Remove("Pedido");
        antigo.Remove("Vinculos");
        antigo.Remove("Comercio");
        antigo["Formato"]=15;
        File.WriteAllText(caminho,antigo.ToJsonString());
        var inv=new Inventario();
        inv.Restaurar(Partida.Ler(caminho)!);
        var f=Habitante.Identidade(new Relevo(p.Semente),p.Semente,405,694,0,9,"Vila Cedro",Oficio.Carpintaria);
        var item=inv.Estoque(f)[0];
        int valor=Inventario.Preco(item);
        var antes=inv.CapturarItens();
        var teste=inv.SimularEquipamento(item,LocalItem.Principal,out string falha);
        Exigir(falha=="" && teste.Em(LocalItem.Principal)?.Id==item.Id &&
            inv.Pecas.Select(i=>i.Id).SequenceEqual(antes.Select(i=>i.Id)) &&
            inv.Moedas==Inventario.SaldoInicial && inv.Estoque(f).Contains(item),"Prévia comercial isolada");
        inv.Negociar(f,item.Id,true);
        inv.Negociar(f,item.Id,true);
        Exigir(inv.Moedas==Inventario.SaldoInicial-valor && inv.Pecas.Count(i=>i.Id==item.Id)==1,"Compra única");
        inv.Negociar(f,item.Id,false);
        inv.Negociar(f,item.Id,false);
        var dados=p with {Comercio=inv.CapturarEconomia(),Itens=inv.CapturarItens()};
        dados.Gravar(caminho,p.Id);
        inv.Restaurar(Partida.Ler(caminho)!);
        Exigir(inv.Moedas==Inventario.SaldoInicial-valor/2 && inv.Estoque(f).Count(i=>i.Id==item.Id)==1,"Venda persistida");
        inv.Negociar(f,item.Id,true);
        (dados with {Comercio=inv.CapturarEconomia(),Itens=inv.CapturarItens()}).Gravar(caminho,p.Id);
        inv.Restaurar(Partida.Ler(caminho)!);
        Exigir(inv.Pecas.Single(i=>i.Id==item.Id).Celula!=null && inv.Estoque(f).All(i=>i.Id!=item.Id),"Recompra");
        var outro=inv.Estoque(f)[0];
        while(inv.GuardarSaque(item with {Id=Guid.NewGuid()})){}
        int saldo=inv.Moedas;
        Exigir(inv.SimularEquipamento(outro,LocalItem.Principal,out falha)==inv &&
            falha!="","Limite da prévia comercial");
        inv.Negociar(f,outro.Id,true);
        Exigir(saldo>=Inventario.Preco(outro) && inv.Moedas==saldo && inv.Estoque(f).Contains(outro),"Sem espaço");
        inv.Restaurar(dados with {Comercio=dados.Comercio! with {Moedas=0}});
        inv.Negociar(f,item.Id,true);
        Exigir(inv.Moedas==0 && inv.Estoque(f).Any(i=>i.Id==item.Id),"Sem saldo");
        inv.Restaurar(dados);
        var vida=new Vida(100);
        vida.Restaurar(40);
        var limites=Atributos.Calcular(null,1,default);
        var energia=new Recursos();
        energia.Restaurar(limites);
        saldo=inv.Moedas;
        inv.Descansar(true,vida,energia,limites);
        inv.Descansar(true,vida,energia,limites);
        Exigir(vida.Atual==100 && inv.Moedas==saldo-Inventario.Pernoite,"Descanso sem cobrança repetida");
        p.Gravar(caminho,p.Id);
        GD.Print("PASS I.4 v15 para v18, estoque, saldo, lotação, recompra, identidade e descanso");
    }

    private static void ValidarEstilos(Partida baseSalva,string caminho)
    {
        var exemplo=Aparencia.Inicial(4,EstiloVisual.Feminino);
        foreach(var especie in Enum.GetValues<Especie>())
        {
            var ficha=exemplo with {Especie=especie};
            Exigir(ficha.PaletaComum && ficha.Cores==exemplo.Cores,"Cores ao trocar de espécie");
        }
        Exigir(Aparencia.Modelos[4].Visual.Cores==Aparencia.Paletas[Especie.Brumor],"Paleta anterior");
        foreach(var corte in Enum.GetValues<Corte>().Where(c=>c!=Corte.Raspado))
        {
            (exemplo with {Corte=corte}).Montar().Criar(conferir:(g,cores)=>{
                var pele=g[32,22,30];
                foreach(int x in new[]{19,44})
                {
                    for(int y=27;y<=39;y++)
                        Exigir(g[x,y,36]!=0 && g[x,y,36]!=pele,$"Lateral Brumor {corte} {x} {y}");
                    Exigir(g[x,22,38]!=0 && g[x,22,38]!=pele && g[x,38,32]!=0 && g[x,38,32]!=pele,$"Têmpora e nuca {corte}");
                }
            },verificarRegiao:true).Free();
        }
        var legado=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        legado.Remove("Pedido");
        legado.Remove("Vinculos");
        legado.Remove("Comercio");
        legado["Formato"]=14;
        legado["Visual"]!.AsObject().Remove("Estilo");
        File.WriteAllText(caminho,legado.ToJsonString());
        var antiga=Partida.Ler(caminho)!;
        Exigir(antiga.Visual==baseSalva.Visual,"Estilo anterior à v15");
        foreach(var estilo in Enum.GetValues<EstiloVisual>())
        foreach(int indice in new[]{0,1,4})
        {
            var visual=Aparencia.Inicial(indice,estilo);
            var partida=baseSalva with {Visual=visual};
            partida.Gravar(caminho,baseSalva.Id);
            var lida=Partida.Ler(caminho)!;
            Exigir(lida.Formato==Partida.Versao && lida.Visual==visual && lida.Classe==baseSalva.Classe &&
                lida.Equipado==baseSalva.Equipado,"Retomada de estilo");
            var avatar=new Avatar(visual:lida.Visual!.Montar());
            try
            {
                ModeloArma.Catalogo.First(a=>a.Dupla).Vestir(avatar);
                avatar.TrocarTraje(default(Traje) with {Cabeca=EstiloArmadura.Pesado});
                avatar.TrocarTraje(default);
            }
            finally {avatar.Raiz.Free();}
        }
        var editada=baseSalva.Visual! with {Estilo=EstiloVisual.Feminino,Corte=Corte.RaboAlto,
            Barba=BarbaVisual.Cheia,Corpo=CorpoVisual.Esbelto};
        (baseSalva with {Visual=editada}).Gravar(caminho,baseSalva.Id);
        Exigir(Partida.Ler(caminho)!.Visual==editada,"Peças manuais persistidas");
        bool rejeitou=false;
        try{(baseSalva with {Visual=editada with {Estilo=(EstiloVisual)99}}).Gravar(caminho,baseSalva.Id);}
        catch(InvalidDataException){rejeitou=true;}
        Exigir(rejeitou,"Estilo inválido");
        baseSalva.Gravar(caminho,baseSalva.Id);
        GD.Print("PASS I.3.2 v14 para v18, três espécies, dois estilos, elmos e duas mãos");
    }

    private static void ValidarGaleria()
    {
        var cena=GD.Load<PackedScene>("res://Galeria.tscn");
        int[] tamanhos=[2,3,2,3,1,1];
        for(int abertura=0;abertura<2;abertura++)
        {
            var galeria=cena.Instantiate<Galeria>();
            try
            {
                Exigir(galeria.GetChildCount(true)==0,"Galeria sem cópias gravadas");
                for(int i=0;i<7;i++)
                {
                    galeria.Comparar=abertura==0?Math.Min(i,5):2;
                    galeria.Morador=i;
                    galeria.Elmo=i%5;
                    galeria.Armadura=i%5;
                    var grupo=new Node3D();
                    try
                    {
                        galeria.Montar(grupo);
                        Exigir(grupo.GetChildCount()==tamanhos[galeria.Comparar],"Quantidade na galeria");
                        foreach(Node3D modelo in grupo.GetChildren())
                            Exigir(modelo.Owner==null && Mathf.IsEqualApprox(modelo.Scale.X,Escalas.PorteD),"Escala e propriedade");
                    }
                    finally { grupo.Free(); }
                }
            }
            finally { galeria.Free(); }
        }
        GD.Print("PASS I.3.3 cena, seis modos, sete moradores e escala");
    }

    private static void ValidarHabitantes(Povoado vila,Povoado recarregado)
    {
        var tela=new Rect2(0,0,800,600);
        var ancora=new Vector2(400,300);
        var tamanho=new Vector2(181,36);
        var a=Terreno.EncaixarNome(ancora,tamanho,tela,[])!.Value;
        var b=Terreno.EncaixarNome(ancora,tamanho,tela,[a])!.Value;
        Exigir(a.Position==a.Position.Round() && b.End.Y<=a.Position.Y-5 &&
            Terreno.EncaixarNome(ancora,tamanho,tela,[a,b])==null &&
            Terreno.EncaixarNome(new Vector2(5,300),tamanho,tela,[])==null,"Encaixe das placas");
        Exigir(Terreno.FonteNpc(0)==24 && Terreno.FonteNpc(5)==20 &&
            Terreno.FonteNpc(10)==18 && Terreno.FonteNpc(16)==16,"Escalas dos nomes");
        GD.Print("PASS I.3.1.1 placas, limites e escalas");
        var pessoas=Habitante.Gerar(vila,42).ToArray();
        var fichas=pessoas.Select(h=>h.Ficha).ToArray();
        Exigir(fichas.Single(f=>f.Lugar==vila.Nome && f.Trabalho==Oficio.Carpintaria).Nome=="Nilo do Vale","Destino local");
        Exigir(pessoas.Length==vila.Edificios.Count+4 && fichas.Select(f=>f.Id).Distinct().Count()==pessoas.Length &&
            fichas.All(f=>f.Nome!="Nara") && fichas.SequenceEqual(Habitante.Gerar(recarregado,42).Select(h=>h.Ficha)),
            "Identidades dos habitantes");
        var lia=fichas.Single(f=>f.Nome=="Lia do Vale");
        ValidarGaleria();
        var nara=Terreno.VisualNara();
        Exigir(nara.Penteado==PenteadoLocal.Original && nara.Visual==
            new Aparencia(Especie.Vareli,CorpoVisual.Regular,Corte.Coque,BarbaVisual.Nenhuma,2,4,1,RoupaVisual.Faixa)
            && !nara.Mochila,"Nara preservada");
        var moradoras=fichas.Where(f=>f.Perfil==PerfilLocal.Feminino).ToArray();
        Exigir(moradoras.All(f=>f.Visual.Barba==BarbaVisual.Nenhuma && f.Visual.Corte!=Corte.Raspado)
            && moradoras.Select(f=>f.Visual.Especie).Distinct().Count()==3,"Perfis femininos");
        foreach(var f in moradoras.DistinctBy(f=>f.Penteado))
            f.Montar().Criar(verificarRegiao:true).Free();
        GD.Print($"PASS I.3.1 {moradoras.Length} moradoras, {moradoras.Select(f=>f.Penteado).Distinct().Count()} penteados, {lia.Nome} {lia.Id} {lia.Visual.Especie} {lia.Penteado}");
        Exigir(lia.Perfil==PerfilLocal.Feminino && lia.Visual is {Pele:2,Cabelo:0} &&
            lia.Penteado==PenteadoLocal.TrancaLateral,"Lia mantém espécie e cores");
        foreach(var h in pessoas)
        {
            _=h.Ficha.Montar();
            bool dentro=false,fora=false;
            for(int i=0;i<720;i++)
            {
                var p=h.Posicao;
                int x=(int)p.X,y=(int)p.Y;
                var coluna=vila.Blocos(x,y);
                Exigir(vila.Amostrar(x,y).Topo+1==p.Z && (coluna==null ||
                    !coluna.Keys.Any(z=>z>=p.Z && z<p.Z+2)), $"Trajeto de {h.Ficha.Nome} em {p}");
                dentro|=p==h.Caminho[0];
                fora|=p==h.Caminho[3];
                h.Avancar(.1f);
            }
            Exigir(dentro && fora,"Rotina completa");
            var antes=h.Posicao;
            string primeira=h.Conversar(false,false);
            h.Avancar(1);
            Exigir(h.Posicao==antes && h.Conversar(true,false)!=primeira,"Conversa contextual");
        }
        GD.Print($"PASS I.3 {pessoas.Length} habitantes, trajetos e diálogos");
    }

    private static void ValidarArquitetura(Povoado vila)
    {
        foreach(var lugar in vila.Nucleos.Skip(1))
        {
            var predios=vila.Edificios.Where(e=>e.Nucleo==lugar.Nome).ToArray();
            if(lugar.Casas>2)
            {
                var fileiras=predios.Select(e=>e.Porta.Y).Distinct().Order().ToArray();
                int largura=predios.Max(e=>e.Porta.X)-predios.Min(e=>e.Porta.X);
                Exigir(largura==22 && fileiras[1]-fileiras[0]>=12,"Folga das fachadas na seed 42");
                GD.Print($"PASS {lugar.Nome} fachadas={largura} passo={fileiras[1]-fileiras[0]}");
            }
            Exigir(predios.Length==lugar.Casas && predios.Select(e=>e.Uso).Distinct().Count()==
                (lugar.Casas==2?1:4),"Distribuição dos prédios");
            foreach(var e in predios)
            {
                for(int passo=-Math.Abs(e.Porta.X-lugar.Centro.X);passo<=4;passo++)
                {
                    int x=e.Porta.X+passo*e.Lado;
                    var parede=vila.Blocos(x,e.Porta.Y);
                    Exigir(vila.Amostrar(x,e.Porta.Y).Topo==e.Piso &&
                        (parede==null || !parede.Keys.Any(z=>z>e.Piso && z<=e.Piso+2)),
                        $"Acesso {e.Nucleo} {e.Uso} {passo}");
                }
                var frente=vila.Blocos(e.Porta.X,e.Porta.Y)!;
                Exigir(Povoado.FaixasLod(frente).First().Base==e.Piso+5,"Verga em LOD");
                Exigir(vila.TelhadosLod().Any(t=>t.Tipo=="Roof_Ridge" &&
                    (int)t.Posicao.Y==e.Porta.Y && Math.Abs(t.Posicao.X-e.Porta.X)<2),"Cumeeira");
            }
        }
        foreach(string nome in new[]{"Toldo_01","Toldo_02","Caneca_01","Tonel_01","Frutas_01","Fonte_01","Bigorna_01","Forja_01"})
            Exigir(GD.Load<ArrayMesh>($"res://Assets/Architecture/{nome}.vox")?.GetSurfaceCount()>0,nome);
        GD.Print($"PASS I.2 {vila.Edificios.Count} acessos, cumeeiras, vergas e 8 módulos");
    }

    private void ValidarMapa(Partida partida,string caminho,TerrenoContinental mundo,Povoado vila)
    {
        partida.Gravar(caminho,partida.Id);
        var legado=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        legado["Gerador"]=6;
        File.WriteAllText(caminho,legado.ToJsonString());
        Exigir(Partida.Ler(caminho)!.Gerador==6,"Leitura antes de ampliar vilas");
        legado["Gerador"]=5;
        File.WriteAllText(caminho,legado.ToJsonString());
        Exigir(Partida.Ler(caminho)!.Gerador==5,"Leitura do gerador I.1");
        legado["Gerador"]=4;
        File.WriteAllText(caminho,legado.ToJsonString());
        Exigir(Partida.Ler(caminho)!.Gerador==4,"Leitura do continente anterior");
        legado.Remove("Pedido");
        legado.Remove("Vinculos");
        legado.Remove("Comercio");
        legado["Formato"]=11;
        legado["Gerador"]=3;
        legado.Remove("Mapa");
        legado.Remove("Ruinas");
        File.WriteAllText(caminho,legado.ToJsonString());
        Exigir(Partida.Ler(caminho)!.Mapa==null,"Migração v11");
        var carta=new Cartografia();
        var inicio=new V(mundo.Inicio.X+.5f,mundo.Inicio.Y+.5f,0);
        carta.Visitar(inicio,vila.Ruinas);
        var pin=new PinMapa(Guid.NewGuid(),1,2,"Destino");
        carta.Marcar(pin);
        pin=pin with {X=100,Y=80,Nome="Bosque"};
        carta.Marcar(pin);
        ValidarArquitetura(vila);
        var repetida=new Povoado(mundo,42);
        ValidarHabitantes(vila,repetida);
        Exigir(vila.Edificios.SequenceEqual(repetida.Edificios),"Mesmas funções por seed");
        Exigir(vila.Nucleos[0].Nome=="Vila Cedro" && vila.Nucleos[0].Centro==(397,702) &&
            vila.Estradas.Any(e=>e.Eixo.Any(p=>vila.Amostrar(p.X,p.Y).Agua>=0)),"Cedro e travessias");
        Exigir(vila.Ruinas.Count>0 && vila.Ruinas.SequenceEqual(repetida.Ruinas),"Seed das ruínas");
        GD.Print($"I.1 {string.Join(", ",vila.Nucleos.Select(n=>n.Nome+" "+n.Centro))} pontes em {vila.Estradas.Sum(e=>e.Ponte.Count(p=>p))} células");
        Exigir(vila.Nucleos.SequenceEqual(repetida.Nucleos) && vila.Nucleos.Select(n=>n.Tipo).Distinct().Count()==3 &&
            vila.Estradas.Count==vila.Nucleos.Count-1,"Rede continental");
        for(int k=0;k<vila.Estradas.Count;k++)
        {
            var via=vila.Estradas[k];
            Exigir(via.Eixo.SequenceEqual(repetida.Estradas[k].Eixo),"Rota repetível");
            for(int i=0;i<via.Eixo.Length;i++)
            {
                var (x,y)=via.Eixo[i];
                var c=vila.Amostrar(x,y);
                int h=via.Alturas[i];
                Exigir((i==0 || Math.Abs(h-via.Alturas[i-1])<=1) &&
                    (c.Topo==h || c.Agua>=0 && h>c.Agua && vila.Blocos(x,y)!.ContainsKey(h)),$"Acesso de estrada {k} passo {i}/{via.Eixo.Length} ({x},{y}) piso {c.Topo} esperado {h}");
            }
        }
        foreach(var r in vila.Ruinas)
        {
            for(int y=r.Y-9;y<r.Y;y++)
            {
                var c=vila.Amostrar(r.X,y);
                Exigir(c.Agua<0 && Math.Abs(c.Topo-vila.Amostrar(r.X,y+1).Topo)<=1 &&
                    vila.Blocos(r.X,y)?.Keys.Any(z=>z<=c.Topo+3)!=true && vila.Reservado(r.X,y),"Caminho seco e livre");
            }
            Exigir(vila.Blocos(r.X,r.Y+1)!.ContainsKey(r.Piso+1),"Portão");
        }
        var perto=vila.Ruinas.MinBy(r=>V.DistanceSquared(inicio,r.Frente))!;
        GD.Print($"H1 seed 42 · {vila.Ruinas.Count} entradas · {perto.Nome} deslocamento {perto.Frente.X-inicio.X}, {perto.Frente.Y-inicio.Y}");
        var antes=carta.Capturar();
        using var imagem=MapaAventura.TerrenoBase(vila);
        var mapa=new MapaAventura{Fechar=()=>{}};
        mapa.Iniciar(imagem,carta,vila,_=>1,new Vector2(inicio.X,inicio.Y),0);
        AddChild(mapa);
        var ponto=new Vector2(839,62);
        Exigir(mapa.Mundo(mapa.Tela(ponto)).DistanceTo(ponto)<.01f,"Projeção do mapa");
        mapa.Alternar();
        Exigir(mapa.Completo && carta.Capturar().Visitado.SequenceEqual(antes.Visitado) &&
            !carta.Descoberta(perto.Id),"Completo não descobre");
        mapa.Alternar();
        mapa.Free();
        Exigir(carta.Visitar(perto.Frente,vila.Ruinas)==perto && carta.Visitar(perto.Frente,vila.Ruinas)==null,"Descoberta única");
        (partida with {Mapa=carta.Capturar()}).Gravar(caminho,partida.Id);
        var salva=Partida.Ler(caminho)!;
        var volta=new Cartografia();
        volta.Restaurar(salva.Mapa);
        Exigir(volta.Descoberta(perto.Id) && volta.Pins.Single()==pin &&
            volta.Capturar().Visitado.SequenceEqual(carta.Capturar().Visitado) &&
            !new Cartografia().Descoberta(perto.Id),"Retomada do mapa");
        volta.Apagar(pin.Id);
        Exigir(volta.Pins.Count==0 && carta.Pins.Count==1,"Apagar PIN sem alterar origem");
        partida.Gravar(caminho,partida.Id);
    }

    private void ValidarSaque(Partida partida,string caminho)
    {
        partida.Gravar(caminho,partida.Id);
        var json=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        json.Remove("Pedido");
        json.Remove("Vinculos");
        json.Remove("Comercio");
        json["Formato"]=10;
        json.Remove("Saques");
        json.Remove("Mapa");
        json.Remove("Ruinas");
        File.WriteAllText(caminho,json.ToJsonString());
        var antiga=Partida.Ler(caminho)!;
        Exigir(antiga.Saques==null,"Legado sem baús");
        var saque=new Saque();
        var continente=new TerrenoContinental(42);
        var vila=new Povoado(continente,42);
        ValidarMapa(partida,caminho,continente,vila);
        var inicio=new System.Numerics.Vector2(continente.Inicio.X,continente.Inicio.Y);
        int x=(int)inicio.X/32,y=(int)inicio.Y/32,setor=x+y*Bandos.Setores;
        var mundo=new Cubetuzas.Voxels.Secoes();
        var floresta=new Floresta(42,continente:continente){Vila=vila};
        var partes=Fluxo.GerarFonte(new(x,y),0,42,Terreno.Cores,vila,floresta).Partes;
        foreach(var parte in partes)mundo.Instalar(parte.Chave,parte.Grade);
        var bau=Saque.Planejar(42,setor,vila,mundo,inicio)??throw new InvalidOperationException("Sem baú inicial 42");
        foreach(var parte in partes)mundo.Remover(parte.Chave);
        foreach(var parte in partes)mundo.Instalar(parte.Chave,parte.Grade);
        Exigir(Saque.Planejar(42,setor,vila,mundo,inicio)==bau,"Posição após recarga");
        GD.Print($"Baú 42 relativo ao início: {bau.Ponto.X-inicio.X}, {bau.Ponto.Y-inicio.Y}");
        Exigir(saque.Abrir(42,bau) && !saque.Abrir(42,bau),"Uma abertura");
        var id=saque.Pendentes.Single().Item.Id;
        var h=new Cascardo(bau.Ponto,V.UnitX){Id=3,Nivel=2};
        var prazos=new Dictionary<int,double>();
        for(int i=0;i<20;i++)
        {
            h.Receber(Cascardo.Maxima);
            if(Progressao.PremioDerrota(h,prazos,200*i)>0)saque.Derrota(42,h,2);
            Exigir(Progressao.PremioDerrota(h,prazos,200*i)==0,"Evento repetido");
            prazos.Remove(h.Id);
            h.Repor(Cascardo.Maxima,V.Zero);
        }
        Exigir(saque.Pendentes.Count is >1 and <21 && saque.Pendentes.Skip(1).All(a=>a.Item.Nivel==2),"Nível e chance");
        (antiga with {Saques=saque.Capturar()}).Gravar(caminho,antiga.Id);
        var volta=Partida.Ler(caminho)!;
        var retomado=new Saque();
        retomado.Restaurar(volta.Saques);
        var achado=retomado.Pendentes[0];
        Exigir(!retomado.Abrir(42,bau) && achado.Item.Id==id && achado.Item.Nivel==bau.Nivel,"Baú retomado");
        var cheia=new Inventario();
        for(int i=0;i<Inventario.Capacidade;i++)cheia.GuardarSaque(achado.Item with {Id=Guid.NewGuid()});
        Exigir(!retomado.Recolher(achado,cheia),"Mochila cheia");
        var inv=new Inventario();
        inv.Restaurar(volta);
        foreach(var a in retomado.Pendentes.ToArray())
            Exigir(retomado.Recolher(a,inv) && !retomado.Recolher(a,inv),"Coleta única");
        (volta with {Saques=retomado.Capturar(),Itens=inv.CapturarItens()}).Gravar(caminho,volta.Id);
        var fim=Partida.Ler(caminho)!;
        Exigir(fim.Saques is {Pendentes.Length:0,Derrotas:20} && fim.Saques.Abertos.Contains(setor) &&
            fim.Itens!.Count(i=>i.Id==id)==1,"Persistência após coleta");
        partida.Gravar(caminho,partida.Id);
    }

    private void ValidarTrajes(Partida referencia,string caminho)
    {
        var json=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        json.Remove("Pedido");
        json.Remove("Vinculos");
        json.Remove("Comercio");
        json["Formato"]=9;
        json.Remove("KitArmaduras");
        json.Remove("OcultarElmo");
        json.Remove("Saques");
        json.Remove("Mapa");
        json.Remove("Ruinas");
        File.WriteAllText(caminho,json.ToJsonString());
        var antiga=Partida.Ler(caminho)!;
        var bolsa=new Inventario();
        bolsa.Restaurar(antiga);
        Exigir(bolsa.ReceberArmaduras()=="" && bolsa.ReceberArmaduras()!="","Kit de armaduras único");
        var ficha=Atributos.Calcular(antiga.Classe,3,antiga.Investidos);
        var vida=new Vida(ficha.VidaMaxima);
        vida.Ferir(23);
        float hp=vida.Atual;
        var reserva=new Recursos();
        reserva.Restaurar(ficha);
        reserva.Tentar(20,30,()=>true);
        var inicio=reserva.Estado;
        void Trocar(Exemplar p,LocalItem slot)
        {
            Exigir(bolsa.Mover(p.Id,slot)=="","Troca "+p.Modelo);
            var efetivo=bolsa.ComTraje(ficha);
            vida.AjustarMaxima(efetivo.VidaMaxima,true);
            reserva.Ajustar(efetivo,true);
            Exigir(vida.Atual==hp && reserva.Estado==inicio,"Saldo gratuito na troca");
        }
        var aneis=bolsa.Pecas.Where(i=>i.Modelo=="anel.teste").ToArray();
        foreach(var p in aneis.Where(i=>i.Local!=LocalItem.Mochila))Trocar(p,LocalItem.Mochila);
        Trocar(aneis[0],LocalItem.Anel1);
        Trocar(aneis[1],LocalItem.Anel2);
        Trocar(bolsa.Pecas.Single(p=>p.Modelo=="colar.aurora"),LocalItem.Colar);
        var acessorios=bolsa.ComTraje(ficha);
        Exigir(acessorios.Valores.Forca==ficha.Valores.Forca+aneis.Sum(i=>(int)i.Bonus[0].Valor) &&
            acessorios.Valores.Resistencia==ficha.Valores.Resistencia+3,"Anéis e colar");
        var trajes=new List<Traje>();
        foreach(var estilo in new[]{EstiloArmadura.Leve,EstiloArmadura.Medio,EstiloArmadura.Mistico,EstiloArmadura.Pesado})
        {
            var pecas=bolsa.Pecas.Where(i=>Inventario.Modelo(i).Estilo==estilo).ToArray();
            Exigir(pecas.Length==5,"Cinco peças por traje");
            foreach(var p in pecas)Trocar(p,Inventario.Modelo(p).Encaixe!.Value);
            trajes.Add(bolsa.Aparato);
            var efetivo=bolsa.ComTraje(ficha);
            Exigir(efetivo.Defesa==pecas.Sum(i=>Inventario.Modelo(i).Defesa) &&
                efetivo.DanoRecebido<acessorios.DanoRecebido,"Defesa do conjunto");
            if(estilo==EstiloArmadura.Mistico)Exigir(efetivo.ManaMaxima>ficha.ManaMaxima,"Mana do Lume");
        }
        var completa=bolsa.ComTraje(ficha);
        bolsa.OcultarElmo=true;
        Exigir(bolsa.Aparato.Cabeca==EstiloArmadura.Nenhum && bolsa.ComTraje(ficha)==completa,"Ocultar sem perder bônus");
        var salvo=antiga with {Itens=bolsa.CapturarItens(),KitArmaduras=true,OcultarElmo=true,
            VidaJogador=completa.VidaMaxima,Reservas=EstadoRecursos.Cheio(completa)};
        salvo.Gravar(caminho,referencia.Id);
        var volta=Partida.Ler(caminho)!;
        bolsa.Restaurar(volta);
        Exigir(volta.Formato==Partida.Versao && bolsa.OcultarElmo && bolsa.KitArmaduras && bolsa.ComTraje(ficha)==completa &&
            volta.Pet==referencia.Pet && volta.Encontrou==referencia.Encontrou && volta.FalouComNara==referencia.FalouComNara &&
            volta.Investidos==referencia.Investidos && volta.VidaJogador==completa.VidaMaxima,"Retomada de traje");
        foreach(var p in bolsa.Pecas.Where(i=>i.Local!=LocalItem.Mochila && Inventario.Modelo(i).Categoria==null).ToArray())
            Trocar(p,LocalItem.Mochila);
        Exigir(bolsa.ComTraje(ficha)==ficha,"Retirar todos os bônus");
        foreach(var modelo in Aparencia.Modelos)
        {
            var a=new Avatar(visual:modelo.Visual.Montar());
            var baseD=new Avatar(visual:modelo.Visual.Montar());
            AddChild(a.Raiz);
            AddChild(baseD.Raiz);
            try
            {
                Equipamento.Inicial(Classe.Paladino).Vestir(a);
                Equipamento.Inicial(Classe.Paladino).Vestir(baseD);
                void Posar(Action<Avatar> aplicar)
                {
                    aplicar(a);
                    aplicar(baseD);
                    foreach(var osso in Enum.GetValues<Osso>())
                        Exigir(a[osso].GlobalTransform.IsEqualApprox(baseD[osso].GlobalTransform),"Pose "+osso);
                    Exigir(a.Raiz.GlobalTransform.IsEqualApprox(baseD.Raiz.GlobalTransform) &&
                        a.EmpunhaduraD.GlobalTransform.IsEqualApprox(baseD.EmpunhaduraD.GlobalTransform) &&
                        a.EmpunhaduraE.GlobalTransform.IsEqualApprox(baseD.EmpunhaduraE.GlobalTransform) && a.Escudo,"Porte e encaixes");
                }
                foreach(var traje in trajes)
                {
                    baseD.TempoCorte=a.TempoCorte=-1;
                    Posar(p=>p.Reiniciar(0));
                    a.TrocarTraje(traje);
                    Posar(p=>p.Reaplicar());
                    Posar(p=>p.Amostrar(.25f,true));
                    Posar(p=>p.Avancar(V.Zero,false,.1f,0,false,4));
                    Posar(p=>p.PosarEsquiva(new PassoDefensivo(false),.2f));
                    baseD.TempoCorte=a.TempoCorte=a.RitmoGolpe.Inicio;
                    Posar(p=>p.Reaplicar());
                    baseD.TempoCorte=a.TempoCorte=-1;
                    Posar(p=>p.Avancar(V.UnitX,true,.3f,0,true));
                }
                a.TrocarTraje(default);
                Posar(p=>p.Reiniciar(0));
            }
            finally {a.Raiz.Free(); baseD.Raiz.Free();}
        }
    }

    private static void ValidarArmas(Partida partida,string caminho)
    {
        var sorteio=new Random(39);
        foreach(var visual in ModeloArma.Catalogo)
        foreach(var raridade in Enum.GetValues<Raridade>())
        {
            var p=Armas.Criar(visual.Chave,20,raridade,0,sorteio);
            Acervo.Validar([p],true);
            Exigir(p.Bonus.Select(b=>b.Tipo).Distinct().Count()==(int)raridade &&
                !p.Bonus.Any(b=>b.Tipo==(visual.Classe==Classe.Mago?BonusItem.Forca:BonusItem.Inteligencia)),
                "Afixos "+visual.Nome);
            Exigir((Armas.Efeito(p)!=Lenda.Nenhuma)==(raridade==Raridade.Lendario),"Lenda exclusiva");
        }
        foreach(var classe in Enum.GetValues<Classe>())
        {
            var kit=Equipamento.Inicial(classe);
            var ativa=Armas.ClasseDe(null,kit.Direita,kit.Esquerda==ItemInicial.Escudo);
            Exigir(Armas.ClasseDe(Classe.Aventureiro,kit.Direita,kit.Esquerda==ItemInicial.Escudo)==ativa,
                "Repertório de teste "+classe);
            var energia=new Recursos();
            energia.Restaurar(Atributos.Calcular(null,1,default));
            var fluxo=new Habilidades();
            for(int i=0;i<3;i++)
            {
                var arte=Habilidade.Buscar(ativa,i);
                Exigir(ativa==classe && arte!=null && fluxo.Validar(arte,ativa,1,kit.Direita,true,energia,0,true,
                    kit.Esquerda==ItemInicial.Escudo)=="","Habilidade da mochila "+classe);
            }
        }
        Exigir(Armas.ClasseDe(null,null,false)==null && Armas.ClasseDe(Classe.Mago,ItemInicial.Espada,false)==Classe.Mago,
            "Classe persistente");
        var json=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        json.Remove("Pedido");
        json.Remove("Vinculos");
        json.Remove("Comercio");
        json["Formato"]=8;
        json.Remove("MostruarioArmas");
        json.Remove("KitArmaduras");
        json.Remove("OcultarElmo");
        json.Remove("Saques");
        json.Remove("Mapa");
        json.Remove("Ruinas");
        File.WriteAllText(caminho,json.ToJsonString());
        var v8=Partida.Ler(caminho)!;
        var inv=new Inventario();
        inv.Restaurar(v8);
        Exigir(inv.ReceberArmas()=="" && inv.ReceberArmas()!="","Entrega única");
        var comum=inv.Pecas.First(p=>p.Modelo=="espada.A" && p.Raridade==Raridade.Comum);
        var rara=inv.Pecas.First(p=>p.Modelo=="espada.A" && p.Raridade==Raridade.Raro);
        var lendaria=inv.Pecas.First(p=>p.Modelo=="espada.A" && p.Raridade==Raridade.Lendario);
        Exigir(inv.Mover(comum.Id,LocalItem.Principal)=="","Equipar comum");
        var inicial=inv.PerfilArmas;
        var previsto=inv.Prever(rara,LocalItem.Principal).PerfilArmas;
        Exigir(previsto.Potencia>inicial.Potencia && inv.PerfilArmas==inicial,"Comparação isolada");
        for(int i=0;i<10;i++)
        {
            Exigir(inv.Mover(rara.Id,LocalItem.Principal)=="" && inv.PerfilArmas==previsto,"Sem empilhar");
            Exigir(inv.Mover(comum.Id,LocalItem.Principal)=="" && inv.PerfilArmas==inicial,"Restaurar perfil");
        }
        Exigir(inv.Mover(comum.Id,LocalItem.Mochila)=="" && inv.PerfilArmas==Armas.Neutras,"Retirar bônus");
        Exigir(inv.Mover(lendaria.Id,LocalItem.Principal)=="","Equipar lendária");
        var dados=inv.PerfilArmas;
        float baseDano=6*dados.Potencia;
        var minimo=dados.Resolver(6,0,1);
        var maximo=dados.Resolver(6,1,1);
        var critico=dados.Resolver(6,.5f,0);
        var habilidade=dados.Resolver(6,.5f,0,false);
        Exigir(!minimo.Critico && !maximo.Critico && Math.Abs(minimo.Dano-baseDano*.92f)<.001f &&
            Math.Abs(maximo.Dano-baseDano*1.08f)<.001f && !dados.Resolver(6,.5f,dados.Chance).Critico,"Variação");
        Exigir(critico.Critico && critico.Efeito==Lenda.Gume && habilidade.Efeito==Lenda.Nenhuma &&
            Math.Abs(critico.Dano-habilidade.Dano*1.25f)<.001f &&
            Math.Abs(habilidade.Dano-baseDano*dados.Multiplicador)<.001f,"Gatilho do gume");
        var salvo=v8 with {Equipado=inv.Equipado,Itens=inv.CapturarItens(),MostruarioArmas=true};
        salvo.Gravar(caminho,partida.Id);
        var volta=Partida.Ler(caminho)!;
        inv.Restaurar(volta);
        Exigir(volta.Formato==Partida.Versao && inv.PerfilArmas==dados && inv.ReceberArmas()!="","Retomada do mostruário");
    }

    private static void ValidarMochila(Partida referencia,string caminho)
    {
        var livre=referencia with {Gerador=Partida.VersaoGerador,Classe=null,Visual=null,Nome="",Equipado=null,Itens=[],
            VidaJogador=80,Reservas=EstadoRecursos.Cheio(Atributos.Calcular(null,3,referencia.Investidos))};
        livre.Gravar(caminho,referencia.Id);
        var json=JsonNode.Parse(File.ReadAllText(caminho))!.AsObject();
        json.Remove("Pedido");
        json.Remove("Vinculos");
        json.Remove("Comercio");
        json["Formato"]=7;
        json.Remove("KitRecebido");
        json.Remove("MostruarioArmas");
        json.Remove("KitArmaduras");
        json.Remove("OcultarElmo");
        json.Remove("Saques");
        json.Remove("Mapa");
        json.Remove("Ruinas");
        File.WriteAllText(caminho,json.ToJsonString());
        var bolsa=new Inventario();
        bolsa.Restaurar(Partida.Ler(caminho)!);
        Exigir(bolsa.ReceberKit()=="" && bolsa.Pecas.Count==13 && bolsa.ReceberKit()!="","Kit único sem classe");
        Guid Id(string modelo)=>bolsa.Pecas.First(i=>i.Modelo==modelo).Id;
        void Mover(string modelo,LocalItem local,int? pos=null)
            =>Exigir(bolsa.Mover(Id(modelo),local,pos)=="","Mover "+modelo);
        Mover("espada.A",LocalItem.Principal);
        Mover("escudo.torre",LocalItem.Secundaria);
        var cheia=bolsa.CapturarItens().ToList();
        for(int i=0;i<Inventario.Capacidade;i++)
            if(!cheia.Any(p=>p.Celula==i))cheia.Add(new(Guid.NewGuid(),"espada.C",1,Raridade.Comum,[],LocalItem.Mochila,i));
        var teste=new Inventario();
        teste.Restaurar(livre with {Itens=cheia.ToArray(),Equipado=bolsa.Equipado});
        var original=teste.Pecas.ToArray();
        Exigir(teste.Mover(Id("espada.B"),LocalItem.Principal)!="" && teste.Pecas.SequenceEqual(original),
            "Mochila cheia mantém todo o conjunto");
        Mover("espada.B",LocalItem.Principal);
        Exigir(bolsa.ReservaSegunda && bolsa.Em(LocalItem.Secundaria)==null,"Reserva da segunda mão");
        Mover("espada.A",LocalItem.Principal);
        Mover("escudo.torre",LocalItem.Secundaria);
        Mover("adaga.agulhas",LocalItem.Principal);
        Exigir(bolsa.Equipado==Equipamento.Inicial(Classe.Ladino),"Par automático");
        Mover("adaga.agulhas",LocalItem.Mochila,27);
        Exigir(bolsa.Equipado==null && bolsa.Pecas.Any(p=>p.Celula==27),"Retirar par");
        var aneis=bolsa.Pecas.Where(i=>i.Modelo=="anel.teste").ToArray();
        Exigir(bolsa.Mover(aneis[0].Id,LocalItem.Anel1)=="" && bolsa.Mover(aneis[1].Id,LocalItem.Anel2)=="" &&
            bolsa.Mover(aneis[2].Id,LocalItem.Anel1)=="" && bolsa.Em(LocalItem.Anel2)?.Id==aneis[1].Id &&
            bolsa.Em(LocalItem.Anel1)?.Id==aneis[2].Id && !bolsa.Descartar(aneis[2].Id),"Escolha do anel");
        Mover("battleaxe.eclipse",LocalItem.Principal);
        Mover("arco.freixo",LocalItem.Mochila,26);
        Mover("cajado.prisma",LocalItem.Mochila,26);
        Exigir(bolsa.Descartar(aneis[0].Id),"Descarte de peça livre");
        var registro=livre with {Equipado=bolsa.Equipado,Itens=bolsa.CapturarItens(),KitRecebido=bolsa.KitRecebido};
        registro.Gravar(caminho,livre.Id);
        var volta=Partida.Ler(caminho)!;
        teste.Restaurar(volta);
        Exigir(volta.Formato==Partida.Versao && volta.Classe==null && teste.ReservaSegunda && teste.ReceberKit()!="" &&
            teste.Pecas.Select(p=>(p.Id,p.Local,p.Celula)).SequenceEqual(bolsa.Pecas.Select(p=>(p.Id,p.Local,p.Celula))),
            "Retomada sem classe, posições e kit");
        var figura=new Avatar();
        teste.Vestir(figura);
        Exigir(figura.Dupla && figura.Arma==ItemInicial.Machado && figura.ModeloTeste?.Chave=="battleaxe.eclipse",
            "Modelo retomado sem classe");
        figura.Raiz.Free();
        var invalida=teste.CapturarItens();
        invalida[Array.FindIndex(invalida,p=>p.Celula==27)]=invalida.First(p=>p.Celula==27) with {Celula=26};
        try{(volta with {Itens=invalida}).Gravar(caminho,volta.Id);}
        catch(InvalidDataException){return;}
        throw new InvalidOperationException("Duas peças na mesma célula");
    }

    private static void ValidarAcervo(Partida baseSalva,string caminho)
    {
        foreach(var classe in Enum.GetValues<Classe>())
        {
            var inicial=Equipamento.Inicial(classe);
            var inicio=new Inventario();
            Exigir(inicio.Iniciar(classe) && inicio.Moedas==Inventario.SaldoInicial && !inicio.Iniciar(classe),"Concessão única "+classe);
            var kit=inicio.CapturarItens();
            for(int slot=0;slot<3;slot++)
                Exigir(Habilidade.Buscar(classe,slot) is {} arte && arte.Grau(1)==1 &&
                    arte.Aceita(inicial.Direita,inicial.Esquerda==ItemInicial.Escudo),"Habilidade inicial "+classe);
            Exigir(Acervo.Validar(kit)==inicial && kit.Length==(inicial.Esquerda.HasValue?2:1),"Kit "+classe);
        }
        var semItens=new Inventario();
        semItens.Restaurar(baseSalva with {Itens=[],Equipado=null,KitRecebido=false,Comercio=new(0,[])});
        Exigir(!semItens.Iniciar(Classe.Aventureiro) && semItens.Moedas==0 && semItens.CapturarItens().Length==0,
            "Retomada sem reposição de itens ou moedas");
        GD.Print("PASS J.3 seis classes, 18 habilidades, kit único e retomada sem reposição");
        foreach(var visual in ModeloArma.Catalogo)
            Exigir(ModeloItem.Buscar(visual.Chave).Visual==visual,"Modelo "+visual.Chave);
        var par=baseSalva.Itens!;
        Exigir(par.Length==2 && par[0].Modelo==par[1].Modelo && par[0].Id!=par[1].Id,"Adagas independentes");
        var a=par[0] with {Nivel=3,Raridade=Raridade.Incomum,Bonus=[new(BonusItem.Forca,2)]};
        var b=par[1] with {Nivel=2,Raridade=Raridade.Incomum,Bonus=[new(BonusItem.Destreza,3)]};
        var grande=new Exemplar(Guid.NewGuid(),"espada.B",1,Raridade.Comum,[],LocalItem.Mochila,0);
        var salvo=baseSalva with {Itens=[a,b,grande],FalouComNara=true};
        for(int i=0;i<2;i++)
        {
            salvo.Gravar(caminho,salvo.Id);
            salvo=Partida.Ler(caminho)!;
            var bolsa=new Inventario();
            bolsa.Restaurar(salvo);
            var itens=bolsa.CapturarItens();
            Exigir(itens.Length==3 && itens[0].Id==a.Id && itens[1].Id==b.Id &&
                itens[0].Bonus.SequenceEqual(a.Bonus) && itens[1].Bonus.SequenceEqual(b.Bonus) &&
                itens[2].Id==grande.Id && itens[2].Local==LocalItem.Mochila &&
                !bolsa.Iniciar(Classe.Ladino) && bolsa.Quantidade(ItemInicial.Adaga)==2 &&
                bolsa.Quantidade(Recurso.Fruta)==baseSalva.Frutas && bolsa.Quantidade(Recurso.Erva)==baseSalva.Ervas &&
                salvo.Pet==baseSalva.Pet && salvo.FalouComNara && salvo.Encontrou==baseSalva.Encontrou &&
                salvo.Investidos==baseSalva.Investidos && salvo.Experiencia==baseSalva.Experiencia &&
                salvo.Visual==baseSalva.Visual && salvo.Classe==baseSalva.Classe,"Retomada do acervo");
            salvo=salvo with {Itens=itens};
        }
        var original=File.ReadAllBytes(caminho);
        void Rejeitar(params Exemplar[] invalidos)
        {
            try{(salvo with {Itens=invalidos}).Gravar(caminho,salvo.Id);}
            catch(InvalidDataException)
            {
                Exigir(original.SequenceEqual(File.ReadAllBytes(caminho)),"Arquivo alterado após rejeição");
                return;
            }
            throw new InvalidOperationException("Acervo inválido aceito");
        }
        Rejeitar(a,b with {Id=a.Id});
        Rejeitar(a,b with {Modelo="inexistente"});
        Rejeitar(a,b with {Nivel=0});
        Rejeitar(a,b with {Local=LocalItem.Principal});
        Rejeitar(a,b with {Bonus=[]});
        Rejeitar(a,b with {Bonus=[new(BonusItem.Forca,float.NaN)]});
        Rejeitar(a);
        var pesada=grande with {Local=LocalItem.Principal,Celula=null};
        Exigir(Acervo.Validar([pesada])==new Equipamento(ItemInicial.Espada),"Uma arma ocupa duas mãos");
        var escudo=Acervo.Inicial(Equipamento.Inicial(Classe.Paladino))[1];
        try{Acervo.Validar([pesada,escudo]);}
        catch(InvalidDataException){return;}
        throw new InvalidOperationException("Escudo e espada de duas mãos");
    }

    private static void ValidarCiclo(Partida partida,string caminho)
    {
        var p=new Progressao();
        var gastos=default(Pontos);
        var fogo=Habilidade.Fogo;
        var energia=new Recursos();
        var magia=new Habilidades();
        var alvo=new Cascardo(V.Zero,V.UnitX);
        for(int n=1;n<=Progressao.Limite;n++)
        {
            Exigir(p.Nivel==n && gastos.Validos(n),"Curva de experiência");
            if(n==5)
            {
                gastos=gastos.Investir(Atributo.Inteligencia,n);
                var ficha=Atributos.Calcular(Classe.Mago,n,gastos);
                energia.Restaurar(ficha);
                Exigir(fogo.Grau(n)==2 && magia.Preparar(fogo) && magia.Executar(energia,()=>{
                    alvo.Receber(BalanceamentoCombate.Cajado.Dano*ficha.Magico*fogo.Potencia(n));
                    return true;
                }) && alvo.Vida.Atual<Cascardo.Maxima,"Combate no segundo grau");
                var save=partida with {VidaJogador=ficha.VidaMaxima,Experiencia=p.Total,Investidos=gastos,Reservas=energia.Estado};
                save.Gravar(caminho,save.Id);
                var volta=Partida.Ler(caminho)!;
                var retomada=new Progressao();
                retomada.Receber(volta.Experiencia);
                Exigir(retomada.Nivel==n && volta.Investidos==gastos && volta.Reservas==energia.Estado &&
                    volta.Pet==save.Pet && energia.Estado.Mana==ficha.ManaMaxima-fogo.Mana,"Retomada do ciclo");
            }
            if(!p.Maximo)p.Receber(Progressao.Custo(n));
        }
        Exigir(p.Total==Progressao.Teto && Progressao.Premio(20)==135 &&
            Math.Abs(BalanceamentoCombate.DanoRegional(20)-8.3f)<.001f,"Teto regional");
    }

    private static void ValidarCombos(Avatar a)
    {
        var perfis=new HashSet<PerfilCombate>();
        foreach(var modelo in ModeloArma.Catalogo.Where(m=>m.Disparo==null))
        {
            modelo.Vestir(a);
            var perfil=modelo.Perfil;
            Exigir(perfil.Serie.Length==2,"Ciclo "+modelo.Nome);
            ValidarContato(a,modelo);
            perfis.Add(perfil);
            var arma=a.Arma!.Value;
            foreach(float ritmo in new[]{.5f,1f,3f})
            {
                var combo=new Combo();
                var corte=new CorteEspada();
                bool Pedir()=>combo.Solicitar(corte,arma,a.Escudo,a.Dupla,AjusteGolpe.Padrao,false,ritmo);
                void Posar(float t)
                {
                    a.GolpeEsquerdo=combo.Esquerda;
                    a.RitmoGolpe=corte.Ritmo;
                    a.TempoCorte=t;
                    a.Ligacao=combo.Ligacao;
                    a.Reaplicar();
                }
                Exigir(Pedir(),"Iniciar "+modelo.Nome);
                for(int i=0;i<perfil.Serie.Length;i++)
                {
                    var r=corte.Ritmo;
                    Exigir(r.Tipo==perfil.Serie[i],"Ordem "+modelo.Nome);
                    corte.Avancar(r.Fim);
                    combo.Animar(r,r.Inicio,.01f,false);
                    combo.Animar(r,r.Fim,.01f,false);
                    if(i%2==0)Exigir(!Pedir() && combo.Pendente,"Reserva");
                    for(int k=1;k<=32;k++)
                    {
                        float t=r.Fim+(r.Duracao-r.Fim)*k/32;
                        combo.Animar(r,t,(r.Duracao-r.Fim)/32,i%2!=0);
                        Posar(t);
                        Exigir(a.EmpunhaduraD.GlobalTransform.IsFinite() &&
                            a.EmpunhaduraE.GlobalTransform.IsFinite(),"Trajetória "+modelo.Nome);
                    }
                    corte.Avancar(r.Duracao);
                    Posar(-1);
                    var d=a.EmpunhaduraD.GlobalTransform;
                    var e=a.EmpunhaduraE.GlobalTransform;
                    Exigir(combo.Ligacao.Peso>0 && Pedir(),"Ligação "+modelo.Nome);
                    combo.Animar(corte.Ritmo,0,0,false);
                    Posar(0);
                    Exigir(d.IsEqualApprox(a.EmpunhaduraD.GlobalTransform) &&
                        e.IsEqualApprox(a.EmpunhaduraE.GlobalTransform),$"Salto entre golpes {modelo.Nome} {i} x{ritmo} {d.Origin} {a.EmpunhaduraD.GlobalPosition}");
                }
                var fim=corte.Ritmo;
                combo.Animar(fim,fim.Inicio,.01f,false);
                combo.Animar(fim,fim.Fim,.01f,false);
                combo.Animar(fim,fim.Duracao,fim.Duracao-fim.Fim,false);
                Exigir(!combo.Pendente && combo.Ligacao.Peso==0 && !combo.Atualizar(.02f),"Soltar ataque");
            }
        }
        Exigir(perfis.Count==6,"Seis categorias de combo");
    }

    private void ValidarGestos()
    {
        var avatar=new Avatar();
        AddChild(avatar.Raiz);
        var poses=new HashSet<(Transform3D,Transform3D)>();
        try
        {
            foreach(var classe in Enum.GetValues<Classe>())
            {
                Equipamento.Inicial(classe).Vestir(avatar);
                for(int slot=0;slot<3;slot++)
                {
                    var arte=Habilidade.Buscar(classe,slot)!.Tipo;
                    avatar.ArteAtiva=null;
                    avatar.Reaplicar();
                    var repouso=avatar.EmpunhaduraD.GlobalTransform;
                    for(int i=0;i<=16;i++)
                    {
                        float t=i/8f;
                        avatar.ArteAtiva=GestoArte.Amostrar(arte,Math.Min(1,t),Math.Max(0,t-1),
                            Math.Max(0,t-1),.15f,avatar.CompensacaoPunho,Math.Max(0,t-1));
                        avatar.Reaplicar();
                        var d=avatar.EmpunhaduraD.GlobalTransform;
                        var e=avatar.EmpunhaduraE.GlobalTransform;
                        Exigir(d.IsFinite() && e.IsFinite() && avatar.TempoCorte<0 && avatar.TempoTiro<0,
                            "Gesto independente "+arte);
                        if(i==8)Exigir(poses.Add((d,e)),"Pose repetida "+arte);
                        if(i==16)Exigir(d.IsEqualApprox(repouso),"Retorno "+arte);
                    }
                }
            }
            foreach(var machado in ModeloArma.Catalogo.Where(m=>m.Classe==Classe.Guerreiro))
            {
                avatar.ArteAtiva=null;
                machado.Vestir(avatar);
                foreach(var tipo in new[]{Arte.Sismo,Arte.Salto})
                {
                    avatar.ArteAtiva=GestoArte.Amostrar(tipo,1,0,0,0,avatar.CompensacaoPunho,1);
                    avatar.Reaplicar();
                    var fio=avatar.Fio();
                    var eixo=avatar.EmpunhaduraD.GlobalBasis.Orthonormalized();
                    Exigir(eixo.X.Y>.999f && eixo.Y.Z>.999f &&
                        Math.Abs(fio.Base.Z)<.005f && Math.Abs(fio.Ponta.Z)<.005f,
                        $"Gume {machado.Nome} {tipo}: {fio.Base.Z} / {fio.Ponta.Z}");
                }
            }
            foreach(var modelo in ModeloArma.Catalogo.Where(m=>m.Dupla))
            {
                avatar.ArteAtiva=null;
                modelo.Vestir(avatar);
                float distancia=(modelo.Grande?modelo.SeparacaoMaos:Espada.Separacao*Espada.Unidade)
                    *(float)Escalas.VoxelFigura;
                for(int slot=0;slot<3;slot++)
                for(int i=0;i<=8;i++)
                {
                    var tipo=Habilidade.Buscar(modelo.Classe,slot)!.Tipo;
                    avatar.ArteAtiva=GestoArte.Amostrar(tipo,i/8f,0,0,0,avatar.CompensacaoPunho);
                    avatar.Reaplicar();
                    var delta=avatar.EmpunhaduraE.GlobalPosition-avatar.EmpunhaduraD.GlobalPosition;
                    Exigir(Math.Abs(delta.Length()-distancia)<.001f &&
                        Math.Abs(delta.Normalized().Dot(avatar.EmpunhaduraD.GlobalBasis.Y.Normalized()))>.999f,
                        $"Cabo {modelo.Nome} {tipo}");
                }
            }
            avatar.ArteAtiva=null;
            ValidarCombos(avatar);
        }
        finally {avatar.Raiz.Free();}
    }

    private static void ValidarCatalogo()
    {
        var ids=new HashSet<string>();
        var tipos=new HashSet<Arte>();
        var fluxo=new Habilidades();
        var energia=new Recursos();
        foreach(var classe in Enum.GetValues<Classe>())
        for(int i=0;i<3;i++)
        {
            var arte=Habilidade.Buscar(classe,i)!;
            var equipamento=Equipamento.Inicial(classe);
            energia.Restaurar(Atributos.Calcular(classe,1,default));
            float inicial=energia.Estado.Mana;
            Exigir(ids.Add(arte.Id) && tipos.Add(arte.Tipo) && arte.Potencia(1)<arte.Potencia(5)
                && arte.Potencia(5)<arte.Potencia(10),arte.Nome);
            Exigir(fluxo.Validar(arte,classe,1,equipamento.Direita,true,energia,0,true,
                equipamento.Esquerda==ItemInicial.Escudo)=="" && !arte.Aceita(ItemInicial.Escudo,false),
                "Equipamento inicial "+arte.Nome);
            if(classe==Classe.Paladino)Exigir(!arte.Aceita(ItemInicial.Espada,false),"Sem escudo");
            Exigir(fluxo.Preparar(arte) && fluxo.Executar(energia,()=>true)
                && energia.Estado.Mana==inicial-arte.Mana && !fluxo.Executar(energia,()=>true),"Custo "+arte.Nome);
        }
        Exigir(ids.Count==18,"Catálogo incompleto");
        fluxo.Ativar(Arte.Furia,2);
        fluxo.Ativar(Arte.Veu,4);
        fluxo.Ativar(Arte.Barreira,5);
        fluxo.Avancar(4);
        Exigir(fluxo.Veu==0 && fluxo.Barreira==1 && fluxo.Multiplicador==2,"Duração");
        fluxo.Avancar(2);
        Exigir(fluxo.Multiplicador==1 && fluxo.Barreira==0,"Fim dos efeitos");
        var vidaTeste=new Vida(100);
        vidaTeste.Ferir(8);
        vidaTeste.Curar(30);
        Exigir(vidaTeste.Atual==100,"Cura limitada");
        var terreno=new Cubetuzas.Voxels.Secoes();
        terreno.Adicionar(new(0,0,0),g=>{
            for(int x=0;x<16;x++)for(int y=0;y<6;y++)g[x,y,0]=1;
            g[6,2,2]=1;
        });
        var corpo=new Corpo(terreno,new V(2,2.5f,1));
        Exigir(corpo.Deslocar(new V(3,2.5f,1)) && !corpo.Deslocar(new V(9,2.5f,1))
            && corpo.Posicao.X==3,"Colisão contínua");
        var centro=new V(5,2.5f,2.2f);
        V[] alvos=[centro+V.UnitY,centro-V.UnitY,centro+V.UnitX*2,centro-V.UnitX*4];
        Exigir(alvos.Count(p=>Habilidades.Alcanca(terreno,centro,p,3,null))==2 &&
            alvos.Count(p=>Habilidades.Alcanca(terreno,centro,p,3,V.UnitY))==1,"Área, cone e parede");
        corpo.Morador=new V(4,2.5f,1);
        Exigir(!corpo.Deslocar(new V(5,2.5f,1)),"Colisão com morador");
        corpo.Morador=null;
        corpo.Boneco=new V(4,2.5f,1);
        Exigir(corpo.Teleportar(V.UnitX,7) && corpo.Posicao.X>4.7f && corpo.Posicao.X<6,
            "Teleporte passa pelo boneco e para antes da parede");
        corpo.Boneco=null;
        var saltador=new Corpo(terreno,new V(3,2.5f,1));
        Exigir(saltador.PlanejarArte(Arte.Salto,V.UnitX,6,out var pouso) && pouso.X==9,
            "Salto verifica o arco acima do obstáculo");
        var partidaSalto=saltador.Posicao;
        for(int i=1;i<=30;i++)
            Exigir(saltador.Deslocar(Corpo.Arco(partidaSalto,pouso,i/30f)),"Trajeto do salto");
        Exigir(saltador.NoChao && saltador.Posicao==pouso,"Pouso");
        foreach(var arma in new[]{ItemInicial.Adaga,ItemInicial.Machado})
        {
            var golpe=new CorteEspada();
            golpe.Iniciar(RitmoCorte.Leve);
            golpe.Avancar(golpe.Ritmo.Fim);
            var fio=new Lamina(new V(0,0,1),new V(2,0,1));
            bool Tocar(int id,float y)=>golpe.Atingir(0,fio,fio,V.UnitZ,V.UnitZ,new V(1,y,0),
                (_,_,_)=>false,true,id,arma);
            Exigir(Tocar(1,.77f) && !Tocar(1,.77f) && Tocar(2,-.77f)==(arma==ItemInicial.Machado),
                "Contato lateral e limite por golpe "+arma);
            golpe.Cancelar();
            golpe.Iniciar(RitmoCorte.Leve);
            golpe.Avancar(golpe.Ritmo.Fim);
            Exigir(Tocar(2,-.77f),"Novo golpe libera alvo");
        }
        var origem=new V(2,1,2);
        Exigir(Habilidades.FaixaInvestida(terreno,origem,origem+V.UnitX*3,V.UnitX,new V(3,2.5f,2)) &&
            !Habilidades.FaixaInvestida(terreno,origem,origem+V.UnitX*3,V.UnitX,new V(3,3,2)) &&
            !Habilidades.FaixaInvestida(terreno,centro,centro,V.UnitX,centro+V.UnitX*2),
            "Faixa lateral e parede da investida");
        var magico=new Corpo(terreno,new V(1,4,1));
        Exigir(magico.Teleportar(V.UnitX,12) && magico.Posicao.X==13,"Teleporte longo");
        var queda=new Corpo(terreno,new V(1,4,5));
        queda.Avancar(default,false,.1f);
        float zQueda=queda.Posicao.Z;
        Exigir(!queda.Teleportar(V.UnitX,0) && !queda.PousoProtegido,"Falha não protege queda");
        Exigir(queda.Teleportar(V.UnitX,12) && queda.Posicao==new V(13,4,zQueda) &&
            queda.Vertical==0 && !queda.NoChao,"Teleporte aéreo interrompe queda");
        for(int i=0;i<120 && !queda.NoChao;i++)queda.Avancar(default,false,1f/60);
        Exigir(queda.NoChao && queda.PousoProtegido,"Primeiro pouso protegido");
        queda.Avancar(default,true,1f/60);
        Exigir(!queda.PousoProtegido,"Nova queda sem proteção");
        var aereo=new Corpo(terreno,new V(1,4,1));
        aereo.Avancar(default,true,.25f);
        float altura=aereo.Posicao.Z;
        Exigir(aereo.ImpulsoAereo(V.UnitX),"Salto no ar");
        aereo.Avancar(default,false,.25f);
        Exigir(aereo.Posicao.Z>altura+1 && !aereo.NoChao,"Ganho de altura");
        for(int i=0;i<120 && !aereo.NoChao;i++)aereo.Avancar(default,false,1f/60);
        Exigir(aereo.NoChao && aereo.Posicao.X>10,"Alcance e aterrissagem");
        var investida=new Corpo(terreno,new V(3,2.5f,1)){Boneco=new V(4,2.5f,1)};
        investida.Avancar(System.Numerics.Vector2.UnitX,false,.21f,6/.21f);
        Exigir(investida.Posicao.X>3 && investida.Posicao.X<4,"Investida até o contato");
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
            ValidarCatalogo();
            ValidarGestos();
            var magia=new Habilidades();
            var fogo=Habilidade.Fogo;
            Exigir(new[]{"habilidade_1","habilidade_2","habilidade_especial"}.All(
                a=>InputMap.HasAction(a) && InputMap.ActionGetEvents(a).Count>0),"Mapa de habilidades");
            string Avaliar(ItemInicial armaTeste,float alcance,bool livre=true)=>
                magia.Validar(fogo,Classe.Mago,1,armaTeste,true,recursos,alcance,livre);
            Exigir(Habilidade.Buscar(Classe.Mago,0)==fogo && Habilidade.Buscar(Classe.Ladino,0)?.Tipo==Arte.Rapido &&
                fogo.Grau(1)==1 && fogo.Grau(5)==2 && fogo.Grau(10)==3,"Catálogo e graus");
            Exigir(Avaliar(ItemInicial.Arco,5)!="" && Avaliar(ItemInicial.Cajado,19)!="" &&
                Avaliar(ItemInicial.Cajado,8,false)!="" && Avaliar(ItemInicial.Cajado,8)=="","Condições");
            magia.Preparar(fogo);
            magia.Interromper();
            Exigir(!magia.Executar(recursos,()=>true) && recursos.Estado==cheio,"Interrupção");
            magia.Preparar(fogo);
            Exigir(!magia.Executar(recursos,()=>false) && recursos.Estado==cheio,"Estorno");
            Exigir(magia.Preparar(fogo) && magia.Executar(recursos,()=>true) &&
                !magia.Executar(recursos,()=>true) && recursos.Estado.Mana==cheio.Mana-fogo.Mana &&
                magia.Restante(fogo)==0 && magia.Preparar(fogo),"Cobrança única sem recarga");
            Exigir(magia.Executar(recursos,()=>true) && recursos.Estado.Mana==cheio.Mana-2*fogo.Mana,
                "Segundo lançamento");
            var temporizada=fogo with {Id="teste.temporizada",Recarga=3,Mana=0};
            Exigir(magia.Preparar(temporizada) && magia.Executar(recursos,()=>true) &&
                !magia.Preparar(temporizada),"Recarga opcional");
            magia.Avancar(0);
            Exigir(magia.Restante(temporizada)==temporizada.Recarga,"Pausa");
            magia.Avancar(temporizada.Recarga);
            Exigir(magia.Restante(temporizada)==0,"Fim da recarga");
            recursos.Tentar(0,recursos.Estado.Mana,()=>true);
            Exigir(magia.Restante(fogo)==0 && Avaliar(ItemInicial.Cajado,8)=="Mana insuficiente","Sem mana");
            recursos.Restaurar(mago);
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
            for(int v=1;v<=6;v++)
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
                if(v==6)baseJson["Reservas"]=System.Text.Json.JsonSerializer.SerializeToNode(
                    EstadoRecursos.Cheio(Atributos.Calcular(Classe.Ladino,3,default)));
                int xpAnterior=v>=4?240:0;
                File.WriteAllText(caminho,baseJson.ToJsonString());
                var antiga=Partida.Ler(caminho)!;
                Exigir(antiga.Pet!=null && antiga.Experiencia==xpAnterior,"Missão anterior");
                if(v==6)
                {
                    var antes=File.ReadAllBytes(caminho);
                    var ids=Partida.Ler(caminho)!.Itens!.Select(i=>i.Id);
                    Exigir(ids.SequenceEqual(antiga.Itens!.Select(i=>i.Id)),"IDs antes da conversão");
                    antiga.Gravar(caminho,antiga.Id);
                    string backup=Directory.GetFiles(pasta,Path.GetFileName(caminho)+".*.v6.bak").Single();
                    Exigir(antes.SequenceEqual(File.ReadAllBytes(backup)),"Backup v6");
                }
                else
                {
                    File.Delete(caminho);
                    antiga.Gravar(caminho,null);
                }
                var nova=Partida.Ler(caminho)!;
                Exigir(nova.Itens!.Select(i=>i.Id).SequenceEqual(antiga.Itens!.Select(i=>i.Id)),"IDs migrados");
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
                    Atributos.Calcular(lida.Classe,3,lida.Investidos)==Atributos.Calcular(relida.Classe,3,relida.Investidos),"Save v7");
                try
                {
                    (lida with {Investidos=new Pontos(5,0,0,0,0)}).Gravar(caminho,lida.Id);
                    throw new InvalidOperationException("Aceitou gasto acima do saldo");
                }
                catch(InvalidDataException){}
                Exigir(lida.Experiencia==240 && lida.Grupos![0].Restante==48.25 &&
                    lida.Grupos[1].Vida==72.5f,"Retomada");
                if(v==6)
                {
                    ValidarMochila(lida,caminho);
                    ValidarArmas(lida,caminho);
                    ValidarTrajes(lida,caminho);
                    ValidarArco();
                    ValidarCascardos();
                    ValidarRuinas(lida,caminho);
                    ValidarSaque(lida,caminho);
                    ValidarAcervo(lida,caminho);
                    var veterano=lida with {Nome="Lia",Visual=Aparencia.Modelos[0].Visual,
                        Classe=Classe.Mago,Equipado=Equipamento.Inicial(Classe.Mago),
                        Itens=Acervo.Inicial(Equipamento.Inicial(Classe.Mago)),Experiencia=Progressao.Teto,
                        Reservas=EstadoRecursos.Cheio(Atributos.Calcular(Classe.Mago,Progressao.Limite,pontos))};
                    ValidarCiclo(veterano,caminho);
                    veterano.Gravar(caminho,lida.Id);
                    ValidarPerfis(caminho);
                    ValidarCompanheiros(veterano,caminho);
                    ValidarComercio(veterano,caminho);
                    ValidarEstilos(veterano,caminho);
                    var retomada=Partida.Ler(caminho)!;
                    var progresso=new Progressao();
                    progresso.Receber(retomada.Experiencia);
                    Exigir(Habilidade.Buscar(retomada.Classe,0)?.Grau(progresso.Nivel)==3,"Retomar grau de fogo");
                }
            }
            ValidarLaboratorio();
            GD.Print("PASS H.6, H.5, H.4, H.3, H.2, H.1, G.6, G.5, G.4, G.3, G.2, G.1 e F.1–F.6: kit, trocas, anéis, persistência, combos de seis categorias, 18 habilidades e poses, cabos de duas mãos, colisão, efeitos temporários, cura, recursos, reservas, exaustão, regeneração, experiência, seis classes, saldo, ritmo, vida, v1–v14 para v18, retomada e rejeição de gasto inválido");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
        finally
        {
            File.Delete(caminho);
            foreach(var copia in Directory.GetFiles(pasta,Path.GetFileName(caminho)+".*.bak"))
                File.Delete(copia);
        }
    }
}
