using System;
using System.Linq;
using Godot;
using Cubetuzas.Figuras;

public partial class Laboratorio
{
    private static void Exigir(bool ok,string motivo)
    {
        if(!ok) throw new InvalidOperationException(motivo);
    }

    private static (Transform3D t,Aabb caixa) Peca(Avatar a,Osso id)
    {
        var no=a[id];
        var parte=no.GetChild<Node3D>(0);
        var malha=parte.GetChild<MeshInstance3D>(0);
        return (no.Transform*parte.Transform*malha.Transform,malha.GetAabb());
    }

    // Projeção das duas caixas sobre os eixos locais da manga e do punho.
    private static float Folga(Avatar a,bool esquerda)
    {
        var (m,manga)=Peca(a,esquerda?Osso.OmbroE:Osso.OmbroD);
        var (p,punho)=Peca(a,esquerda?Osso.MaoE:Osso.MaoD);
        float maior=float.MinValue;
        foreach(var eixo in new[]{m.Basis.X,m.Basis.Y,m.Basis.Z,p.Basis.X,p.Basis.Y,p.Basis.Z})
        {
            var n=eixo.Normalized();
            float Raio(Transform3D t,Aabb caixa)=>.5f*(t.Basis.Transposed()*n).Abs().Dot(caixa.Size);
            float distancia=Math.Abs(n.Dot(m*manga.GetCenter()-p*punho.GetCenter()));
            maior=Math.Max(maior,distancia-Raio(m,manga)-Raio(p,punho));
        }
        return maior;
    }

    private void ConferirCiclo(bool corrida)
    {
        Exigir(MedirCiclo(corrida).folga>0,"Contato ou folga");
    }

    private (float folga,float faseMinima,bool esquerda) MedirCiclo(bool corrida)
    {
        float faseMinima=0;
        bool esquerda=false;
        float minimo=100,erro=0,altura=0;
        int suspenso=0;
        for(int i=0;i<240;i++)
        {
            float f=i/240f;
            atual.Amostrar(f,corrida);
            var m=atual.Movimento;
            if(m.Pe(false).Y>0 && m.Pe(true).Y>0) suspenso++;
            altura=Math.Max(altura,m.Pe(false).Y);
            foreach(bool esq in new[]{false,true})
            {
                float margem=Folga(atual,esq);
                if(margem<minimo){minimo=margem;faseMinima=f;esquerda=esq;}
                var (t,caixa)=Peca(atual,esq?Osso.PeE:Osso.PeD);
                float piso=(t*caixa).Position.Y;
                float local=(f+(esq?.5f:0))%1;
                Exigir(piso>=-.001f,"Bota abaixo do piso");
                if(local>=m.Apoio) continue;
                Exigir(Math.Abs(piso)<.001f,"Apoio ausente");
                float ponta=local<m.Apoio/2?-2.5f:3.5f;
                float z=(t*new Vector3(32,0,2*ponta-32)).Z;
                erro=Math.Max(erro,Math.Abs(z-ponta-(m.Apoio/2-local)*m.Comprimento));
            }
        }
        Exigir(corrida?suspenso>0 && suspenso<(atual.Movimento.Agil?130:90):suspenso==0,"Suspensão");
        GD.Print($"{modelo.Text} corrida={corrida} ciclo={atual.Movimento.Comprimento:F2} altura={altura:F2} suspenso={suspenso} folga={minimo:F4} erroApoio={erro:F6}");
        Exigir(erro<.001f,"Contato");
        return (minimo,faseMinima,esquerda);
    }

    private async void Validar()
    {
        try
        {
            Pausar(true);
            string dir=ProjectSettings.GlobalizePath("res://testes/etapa-18b.3/");
            System.IO.Directory.CreateDirectory(dir);
            async System.Threading.Tasks.Task Foto(string nome)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Exigir(img.SavePng(dir+nome+".png")==Error.Ok,"Imagem");
            }
            for(int i=0;i<6;i++)
            {
                modelo.Select(i);
                modelo.EmitSignal(OptionButton.SignalName.ItemSelected,i);
                ConferirCiclo(false);
                ConferirCiclo(true);
                modo.Select(1);
                for(int v=0;v<3;v++)
                {
                    vista.Select(v);
                    Mostrar(.43f);
                    await Foto($"modelo-{i}-{v}");
                }
            }
            modelo.Select(1);
            Montar();
            vista.Select(1);
            for(int j=0;j<4;j++)
            {
                Mostrar(.25f*j);
                await Foto($"fase-{j}");
            }
            Mostrar(0);
            Quadro(1);
            Exigir(parado && fase>0,"Avanço");
            Quadro(-1);
            Exigir(Math.Min(fase,1-fase)<.0001f,"Retorno");
            foreach(int i in Enumerable.Range(0,velocidades.Length))
            {
                ritmo.Select(i);
                Mostrar(0);
                Pausar(false);
                _Process(.05);
                Exigir(Math.Abs(fase-.05f*Frequencia*velocidades[i])<.0001f,"Ritmo");
                Pausar(true);
                float congelada=fase;
                _Process(.1);
                Exigir(fase==congelada,"Pausa");
            }
            ritmo.Select(2);
            modo.Select(2);
            for(int j=0;j<6;j++)
            {
                modelo.Select(j);
                Montar();
                float anteriorPeso=0;
                for(int i=0;i<240;i++)
                {
                    Mostrar(i/240f);
                    var m=atual.Movimento;
                    Exigir(Math.Abs(m.Corrida-anteriorPeso)<=.101f,"Transição abrupta");
                    anteriorPeso=m.Corrida;
                    Exigir(Folga(atual,false)>0 && Folga(atual,true)>0,"Mão na manga");
                    if(i==120) Exigir(m.Corrida==1,"Corrida incompleta");
                    if(i==239) Exigir(m.Peso==0 && m.Corrida==0,"Repouso");
                    if(j==1 && i is 45 or 82 or 120 or 157 or 239) await Foto($"transicao-{i}");
                }
            }
            GD.Print("PASS transições nos seis modelos");
            GD.Print("PASS laboratório");
            GetTree().Quit();
        }
        catch(Exception e) {GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
