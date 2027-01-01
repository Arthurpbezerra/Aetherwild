using Godot;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Cubetuzas.Figuras;

public partial class Criacao
{
    private static void Exigir(bool passou,string motivo)
    {
        if(!passou) throw new InvalidOperationException(motivo);
    }

    private static void Anatomia(Avatar a)
    {
        Aabb Caixa(Osso id)
        {
            var no=a[id];
            var parte=no.GetChild<Node3D>(0);
            var mesh=parte.GetChild<MeshInstance3D>(0);
            return (no.Transform*parte.Transform*mesh.Transform)*mesh.GetAabb();
        }
        foreach(bool esq in new[]{false,true})
        {
            float vao=Caixa(esq?Osso.OmbroE:Osso.OmbroD).Position.Y-Caixa(esq?Osso.MaoE:Osso.MaoD).End.Y;
            Exigir(vao>0 && vao<=2,$"Vão das mãos {vao}");
        }
        Exigir(Caixa(Osso.PeD).Position.Y==0 && Caixa(Osso.PeE).Position.Y==0,"Apoio dos pés");
    }

    private static void Comparar(Avatar a,Avatar b)
    {
        foreach(var osso in Enum.GetValues<Osso>())
        {
            var p=a[osso]; var q=b[osso];
            Exigir(p.GetChildCount()==q.GetChildCount(),"Partes");
            foreach(var parte in p.GetChildren().OfType<Node3D>().Where(n=>n is not Marker3D))
            {
                var outra=q.GetNode<Node3D>(parte.Name.ToString());
                Exigir(parte.Visible==outra.Visible && parte.Transform==outra.Transform,"Transformação");
                var ma=parte.GetChild<MeshInstance3D>(0).Mesh.SurfaceGetArrays(0);
                var mb=outra.GetChild<MeshInstance3D>(0).Mesh.SurfaceGetArrays(0);
                Exigir(ma[0].AsVector3Array().SequenceEqual(mb[0].AsVector3Array()) &&
                    ma[(int)Mesh.ArrayType.Color].AsColorArray().SequenceEqual(mb[(int)Mesh.ArrayType.Color].AsColorArray()),"Forma e cores");
            }
        }
    }

    private void ValidarEstilos()
    {
        try
        {
            nome.Text="Teste";
            foreach(var estilo in Enum.GetValues<EstiloVisual>())
            {
                MudarEstilo(estilo);
                for(int i=-1;i<Aparencia.Modelos.Count;i++)
                {
                    Selecionar(i);
                    Exigir(visual==Aparencia.Inicial(i,estilo),"Modelo e estilo");
                    var original=visual;
                    Avancar();
                    foreach(var c in Enum.GetValues<Classe>())Escolher(c);
                    Alternar(false);
                    Exigir(visual==original,"Troca de classe");
                }
                Selecionar(-1);
                Editar(visual with {Corte=Corte.TrancasCurtas,Barba=BarbaVisual.Curta,
                    Corpo=CorpoVisual.Esbelto,Olhar=Olhar.Estreito});
                var manual=visual;
                Avancar();
                Escolher(Classe.Guerreiro);
                Alternar(false);
                Exigir(visual==manual,"Edição manual");
            }
            GD.Print("PASS I.3.2 criação manual, 12 variantes e seis classes");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }

    private async void ValidarCriacao()
    {
        try
        {
            bool validarItens=OS.GetCmdlineUserArgs().Contains("--validar-itens");
            string dir=ProjectSettings.GlobalizePath(validarItens?"res://testes/etapa-20/criacao/":OS.GetCmdlineUserArgs().Contains("--validar-18c2")?"res://testes/etapa-18c.2/criacao/":"res://testes/etapa-18c.1/");
            System.IO.Directory.CreateDirectory(dir);
            async Task Foto(string arquivo)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                if(mundo==null) Exigir(img.GetPixel(286,420)!=img.GetPixel(100,420),"Prévia vazia");
                Exigir(img.SavePng(dir+arquivo+".png")==Error.Ok,"Captura");
            }
            var tempos=new List<double>();
            void Clicar(Button b)
            {
                var t=Stopwatch.GetTimestamp();
                foreach(bool pressionado in new[]{true,false})
                {
                    var pos=b.GetGlobalRect().GetCenter();
                    using var evento=new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=pressionado,
                        Position=pos,GlobalPosition=pos,ButtonMask=pressionado?MouseButtonMask.Left:0};
                    GetViewport().PushInput(evento,true);
                }
                if(b!=confirmar) tempos.Add(Stopwatch.GetElapsedTime(t).TotalMilliseconds);
            }
            string[] direita={"Espada","Arco","Adaga","Cajado","Machado","Espada"};
            float minimo=float.PositiveInfinity;
            void Conferir(Avatar a,Classe c)
            {
                void Verificar(Marker3D mao,string? item)
                {
                    Exigir(mao.GetChildCount()==(item==null?0:1),"Quantidade "+c);
                    if(item==null) return;
                    var p=mao.GetChild<Node3D>(0);
                    var mesh=p.GetChild<MeshInstance3D>(0);
                    var osso=mao.GetParent<Node3D>();
                    var t=osso.Transform*mao.Transform*p.Transform*mesh.Transform;
                    float baixo=mesh.Mesh.SurfaceGetArrays(0)[0].AsVector3Array().Min(v=>(t*v).Y);
                    minimo=Math.Min(minimo,baixo);
                    Exigir(baixo>0,$"{item} atravessa o chão em repouso ({baixo})");
                    var punho=osso.GetChild<Node3D>(0);
                    Exigir((punho.Transform*(Vector3.Up*3)).IsEqualApprox(mao.Position) &&
                        punho.Basis.Y.Normalized().IsEqualApprox(mao.Basis.Y),"Cabo fora do punho "+item);
                    Exigir(p.Position==Vector3.Zero && p.GetChildCount()==1 &&
                        p.GetChild<MeshInstance3D>(0).Name.ToString()==item,"Encaixe "+item);
                }
                Verificar(a.EmpunhaduraD,direita[(int)c]);
                Verificar(a.EmpunhaduraE,c==Classe.Ladino?"Adaga":c==Classe.Paladino?"Escudo":null);
            }
            await Foto("inicio");
            Clicar(entrar);
            Exigir(mundo==null && aviso.Text.Length>0,"Nome em branco");
            nome.Text="Lia da Serra";
            nome.EmitSignal(LineEdit.SignalName.TextChanged,nome.Text);
            for(int i=0;i<6;i++)
            {
                Clicar(abas[i+1]);
                Exigir(visual==Aparencia.Inicial(i,EstiloVisual.Masculino) && nome.Text=="Lia da Serra","Troca de modelo");
                Anatomia(previa);
                var original=visual;
                Clicar(entrar);
                foreach(var (c,b) in opcoes)
                {
                    Clicar(b);
                    Exigir(classe==c && visual==original && nome.Text=="Lia da Serra","Independência");
                    Conferir(previa,c);
                    if(i==3)
                    {
                        await Foto($"classe-{c}");
                        Girar(-90);
                        await Foto($"classe-{c}-perfil");
                        Girar(0);
                    }
                }
                Clicar(voltarClasse);
                Exigir(entrar.Visible && classe==Classe.Paladino && visual==original,"Volta ao modelo");
                if(i is 1 or 3)
                {
                    Zoom(-.7f);
                    await Foto($"silvane-{i}-frente");
                    Girar(-90);
                    await Foto($"silvane-{i}-perfil");
                    Girar(180);
                    await Foto($"silvane-{i}-costas");
                    Girar(0);
                    Zoom(.7f);
                }
                visual.Montar().Criar(verificarRegiao:true).Free();
            }
            GD.Print($"PASS altura mínima {minimo:F2}, 36 pares, seis modelos, nome, apoio, mãos e equivalência da varredura integral");
            await Foto("paladino");
            void TestarMundo()
            {
                var a=visual;
                Clicar(entrar);
                var escolhida=classe;
                Clicar(confirmar);
                var primeiro=mundo;
                confirmar.EmitSignal(BaseButton.SignalName.Pressed);
                Exigir(primeiro!=null && primeiro==mundo && mundo!.ClasseInicial==escolhida &&
                    mundo.Equipado==Equipamento.Inicial(escolhida),"Confirmação única");
                Conferir(mundo!.Personagem,escolhida);
                Exigir(mundo!=null && mundo.NomeJogador==nome.Text && mundo.VisualInicial==a,"Dados no mundo");
                Comparar(previa,mundo!.Personagem);
                var p=mundo.Jogador.Posicao;
                for(int i=0;i<15;i++) mundo.Mover(new(1,0),false,1f/60);
                Exigir(mundo.Jogador.Posicao!=p,"Movimento");
            }
            TestarMundo();
            await Foto("mundo-modelo");
            Voltar();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Clicar(voltarClasse);
            Clicar(abas[4]);
            Clicar(entrar);
            Clicar(opcoes[Classe.Patrulheiro]);
            Clicar(voltarClasse);
            TestarMundo();
            await Foto("mundo-arco");
            Voltar();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Clicar(voltarClasse);
            Clicar(abas[0]);
            foreach(var b in avancos.Concat(cores.Select(c=>c[1])))
            {
                var anterior=visual;
                var figura=previa;
                Clicar(b);
                Exigir(anterior!=visual && previa!=figura,"Edição");
            }
            Exigir(visual==new Aparencia(Especie.Silvane,CorpoVisual.Robusto,Corte.Franja,BarbaVisual.Curta,
                1,1,1,RoupaVisual.Faixa,Olhar.Estreito){PaletaComum=true},"Opções manuais");
            Anatomia(previa);
            await Foto("manual");
            using var clique=new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true};
            using var arrasto=new InputEventMouseMotion{ButtonMask=MouseButtonMask.Left,Relative=new(-90/.65f,0)};
            clique.Position=clique.GlobalPosition=new(286,406);
            arrasto.Position=arrasto.GlobalPosition=new(148,406);
            GetViewport().PushInput(clique,true);
            GetViewport().PushInput(arrasto,true);
            clique.Pressed=false;
            GetViewport().PushInput(clique,true);
            Exigir(Math.Abs(angulo+90)<.01f,"Rotação");
            await Foto("perfil");
            using var roda=new InputEventMouseButton{ButtonIndex=MouseButton.WheelUp,Pressed=true,
                Position=new(286,406),GlobalPosition=new(286,406)};
            GetViewport().PushInput(roda,true);
            roda.Pressed=false;
            GetViewport().PushInput(roda,true);
            Exigir(camera.Size<3,"Zoom");
            var escolhido=visual;
            Clicar(entrar);
            Clicar(opcoes[Classe.Mago]);
            Clicar(opcoes[Classe.Ladino]);
            Clicar(voltarClasse);
            Exigir(visual==escolhido && classe==Classe.Ladino && nome.Text=="Lia da Serra",$"Volta à edição {classe} {visual==escolhido} {nome.Text} {entrar.Visible}");
            TestarMundo();
            await Foto("mundo-manual");
            using var tecla=new InputEventKey{Pressed=true,Keycode=Key.F2};
            GetViewport().PushInput(tecla,true);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Exigir(mundo==null && pagina.Visible && visual==escolhido && nome.Text=="Lia da Serra","Retorno");
            await Foto("retorno");
            if(OS.GetCmdlineUserArgs().Contains("--validar-18c2"))
            {
                foreach(var c in Enum.GetValues<Classe>())
                {
                    Escolher(c);
                    Explorar();
                    var terreno=mundo!;
                    for(int i=0;i<60;i++) terreno.Mover(new(1,0),i==24,1f/60,true);
                    terreno.TestarTravessiaEquipada();
                    if(validarItens)
                    {
                        terreno.Reiniciar();
                        Conferir(terreno.Personagem,c);
                        Exigir(!terreno.Bolsa.Iniciar(c) && terreno.Bolsa.Equipado==Equipamento.Inicial(c),"Repetição após R");
                        using var abrir=new InputEventKey{Keycode=Key.I,Pressed=true};
                        GetViewport().PushInput(abrir,true);
                        Exigir(Input.MouseMode==Input.MouseModeEnum.Visible,"Abrir inventário");
                        await Foto($"inventario-{c}");
                        abrir.Pressed=false;
                        GetViewport().PushInput(abrir,true);
                    }
                    Voltar();
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
            }
            using var processo=Process.GetCurrentProcess();
            GD.Print($"PASS edição, giro, zoom, nome, F2 e três explorações com malhas e cores iguais. Mediana={tempos.Order().ElementAt(tempos.Count/2):F2} ms pior={tempos.Max():F2} ms pico={processo.PeakWorkingSet64}");
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
