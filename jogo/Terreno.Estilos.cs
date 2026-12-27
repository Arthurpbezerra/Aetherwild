using Godot;
using Cubetuzas.Voxels;
using System;
using System.Linq;
using V=System.Numerics.Vector3;
using System.Threading.Tasks;

public partial class Terreno
{
    private int estilo;
    private ColorRect? estudo;
    private static readonly string[] nomesEstilo=["A · Atual","B · Vibrante","C · Suave"];

    // Estudo temporário em tela. Não altera materiais, mapas de sombra ou a partida.
    private void Previa(int opcao)
    {
        estilo=opcao;
        if(opcao==0)
        {
            estudo?.Hide();
            return;
        }
        if(estudo==null)
        {
            var shader=new Shader{Code="""
                shader_type canvas_item;
                render_mode unshaded, blend_disabled;
                uniform sampler2D cena : hint_screen_texture, repeat_disable, filter_nearest;
                uniform bool suave;
                void fragment() {
                    vec3 cor=textureLod(cena,SCREEN_UV,0.0).rgb;
                    float l=dot(cor,vec3(.2126,.7152,.0722));
                    float sombra=1.0-smoothstep(.16,.58,l);
                    float sol=smoothstep(.31,.77,l);
                    float calor=1.0-smoothstep(.02,.22,cor.b-cor.r);
                    vec3 paleta=mix(vec3(l),cor,suave?1.06:1.16);
                    paleta=(paleta-.44)*(suave?.96:1.075)+.44;
                    paleta+=sombra*vec3(.012,.043,.115)*(suave?.55:1.0);
                    paleta+=sol*mix(vec3(.008,.028,.042),vec3(.073,.043,-.016),calor)*(suave?.57:1.0);
                    COLOR=vec4(clamp(paleta,0.0,1.0),1.0);
                }
                """};
            estudo=new ColorRect{Material=new ShaderMaterial{Shader=shader},MouseFilter=Control.MouseFilterEnum.Ignore};
            camada.AddChild(estudo);
            camada.MoveChild(estudo,0);
            estudo.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        }
        ((ShaderMaterial)estudo.Material).SetShaderParameter("suave",opcao==2);
        estudo.Show();
    }

    private async void CompararEstilos()
    {
        SetPhysicsProcess(false);
        SetProcessUnhandledInput(false);
        try
        {
            bool compararContato=OS.GetCmdlineUserArgs().Contains("--validar-24j");
            string pasta=compararContato?"res://testes/etapa-24j/":luzVibrante?"res://testes/etapa-24i/":"res://testes/etapa-24h/";
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            var partida=Jogador.Posicao;
            if(compararContato)
            {
                Verificar(contatoAtivo,"Padrão");
                for(int i=0;i<2;i++)
                {
                    using var teclaO=new InputEventKey{Keycode=Key.O,PhysicalKeycode=Key.O,Pressed=true};
                    GetViewport().PushInput(teclaO,true);
                    Verificar(contatoAtivo==(i==1),"Troca de contato");
                    teclaO.Pressed=false;
                    GetViewport().PushInput(teclaO,true);
                }
                GD.Print("PASS O · leve e completo");
            }
            int inicial=luzVibrante?alcanceSol:estilo;
            var atalho=luzVibrante?Key.K:Key.J;
            for(int n=1;n<=3;n++)
            {
                int esperado=(inicial+n)%3;
                using var tecla=new InputEventKey{Keycode=atalho,PhysicalKeycode=atalho,Pressed=true};
                GetViewport().PushInput(tecla,true);
                Verificar(Jogador.Posicao==partida && (luzVibrante?
                    alcanceSol==esperado && sol.ShadowEnabled==(esperado!=0):
                    estilo==esperado && estudo!.Visible==(esperado!=0)),
                    "Alternância pelo teclado");
                tecla.Pressed=false;
                GetViewport().PushInput(tecla,true);
            }
            GD.Print($"PASS tecla {atalho}, retorno sem deslocar o jogador");
            foreach(var filho in camada.GetChildren())if(filho is CanvasItem ui && filho!=estudo)ui.Hide();
            SetProcess(false);
            async Task Vista(string nome)
            {
                GD.Print($"{nome} pés={Jogador.Posicao} câmera={camera.GlobalTransform}");
                var original=camera.GlobalTransform;
                for(int i=0;i<3;i++)
                {
                    if(compararContato)
                    {
                        if(contatoAtivo!=(i==1))AlternarContato();
                        atmosfera.SsaoEnabled=i==2;
                        AtualizarContato();
                        GD.Print($"contato={contatoAtivo} SSAO={atmosfera.SsaoEnabled} apoios={apoios.Count(a=>a.Visible)}");
                    }
                    else if(luzVibrante)Sombras(i);else Previa(i);
                    for(int k=0;k<3;k++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var foto=GetViewport().GetTexture().GetImage();
                    Verificar(camera.GlobalTransform==original && foto.GetWidth()==1152 && foto.GetHeight()==768 &&
                        foto.SavePng(pasta+nome+"-"+(char)('A'+i)+".png")==Error.Ok,"Vista "+nome);
                }
                if(compararContato)
                {
                    atmosfera.SsaoEnabled=false;
                    if(!contatoAtivo)AlternarContato();
                    for(int k=0;k<3;k++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                }
                if(compararContato && nome is "quarto" or "bosque" or "coleta")
                {
                    // Repetir a vista inicial depois do deslocamento para detectar cintilação.
                    using var referencia=GetViewport().GetTexture().GetImage();
                    for(int passo=1;passo<=8;passo++)
                    {
                        camera.GlobalTransform=original.Translated(original.Basis.X*(Math.Min(passo,8-passo)*.025f));
                        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                        if(passo==4)
                        {
                            using var meio=GetViewport().GetTexture().GetImage();
                            Verificar(meio.SavePng(pasta+"giro-"+nome+".png")==Error.Ok,"Deslocamento");
                        }
                    }
                    using var retorno=GetViewport().GetTexture().GetImage();
                    int mudou=0,total=0;
                    for(int y=0;y<retorno.GetHeight();y+=5)
                    for(int x=0;x<retorno.GetWidth();x+=5)
                    {
                        var d=referencia.GetPixel(x,y)-retorno.GetPixel(x,y);
                        if(Math.Max(Math.Abs(d.R),Math.Max(Math.Abs(d.G),Math.Abs(d.B)))>8f/255)mudou++;
                        total++;
                    }
                    GD.Print($"retorno {nome} pontos={total} diferença acima de 8={mudou}");
                }
                if(luzVibrante){Sombras(inicial);return;}
                Previa(0);
                Verificar(estudo is {Visible:false},"Retorno à referência");
            }
            void Fixar(int x,int y,float giro,float inclinacao,bool externo)
            {
                terceira=externo;
                Posicionar(x,y,giro);
                pitch=inclinacao;
                AtualizarCamera();
            }
            Fixar(397,708,Mathf.Pi,-.16f,true);
            await Vista("vila");
            Fixar(397,702,Mathf.Pi,0,false);
            var casa=vila!.Ponto(0,13);
            camera.LookAtFromPosition(MalhaGodot.World(casa+new V(10,14,11)),
                MalhaGodot.World(casa+V.UnitZ*5),Vector3.Up);
            await Vista("telhado");
            if(luzVibrante)
            {
                var (x,y)=vila.Celula(-11,-8);
                Fixar(x,y,Mathf.Pi+.72f,-.33f,false);
                await Vista("quarto");
                Fixar(x,y,Mathf.Pi+2.32f,-.3f,false);
                await Vista("cama");
            }
            Fixar(397,689,Mathf.Pi,-.16f,false);
            await Vista("interior");
            var rio=Continente!.MargemRio()!.Value;
            Fixar(rio.X,rio.Y,rio.Angulo,-.25f,false);
            await Vista("margem");
            Fixar(527,737,-Mathf.Pi/2,-.19f,true);
            await Vista("bosque");
            Fixar(397,737,Mathf.Pi/2,-.22f,true);
            yaw+=Mathf.Pi;
            AtualizarCamera();
            await Vista("rosto");
            if(luzVibrante)
            {
                var inicio=camera.GlobalTransform;
                for(int passo=0;passo<=12;passo++)
                {
                    camera.GlobalTransform=inicio.Translated(inicio.Basis.X*(Math.Min(passo,12-passo)*.015f));
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    if(passo%3==0)
                    {
                        using var quadro=GetViewport().GetTexture().GetImage();
                        Verificar(quadro.SavePng(pasta+$"movimento-{passo:D2}.png")==Error.Ok,"Movimento");
                    }
                }
            }
            Fixar(397,737,Mathf.Pi/2,-.28f,false);
            var olho=Jogador.Posicao+V.UnitZ*1.4f;
            var fruta=lotes.Values.SelectMany(l=>l.Itens).Where(i=>i.Tipo=="Bush_Berry")
                .OrderBy(i=>V.Distance(i.Posicao,olho)).First().Posicao+V.UnitZ*1.3f;
            var delta=fruta-olho;
            var pos=fruta-V.Normalize(new V(delta.X,delta.Y,0))*Mathf.Sqrt(16-.55f*.55f);
            pos.Z=fruta.Z+.55f;
            camera.LookAtFromPosition(MalhaGodot.World(pos),MalhaGodot.World(fruta),Vector3.Up);
            GD.Print($"Cacho a {V.Distance(pos,fruta):F2} blocos");
            await Vista("coleta");
            GD.Print(compararContato?"PASS 24j · nove vistas, leve, completo e ensaio SSAO":luzVibrante?"PASS 24i · nove vistas, três alcances":"PASS 24h · sete vistas");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
