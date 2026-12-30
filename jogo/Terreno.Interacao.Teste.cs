using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private static void TestarAlcance()
    {
        var mundo=new Secoes();
        mundo.Adicionar(new(0,0,0),0);
        mundo.Adicionar(new(1,0,0),0);
        mundo.Editar(33,5,2,12);
        V peito=new(29,5.5f,2.5f);
        Alvo? Mirar(V origem)=>Interacao.Selecionar(mundo,origem,origem,V.UnitX);
        Verificar(Mirar(peito) is {X:33,Material:12},"Limite inclusivo entre chunks");
        Verificar(Mirar(peito-V.UnitX*.01f)==null,"Fora do alcance");
        Verificar(Mirar(peito+V.UnitX*.01f) is {X:33},"Dentro do alcance");
        mundo.Editar(30,5,2,Liquido.Id);
        Verificar(Mirar(peito) is {X:33},"Água transparente");
        mundo.Editar(30,5,2,1);
        Verificar(Mirar(peito) is {X:30,Material:1},"Parede deve ser o primeiro alvo");
        var alto=peito+V.UnitZ*3;
        var raio=new V(33,5.5f,2.5f)-alto;
        Verificar(Interacao.Selecionar(mundo,peito,alto,raio)==null,"Parede entre jogador e alvo");
        mundo.Editar(30,5,2,0);
        Verificar(Interacao.Selecionar(mundo,peito,alto,raio) is {X:33},"Visão liberada");
        GD.Print("PASS 3,99 / 4 / 4,01 blocos, divisa, água, parede e câmera alta");
    }

    private static void TestarInventario()
    {
        foreach(var classe in Enum.GetValues<Classe>())
        {
            var inv=new Inventario();
            Verificar(inv.Iniciar(classe) && !inv.Iniciar(Classe.Mago),"Concessão repetida");
            var conjunto=Equipamento.Inicial(classe);
            Verificar(inv.Equipado==conjunto && inv.Quantidade(conjunto.Direita)==(classe==Classe.Ladino?2:1),"Quantidade");
            if(classe==Classe.Paladino) Verificar(inv.Quantidade(ItemInicial.Escudo)==1,"Escudo");
        }
        var mundo=new Secoes();
        mundo.Adicionar(new(0,0,0),0);
        mundo.Editar(2,2,3,73);
        var topo=Fonte.Localizar(mundo,new(2,2,3,73,V.Zero));
        var lado=Fonte.Localizar(mundo,new(3,2,2,72,V.Zero));
        Verificar(topo.HasValue && topo==lado,"Identidade da planta");
        var bolsa=new Inventario();
        for(int i=0;i<Inventario.Limite;i++) Verificar(bolsa.Colher(new(i,0,0,Recurso.Erva)),"Coleta");
        var extra=new Fonte(100,0,0,Recurso.Erva);
        Verificar(!bolsa.Colher(extra) && !bolsa.Colhida(extra),"Limite");
        foreach(int n in new[]{int.MinValue,-1,0,21,int.MaxValue})
            Verificar(!bolsa.Consumir(Recurso.Erva,n) && bolsa.Quantidade(Recurso.Erva)==20,"Quantidade inválida");
        Verificar(bolsa.Consumir(Recurso.Erva,20) && !bolsa.Consumir(Recurso.Erva) && bolsa.Colher(extra),"Remoção");
        GD.Print("PASS seis classes, duas adagas, limite, saldos e fonte única");
    }

    private async void ValidarInteracao()
    {
        try
        {
            SetPhysicsProcess(false);
            TestarAlcance();
            bool testarBolsa=Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-20")>=0;
            if(testarBolsa) TestarInventario();
            var dir=ProjectSettings.GlobalizePath(Array.IndexOf(OS.GetCmdlineUserArgs(),"--regressao-21")>=0
                ?"res://testes/etapa-21/coleta/":testarBolsa?"res://testes/etapa-20/":"res://testes/etapa-19/");
            System.IO.Directory.CreateDirectory(dir);
            async Task Foto(string nome)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Verificar(img.SavePng(dir+nome+".png")==Error.Ok,"Captura");
            }
            void Teclar(Key key,bool eco=false)
            {
                using var e=new InputEventKey{Keycode=key,Pressed=true,Echo=eco};
                GetViewport().PushInput(e,true);
                e.Pressed=false;
                GetViewport().PushInput(e,true);
            }
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Capturar(true);
            var antes=Mundo.Hash();
            for(int i=0;i<2;i++)
            {
                if(i==1) Teclar(Key.V);
                Verificar(terceira==(i==0),"Alternar câmera");
                pitch=terceira?-.87f:-1.25f;
                AtualizarCamera();
                duracao=0;
                await Foto("mira-"+i);
                Verificar(Selecionar()!=null && !faixa.Visible,"Terreno comum sem dica permanente "+i);
                Teclar(Key.E,true);
                Verificar(duracao==0,"Repetição de tecla");
                Teclar(Key.E);
                Verificar(duracao>0 && Selecionar() is {} visto && leitura.Text==NomeObjeto(visto.Material),"Resposta");
                await Foto("resposta-"+i);
                pitch=1.45f;
                AtualizarCamera();
                Teclar(Key.E);
                Verificar(Selecionar()==null && leitura.Text.Contains("Aproxime"),"Alvo antigo");
                AtualizarInteracao(3);
                Verificar(!faixa.Visible,"Fim do aviso");
            }
            pitch=terceira?-.87f:-1.25f;
            AtualizarCamera();
            var inicio=Stopwatch.GetTimestamp();
            for(int i=0;i<10000;i++) Selecionar();
            GD.Print($"Seleção média {Stopwatch.GetElapsedTime(inicio).TotalMicroseconds/10000:F2} µs");
            for(int passo=0;passo<35;passo++) Mover(new(-1,0),false,1f/60);
            // Localizar o arbusto da área inicial na semente 42 pelas duas câmeras.
            for(int i=0;i<2;i++)
            {
                if(i==1) Teclar(Key.V);
                bool achou=false;
                for(int j=0;j<36 && !achou;j++)
                for(int k=0;k<12 && !achou;k++)
                {
                    yaw=Mathf.Pi/2+(j-16)*.06f;
                    pitch=-.08f*k;
                    orbita.Reiniciar(Jogador.Posicao.Z);
                    AtualizarCamera();
                    achou=(!terceira || Personagem.Raiz.Visible) && Selecionar() is { Material:72 or 73 };
                }
                Verificar(achou,"Arbusto visível "+i);
                Teclar(Key.E);
                Verificar(leitura.Text.StartsWith("Arbusto"),"Identificação do arbusto");
                await Foto("arbusto-"+i);
            }
            GD.Print("PASS arbusto no início nas duas câmeras");
            if(testarBolsa)
            {
                AtualizarInteracao(3);
                Verificar(leitura.Text.Contains("Coletar"),"Indicação F");
                await Foto("coleta");
                Teclar(Key.F,true);
                Verificar(Bolsa.Quantidade(Recurso.Fruta)==0,"Eco");
                Teclar(Key.F);
                Teclar(Key.F);
                Verificar(Bolsa.Quantidade(Recurso.Fruta)==1 && leitura.Text.Contains("já colhida"),"Duplicação");
                Teclar(Key.I);
                Teclar(Key.M);
                Teclar(Key.F);
                await Foto("inventario");
                Verificar(BolsaAberta && atlas==null && pilhas[0].Tipo==Recurso.Fruta && pilhas[0].Quantidade==1 && consumirItem.Visible,"Bolsa");
                var pos=consumirItem.GetGlobalRect().GetCenter();
                foreach(bool ativo in new[]{true,false})
                {
                    using var clique=new InputEventMouseButton{ButtonIndex=MouseButton.Left,Position=pos,GlobalPosition=pos,
                        Pressed=ativo,ButtonMask=ativo?MouseButtonMask.Left:0};
                    GetViewport().PushInput(clique,true);
                }
                await Foto("consumo");
                Verificar(Bolsa.Quantidade(Recurso.Fruta)==0 && !pilhas.Exists(p=>p.Tipo==Recurso.Fruta),"Consumo");
                Teclar(Key.Escape);
                Teclar(Key.F);
                Verificar(!BolsaAberta && PodeExaminar && Bolsa.Quantidade(Recurso.Fruta)==0,"Recolhe após consumo");
                Teclar(Key.I);
                Teclar(Key.I);
                Verificar(!BolsaAberta,"Fechar por I");
                GD.Print("PASS coleta, bloqueio, exibição, clique, consumo, I e Esc");
            }
            Teclar(Key.M);
            AtualizarInteracao(0);
            Teclar(Key.E);
            Verificar(atlas!=null && !faixa.Visible && !mira.Visible && duracao==0,"Mapa");
            Teclar(Key.M);
            Teclar(Key.Escape);
            Teclar(Key.E);
            Verificar(!PodeExaminar && duracao==0,"Cursor solto");
            Verificar(antes==Mundo.Hash(),"Alteração no mundo");
            GD.Print("PASS primeira e terceira pessoa, E, eco, giro, mapa, cursor e dados intactos");
            GetTree().Quit();
        }
        catch(Exception e) {GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
