using Godot;
using System;

using System.Collections.Generic;
using Cubetuzas.Voxels;
using Cubetuzas.Exploracao;
using V=System.Numerics.Vector3;

namespace Cubetuzas.Figuras;

[Flags]
internal enum AjusteD
{
    Controle=0, Cabelo=1, Cranio=2, Topo=4, Ombros=8, Orelhas=16, Punhos=32,
    Proposta=Cabelo|Ombros|Orelhas|Punhos
}

// Duas células de desenho por voxel da figura. Compartilhado entre F5 e o estúdio.
internal enum PenteadoLocal { Original, CoqueAlto, RaboAlto, TrancaLateral, TrancasCurtas }

internal sealed class ModeloD
{
    internal PenteadoLocal Penteado { get; set; }
    internal Aparencia? Visual {get;init;}
    public AjusteD Ajustes=AjusteD.Proposta;
    public PaletaD Paleta=new();
    public float AberturaMaos=15,InclinacaoMaos=17;
    internal bool TonsDeCinza;
    internal bool Morador { get; set; }
    private bool Jogadora=>!Morador && Visual?.Estilo==EstiloVisual.Feminino;
    internal int DistanciaOmbro=>(Robusto?15:13)-(Jogadora?1:0);
    internal bool Robusto=>Visual?.Corpo==CorpoVisual.Robusto;
    internal int DeltaPerna=>(Visual?.Especie switch {Especie.Silvane=>2,Especie.Brumor=>-2,_=>0})-(Robusto?1:0);
    internal int Pescoco=>Visual?.Especie==Especie.Silvane?1:0;
    public bool Crista;
    public bool Barba;
    public bool Mochila=true,Espada;

    public Node3D Criar(bool estudo=false,Action<Grade,V[]>? conferir=null,bool verificarRegiao=false,Traje traje=default)
    {
        bool Usar(AjusteD item)=>(Ajustes & item)!=0;
        var grade=new Grade(64,64,56);
        (int x,int y,int z) minimo=(64,64,56),maximo=default;
        var cores=new List<V>{V.Zero};
        var material=new StandardMaterial3D{VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
        var raiz=new Node3D();
        // X lateral, Y para trás, Z para cima. Depois vêm largura, profundidade, altura e cor.
        void Pintar(int x,int y,int z,int l,int p,int a,string hex,int corte=0)
        {
            minimo=(Math.Min(minimo.x,32+x),Math.Min(minimo.y,32+y),Math.Min(minimo.z,z));
            maximo=(Math.Max(maximo.x,32+x+l),Math.Max(maximo.y,32+y+p),Math.Max(maximo.z,z+a));
            var c=new Color(hex);
            if(TonsDeCinza) c=new Color(c.V,c.V,c.V);
            var cor=new V(c.R,c.G,c.B);
            if(!cores.Contains(cor)) cores.Add(cor);
            byte id=(byte)cores.IndexOf(cor);
            for(int k=0;k<a;k++)
            for(int j=0;j<p;j++)
            for(int i=0;i<l;i++)
                if(Math.Min(i,l-1-i)+Math.Min(j,p-1-j)>=corte)
                    grade[32+x+i,32+y+j,z+k]=id;
        }
        void Montar(string nome,Vector3 pos=default,float angulo=0)
        {
            var malha=Mesher.BuildRegion(grade,cores.ToArray(),minimo,maximo);
            if(verificarRegiao)
            {
                var integral=Mesher.Build(grade,cores.ToArray());
                if(!System.Linq.Enumerable.SequenceEqual(malha.Vertices,integral.Vertices) ||
                   !System.Linq.Enumerable.SequenceEqual(malha.Indices,integral.Indices))
                    throw new InvalidOperationException($"Varredura incompleta em {nome}");
            }
            minimo=(64,64,56);
            maximo=default;
            var parte=new Node3D{Name=nome,Position=pos/2,RotationDegrees=new(0,0,angulo),Scale=Vector3.One/2};
            raiz.AddChild(parte);
            parte.AddChild(new MeshInstance3D{Mesh=MalhaGodot.Upload(malha),MaterialOverride=material,
                Position=new(-32,0,32),Layers=2});

            grade.Fill(0);
        }
        var (Pele,Cabelo,Tunica)=(Paleta.Pele,Paleta.Cabelo,Paleta.Tunica);
        string roxo=Cabelo.ToHtml(false),sombra=Cabelo.Darkened(.27f).ToHtml(false),
            brilho=Cabelo.Lightened(.14f).ToHtml(false),tecido=Tunica.ToHtml(false);
        string pele=Pele.ToHtml(false),couro=PaletaD.Couro,ouro=PaletaD.Ouro;
        bool fino=Visual?.Especie==Especie.Silvane, baixo=Visual?.Especie==Especie.Brumor;
        bool forte=Robusto;
        bool feminino=Visual?.Estilo==EstiloVisual.Feminino;
        bool esbelto=Visual?.Corpo==CorpoVisual.Esbelto;
        int pernas=DeltaPerna;
        int pescoco=Pescoco;
        var roupa=Visual?.Roupa??RoupaVisual.Tunica;
        bool metal=roupa is RoupaVisual.Placas or RoupaVisual.Gala;
        string acabamento=roupa switch {
            RoupaVisual.Tunica=>PaletaD.Manga, RoupaVisual.Couro=>"995134",
            RoupaVisual.Placas=>"48404E", RoupaVisual.Faixa=>"ACCD67", _=>ouro
        };
        string Borda(string original)=>roupa==RoupaVisual.Tunica?original:Tunica.Darkened(.32f).ToHtml(false);
        string irisCor=Visual==null?PaletaD.IrisClara:Visual.Cores.Olhos[Visual.Olhos];
        string fundoIris=irisCor==PaletaD.IrisClara?PaletaD.IrisEscura:new Color(irisCor).Darkened(.52f).ToHtml(false);
        static (string,string,string) Cores(EstiloArmadura e)=>e switch {
            EstiloArmadura.Leve=>("36725D","213F3E","C1DD74"),
            EstiloArmadura.Medio=>("A95632","532E2A","F6C05D"),
            EstiloArmadura.Pesado=>("697F9C","283B5A","DFECFF"),
            _=>("6846A0","322454","5FF2DF")
        };
        void Elmo()
        {
            var (baseCor,escuro,friso)=Cores(traje.Cabeca);
            bool pesado=traje.Cabeca==EstiloArmadura.Pesado;
            int r=(baixo?14:fino?12:13)+(pesado?1:0);
            Pintar(-r,-12,39,2*r,25,4,baseCor,3);
            Pintar(-r+1,-11,43,2*r-2,23,2,baseCor,4);
            Pintar(-r+2,-10,45,2*r-4,21,2,baseCor,5);
            Pintar(-r+4,-7,47,2*r-8,15,1,escuro,4);
            Pintar(-r,-13,39,2*r,26,1,escuro,3);
            Pintar(-r+2,-13,40,2*r-4,2,1,friso);
            Pintar(-r+1,7,34,2*r-2,6,6,escuro,2);
            foreach(int lado in new[]{-1,1})
            {
                int x=lado<0?-r:r-3;
                Pintar(x,-10,pesado?30:35,3,5,pesado?10:5,baseCor,1);
                Pintar(x,-10,37,3,5,1,friso,1);
            }
            if(pesado)
            {
                Pintar(-2,-13,41,4,4,5,escuro,1);
                Pintar(-2,-10,45,4,19,4,escuro,1);
                Pintar(-1,-10,48,2,15,2,friso);
                Pintar(-1,-14,36,2,3,8,friso);
            }
            else if(traje.Cabeca==EstiloArmadura.Medio)
            {
                Pintar(-r+2,-14,39,2*r-4,4,2,baseCor,1);
                Pintar(-4,-14,40,8,3,2,friso,1);
                for(int j=0;j<3;j++)Pintar(-2,-12+j,42+2*j,4,3,2,escuro);
            }
            else
            {
                for(int j=0;j<4;j++)
                foreach(int lado in new[]{-1,1})Pintar(lado*(2+2*j)-1,-13+j,40+j,3,3,2,friso,1);
                Pintar(-2,-14,39,4,3,5,escuro,1);
                Pintar(-1,-15,40,2,2,3,friso);
            }
        }
        void Couraca()
        {
            var (baseCor,escuro,friso)=Cores(traje.Peito);
            int largura=forte?11:9;
            Pintar(-largura,-8,18,largura*2,14,8,escuro,2);
            for(int j=0;j<3;j++)
            {
                int r=largura-2+j;
                Pintar(-r,-9,18+j*2,2*r,5,2,baseCor,1);
                Pintar(-r+1,-9,18+j*2,2*r-2,1,1,escuro);
            }
            Pintar(-largura+2,-8,24,2*largura-4,3,2,baseCor,1);
            foreach(int lado in new[]{-1,1})
            {
                for(int j=0;j<4;j++)Pintar(lado*(2+j)-1,-10,20+j,2,2,1,friso);
                Pintar(lado*6-1,-9,15,2,3,3,friso);
            }
            Pintar(-2,-9,20,4,2,3,friso,1);
            Pintar(-1,-10,21,2,1,1,escuro);
            if(traje.Peito==EstiloArmadura.Pesado)
                foreach(int lado in new[]{-1,1})Pintar(lado*7-2,-9,18,4,4,5,baseCor,1);
        }
        void Cabeca()
        {
            // Rosto
            int raio=baixo?13:fino?10:Usar(AjusteD.Cranio)?10:11;
            int queixo=fino?8:baixo?12:10;
            Pintar(-raio,-10,26,2*raio,19,16,pele,1);
            if(fino)
            {
                for(int z=26;z<30;z++)
                for(int y=-10;y<9;y++)
                for(int x=8+(z-26)/2;x<10;x++)
                    grade[32+x,32+y,z]=grade[31-x,32+y,z]=0;
            }
            if(Jogadora)
            {
                queixo=Math.Min(queixo,raio-3);
                for(int z=26;z<30;z++)
                for(int y=-10;y<9;y++)
                for(int x=queixo+(z-25)/2;x<raio;x++)
                    grade[32+x,32+y,z]=grade[31-x,32+y,z]=0;
            }
            Pintar(-queixo,-10,26,2*queixo,1,1,Pele.Lerp(new Color(PaletaD.SombraQueixo),.4f).ToHtml(false));

            foreach(int lado in new[]{-1,1})
            {
                int x=lado<0?-9:3;
                int iris=lado<0?-7:3;
                // 6 × 6 células = 3 × 3 voxels. Reflexo no mesmo lado da luz.
                int recuo=Visual?.Olhar==Olhar.Estreito?2:0;
                Pintar(x,-10,31+recuo,6,1,6-recuo,PaletaD.BrancoOlho);
                Pintar(iris,-10,31+recuo,4,1,6-recuo,fundoIris);
                Pintar(iris,-10,31+recuo,4,1,3-recuo,irisCor);
                Pintar(iris,-10,35,2,1,2,PaletaD.Reflexo);
                string sobrancelha=Cabelo.Darkened(.47f).ToHtml(false);
                if(Jogadora)
                {
                    Pintar(x+1,-10,38,4,1,1,Cabelo.Darkened(.2f).ToHtml(false));
                    Pintar(x,-11,36,6,1,1,sobrancelha);
                    Pintar(lado<0?x-1:x+6,-11,37,1,1,1,sobrancelha);
                }
                else if(feminino)
                {
                    Pintar(x,-11,37,6,2,1,sobrancelha);
                    Pintar(x+1,-11,38,4,2,1,sobrancelha);
                    Pintar(lado<0?x-1:x+5,-11,36,2,1,1,sobrancelha);
                }
                else Pintar(x,-11,37,6,2,2,sobrancelha);
                Pintar(x,-10,29,4,1,1,Pele.Lerp(new Color(PaletaD.Rubor),.3f).ToHtml(false));
                int orelha=lado<0?-14:raio;
                Pintar(orelha,-4,30,14-raio,5,5,pele,1);
                if(Usar(AjusteD.Orelhas))
                    Pintar(lado<0?-14:12,-5,31,2,2,3,pele);
                Pintar(lado<0?-14:13,-3,31,1,3,3,Pele.Darkened(.23f).ToHtml(false));
            }
            if(Jogadora) Pintar(-1,-10,28,2,1,1,Pele.Lerp(new Color(PaletaD.Rubor),.65f).ToHtml(false));
            else Pintar(-2,-10,28,4,1,1,Pele.Lerp(new Color(PaletaD.SombraQueixo),.88f).ToHtml(false));
            string medio=Cabelo.Darkened(.12f).ToHtml(false);
            string claro=Cabelo.Lightened(.07f).ToHtml(false);
            int limite=Usar(AjusteD.Cabelo)?12:13;
            // Cada faixa define o contorno horizontal, com cantos cortados à mão.
            void Faixa(int z,int altura,int meiaLargura,int frente,int fundo,int canto,string cor)
                => Pintar(-meiaLargura,frente,z,2*meiaLargura,fundo-frente,altura,cor,canto);

            if(Visual?.Corte==Corte.Raspado)
            {
                // Células ocas retiram a quina superior traseira do crânio.
                for(int x=-raio;x<raio;x++)
                for(int y=6;y<=8;y++)
                for(int z=40;z<=41;z++) grade[32+x,32+y,z]=0;
                Faixa(40,2,raio,-10,6,2,medio);
                Faixa(42,1,raio-1,-9,6,3,roxo);
                Faixa(43,1,raio-3,-7,5,3,claro);
                Pintar(-raio+1,7,36,2*raio-2,2,4,sombra);
            }
            else Cabeleira();

            void Cabeleira()
            {
                // Base rente ao crânio e coroa abaulada.
                Faixa(41,2,limite,-10,10,3,medio);
                Faixa(43,2,12,-9,10,4,roxo);
                Faixa(45,1,11,-8,9,4,claro);
                Pintar(-10,-7,46,19,15,1,roxo,4);
                Pintar(-8,-6,47,14,12,1,claro,3);
                Pintar(-6,-4,48,9,8,1,roxo,2);

                // Nuca. Os relevos sucessivos avançam até Y=11.
                Pintar(-10,6,30,20,4,12,sombra,1);
                Pintar(-8,7,29,16,3,2,sombra,1);
                Pintar(-6,8,28,12,2,2,medio);
                Pintar(-11,5,33,22,5,10,medio,1);
                Pintar(-10,9,34,20,2,8,roxo,1);
                Pintar(-8,9,32,16,2,3,medio,1);
                Pintar(-6,9,31,12,2,2,medio,1);
                Pintar(-8,9,41,16,2,3,roxo,1);
                Pintar(-6,9,43,12,2,2,claro,1);
                // Mechas em diagonal, com pontas em alturas diferentes.
                Pintar(-8,10,38,13,2,4,roxo,1);
                Pintar(-7,10,36,13,2,3,roxo,1);
                Pintar(-5,10,34,11,2,3,roxo,1);
                Pintar(-3,10,33,7,2,2,medio,1);
                Pintar(-6,10,41,9,2,2,roxo,1);
                Pintar(-7,11,41,3,1,2,claro);
                Pintar(-5,11,40,3,1,2,claro);
                Pintar(-3,11,39,3,1,2,claro);
                Pintar(0,11,38,2,1,2,claro);
                Pintar(6,10,38,3,2,4,medio,1);
                Pintar(7,10,36,2,2,3,medio,1);
                Pintar(-10,9,31,3,2,4,medio,1);

                // Têmporas e costeletas. O intervalo Y=-4..0 fica livre para a orelha.
                foreach(int lado in new[]{-1,1})
                {
                    void Lateral(int largura,int y,int z,int p,int h,string cor)
                        {
                        largura=Math.Min(largura,limite);
                        Pintar(lado<0?-largura:9,y,z,largura-9,p,h,cor);
                    }
                    Lateral(12,1,32,7,7,sombra);
                    Lateral(12,-5,34,1,3,medio);
                    Lateral(11,4,30,5,3,medio);
                    Lateral(13,3,35,4,7,medio);
                    Lateral(12,-8,35,12,7,medio);
                    Lateral(13,-6,37,10,6,roxo);
                    Lateral(13,-4,41,6,3,claro);
                    Lateral(13,-6,40,4,2,claro);
                    Lateral(12,-8,32,3,5,sombra);
                    Lateral(11,-8,31,2,2,medio);
                    Lateral(13,-8,36,3,5,roxo);
                    Lateral(12,-10,38,3,5,medio);
                }
                if(Crista)
                {
                    Faixa(41,4,4,-11,10,2,roxo);
                    Faixa(45,4,3,-10,9,2,claro);
                    Pintar(-2,-7,49,4,5,1,brilho);
                    Pintar(-2,1,49,4,4,1,brilho);
                }
                else
                {
                    // Franja escalonada da risca à esquerda do rosto.
                    Pintar(-11,-11,40,10,3,4,medio,1);
                    Pintar(-12,-11,39,5,3,3,roxo,1);
                    Pintar(-limite,-10,38,limite-10,3,3,claro,1);
                    Pintar(-9,-11,42,12,4,3,roxo,1);
                    Pintar(-5,-10,44,10,4,2,claro,1);
                    Pintar(-7,-12,39,5,3,3,roxo,1);
                    Pintar(-5,-12,38,3,3,2,medio);
                    Pintar(-5,-12,40,6,3,3,claro,1);
                    Pintar(-2,-12,42,6,4,2,claro,1);
                    Pintar(1,-11,43,6,4,2,roxo,1);
                    Pintar(6,-10,41,5,3,3,medio,1);
                    Pintar(9,-11,39,3,3,3,roxo,1);
                    Pintar(-4,-2,48,3,3,2,claro);
                    Pintar(-6,-2,49,3,2,1,brilho);
                }
                if(Usar(AjusteD.Topo))
                {
                    Pintar(-5,-3,49,6,5,2,roxo,1);
                    Pintar(-7,-2,51,4,2,1,brilho);
                }
            }
            if(baixo)
            {
                // A mandíbula larga permanece, mas a testa e a coroa perdem duas camadas.
                for(int z=39;z<54;z++)
                for(int x=16;x<48;x++)
                for(int y=18;y<48;y++) grade[x,y,z]=grade[x,y,z+2];
                if(Visual?.Corte!=Corte.Raspado)
                {
                    // A testa Brumor chega até x=-13 e x=12. Fechar a linha do cabelo
                    // depois de baixar a coroa, sem cobrir as orelhas (z=30..34).
                    Faixa(37,4,13,-9,9,1,medio);
                    foreach(int lado in new[]{-1,1})
                    {
                        void Mecha(int externo,int largura,int y,int z,int p,int h,string cor)
                            =>Pintar(lado<0?-externo:externo-largura,y,z,largura,p,h,cor);
                        Mecha(13,3,-10,36,5,5,medio);
                        Mecha(13,2,-9,34,5,5,roxo);
                        Mecha(13,2,-5,35,13,5,medio);
                        Mecha(13,3,1,32,8,6,sombra);
                        Mecha(13,4,4,30,5,8,medio);
                        Mecha(14,2,-7,37,9,4,roxo);
                        Mecha(14,2,-4,36,8,2,roxo);
                        Mecha(14,2,2,34,5,4,roxo);
                        Mecha(14,2,4,32,4,3,medio);
                        Mecha(13,4,7,31,3,7,roxo);
                        Mecha(13,3,-8,40,12,2,claro);
                    }
                    Pintar(-12,6,30,24,4,5,medio,1);
                    Pintar(-10,8,29,20,3,3,sombra,1);
                }
                else Faixa(39,2,13,-10,6,2,medio);
            }
            if(Visual?.Corte==Corte.Medio || (Jogadora && Visual?.Corte==Corte.Longo))
            {
                bool longo=Visual.Corte==Corte.Longo;
                if(!longo) Pintar(-10,8,27,20,5,10,medio,2);
                foreach(int lado in new[]{-1,1})
                {
                    int ponta=(longo?21:27)+(lado>0?1:0);
                    int borda=raio+1;
                    void Fio(int r,int y,int z,int largura,int profundidade,int topo,string cor)
                        =>Pintar(lado<0?-r:r-largura,y,z,largura,profundidade,topo-z,cor);
                    Fio(borda,-9,29,3,4,39,medio);
                    Fio(borda,-11,ponta+3,2,4,36,roxo);
                    Fio(borda-1,-11,ponta,2,3,ponta+6,medio);
                    Fio(borda,-12,ponta+5,1,1,33,claro);
                    Fio(borda,4,27,3,6,36,medio);
                    Fio(borda-1,6,longo?24:26,3,5,34,roxo);
                }
            }
            if(Visual?.Corte==Corte.Longo)
            {
                // Na Silvane, afunilar as pontas atrás da gola sem encurtar o centro.
                if(fino)
                {
                    Pintar(-10,8,27,20,5,10,medio,1);
                    Pintar(-7,10,24,14,3,3,sombra,1);
                }
                else Pintar(-10,8,24,20,5,13,medio,1);
                for(int i=0;i<5;i++)
                {
                    int baseZ=(Mochila?24:18)+Math.Abs(i-2)*2;
                    if(fino && (i==0 || i==4)) baseZ=Math.Max(27,baseZ);
                    Pintar(-10+i*4,11,baseZ,4,3,35-baseZ,i%2==0?roxo:medio,1);
                    Pintar(-9+i*4,13,baseZ+3,1,1,10,claro);
                }
            }
            if(Penteado!=PenteadoLocal.Original)
            {
                // A raiz contorna a face pela frente da orelha. A ponta acompanha a cabeça.
                void Tranca(int lado,int voltas)
                {
                    int x=lado*(baixo?12:10);
                    Pintar(x-2,-10,29,5,5,9,medio,1);
                    Pintar(x-1,-11,31,3,3,6,roxo,1);
                    for(int i=0;i<voltas;i++)
                    {
                        int centro=x-lado*Math.Min(3,i)+lado*(i%2);
                        int y=-12-Math.Min(i,2),z=28-i*3;
                        Pintar(centro-2,y,z,5,5,4,i%2==0?roxo:medio,1);
                        Pintar(centro-1,y-1,z+1,3,2,2,claro,1);
                    }
                    int ponta=x-lado*Math.Min(3,voltas-1)+lado*((voltas-1)%2);
                    int fim=28-voltas*3;
                    Pintar(ponta-2,-14,fim+1,5,5,2,ouro,1);
                    Pintar(ponta-1,-13,fim-2,3,3,3,medio);
                }
                if(Penteado==PenteadoLocal.TrancaLateral)Tranca(-1,6);
                if(Penteado==PenteadoLocal.TrancasCurtas){Tranca(-1,4);Tranca(1,4);}
                if(Penteado==PenteadoLocal.RaboAlto && traje.Cabeca==EstiloArmadura.Nenhum)
                {
                    Pintar(-4,6,42,8,7,5,ouro,1);
                    for(int i=0;i<6;i++)
                    {
                        int y=10+Math.Min(i,2)*2;
                        Pintar(-5+i/2,y,44-i*3,10-i,6,5,i%2==0?roxo:medio,2);
                        Pintar(-3+i/2,y+5,45-i*3,2,1,3,claro);
                    }
                }
                if(Penteado is PenteadoLocal.CoqueAlto or PenteadoLocal.RaboAlto)
                {
                    Pintar(-11,-10,30,3,4,9,medio,1);
                    Pintar(-11,-10,32,2,2,6,roxo);
                    foreach(int x in new[]{-14,12})Pintar(x,-5,29,2,2,2,ouro);
                }
            }
            if(Visual?.Corte is Corte.Coque or Corte.CoqueAlto)
            {
                int z=baixo?43:45;
                Pintar(-4,4,z-2,8,8,5,ouro,2);
                Pintar(-6,3,z+2,12,12,5,medio,3);
                Pintar(-5,4,z+7,10,10,2,roxo,2);
                Pintar(-3,5,z+9,6,7,1,claro,1);
                if(Penteado==PenteadoLocal.CoqueAlto)
                {
                    Pintar(-6,3,z,12,10,2,ouro,2);
                    Pintar(-6,4,z+3,3,6,4,roxo,1);
                }
            }
            if(fino)
            foreach(int lado in new[]{-1,1})
            for(int i=0;i<8;i++)
            {
                int largura=6-i*5/7, x=10+i;
                Pintar(lado<0?-x-largura:x,-3+i/3,31+i*2,largura,4,2,pele);
                if(i<7) Pintar(lado<0?-x-largura+1:x,-3+i/3,31+i*2,largura-1,1,2,Pele.Darkened(.24f).ToHtml(false));
            }
            if(Visual?.Barba is BarbaVisual.Curta or BarbaVisual.Cheia)
            {
                Pintar(-8,-12,26,16,3,2,medio,1);
                Pintar(-6,-12,24,12,5,2,roxo,1);
                foreach(int x in new[]{-9,6}) Pintar(x,-11,27,3,2,2,sombra);
                if(Visual.Barba==BarbaVisual.Cheia)
                {
                    Pintar(-8,-13,23,16,6,4,roxo,2);
                    Pintar(-6,-14,21,12,6,4,medio,2);
                    Pintar(-4,-14,19,8,5,4,roxo,1);
                    Pintar(-2,-14,18,4,4,5,claro,1);
                }
            }
            if(Barba)
            {
                Pintar(-8,-11,26,16,1,2,sombra);
                Pintar(-5,-11,26,10,1,1,medio);
            }
            if(traje.Cabeca!=EstiloArmadura.Nenhum)
            {
                // Remover apenas da malha temporária o volume que atravessaria a coroa.
                for(int z=39;z<56;z++)
                for(int y=0;y<64;y++)
                for(int x=0;x<64;x++)grade[x,y,z]=0;
                Elmo();
                // As orelhas altas da Silvane saem pelas aberturas laterais.
                if(fino)
                foreach(int lado in new[]{-1,1})
                for(int i=4;i<8;i++)
                {
                    int largura=6-i*5/7,x=10+i;
                    Pintar(lado<0?-x-largura:x,-3+i/3,31+i*2,largura,4,2,pele);
                }
            }
            conferir?.Invoke(grade,cores.ToArray());
            Montar("Cabeca",new(0,pernas+pescoco,0));
        }
        void Roupa()
        {
            if(fino)
            {
                // A sombra acompanha a pele escolhida e a gola usa o tecido do traje.
                Pintar(-5,-5,26,10,10,pescoco,Pele.Darkened(.21f).ToHtml(false),1);
                var gola=Tunica.Darkened(.33f).ToHtml(false);
                foreach(int x in new[]{-8,5}) Pintar(x,-5,26,3,10,1,gola,1);
                Pintar(-8,4,26,16,2,1,gola,1);
            }
            if(forte) Pintar(-11,-7,18,22,14,8,tecido,2);
            // Túnica e cinto
            int cintura=(esbelto?7:8)-(Jogadora?1:0);
            Pintar(-cintura,-5,14,2*cintura,10,12,tecido,1);
            Pintar(-cintura-1,-6,20,2*cintura+2,12,6,tecido,2);
            Pintar(-9,-6,14,18,12,1,Borda(PaletaD.Barra),1);
            Pintar(-5,-7,25,10,12,1,Borda(PaletaD.Gola),1);
            Pintar(-3,-7,24,6,2,2,Borda(PaletaD.Decote));
            Pintar(-2,-7,25,4,2,1,Visual is {Pele:>0}?pele:PaletaD.Colo);
            Pintar(-1,-7,23,2,1,1,ouro);
            int cinto=Jogadora?(forte?9:cintura+1):9;
            Pintar(-cinto,-6,15,2*cinto,12,3,couro,1);
            Pintar(-3,-7,14,6,2,5,ouro);
            Pintar(-2,-7,15,4,1,3,PaletaD.Fivela);
            if(Mochila) Pintar(-5,6,25,10,6,1,Borda(PaletaD.GolaClara),1);
            if(roupa is RoupaVisual.Faixa or RoupaVisual.Couro)
            {
                for(int i=0;i<8;i++) Pintar(5-2*i,-8,25-i,4,2,1,couro);
                Pintar(-1,-9,21,3,1,2,ouro);
                if(roupa==RoupaVisual.Couro) Pintar(-9,-8,23,18,2,3,"482F32",1);
            }
            if(roupa==RoupaVisual.Manto)
            {
                Pintar(-9,-6,10,18,12,5,tecido,2);
                Pintar(-9,-6,10,18,12,1,ouro,2);
                foreach(int x in new[]{-3,2}) Pintar(x,-8,11,1,2,14,ouro);
            }
            if(metal)
            {
                for(int i=0;i<3;i++) Pintar(-9,-8,18+2*i,18,3,2,Tunica.Lightened(.1f*i).ToHtml(false),1);
                for(int i=0;i<4;i++)
                foreach(int lado in new[]{-1,1}) Pintar(lado*(2+i*2)-1,-9,21+i,3,2,1,acabamento);
                Pintar(-1,-9,20,2,2,3,ouro);
            }
            if(feminino)
            {
                string friso=fino?"F5E0AE":ouro;
                if(baixo && roupa==RoupaVisual.Couro)
                {
                    const string avental="303958";
                    Pintar(-7,-8,18,14,2,6,avental);
                    Pintar(-7,-7,11,14,2,4,avental);
                    foreach(int x in new[]{-7,5})
                    {
                        Pintar(x,-9,23,2,3,3,couro);
                        Pintar(x,-9,22,2,1,1,ouro);
                    }
                    Pintar(-4,-8,12,8,1,2,"465377");
                }
                else if(!metal && roupa!=RoupaVisual.Manto)
                {
                    Pintar(-10,-6,12,20,12,3,tecido,2);
                    Pintar(-10,-6,12,20,12,1,friso,2);
                    if(!fino)
                        for(int i=0;i<3;i++)
                            foreach(int lado in new[]{-1,1})
                                Pintar(lado*(4-i)-1,-8,25-i,2,1,1,ouro);
                }
            }
            if(traje.Peito!=EstiloArmadura.Nenhum)Couraca();
            if(traje.Colar)
            {
                for(int i=0;i<4;i++)
                foreach(int lado in new[]{-1,1})Pintar(lado*(4-i)-1,-10,25-i,2,1,1,ouro);
                Pintar(-2,-11,20,4,2,4,ouro,1);
                Pintar(-1,-12,21,2,1,2,"69F3E4");
            }
            Montar("Roupa",new(0,pernas,0));
        }
        void Pernas()
        {
            foreach(int x in new[]{-8,1}) Pintar(x,-4,6,7,8,9+pernas,PaletaD.Calca,1);
            if(traje.Calcas!=EstiloArmadura.Nenhum)
            {
                var (baseCor,escuro,friso)=Cores(traje.Calcas);
                foreach(int x in new[]{-8,1})
                {
                    Pintar(x,-4,6,7,8,9+pernas,escuro,1);
                    Pintar(x,-5,7,7,10,6+pernas,baseCor,1);
                    Pintar(x+1,-6,7,5,2,4,escuro,1);
                    Pintar(x+1,-6,10,5,1,1,friso);
                    Pintar(x<0?x:x+6,-4,7,1,8,6+pernas,friso);
                }
            }
            Montar("Calca");
            foreach(int lado in new[]{-1,1})
            {
                int x=lado<0?-8:1;

                Pintar(x,-7,0,7,12,1,PaletaD.Sola,1);
                Pintar(x,-7,1,7,12,2,couro,1);
                Pintar(x,-5,3,7,10,2,PaletaD.Cano,1);
                Pintar(x,-6,5,7,11,1,PaletaD.Dobra,1);
                Pintar(x+1,-7,2,5,2,1,PaletaD.Biqueira);
                if(traje.Botas!=EstiloArmadura.Nenhum)
                {
                    var (baseCor,escuro,friso)=Cores(traje.Botas);
                    Pintar(x,-7,1,7,12,3,escuro,1);
                    Pintar(x,-8,1,7,6,3,baseCor,1);
                    Pintar(x,-6,4,7,11,2,baseCor,1);
                    Pintar(x+1,-7,4,5,1,1,friso);
                    Pintar(x+2,-8,2,3,1,1,friso);
                }
                Montar($"Bota{lado}");
            }
        }
        void MangasEMaos()
        {
            foreach(int lado in new[]{-1,1})
            {
                int extra=!Jogadora && Usar(AjusteD.Ombros)?1:0;
                int inicio=lado<0?-3-extra:-3;
                Pintar(inicio,-4,0,6+extra,9,5,tecido,1);
                Pintar(inicio,-4,0,6+extra,9,1,feminino && !baixo?(fino?"F5E0AE":ouro):acabamento,1);
                Pintar(-2,-3,5,4,7,1,Borda(PaletaD.Ombro),1);
                if(metal)
                {
                    Pintar(-5,-5,2,10,11,5,tecido,2);
                    Pintar(-5,-5,2,10,11,1,acabamento,2);
                }
                if(traje.Peito!=EstiloArmadura.Nenhum)
                {
                    var (baseCor,escuro,friso)=Cores(traje.Peito);
                    int r=traje.Peito==EstiloArmadura.Pesado?6:metal?5:4;
                    Pintar(-r,-r,1,r*2,r*2+1,5,baseCor,2);
                    Pintar(-r,-r,1,r*2,r*2+1,1,friso,2);
                    Pintar(1-r,1-r,6,r*2-2,r*2-1,1,escuro,2);
                    Pintar(-1,-r-1,3,2,2,2,friso);
                }
                Montar($"Manga{lado}",new(lado*DistanciaOmbro,20+pernas,0),lado*24);
                // O centro do punho serve de pivô.
                Pintar(-3,-3,0,6,6,6,pele,Usar(AjusteD.Punhos)?0:1);
                Pintar(-1,-3,1,2,2,2,PaletaD.Punho);
                Pintar(lado<0?1:-3,-3,2,2,2,3,Visual is {Pele:>0}?Pele.Darkened(.12f).ToHtml(false):PaletaD.Polegar);
                if(traje.Luvas!=EstiloArmadura.Nenhum)
                {
                    var (baseCor,escuro,friso)=Cores(traje.Luvas);
                    Pintar(-3,-3,0,6,6,6,escuro);
                    Pintar(-3,-4,1,6,2,4,baseCor,1);
                    Pintar(-3,-3,5,6,6,1,friso);
                    Pintar(-1,-4,2,2,1,2,friso);
                }
                Montar($"Mao{lado}",new(lado*(AberturaMaos+(forte?2:0)),10+pernas,5),lado*InclinacaoMaos);
            }
        }
        void Bolsa()
        {
            int alca=Jogadora?(esbelto?6:7):8;
            foreach(int x in new[]{-alca,alca-2}) Pintar(x,-6,18,2,12,8,couro);
            Pintar(-7,5,14,14,7,11,couro,1);
            Pintar(-7,6,21,14,7,4,PaletaD.Aba,1);
            Pintar(-5,11,15,10,2,5,PaletaD.Bolso);
            foreach(int x in new[]{-5,3})
            {
                Pintar(x,12,18,2,2,6,PaletaD.Tira);
                Pintar(x,13,19,2,1,2,ouro);
            }
            Montar("Mochila",new(0,pernas,0));
        }
        Cabeca();
        Roupa();
        Pernas();
        MangasEMaos();
        Bolsa();
        raiz.GetNode<Node3D>("Mochila").Visible=Mochila;
        if(!estudo) return raiz;
        Pintar(-1,-1,0,2,2,9,couro);
        Pintar(-2,-1,0,4,2,2,ouro);
        Pintar(-5,-1,8,10,3,2,PaletaD.Guarda);
        Pintar(-2,-1,10,4,2,15,PaletaD.Lamina);
        Pintar(-2,-1,10,1,1,15,PaletaD.Gume);
        Pintar(-1,-1,25,2,2,2,PaletaD.Ponta);
        Montar("Espada",new(-AberturaMaos-3,14.5f,6),-116);
        raiz.GetNode<Node3D>("Espada").Visible=Espada;
        return raiz;
    }
}
