using Godot;
using Cubetuzas.WorldGen;
using System;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Security.Cryptography;
using static System.FormattableString;
using static Cubetuzas.WorldGen.Continentes;

public partial class TesteContinentes : Control
{
    [Export] public int Semente {get;set;}=42;
    internal bool EmJogo;
    internal bool NoInicio=>vista==Vista.Biomas;
    private (int X,int Y) inicioMapa,costaMapa;
    private Continentes mapa=null!;
    private ImageTexture textura=null!;
    private Litoral litoral=null!;
    private Lagos lagos=null!;
    private Drenagem drenagem=null!;
    private enum Vista { Biomas, Temperatura, Umidade, Rios, Fluxo, Direcoes, Lagos, Litoral, Altitude }
    private int pico,mar,borda;
    private static readonly Color[] Sentidos={new("E99F60"),new("52CCBE"),new("A994E4"),new("73A6F5"),new("FFE798")};
    private static readonly Color FundoMar=new("142C48");
    private Color CorFluxo(int valor)
    {
        float t=MathF.Log2(Math.Max(1,valor))/MathF.Log2(Math.Max(2,pico));
        return t<.5f ? new Color("244C5B").Lerp(new Color("31D7BF"),t*2)
            : new Color("31D7BF").Lerp(new Color("FFDF83"),t*2-1);
    }
    private int Sentido(int i)
    {
        int j=drenagem.Sucessor[i];
        if(j<0) return 4;
        return j==i-1?0:j==i+1?1:j<i?2:3;
    }
    private Vista vista;
    private bool mostrarSaidas=true;
    private static readonly Color AguaDoce=new("35E0DC"), Saida=new("FF784B");
    private readonly int[] totais=new int[4];
    private static readonly Color[] Cores={new("81BC89"),new("FFE09A"),new("286995"),new("DA7BAC")};
    private static readonly string[] Nomes={"Interior","Costa","Oceano","Depressão interna"};
    private float minimo,maximo;
    private double media;
    private const int Teto=Escalas.Altura-1;
    private static readonly (int Z,Color Cor)[] Faixas={
        (0,new("142950")),(24,new("23618D")),(Escalas.Mar,new("65C6C2")),
        (64,new("8DBE77")),(80,new("DFC879")),(100,new("CD8251")),
        (128,new("956373")),(Teto,new("FFF7EE"))
    };

    private static Color Cor(float z)
    {
        for(int i=1;i<Faixas.Length;i++)
        {
            var a=Faixas[i-1];
            var b=Faixas[i];
            if(z<=b.Z) return a.Cor.Lerp(b.Cor,(z-a.Z)/(b.Z-a.Z));
        }
        throw new InvalidDataException("Altitude inválida");
    }

    private static string Hash(Continentes m)
    {
        using var bytes=new MemoryStream();
        using var w=new BinaryWriter(bytes);
        foreach(var c in m.Dados)
        {
            w.Write(c.Base); w.Write(c.Caos); w.Write(c.Morros); w.Write(c.Altitude);
        }
        return Convert.ToHexString(SHA256.HashData(bytes.GetBuffer().AsSpan(0,(int)bytes.Length)));
    }

    private void Medir()
    {
        minimo=Teto; maximo=0; media=0;
        foreach(var c in mapa.Dados)
        {
            if(!float.IsFinite(c.Base) || !(c.Caos is >=0 and <=1) ||
                !(c.Morros is >=-1 and <=1) || !(c.Altitude is >=0 and <=Teto))
                throw new InvalidDataException("Campo fora do intervalo");
            minimo=Math.Min(minimo,c.Altitude);
            maximo=Math.Max(maximo,c.Altitude);
            media+=c.Altitude;
        }
        media/=mapa.Dados.Length;
    }

    private void Validar()
    {
        if(Lado!=256 || mapa.Dados.Length!=65536 || minimo>=maximo)
            throw new InvalidDataException("Dimensões ou relevo");
        var hash=Hash(mapa);
        var tempos=new double[5];
        for(int i=0;i<tempos.Length;i++)
        {
            long inicio=Stopwatch.GetTimestamp();
            var outra=new Continentes(Semente);
            tempos[i]=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
            if(!mapa.Dados.SequenceEqual(outra.Dados) || Hash(outra)!=hash)
                throw new InvalidDataException("Repetição divergente");
        }
        var ruido=new Relevo(Semente);
        for(int i=mapa.Dados.Length-1;i>=0;i--)
            if(mapa[i%Lado,i/Lado]!=Gerar(ruido,i%Lado,i/Lado))
                throw new InvalidDataException("Ordem inversa");
        if(Hash(new Continentes(Semente^1))==hash) throw new InvalidDataException("Semente ignorada");
        GD.Print(Invariant($"v={Versao} seed={Semente} células={mapa.Dados.Length} min={minimo:F3} média={media:F3} max={maximo:F3}"));
        GD.Print(Invariant($"mediana5={tempos.Order().ElementAt(2):F3} ms pico={Process.GetCurrentProcess().PeakWorkingSet64} bytes"));
        GD.Print($"SHA256={hash}");
        GD.Print("PASS dimensões, intervalos, repetição, ordem inversa e semente distinta");
    }

    private static string Assinatura(Litoral l)=>Convert.ToHexString(
        SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(l.Dados)));

    private void TestarLitoral()
    {
        // Ilha 5x5 com fundo abaixo do mar, cercada por uma faixa de oceano.
        var ilha=new CelulaContinental[49];
        for(int y=1;y<=5;y++)
        for(int x=1;x<=5;x++) ilha[y*7+x]=new(0,0,0,Escalas.Mar);
        ilha[24]=default;
        var isolada=new Litoral(ilha,7);
        for(int y=0;y<7;y++)
        for(int x=0;x<7;x++)
        {
            int d=Math.Min(Math.Min(x,6-x),Math.Min(y,6-y));
            var esperado=d switch {0=>Zona.Oceano,1=>Zona.Costa,2=>Zona.Interior,_=>Zona.Depressao};
            if(isolada[x,y]!=esperado) throw new InvalidDataException($"Ilha {x},{y}");
        }
        ilha[8]=ilha[16]=default;
        if(new Litoral(ilha,7)[3,3]!=Zona.Depressao) throw new InvalidDataException("Diagonal");
        ilha[9]=ilha[17]=new(0,0,0,Escalas.Mar-.01f);
        if(new Litoral(ilha,7)[3,3]!=Zona.Oceano) throw new InvalidDataException("Canal");
        GD.Print("PASS ilha, bacia interna, costa, nível 48, diagonal e canal");

        var tempos=new double[5];
        for(int i=0;i<5;i++)
        {
            long t=Stopwatch.GetTimestamp();
            var copia=new Litoral(mapa);
            tempos[i]=Stopwatch.GetElapsedTime(t).TotalMilliseconds;
            if(!copia.Dados.SequenceEqual(litoral.Dados)) throw new InvalidDataException("Repetição litoral");
        }
        bool Mar(int x,int y)=>(uint)x<Lado && (uint)y<Lado && litoral[x,y]==Zona.Oceano;
        for(int y=0;y<Lado;y++)
        for(int x=0;x<Lado;x++)
        {
            var z=litoral[x,y];
            bool vizinho=Mar(x-1,y)||Mar(x+1,y)||Mar(x,y-1)||Mar(x,y+1);
            bool borda=x==0 || x==Lado-1 || y==0 || y==Lado-1;
            if((mapa[x,y].Altitude<Escalas.Mar)!=(z is Zona.Oceano or Zona.Depressao)
                || (z==Zona.Depressao && (borda || vizinho))
                || ((z is Zona.Interior or Zona.Costa) && (z==Zona.Costa)!=vizinho))
                throw new InvalidDataException($"Litoral {x},{y}");
        }
        GD.Print(Invariant($"litoral mediana5={tempos.Order().ElementAt(2):F3} ms"));
        GD.Print($"interior={totais[0]} costa={totais[1]} oceano={totais[2]} depressão={totais[3]}");
        GD.Print($"PASS litoral SHA256={Assinatura(litoral)}");
    }

    public override async void _Ready()
    {
        try
        {
            var args=EmJogo ? Array.Empty<string>() : OS.GetCmdlineUserArgs();
            if(args.Contains("--lote"))
            {
                ValidarLote(args.Contains("--inverso"));
                GetTree().Quit();
                return;
            }
            foreach(var arg in args)
                if(arg.StartsWith("--seed=")) Semente=int.Parse(arg[7..]);
            long inicio=Stopwatch.GetTimestamp();
            long frio=inicio;
            mapa=new Continentes(Semente);
            GD.Print(Invariant($"primeira={Stopwatch.GetElapsedTime(inicio).TotalMilliseconds:F3} ms"));
            Medir();
            inicio=Stopwatch.GetTimestamp();
            litoral=new Litoral(mapa);
            GD.Print(Invariant($"litoral primeira={Stopwatch.GetElapsedTime(inicio).TotalMilliseconds:F3} ms"));
            for(int i=0;i<mapa.Dados.Length;i++) totais[(int)litoral.Dados[i]]++;
            inicio=Stopwatch.GetTimestamp();
            lagos=new Lagos(mapa,litoral);
            GD.Print(Invariant($"lagos primeira={Stopwatch.GetElapsedTime(inicio).TotalMilliseconds:F3} ms"));
            inicio=Stopwatch.GetTimestamp();
            drenagem=new Drenagem(mapa,litoral,lagos);
            GD.Print(Invariant($"drenagem primeira={Stopwatch.GetElapsedTime(inicio).TotalMilliseconds:F3} ms"));
            for(int i=0;i<mapa.Dados.Length;i++)
            {
                int f=drenagem.Fluxo[i];
                pico=Math.Max(pico,f);
                if(drenagem.Sucessor[i]>=0) continue;
                if(litoral.Dados[i]==Zona.Oceano) mar+=f;
                else borda+=f;
            }
            inicio=Stopwatch.GetTimestamp();
            rios=new Rios(mapa,litoral,lagos,drenagem);
            GD.Print(Invariant($"rios primeira={Stopwatch.GetElapsedTime(inicio).TotalMilliseconds:F3} ms"));
            ResumirRios();
            inicio=Stopwatch.GetTimestamp();
            clima=new Clima(mapa,litoral,drenagem);
            GD.Print(Invariant($"clima primeira={Stopwatch.GetElapsedTime(inicio).TotalMilliseconds:F3} ms"));
            biomas=new Biomas(mapa,litoral,lagos,rios,clima);
            for(int i=0;i<biomas.Dados.Length;i++) contagem[(int)biomas.Dados[i].Tipo]++;
            GD.Print(Invariant($"mapa frio={Stopwatch.GetElapsedTime(frio).TotalMilliseconds:F3} ms"));
            if(args.Contains("--teste") || args.Contains("--capturar"))
            {
                Validar();
                TestarLitoral();
                ValidarLagos();
                ValidarDrenagem();
                ValidarRios();
                ValidarClima();
                ValidarBiomas();
                if(args.Contains("--hidrografia")) Terreno.ValidarRede(new TerrenoContinental(Semente),Semente);
            }
            if(args.Contains("--teste")) { GetTree().Quit(); return; }
            (inicioMapa,costaMapa)=TerrenoContinental.Janelas(litoral,biomas);
            MapasBiomas(args.Contains("--capturar"));
            TextureFilter=TextureFilterEnum.Nearest;
            Atualizar();
            Resized+=QueueRedraw;
            if(!args.Contains("--capturar")) return;
            using var tecla=new InputEventKey{Keycode=Key.Space,Pressed=true};
            foreach(string nome in new[]{"painel","temperatura","umidade","rios","fluxo","direcoes","lagos","litoral","altitude"})
            {
                if((vista==Vista.Biomas?"painel":vista.ToString().ToLowerInvariant())!=nome) throw new InvalidDataException("Troca de vista");
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var foto=GetViewport().GetTexture().GetImage();
                if((vista==Vista.Biomas || !args.Contains("--painel")) && foto.SavePng($"res://testes/etapa-16c/vista-{nome}-{Semente}.png")!=Error.Ok)
                    throw new IOException("Gravação do mapa");
                if(!args.Contains("--painel") && vista is (Vista.Temperatura or Vista.Umidade))
                {
                    using var ciclo=new InputEventKey{Keycode=Key.C,Pressed=true};
                    for(int j=1;j<Campos.GetLength(1);j++)
                    {
                        _UnhandledKeyInput(ciclo);
                        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                        using var camada=GetViewport().GetTexture().GetImage();
                        if(campo!=j || camada.SavePng($"res://testes/etapa-16c/{nome}-{j}-{Semente}.png")!=Error.Ok)
                            throw new IOException("Campo climático");
                    }
                    _UnhandledKeyInput(ciclo);
                    if(campo!=0) throw new InvalidDataException("Retorno ao clima final");
                }
                if(!args.Contains("--painel") && vista==Vista.Lagos)
                {
                    using var alternar=new InputEventKey{Keycode=Key.S,Pressed=true};
                    _UnhandledKeyInput(alternar);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var limpa=GetViewport().GetTexture().GetImage();
                    if(mostrarSaidas || limpa.SavePng($"res://testes/etapa-16c/superficie-{Semente}.png")!=Error.Ok)
                        throw new IOException("Vista sem marcadores");
                    _UnhandledKeyInput(alternar);
                }
                _UnhandledKeyInput(tecla);
            }
            if(vista!=Vista.Biomas) throw new InvalidDataException("Retorno aos biomas");
            GD.Print("PASS captura e alternância");
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }

    private void Atualizar()
    {
        using var img=Image.CreateEmpty(Lado,Lado,false,Image.Format.Rgb8);
        for(int y=0;y<Lado;y++)
        for(int x=0;x<Lado;x++)
        {
            float z=mapa[x,y].Altitude;
            var zona=litoral[x,y];
            var cor=Cores[(int)zona];
            if(zona==Zona.Oceano) cor=cor.Darkened(.45f*(1-z/Escalas.Mar));
            if(zona==Zona.Interior) cor=cor.Lerp(new Color("E4EDB7"),(z-Escalas.Mar)/(Teto-Escalas.Mar));
            if((vista is Vista.Lagos or Vista.Rios) && lagos.Ids[y*Lado+x]>=0) cor=AguaDoce;
            int i=y*Lado+x;
            img.SetPixel(x,Lado-1-y,vista switch {
                Vista.Biomas=>CorBioma(i),
                Vista.Temperatura or Vista.Umidade=>zona==Zona.Oceano?FundoMar:Gradiente(Valor(clima.Dados[i])),
                Vista.Fluxo=>drenagem.Fluxo[i]==0?FundoMar:CorFluxo(drenagem.Fluxo[i]),
                Vista.Direcoes=>zona==Zona.Oceano?FundoMar:Sentidos[Sentido(i)],
                Vista.Altitude=>Cor(z), _=>cor
            });
        }
        if(textura==null) textura=ImageTexture.CreateFromImage(img);
        else textura.Update(img);
        QueueRedraw();
    }

    public override void _UnhandledKeyInput(InputEvent evento)
    {
        if(evento is InputEventKey {Pressed:true,Echo:false,Keycode:Key.R} && vista==Vista.Rios)
        {
            realcar=!realcar;
            QueueRedraw();
        }
        if(evento is InputEventKey {Pressed:true,Echo:false,Keycode:Key.S} && vista==Vista.Lagos)
        {
            mostrarSaidas=!mostrarSaidas;
            QueueRedraw();
        }
        if(evento is InputEventKey {Pressed:true,Echo:false,Keycode:Key.Space or Key.Left or Key.Right} tecla)
        {
            campo=0;
            int total=Enum.GetValues<Vista>().Length;
            vista=(Vista)(((int)vista+total+(tecla.Keycode==Key.Left?-1:1))%total);
            Atualizar();
        }
        if(evento is InputEventKey {Pressed:true,Echo:false,Keycode:Key.C} && vista is Vista.Temperatura or Vista.Umidade)
        {
            campo=(campo+1)%Campos.GetLength(1);
            Atualizar();
        }
    }

    public override void _Draw()
    {
        if(textura==null) return;
        DrawRect(new Rect2(Vector2.Zero,Size),new Color("101D2B"));
        float k=Math.Min(Size.X/1080,Size.Y/768);
        DrawSetTransform((Size-new Vector2(1080,768)*k)/2,0,Vector2.One*k);
        void Texto(int x,int y,string t,int tam=18,string cor="F3F4EE")=>
            DrawString(ThemeDB.FallbackFont,new(x,y),t,HorizontalAlignment.Left,-1,tam,new Color(cor));
        Texto(32,48,vista switch {Vista.Biomas=>"Biomas",Vista.Temperatura or Vista.Umidade=>Campos[Termica?0:1,campo],Vista.Rios=>"Rios e confluências",Vista.Fluxo=>"Fluxo acumulado",Vista.Direcoes=>"Direções",Vista.Lagos=>"Lagos e saídas",Vista.Litoral=>"Oceano e costa",_=>"Altitude do terreno"},30);
        Texto(390,45,"ESPAÇO   Ver "+(vista switch {Vista.Biomas=>"temperatura",Vista.Temperatura=>"umidade",Vista.Umidade=>"rios",Vista.Rios=>"fluxo",Vista.Fluxo=>"direções",Vista.Direcoes=>"lagos",Vista.Lagos=>"litoral",Vista.Litoral=>"altitude",_=>"biomas"}),16,"88DCCE");
        Texto(771,45,$"SEMENTE  {Semente}    /    VERSÃO  {Versao}",16,"88DCCE");
        DrawTextureRect(textura,new Rect2(32,74,660,660),false);
        Texto(32,757,"←  Anterior     → ou Espaço  Próximo     Janela A · Início     Janela B · Costa"+(EmJogo?"     M  Voltar ao jogo":""),16,"C0D2DE");
        void Marcar((int X,int Y) p,string nome)
        {
            int Base(int x)=>Fluxo.Base(x+.5f);
            var r=new Rect2(32+Base(p.X)*660f/32,74+(28-Base(p.Y))*660f/32,82.5f,82.5f);
            DrawRect(r,Colors.Black,false,4);
            DrawRect(r,Colors.White,false,2);
            DrawRect(new Rect2(r.Position,new Vector2(21,23)),FundoMar);
            Texto((int)r.Position.X+4,(int)r.Position.Y+18,nome,16);
        }
        if(vista is Vista.Biomas or Vista.Altitude or Vista.Litoral)
        {
            Marcar(inicioMapa,"A");
            Marcar(costaMapa,"B");
        }
        if(vista==Vista.Biomas) { PainelBiomas(); return; }
        if(vista is Vista.Temperatura or Vista.Umidade) { PainelClima(); return; }
        if(vista==Vista.Rios)
        {
            Vector2 Centro(int i)=>new(32+(i%Lado+.5f)*660/Lado,74+(Lado-i/Lado-.5f)*660/Lado);
            var azul=new Color("1156AB");
            var juncoes=new Color("092F60");
            var rota=new Color("FFDA62");
            foreach(var c in rios.Canais)
            {
                float espessura=Math.Clamp(c.Largura*660/(Lado*Escalas.BlocosPorCelula),1.4f,6);
                if(c.Para>=0) DrawLine(Centro(c.De),Centro(c.Para),azul,espessura);
                DrawCircle(Centro(c.De),espessura/2,azul);
            }
            foreach(var c in rios.Canais)
                if(c.Afluentes>=2) DrawCircle(Centro(c.De),2.5f,juncoes);
            Texto(736,105,"Rede de canais",22);
            Texto(736,153,$"{nascentes} nascentes");
            Texto(736,188,$"{emissarios} saídas de lago ativas");
            Texto(736,223,$"{confluencias} confluências");
            Texto(736,258,$"{rios.Canais.Length} células de canal");
            DrawRect(new Rect2(736,300,30,6),azul);
            Texto(782,310,"Rio",17);
            DrawCircle(new Vector2(751,342),5,juncoes);
            Texto(782,349,"Confluência",17);
            DrawRect(new Rect2(736,374,30,12),AguaDoce);
            Texto(782,387,"Lago",17);
            if(destaque.Length>0)
            {
                int a=destaque[0].De,b=destaque[^1].Para;
                if(realcar)
                {
                    foreach(var c in destaque) DrawLine(Centro(c.De),Centro(c.Para),rota,3);
                    DrawCircle(Centro(a),6,Colors.White);
                    DrawCircle(Centro(b),6,Saida);
                }
                Texto(736,457,realcar?"R   Ocultar percurso":"R   Mostrar percurso",18,"FFDA62");
                Texto(736,502,$"Nascente  ({a%Lado}, {a/Lado})");
                Texto(736,537,$"{Destino(b)}  ({b%Lado}, {b/Lado})",18,"FF996E");
                Texto(736,579,$"{destaque.Length*Escalas.BlocosPorCelula} blocos de percurso");
            }
        }
        else if(vista==Vista.Fluxo)
        {
            Texto(736,105,"Células contribuintes",22);
            Texto(736,143,"Escala logarítmica",16,"ADC1CF");
            for(int i=0;i<6;i++)
            {
                int valor=(int)Math.Round(Math.Pow(Math.Max(1,pico),i/5.0));
                DrawRect(new Rect2(736,170+40*i,80,22),CorFluxo(valor));
                Texto(836,188+40*i,valor.ToString());
            }
            Texto(736,463,"CONTRIBUIÇÃO NAS SAÍDAS",16,"88DCCE");
            Texto(736,505,$"Oceano   {mar}");
            Texto(736,540,$"Borda seca   {borda}");
            Texto(736,585,$"Total   {mar+borda}",24);
        }
        else if(vista==Vista.Direcoes)
        {
            string[] nomes={"Oeste","Leste","Sul","Norte","Saída pela borda"};
            Texto(736,105,"Sentido por célula",22);
            for(int i=0;i<5;i++)
            {
                DrawRect(new Rect2(736,140+46*i,26,24),Sentidos[i]);
                Texto(780,160+46*i,nomes[i]);
            }
            Texto(736,430,"Setas a cada 8 células",18,"88DCCE");
            Texto(736,470,"O azul escuro indica o oceano.",17);
            Vector2[] eixos={Vector2.Left,Vector2.Right,Vector2.Down,Vector2.Up};
            for(int y=4;y<Lado;y+=8)
            for(int x=4;x<Lado;x+=8)
            {
                int dir=Sentido(y*Lado+x);
                if(dir==4) continue;
                var centro=new Vector2(32+(x+.5f)*660/Lado,74+(Lado-y-.5f)*660/Lado);
                var eixo=eixos[dir];
                var ponta=centro+eixo*5;
                DrawLine(centro-eixo*5,ponta,Colors.Black,1.5f);
                foreach(int lado in new[]{-1,1})
                    DrawLine(ponta,centro+eixo.Orthogonal()*3*lado,Colors.Black,1.5f);
            }
        }
        else if(vista==Vista.Lagos)
        {
            int area=0,maior=0;
            foreach(var b in lagos.Bacias)
            {
                area+=b.Area;
                maior=Math.Max(maior,b.Area);
                if(!mostrarSaidas) continue;
                var p=new Vector2(32+(b.Saida%Lado+.5f)*660/Lado,74+(Lado-.5f-b.Saida/Lado)*660/Lado);
                DrawCircle(p,2.7f,new Color("482738"));
                DrawCircle(p,1.8f,Saida);
            }
            Texto(736,105,"Água e relevo",22);
            for(int i=0;i<5;i++)
            {
                int y=155+45*i;
                DrawRect(new Rect2(736,y-17,20,20),i<3?Cores[i]:i==3?AguaDoce:Saida);
                Texto(772,y,i<3?Nomes[i]:i==3?"Lago":"Saída do lago");
            }
            Texto(736,415,$"{lagos.Bacias.Length} lagos",28);
            Texto(736,455,$"{area} células inundadas");
            Texto(736,490,$"Maior lago com {maior} células");
            Texto(736,551,mostrarSaidas?"S   Ocultar saídas":"S   Mostrar saídas",18,"88DCCE");
            Texto(736,582,"As saídas indicam onde há transbordo.",15,"ADC1CF");
        }
        else if(vista==Vista.Litoral)
        {
            Texto(736,105,"Distribuição por área",22);
            for(int i=0;i<Nomes.Length;i++)
            {
                int y=156+i*89;
                DrawRect(new Rect2(736,y-20,22,22),Cores[i]);
                Texto(772,y,Nomes[i],21);
                Texto(772,y+30,$"{totais[i]} células   ·   {100.0*totais[i]/(Lado*Lado):F2}%",17,"ADC1CF");
            }
            Texto(736,536,$"Nível do mar   {Escalas.Mar} blocos",20);
            Texto(736,575,"A costa marca o lado terrestre.",17,"ADC1CF");
        }
        else
        {
            Texto(736,105,"Elevação em blocos",22);
            for(int i=0;i<318;i++) DrawRect(new Rect2(738,132+i,36,1),Cor(Teto*(1-i/317f)));
            foreach(var f in Faixas)
            {
                int y=450-2*f.Z;
                DrawLine(new(776,y),new(786,y),Colors.White);
                Texto(798,y+6,f.Z==Escalas.Mar?$"{f.Z}   nível de referência":f.Z.ToString());
            }
            Texto(736,508,"INTERVALO OBSERVADO",15,"88DCCE");
            Texto(736,548,$"{minimo:F1}  —  {maximo:F1}",28);
            Texto(736,584,$"Média de {media:F1} blocos");
        }
        Texto(736,645,$"{Lado} × {Lado} células");
        Texto(736,675,$"{Escalas.BlocosPorCelula} × {Escalas.BlocosPorCelula} blocos por célula");
        DrawRect(new Rect2(738,705,165,4),Colors.White);
        Texto(736,734,"0",14); Texto(868,734,"256 blocos",14);
    }
}
