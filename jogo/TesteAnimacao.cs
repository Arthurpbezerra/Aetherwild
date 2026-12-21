using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Cubetuzas.Figuras;
using Godot;
using D=System.Numerics.Vector2;
using V=System.Numerics.Vector3;

public partial class TesteAnimacao : Node3D
{
    private const float U=(float)Escalas.VoxelFigura,Dt=1f/60;
    private static void Verificar(bool ok,string erro)
    {
        if(!ok) throw new Exception(erro);
    }

    private static Aabb Limites(Avatar a,Osso osso)
        {
            var no=a[osso];
            var parte=no.GetChild<Node3D>(0);
            var mesh=parte.GetChild<MeshInstance3D>(0);
            return (no.Transform*parte.Transform*mesh.Transform)*mesh.GetAabb();
        }
    private static void Anatomia(Avatar a)
    {
        Aabb Caixa(Osso id)=>Limites(a,id);
        var cabeca=Caixa(Osso.Cabeca);
        Verificar(cabeca.End.Y==25 && cabeca.Position.Y==Caixa(Osso.Peito).End.Y,"Altura e gola");
        var direita=Caixa(Osso.PeD);
        var esquerda=Caixa(Osso.PeE);
        Verificar(direita.Position.Y==0 && esquerda.Position.Y==0 && direita.End.X<esquerda.Position.X,"Solas");
        Verificar(direita.End.Y==3 && esquerda.End.Y==3 && Caixa(Osso.Peito).Position.Y==7,"Botas e cintura");
        var calca=a[Osso.Calca].GetChild<Node3D>(0).GetChild<MeshInstance3D>(0).Mesh;
        Verificar(calca.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array().All(p=>Math.Abs(p.X-32)>=1),"Vão da calça");
        foreach(bool esq in new[]{true,false})
        {
            var manga=Caixa(esq?Osso.OmbroE:Osso.OmbroD);
            var mao=Caixa(esq?Osso.MaoE:Osso.MaoD);
            float vao=manga.Position.Y-mao.End.Y;
            GD.Print($"mão {mao.GetCenter()} vão={vao:F3}");
            Verificar(vao>=1 && vao<=2 && mao.End.Y>=7 && mao.Position.Y<7,"Punho na cintura");
        }
        GD.Print($"PASS altura={cabeca.End.Y} cabeça={cabeca.Size} vão botas={esquerda.Position.X-direita.End.X}");
    }

    private static void Ciclo(Avatar a)
    {
        a.Reiniciar(0);
        var inicio=a[Osso.Peito].Position;
        a.Avancar(V.Zero,true,.75f);
        Verificar(inicio.DistanceTo(a[Osso.Peito].Position)>.1f,"Respiração");
        var anterior=V.Zero;
        for(int i=1;i<=120;i++)
        {
            a.Avancar(V.UnitY*(-.5f*U),true,Dt);
            var m=a.Movimento;
            bool esquerdo=m.Fase>=.5f;
            var pe=m.Pe(esquerdo);
            Verificar(pe.Y==0 && m.Pe(!esquerdo).Y>=0,"Apoio");
            if(i>48 && i%16!=0 && (i-1)%16!=0)
                Verificar(Math.Abs(pe.Z-anterior.Z+.5f)<.001f,"Deslizamento no plano");
            anterior=pe;
            foreach(bool esq in new[]{true,false})
            {
                var mao=a[esq?Osso.MaoE:Osso.MaoD];
                Verificar(Limites(a,esq?Osso.MaoE:Osso.MaoD).GetCenter().DistanceTo(mao.Position)<.001f,"Centro do punho");
                var perna=a[esq?Osso.PeE:Osso.PeD];
                Verificar(Math.Abs(perna.Position.Y-2-m.Pe(esq).Y)<.001f,"Tornozelo");
            }
            Verificar(a[Osso.Cabeca].Position.DistanceTo(a[Osso.Peito].Transform*(Vector3.Up*5))<.001f,"Pescoço");
        }
        for(int i=0;i<12;i++)
        {
            float peso=a.Movimento.Peso;
            a.Avancar(V.Zero,true,Dt);
            Verificar(a.Movimento.Peso<=peso && peso-a.Movimento.Peso<.1f,"Transição");
        }
        Verificar(a.Movimento.Peso==0 && a.Movimento.Pe(false)==V.Zero && a.Movimento.Pe(true)==V.Zero,"Repouso");
        GD.Print("PASS respiração, apoio, encaixes, transição e repouso");
        for(int i=0;i<6;i++)
        {
            long t=Stopwatch.GetTimestamp();
            for(int j=0;j<600;j++) a.Avancar(V.UnitY*.1f,true,Dt);
            GD.Print(FormattableString.Invariant($"600 poses #{i} {Stopwatch.GetElapsedTime(t).TotalMilliseconds:F3} ms"));
        }
    }

    private async Task Foto(string nome)
    {
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        using var img=GetViewport().GetTexture().GetImage();
        var dir=ProjectSettings.GlobalizePath("res://testes/etapa-11e.3/");
        System.IO.Directory.CreateDirectory(dir);
        Verificar(img.SavePng(dir+nome+".png")==Error.Ok,nome);
        GD.Print($"PASS {nome}");
    }

    // O mesmo percurso alimenta a verificação e os quadros do painel.
    private static void Percurso(Avatar a,Terreno cena,int fim)
    {
        var corpo=new Cubetuzas.Exploracao.Corpo(cena.Mundo,new V(22.5f,11.5f,23));
        a.Reiniciar(Mathf.Pi/2);
        int degraus=0,alternancias=0;
        float anterior=0,folga=100,maximo=0;
        bool subiu=false,caiu=false,pousou=false;
        for(int i=1;i<=fim;i++)
        {
            var origem=corpo.Posicao;
            corpo.Avancar(i<=190?D.UnitX:D.Zero,i==211,Dt,6);
            var delta=corpo.Posicao-origem;
            if(corpo.NoChao && delta.Z>.8f) degraus++;
            var d=a[Osso.MaoD].Position;
            var e=a[Osso.MaoE].Position;
            a.Avancar(delta,corpo.NoChao,Dt);
            Encaixes(a);
            var direita=Limites(a,Osso.MaoD);
            var esquerda=Limites(a,Osso.MaoE);
            var torso=Limites(a,Osso.Peito);
            folga=Math.Min(folga,Math.Min(torso.Position.X-direita.End.X,esquerda.Position.X-torso.End.X));
            maximo=Math.Max(maximo,Math.Max(d.DistanceTo(direita.GetCenter()),e.DistanceTo(esquerda.GetCenter())));
            if(corpo.NoChao)
                Verificar(Math.Abs(Math.Min(Limites(a,Osso.PeD).Position.Y,Limites(a,Osso.PeE).Position.Y))<.001f,"Sola no piso");
            if(i>12 && i<=190)
            {
                float centro=2.5f-2.05f*a.Movimento.Peso;
                float z=direita.GetCenter().Z-centro;
                Verificar(Math.Abs(z+esquerda.GetCenter().Z-centro)<.001f,"Alternância");
                if(z*anterior<0) alternancias++;
                anterior=z;
            }
            var gesto=a.Movimento.Mao(true);
            if(i==214) Verificar(gesto.Z<-.4f,"Impulsão");
            if(i>220 && delta.Z>0 && gesto.Z>.7f) subiu=true;
            if(!corpo.NoChao && delta.Z<0 && gesto.X>1) caiu=true;
            if(caiu && corpo.NoChao && gesto.Y<-.15f) pousou=true;
        }
        if(fim!=320) return;
        GD.Print($"degraus={degraus} alternâncias={alternancias} folga={folga:F3} máximo/tick={maximo:F3}");
        Verificar(degraus==3 && alternancias>=15 && folga>0 && maximo<1.25f,"Arcos e tronco");
        Verificar(subiu && caiu && pousou,"Fases aéreas");
        foreach(bool esq in new[]{false,true})
        {
            float vao=Limites(a,esq?Osso.OmbroE:Osso.OmbroD).Position.Y-Limites(a,esq?Osso.MaoE:Osso.MaoD).End.Y;
            GD.Print($"vão após pouso={vao:F3}");
            Verificar(vao>=1 && vao<=2,"Retorno à cintura");
        }
        GD.Print("PASS mãos no piso, degraus, salto, pouso e repouso");
    }
    private async Task Sequencia(Terreno cena)
    {
        var painel=new Node3D();
        AddChild(painel);
        var cam=new Camera3D {Projection=Camera3D.ProjectionType.Orthogonal,Size=66*U,Position=new(0,0,6)};
        painel.AddChild(cam);
        cam.Current=true;
        AjusteD[] estudos={AjusteD.Controle,AjusteD.Cabelo,AjusteD.Cranio,AjusteD.Topo,
            AjusteD.Ombros,AjusteD.Orelhas,AjusteD.Punhos,AjusteD.Proposta};
        var variantes=new Avatar[estudos.Length];
        for(int i=0;i<estudos.Length;i++)
        {
            var a=variantes[i]=new Avatar(visual:new(){Ajustes=estudos[i]});
            painel.AddChild(a.Raiz);
            a.Raiz.Position=new Vector3((i%4-1.5f)*24,i<4?2:-28,0)*U;
            float largura=Limites(a,Osso.OmbroE).End.X-Limites(a,Osso.OmbroD).Position.X;
            if(estudos[i]==AjusteD.Proposta)
                Verificar(largura is >16.6f and <16.7f,"Largura dos ombros");
            GD.Print($"{estudos[i]} ombros={largura:F3} altura={Limites(a,Osso.Cabeca).End.Y}");
        }
        await Foto("variantes");
        foreach(var a in variantes) a.Raiz.Free();
        var poses=new Avatar[8];
        for(int i=0;i<8;i++)
        {
            var a=poses[i]=new Avatar();
            painel.AddChild(a.Raiz);
            a.Raiz.Position=new Vector3((i%4-1.5f)*24,i<4?2:-28,0)*U;
            a.Reiniciar(1.12f);
            var frente=new V(Mathf.Sin(1.12f),-Mathf.Cos(1.12f),0);
            for(int j=0;j<48+6*i;j++) a.Avancar(frente*(.5f*U),true,Dt);
        }
        await Foto("ciclo");
        for(int i=0;i<8;i++)
        {
            var a=poses[i];
            a.Reiniciar(.48f);
            var frente=new V(Mathf.Sin(.48f),-Mathf.Cos(.48f),0);
            for(int j=0;j<60;j++) a.Avancar(frente*(.5f*U),true,Dt);
            for(int j=0;j<i*2;j++) a.Avancar(V.Zero,true,Dt);
        }
        await Foto("parada");
        int[] quadros={21,22,72,112,214,230,255,269};
        for(int i=0;i<8;i++)
        {
            Percurso(poses[i],cena,quadros[i]);
            poses[i].Raiz.Rotation=new Vector3(0,.68f,0);
        }
        await Foto("degraus-salto");
        for(int i=0;i<8;i++)
        {
            var a=poses[i];
            if(i>=4) a.Raiz.RotateY(Mathf.Pi);
            Encaixes(a);
            Marcar(a.EmpunhaduraD,Colors.Orange);
            Marcar(a.EmpunhaduraE,Colors.Cyan);
            Marcar(a.Costas,Colors.Lime);
        }
        await Foto("encaixes");
        painel.Free();
    }

    private static void Marcar(Marker3D p,Color cor)
    {
        var material=new StandardMaterial3D{AlbedoColor=cor,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
        p.AddChild(new MeshInstance3D{Mesh=new BoxMesh{Size=new(.5f,7,.5f)},MaterialOverride=material});
        p.AddChild(new MeshInstance3D{Mesh=new BoxMesh{Size=new(.6f,.6f,2)},Position=new(0,3,-1),MaterialOverride=material});
    }

    private static void Encaixes(Avatar a)
    {
        void Conferir(Marker3D p,Osso osso,Vector3 pos,float graus)
        {
            var esperado=a[osso].GlobalTransform*new Transform3D(
                new Basis(Vector3.Back,Mathf.DegToRad(graus)),pos);
            Verificar(p.GetParent()==a[osso] && p.GlobalTransform.IsEqualApprox(esperado),p.Name);
        }
        Conferir(a.EmpunhaduraD,Osso.MaoD,Vector3.Zero,-17);
        Conferir(a.EmpunhaduraE,Osso.MaoE,Vector3.Zero,17);
        Conferir(a.Costas,Osso.Peito,new(0,1.5f,-7),0);
    }

    private void Combinacoes()
    {
        PaletaD[] paletas={new(),new(){Pele=new("985538"),Cabelo=new("DB952A"),Tunica=new("673CA5")},
            new(){Pele=new("C68256"),Cabelo=new("292338"),Tunica=new("488544")}};
        var variantes=new System.Collections.Generic.HashSet<string>();
        foreach(var paleta in paletas)
        for(int i=0;i<4;i++)
        {
            var modelo=new ModeloD{Paleta=paleta,Crista=(i&2)!=0,Barba=(i&1)!=0};
            var a=new Avatar(visual:modelo);
            AddChild(a.Raiz);
            var malha=a[Osso.Cabeca].GetChild<Node3D>(0).GetChild<MeshInstance3D>(0).Mesh;
            var dados=malha.SurfaceGetArrays(0);
            var vertices=dados[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var cores=dados[(int)Mesh.ArrayType.Color].AsColorArray();
            variantes.Add($"{vertices.Length}/{cores.Sum(c=>c.R+c.G+c.B)}");
            Verificar(Limites(a,Osso.Cabeca).End.Y==25,"Altura das variantes");
            a.Avancar(V.UnitX*.1f,true,Dt);
            Encaixes(a);
            a.Raiz.Free();
        }
        Verificar(variantes.Count==12,"Variantes repetidas");
        GD.Print("PASS 12 combinações D com três encaixes");
    }

    private static void Rosto()
    {
        foreach(bool crista in new[]{false,true})
        {
            V[] Amostra(ModeloD modelo)
            {
                modelo.Crista=crista;
                V[] pontos=[];
                modelo.Criar(conferir:(g,cores)=>{
                    V Cor(int x,int y,int z)=>cores[g[x+32,y+32,z]];
                    foreach(int inicio in new[]{-9,3})
                    {
                        int brilhos=0;
                        for(int x=inicio;x<inicio+6;x++)
                        for(int z=31;z<37;z++)
                        {
                            Verificar(Cor(x,-12,z)==V.Zero && Cor(x,-11,z)==V.Zero,"Recorte ocular");
                            var cor=Cor(x,-10,z);
                            Verificar(cor!=V.Zero,"Olho incompleto");
                            if(z>=35 && x>=(inicio<0?-7:3) && x<(inicio<0?-5:5))
                                Verificar(cor==V.One,"Reflexo da 11b");
                            if(cor==V.One) brilhos++;
                        }
                        Verificar(brilhos==4,"Brilho");
                    }
                    foreach(int x in new[]{-13,12})
                    {
                        for(int y=-12;y< -5;y++)
                            Verificar(Cor(x,y,32)==V.Zero,"Orelha coberta");
                        Verificar(Cor(x,-5,32)==Cor(0,-10,30),"Orelha sem pele");
                    }
                    pontos=[Cor(0,-10,30),Cor(-5,-11,37),Cor(-6,-10,31),Cor(0,4,43)];
                }).Free();
                return pontos;
            }
            var a=Amostra(new());
            var b=Amostra(new(){Paleta=new(){Pele=new("985538")}});
            var c=Amostra(new(){Paleta=new(){Cabelo=new("DB952A")}});
            Verificar(a[0]!=b[0] && a.Skip(1).SequenceEqual(b.Skip(1)) &&
                a[0]==c[0] && a[1]!=c[1] && a[2]==c[2] && a[3]!=c[3],"Paletas D");
            GD.Print($"PASS recorte, brilhos e paletas D crista={crista}");
        }
    }
    private static void Projecao(Avatar avatar,Camera3D cam,string nome)
    {
        var meshes=avatar.Raiz.FindChildren("*","MeshInstance3D",true,false)
            .Cast<MeshInstance3D>().Where(m=>m.IsVisibleInTree()).ToArray();
        var cabeca=Limites(avatar,Osso.Cabeca);
        Verificar(cabeca.Size.IsEqualApprox(new Vector3(14,12,12)) && cabeca.End.Y==25,"Proporções");
        foreach(var mesh in meshes)
        {
            var escala=mesh.GlobalTransform.Basis.Scale;
            Verificar(escala.IsEqualApprox(Vector3.One*U/2),"Escala global");
        }
        string Razao(bool rosto)
        {
            var min=new Vector2(float.MaxValue,float.MaxValue);
            var max=-min;
            foreach(var mesh in meshes)
            {
                if(rosto && !avatar[Osso.Cabeca].IsAncestorOf(mesh)) continue;
                foreach(var v in mesh.Mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array())
                {
                    var p=cam.UnprojectPosition(mesh.GlobalTransform*v);
                    min=min.Min(p);
                    max=max.Max(p);
                }
            }
            var tamanho=max-min;
            return $"{tamanho.X:F1}x{tamanho.Y:F1} ({tamanho.X/tamanho.Y:F3})";
        }
        var alvo=avatar.Raiz.GlobalPosition+Vector3.Up*1.25f;
        GD.Print($"{nome} janela={cam.GetViewport().GetVisibleRect().Size} distância ao alvo={cam.GlobalPosition.DistanceTo(alvo):F2} FOV={cam.Fov} cabeça={Razao(true)} figura={Razao(false)}");
    }
    public override async void _Ready()
    {
        try
        {
            bool render=OS.GetCmdlineUserArgs().Contains("--capturar");
            RenderingServer.SetDefaultClearColor(new Color("152339"));
            var a=new Avatar();
            AddChild(a.Raiz);
            Rosto();
            Combinacoes();
            Anatomia(a);
            Ciclo(a);
            a.Raiz.Free();

            var cena=GD.Load<PackedScene>("res://Terreno.tscn").Instantiate<Terreno>();
            cena.Historico=true; cena.Automatico=true;
            cena.Semente=42;
            AddChild(cena);
            var prova=new Avatar();
            AddChild(prova.Raiz);
            Percurso(prova,cena,320);
            prova.Raiz.Free();
            if(render)
            {
                var camera=GetViewport().GetCamera3D()!;
                cena.Visible=false;
                camera.Current=false;
                await Sequencia(cena);
                cena.Visible=true;
                camera.Current=true;
            }
            var avatar=cena.Personagem;
            Verificar(avatar.Raiz.Visible,"Terceira pessoa inicial");
            if(render)
            {
                async Task Vista(string nome)
                {
                    await Foto(nome);
                    var volta=avatar.Raiz.Rotation;
                    avatar.Raiz.RotateY(Mathf.Pi);
                    await Foto(nome+"-frente");
                    Projecao(avatar,GetViewport().GetCamera3D()!,nome);
                    avatar.Raiz.Rotation=volta;
                }
                await Vista("exploracao");
                cena.Reiniciar(true);
                await Vista("lago");
                cena.Reiniciar();
                var cam=GetViewport().GetCamera3D()!;
                var original=cam.Transform;
                var ambiente=cam.Environment;
                var rot=avatar.Raiz.Rotation;
                cam.Environment=null;
                cam.CullMask=2;
                avatar.Raiz.Rotation=Vector3.Zero;
                var centro=avatar.Raiz.Position+Vector3.Up*12.5f*U;
                cam.LookAtFromPosition(centro+Vector3.Back*4.6f,centro);
                await Foto("perspectiva");
                Projecao(avatar,cam,"perspectiva nivelada");
                cam.LookAtFromPosition(centro+Vector3.Back*5.2f,centro);
                await Foto("recuo");
                Projecao(avatar,cam,"recuo");
                cam.Fov=68;
                await Foto("recuo-68");
                Projecao(avatar,cam,"recuo com zoom");
                cam.Fov=75;
                cam.LookAtFromPosition(centro+Vector3.Back*4.6f,centro);
                cam.SetOrthogonal(30*U,.05f,100);
                Projecao(avatar,cam,"ortográfica");
                var frontal=cam.Transform;
                cam.LookAtFromPosition(centro+Vector3.Up*5,centro,Vector3.Forward);
                await Foto("topo");
                cam.Transform=frontal;
                using var painel=Image.CreateEmpty(780,300,false,Image.Format.Rgba8);
                for(int i=0;i<3;i++)
                {
                    avatar.Raiz.RotationDegrees=new(0,new[]{0,-90,180}[i],0);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var img=GetViewport().GetTexture().GetImage();
                    int h=img.GetHeight(),w=h*26/30;
                    using var recorte=img.GetRegion(new Rect2I((img.GetWidth()-w)/2,0,w,h));
                    recorte.Resize(260,300,Image.Interpolation.Nearest);
                    painel.BlitRect(recorte,new Rect2I(0,0,260,300),new Vector2I(260*i,0));
                }
                painel.FillRect(new Rect2I(8,25,2,250),new Color("527283"));
                foreach(int h in new[]{0,11,22,25}) painel.FillRect(new Rect2I(8,274-h*10,10,2),new Color("eec271"));
                Verificar(painel.SavePng("res://testes/etapa-11e.3/regua.png")==Error.Ok,"Régua");
                cam.CullMask=0xfffff;
                cam.Environment=ambiente;
                cam.SetPerspective(75,.05f,4000);
                cam.Transform=original;
                avatar.Raiz.Rotation=rot;
            }
            cena.AlternarCamera();
            Verificar(!avatar.Raiz.Visible,"Primeira pessoa");
            cena.AlternarCamera();
            for(int i=0;i<40;i++)
            {
                cena.Mover(D.UnitY,false,Dt);
                Verificar(cena.Jogador.NoChao && avatar.Raiz.Position.IsEqualApprox(MalhaGodot.World(cena.Jogador.Posicao)),"Raiz");
            }
            Verificar(avatar.Movimento.Peso==1 && avatar.Raiz.Visible,"Caminhada na cena");
            if(render) await Foto("caminhada");
            for(int i=0;i<15;i++) cena.Mover(D.Zero,false,Dt);
            Verificar(avatar.Movimento.Peso==0,"Parada na cena");
            cena.Mover(D.Zero,true,Dt);
            Verificar(!cena.Jogador.NoChao && avatar.Movimento.Peso==0,"Ciclo no ar");
            GD.Print("PASS integração com exploração");
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
