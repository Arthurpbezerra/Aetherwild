using System;
using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private Brumelo? animal;
    private BrumeloVisual? figuraAnimal;

    private void SituarBrumelo(int x,int y)
    {
        if(Automatico || Continente==null) return;
        if(Continente.Inicio==(x,y) && animal?.Amigo!=true)
        {
            animal=Brumelo.Encontrar(Mundo,Jogador.Posicao);
            if(animal!=null && figuraAnimal==null)
            {
                figuraAnimal=new();
                IluminarFigura(figuraAnimal.Raiz);
                AddChild(figuraAnimal.Raiz);
            }
        }
        AvancarBrumelo(0);
    }

    private void AvancarBrumelo(float dt)
    {
        if(animal==null || figuraAnimal==null) return;
        if(animal.Amigo && Jogador.NoChao && !esquiva.Ativa) animal.Reagrupar(Jogador.Posicao);
        bool ativo=V.DistanceSquared(Jogador.Posicao,animal.Posicao)<32*32 &&
            (animal.Amigo || Brumelo.Livre(Mundo,animal.Posicao));
        figuraAnimal.Raiz.Visible=ativo;
        Jogador.Animal=ativo && !animal.Amigo?animal:null;
        if(!ativo) return;
        if(dt>0) animal.Avancar(Jogador.Posicao,dt,Bolsa.Quantidade(Recurso.Fruta)>0);
        if(ativo && !encontrou && animal.Perto(Jogador.Posicao)) encontrou=true;
        figuraAnimal.Atualizar(animal,dt);
    }

    private static void TestarObstaculos()
    {
        foreach(string caso in new[]{"parede","água","precipício","teto"})
        {
            var dados=new Cubetuzas.Voxels.Secoes();
            dados.Adicionar(new(0,0,0),g=>{
                for(int x=0;x<32;x++)
                for(int y=0;y<32;y++)
                {
                    if(x!=10 || caso!="precipício") g[x,y,1]=1;
                    if(x!=10) continue;
                    if(caso=="parede") g[x,y,2]=1;
                    if(caso=="água") g[x,y,2]=Cubetuzas.Voxels.Liquido.Id;
                    if(caso=="teto") g[x,y,3]=1;
                }
            });
            var b=new Brumelo(dados,new(7,5,2),new(13,5,2));
            for(int i=0;i<18;i++) b.Avancar(new(25,5,2),.25f);
            Verificar(b.Posicao.X is >9 and <9.51f && Brumelo.Livre(dados,b.Posicao),caso);
            var jogador=new Corpo(dados,new(6,5,2)){Animal=b};
            for(int i=0;i<60;i++) jogador.Avancar(System.Numerics.Vector2.UnitX,false,1f/60);
            Verificar(jogador.Posicao.X>8 && jogador.Posicao.X<=b.Posicao.X-Brumelo.Contato,"Contato lateral");
        }
        GD.Print("PASS parede, água, precipício, teto e contato lateral");
    }

    private async void ValidarBrumelo()
    {
        try
        {
            SetPhysicsProcess(false);
            TestarObstaculos();
            var b=animal??throw new InvalidOperationException("Sem trecho plano");
            const float dt=1f/60;
            var dir=ProjectSettings.GlobalizePath("res://testes/etapa-21/");
            System.IO.Directory.CreateDirectory(dir);
            async System.Threading.Tasks.Task Foto(string nome)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var imagem=GetViewport().GetTexture().GetImage();
                Verificar(imagem.SavePng(dir+nome+".png")==Error.Ok,"Captura");
            }
            var p=b.Posicao;
            GD.Print($"início {Jogador.Posicao} animal {p}");
            await Foto("inicio");
            for(int i=0;i<60;i++) AvancarBrumelo(dt);
            Verificar(b.Posicao==p && b.Estado==Comportamento.Repouso,"Repouso");
            for(int i=0;i<115;i++) AvancarBrumelo(dt);
            Verificar(b.Percurso>.8f && b.Estado==Comportamento.Passeio,"Passeio");
            await Foto("passeio");
            for(int i=0;i<180 && b.Estado!=Comportamento.Alerta;i++)
            {
                var rumo=b.Posicao-Jogador.Posicao;
                Mover(System.Numerics.Vector2.Normalize(new(rumo.X,rumo.Y)),false,dt);
                AvancarBrumelo(dt);
            }
            Verificar(b.Estado==Comportamento.Alerta,"Aproximação");
            var perto=b.Posicao;
            yaw=Mathf.Atan2(Jogador.Posicao.X-perto.X,perto.Y-Jogador.Posicao.Y);
            pitch=-.56f;
            AlternarCamera();
            for(int i=0;i<25;i++) AvancarBrumelo(dt);
            await Foto("alerta");
            for(int i=0;i<45;i++) AvancarBrumelo(dt);
            GD.Print($"passeio={V.Distance(p,perto):F2} fuga={V.Distance(perto,b.Posicao):F2} estado={b.Estado}");
            Verificar(b.Estado==Comportamento.Fuga && V.Distance(perto,b.Posicao)>1 &&
                V.Distance(b.Posicao,Jogador.Posicao)>V.Distance(perto,Jogador.Posicao),"Fuga");
            await Foto("reacao");
            for(int i=0;i<600;i++) b.Avancar(p+V.UnitX*18,dt);
            Verificar(b.Percurso>7,"Retorno ao passeio");
            var t=System.Diagnostics.Stopwatch.GetTimestamp();
            for(int i=0;i<3600;i++)
            {
                AvancarBrumelo(dt);
                Verificar(b.Posicao.Z==p.Z && Brumelo.Livre(Mundo,b.Posicao),"Apoio");
            }
            GD.Print($"3600 atualizações com verificação {System.Diagnostics.Stopwatch.GetElapsedTime(t).TotalMilliseconds:F2} ms");
            Reiniciar(true);
            Verificar(!figuraAnimal!.Raiz.Visible,"Fora da região");
            Reiniciar();
            Verificar(animal?.Posicao==p && figuraAnimal.Raiz.Visible,"Retorno ao início");
            GD.Print("PASS repouso, passeio, alerta, fuga, retorno e reinício");
            GetTree().Quit();
        }
        catch(Exception e) {GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
