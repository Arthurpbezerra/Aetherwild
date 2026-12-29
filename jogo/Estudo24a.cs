using Godot;
using Cubetuzas.Voxels;
using System;
using System.Linq;
using System.Threading.Tasks;
using V=System.Numerics.Vector3;

// Maquetes de escala da 24a. Fora do gerador e das cenas de jogo.
public partial class Estudo24a : Node3D
{
    private static readonly V[] Paleta=("000000 653D31 995739 C07A46 E3A45A FFD779 FFF0CB DBC3AA " +
        "13727B 22A5A2 5AD1BB F5B449 215644 287349 489B51 76BD53 ABD85C " +
        "B8314A F75449 FF9670 31465A 3B5365 8DBA64 80AD5C").Split(' ').Select(hex=>{
            var c=new Color(hex); return new V(c.R,c.G,c.B);
        }).ToArray();

    private static Grade Cama(int n,int largura=2)
    {
        int w=8*largura;
        var g=new Grade(n*largura,3*n,10*n/8);
        int k=n/8;
        // Intervalos semiabertos na grade de oito, com acabamentos na grade fina.
        void P(int x,int y,int z,int a,int b,int c,byte cor)
        {
            for(int i=x*k;i<a*k;i++)
            for(int j=y*k;j<b*k;j++)
            for(int h=z*k;h<c*k;h++) g[i,j,h]=cor;
        }
        P(0,0,2,w,24,4,1);
        P(0,0,3,w,24,4,3);
        P(0,1,4,w,23,6,7);
        P(0,1,5,w,23,6,6);
        P(0,1,4,w,16,7,8);
        P(0,1,5,w,16,7,9);
        P(0,2,6,w,3,7,10);
        P(0,13,4,w,14,7,11);
        P(0,15,5,w,17,7,10);
        for(int i=0;i<w;i+=8)
        {
            P(i+1,18,6,i+7,22,7,7);
            P(i+1,18,7,i+7,22,8,6);
        }
        P(1,23,4,w-1,24,9,2);
        P(1,23,8,w-1,24,9,4);
        P(1,0,4,w-1,1,5,2);
        foreach(int x in new[]{0,w-1})
        foreach(int y in new[]{0,23})
        {
            int altura=y==0?6:10;
            P(x,y,0,x+1,y+1,altura,2);
            P(x,y,0,x+1,y+1,1,1);
            P(x,y,altura-1,x+1,y+1,altura,4);
        }
        if(n==16)
        {
            for(int x=2;x<2*w-2;x++)
            {
                g[x,0,8]=3;
                g[x,46,16]=3;
                for(int y=5;y<26;y++)
                    if(x==2 || x==2*w-3) g[x,y,13]=10;
            }
            for(int y=2;y<46;y++)
            foreach(int x in new[]{0,2*w-1})
            {
                g[x,y,4]=2;
                if(y%12==3) g[x,y,6]=5;
                if(y<32 && y%7==3) g[x,y,9]=10;
            }
            for(int x=0;x<16;x++)
            {
                if(x%4<2) g[x,29,13]=6;
                if(largura==2 && x%4<2) g[x+16,29,13]=6;
                if(x<3 || x>12) foreach(int y in new[]{36,43}) g[x,y,15]=0;
            }
            for(int i=-3;i<=3;i++)
            foreach(int sign in new[]{-1,1}) g[w+i,17+sign*(3-Math.Abs(i)),13]=5;
            g[w,17,13]=11;
            for(int x=3;x<13;x++)
            for(int y=37;y<43;y++) g[x,y,16]=6;
            if(largura==2)
                for(int x=0;x<16;x++)
                for(int y=36;y<44;y++)
                for(int z=12;z<=16;z++) g[x+16,y,z]=g[x,y,z];
            for(int y=3;y<30;y++)
            foreach(int x in new[]{0,2*w-1}) g[x,y,13]=0;
        }
        return g;
    }

    private static Grade Arbusto(bool frutas)
    {
        var g=new Grade(16,14,13);
        for(int h=0;h<7;h++)
        {
            for(int x=7;x<=8;x++) for(int y=6;y<=7;y++) g[x,y,h]=2;
            if(h<2) continue;
            g[8+h-2,6,h]=3; g[7-h+2,7,h]=1;
        }
        // Moitas escalonadas em volta de um miolo mais alto.
        void Folhas(int x,int y,int z,int r)
        {
            for(int i=0;i<16;i++)
            for(int j=0;j<14;j++)
            for(int h=1;h<13;h++)
            {
                int a=i-x,b=j-y,c=h-z;
                if(a*a+b*b+c*c*1.3>r*r+1) continue;
                int tom=13+Math.Clamp((c+1)/2+(z>=8?1:0),0,3);
                if(h<5) tom=12;
                g[i,j,h]=(byte)Math.Max(tom,(int)g[i,j,h]);
            }
        }
        Folhas(7,9,6,4); Folhas(11,9,8,3); Folhas(4,8,8,3);
        Folhas(7,6,9,4); Folhas(12,6,6,3); Folhas(3,5,5,3);
        Folhas(10,4,5,3); Folhas(6,3,7,3); Folhas(10,6,9,2);
        Folhas(5,5,3,2); Folhas(10,7,3,3); Folhas(7,4,3,2);
        for(int x=4;x<=11;x++)
        {
            g[x,6,1]=(byte)(x%2==0?1:2);
            g[x,6,0]=12;
            if(x%3!=0) g[x,5,0]=13;
        }
        if(frutas)
        foreach(var (x,y,z) in new[]{(3,2,5),(7,0,7),(11,2,5),(13,5,8),(9,4,10),(2,8,8),(7,12,6),(0,5,6)})
        {
            for(int i=0;i<2;i++) for(int j=0;j<2;j++) for(int h=0;h<2;h++)
                g[x+i,y+j,z+h]=(byte)(h==0?17:18);
            g[x,y,z+1]=19;
        }
        return g;
    }

    private Node3D Objeto(Grade g,int n)
    {
        var raiz=new Node3D();
        AddChild(raiz);
        var m=Mesher.Build(g,Paleta);
        var malha=MalhaGodot.Upload(m);
        var tamanho=malha.GetAabb().Size/n;
        GD.Print($"grade={g.Width}x{g.Depth}x{g.Height} escala={n} faces={m.Faces} tamanho Godot={tamanho}");
        raiz.AddChild(new MeshInstance3D{Mesh=malha,Scale=Vector3.One/n,
            Position=new(-g.Width*.5f/n,0,g.Depth*.5f/n),
            MaterialOverride=new StandardMaterial3D{VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded}});
        return raiz;
    }

    public override async void _Ready()
    {
        try
        {
            var cam=new Camera3D{Environment=new Godot.Environment{
                BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new("142337")}};
            AddChild(cam);
            var d=new Avatar(porte:Avatar.PorteVisual.Original);
            AddChild(d.Raiz);
            var estreita=Objeto(Cama(16,1),16);
            var simples=Objeto(Cama(8),8);
            var fina=Objeto(Cama(16),16);
            var cheio=Objeto(Arbusto(true),8);
            var vazio=Objeto(Arbusto(false),8);
            var piso=new Grade(24,18,1);
            for(int x=0;x<24;x++) for(int y=0;y<18;y++)
                piso[x,y,0]=(byte)(22+(x*7+y*11+x*y)%5/4);
            var grama=Objeto(piso,1);
            grama.Position=Vector3.Down;
            var titulo=new Label{Position=new(46,34)};
            var sub=new Label{Position=new(47,76)};
            var rodape=new Label{Position=new(0,691),Size=new(1152,40),HorizontalAlignment=HorizontalAlignment.Center};
            foreach(var l in new[]{titulo,sub,rodape})
            {
                AddChild(l);
                l.AddThemeFontSizeOverride("font_size",l==titulo?29:19);
                l.Modulate=new Color(l==titulo?"FFD98C":"D2E5F0");
                l.AddThemeConstantOverride("outline_size",5);
            }
            string dir=ProjectSettings.GlobalizePath("res://testes/etapa-24a/");
            System.IO.Directory.CreateDirectory(dir);
            async Task Vista(string nome,string texto,string legenda,float giro,float angulo,float tamanho,
                Node3D esquerda,Node3D direita,float pos,float meio,bool jogo=false)
            {
                foreach(var item in new[]{estreita,simples,fina,cheio,vazio})
                    item.Visible=item==esquerda || item==direita;
                grama.Visible=jogo;
                esquerda.Position=new(-pos+(jogo?0:.16f),0,0);
                direita.Position=new(pos,0,0);
                esquerda.Rotation=new(0,giro,0);
                direita.Rotation=new(0,giro,0);
                d.Reiniciar(jogo?Mathf.Pi:giro);
                d.Raiz.Position=new(meio,0,0);
                cam.Projection=jogo?Camera3D.ProjectionType.Perspective:Camera3D.ProjectionType.Orthogonal;
                cam.Size=tamanho;
                cam.Rotation=new(-angulo,0,0);
                cam.Position=new Vector3(0,jogo?1.25f:1.03f,0)+cam.Basis.Z*(jogo?4.6f:10f);
                titulo.Text="AETHERWILD    /    "+texto;
                sub.Text="24a     ·     Modelo D     /     "+(jogo?"perspectiva a 4,6 blocos":"estudo de escala");
                rodape.Text=legenda;
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                if(img.SavePng(dir+nome+".png")!=Error.Ok) throw new Exception(nome);
            }
            await Vista("conjunto","Casa e bosque","Cama de madeira     /     16 voxels por bloco                       Arbusto com frutas     /     8 voxels por bloco",
                -.92f,.32f,5.65f,fina,cheio,2.35f,.44f);
            await Vista("frente","Frente","2 × 3 blocos                              2,27 blocos de altura                              2 × 1,75 blocos",
                0,0,4.65f,fina,cheio,2.12f,.07f);
            await Vista("perfil","Perfil","Cama     /     3 blocos de comprimento                                      Arbusto     /     1,625 blocos de altura",
                -Mathf.Pi/2,0,5.25f,fina,cheio,2.06f,.42f);
            await Vista("camas","Resolução da cama","08     /     16 × 24 × 10 voxels                                                    16     /     32 × 48 × 20 voxels",
                -.93f,.42f,6.6f,simples,fina,2.87f,.08f);
            await Vista("largura","Largura da cama","Anterior     /     1 × 3 blocos                                                   Proposta     /     2 × 3 blocos",
                -.68f,.45f,6.45f,estreita,fina,2.79f,-.08f);
            await Vista("coleta","Estados do arbusto","Com frutas                                                                                          Após a coleta",
                -.29f,.2f,4.65f,cheio,vazio,2.01f,0);
            await Vista("distancia","Distância de exploração","Estudo isolado     ·     Campo de visão de "+cam.Fov+"°     ·     Câmera em terceira pessoa",
                -.96f,.27f,5,fina,cheio,2.55f,0,true);
            GD.Print("PASS sete pranchas");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString()); GetTree().Quit(1);}
    }
}
