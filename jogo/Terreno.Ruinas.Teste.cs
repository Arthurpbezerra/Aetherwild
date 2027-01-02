using System;
using System.Linq;
using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    // --validar-44 usa mundo descartável, sem acesso ao arquivo de partida.
    private async void ValidarTravessia()
    {
        try
        {
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Verificar(arquivoPartida=="" && vila!=null && animal!=null,"Isolamento");
            // Exercitar o ciclo exterior antes de trocar de instância.
            var praca=vila!.Celula(0,0);
            Posicionar(praca.X,praca.Y,0);
            for(int i=0;i<4;i++)AtualizarMoradores(0);
            Verificar(vizinhosVisiveis.Count==4 && nara?.Nome=="Nara","Moradores da vila inicial");
            var r=vila!.Ruinas.MinBy(r=>V.DistanceSquared(r.Frente,Jogador.Posicao))!;
            Posicionar(r.X,r.Y-3,0);
            AtualizarMoradores(0);
            Verificar(vizinhosVisiveis.Keys.All(h=>V.DistanceSquared(h.Posicao,Jogador.Posicao)<=42*42),
                "Descarga dos moradores");
            GD.Print("PASS I.3 avatares da vila e transição exterior");
            animal!.RestaurarVinculo(r.Frente+V.UnitX);
            vinculos=new(EspeciePet.Luneco,true,32,125);
            AvancarBrumelo(0);
            encontrou=true;
            AtualizarPortais();
            Verificar(portais.TryGetValue(r,out var arco) && arco.Visible,"Arco exterior");
            var original=Mundo;
            var antes=recursos.Estado;
            void ConferirCajado()
            {
                AtualizarHud();
                Verificar(ClasseInicial==null && classeHud==Classe.Mago && PodeAtingirHostis &&
                    Enumerable.Range(0,3).All(i=>Habilidade.Buscar(ClasseAtiva,i)?.Aceita(Personagem.Arma,Personagem.Escudo)==true),
                    "Cajado de teste na exploração livre");
            }
            ModeloArma.Catalogo.First(m=>m.Chave=="cajado.vulcao").Vestir(Personagem);
            emprestada=true;
            ConferirCajado();
            EntrarRuina(r);
            ConferirCajado();
            Verificar(DentroRuina && Mundo!=original && animal?.Amigo==true &&
                antes==recursos.Estado && expedicoes.Reveladas==1,"Transição interna");
            Verificar(ornamentos.Count>=6 && saloes!.GetChildCount()>expedicoes.Atual!.Salas.Length,"Relevos e modelos");
            PosarBandos();
            Verificar(inimigos.Count>=10 && vigias.Count<inimigos.Count &&
                inimigos.All(h=>vigias.ContainsKey(h)==(V.DistanceSquared(h.Posicao,Jogador.Posicao)<=72*72)),"Modelos da guarnição");
            var duplaAntes=vinculos;
            AbrirBolsa(true);
            MostrarPets();
            Verificar(paginaPets.Visible && paginaPets.GetChildCount()==2,"Duas fichas de companhia");
            TrocarPet(EspeciePet.Brumelo);
            MostrarPets();
            Verificar(animal?.Especie==EspeciePet.Brumelo && figuraAnimal?.Especie==EspeciePet.Brumelo &&
                paginaPets.GetChildCount()==2,"Troca para Brumelo sem duplicação");
            TrocarPet(EspeciePet.Luneco);
            AbrirBolsa(false);
            Verificar(vinculos==duplaAntes && paginaPets.GetChildCount()==0,"Reserva e trilhas preservadas");
            GD.Print("PASS I.6 painel e troca na ruína");
            var salva=CapturarPartida();
            Verificar(salva.Vinculos.Ativo==EspeciePet.Luneco && animal?.Especie==EspeciePet.Luneco,"Luneco no portal");
            Verificar(salva.Ruinas!.Ativa==r.Id && salva.Posicao==r.Frente && salva.Pet!=null,"Âncora exterior");
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            using var tecla=new InputEventKey{Keycode=Key.M,Pressed=true};
            _UnhandledKeyInput(tecla);
            Verificar(atlas!=null,"Mapa interno");
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            _UnhandledKeyInput(tecla);
            Verificar(atlas==null && DentroRuina,"Fechar mapa interno");
            Equipamento.Inicial(Classe.Aventureiro).Vestir(Personagem);
            Esquivar();
            Verificar(esquiva.Ativa,"Início do rolamento");
            ComandarAtaque(true);
            Verificar(segurandoAtaque && !corte.EmCurso,"Reservar ataque");
            for(int i=0;i<24;i++)Mover(System.Numerics.Vector2.UnitY,false,1f/60);
            ComandarAtaque(false);
            Verificar(!esquiva.Ativa && corte.EmCurso,"Ataque após rolamento");
            PararCorte();
            foreach(var classe in Enum.GetValues<Classe>())
            for(int slot=0;slot<3;slot++)
            {
                Equipamento.Inicial(classe).Vestir(Personagem);
                animando=Habilidade.Buscar(classe,slot)!;
                Verificar(animando!=null && habilidades.Preparar(animando),"Reservar gesto "+classe);
                ComandarAtaque(true);
                using var soltar=new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false};
                _UnhandledInput(soltar);
                Verificar(!ataqueNaSaida && !segurandoAtaque,"Cancelar reserva "+classe);
                ComandarAtaque(true);
                Verificar(ataqueNaSaida && segurandoAtaque && !disparo.Ativo && !corte.EmCurso,"Durante "+classe);
                EncerrarGesto();
                ComandarAtaque(false);
                Verificar(!ataqueNaSaida && (Distancia?disparo.Ativo:corte.EmCurso),"Retomada "+classe+" "+slot);
                PararCorte();
            }
            GD.Print("PASS reserva de ataque nos 18 gestos");
            ModeloArma.Catalogo.First(m=>m.Chave=="cajado.vulcao").Vestir(Personagem);
            SairRuina();
            ConferirCajado();
            Verificar(original==Mundo && Jogador.Posicao==r.Frente && animal?.Amigo==true,"Retorno");
            RetomarRuina(salva.Ruinas);
            Verificar(DentroRuina && expedicoes.Reveladas==1,"Retomada");
            var d=expedicoes.Desafios;
            d.Ativar(Marco.Chave);
            d.Ativar(Marco.Portao);
            var guarda=inimigos.Single(h=>h.Id==d.IdVigia(d.Arena));
            guarda.Receber(10000);
            RegistrarDerrota(guarda);
            AtualizarChefe();
            Jogador=new Corpo(Mundo,d.Arena.Destino.Centro+d.Arena.Rumo*(d.Arena.Destino.Raio-3));
            Verificar(altar!=null && UsarAltar() && chefe!=null,"Invocação");
            // Amostrar cada transição das duas formas sem mudar a partida de teste.
            foreach(bool furia in new[]{false,true})
            {
                var teste=Cascardo.Invocar(expedicoes.Atual!,2,new());
                if(furia)teste.Receber(teste.Vida.Maxima*.51f);
                int golpes=0;
                var estado=teste.Acao;
                for(int quadro=0;quadro<1800;quadro++)
                {
                    teste.Avancar(Mundo,teste.Posicao+V.UnitY*1.8f,1f/60);
                    if(teste.Acao==estado)continue;
                    estado=teste.Acao;
                    if(estado==AcaoInseto.Golpe)golpes++;
                    if(estado==AcaoInseto.Recuperacao)
                    {
                        bool fim=golpes%teste.TotalCombo==0;
                        var peito=teste.Posicao+teste.Frente*.8f+V.UnitZ*1.6f;
                        Verificar(teste.NucleoExposto==fim && teste.PontoFraco(peito)==fim,"Exposição entre elos");
                        if(golpes==teste.TotalCombo*3)break;
                    }
                    figuraChefe!.Posar(teste);
                }
                Verificar(golpes==(furia?9:6),"Três séries por forma");
            }
            GD.Print("PASS H.7.5 e H.7.6 combinações e vulnerabilidade");
            figuraChefe!.Posar(chefe!);
            chefe!.Receber(chefe.Vida.Maxima*.51f);
            figuraChefe.Posar(chefe);
            Verificar(chefe.Furioso && chefe.Acao==AcaoInseto.Recuperacao,"Forma de fúria");
            Acertar(ContatoTiro.Cascardo,10000,chefe!.Posicao+V.UnitZ*3,hostil:chefe);
            chefe.Avancar(Mundo,Jogador.Posicao,1);
            AtualizarChefe();
            Verificar(VitoriaRaiz && chefe==null && altar!=null,"Saída da arena");
            var seiva=SaqueLocal.Pendentes.Single(a=>PremioChefe(a));
            revisarSaque=0;
            AtualizarSaque(0);
            Verificar(sinais.ContainsKey(seiva) && sinais.Keys.OfType<Bau>().Any(b=>!b.Especial) &&
                ornamentos.ContainsKey("BauCarvalho") && ornamentos.ContainsKey("BauGuardiao"),
                "Baús distintos na instância");
            ModeloArma.Seiva.Vestir(Personagem);
            int derrotados=expedicoes.Mortos;
            Renascer();
            Verificar(animal is {Amigo:true,Especie:EspeciePet.Luneco} && vinculos.TrilhaLuneco>=125 &&
                vinculos.TrilhaBrumelo==32,"Vínculo após derrota");
            GD.Print("PASS I.5 portal, retorno, reentrada e derrota");
            Verificar(Jogador.Posicao==expedicoes.Atual!.Inicio && VitoriaRaiz && expedicoes.Mortos==derrotados,"Derrota");
            SairRuina();
            EntrarRuina(r,true);
            Verificar(expedicoes.Tentativa==2 && !VitoriaRaiz && expedicoes.Mortos==0 &&
                expedicoes.Tesouro.Pendentes.Any(a=>a.Resgate && a.Item.Id==seiva.Item.Id),"Reinício");
            SairRuina();
            sons?.Silenciar();
            await ToSignal(GetTree().CreateTimer(.15),SceneTreeTimer.SignalName.Timeout);
            GD.Print("PASS H.7.4 baús, resgate, transição, pet, esquiva, invocação, vitória e saída");
            GetTree().Quit();
        }
        catch(Exception ex){GD.PushError(ex.ToString());GetTree().Quit(1);}
    }
}
