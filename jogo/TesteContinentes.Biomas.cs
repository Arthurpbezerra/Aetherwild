using Cubetuzas.WorldGen;
using Godot;
using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Security.Cryptography;
using static System.FormattableString;
using static Cubetuzas.WorldGen.Continentes;

public partial class TesteContinentes
{
	private Biomas biomas=null!;
	private readonly int[] contagem=new int[Enum.GetValues<Bioma>().Length];
	private static readonly Color[] Paleta={
		new("183E69"),new("42CCF5"),new("097FDA"),new("F8FAFD"),new("928797"),
		new("F9CB78"),new("076551"),new("CE9C42"),new("528D8E"),new("39814B"),new("A0CB68")
	};
	private readonly ImageTexture[] miniaturas=new ImageTexture[3];

	private Color CorBioma(int i)
	{
		var tipo=biomas.Dados[i].Tipo;
		return (int)tipo>=3 && litoral.Dados[i]==Zona.Costa ? Cores[(int)Zona.Costa] : Paleta[(int)tipo];
	}

	private void MapasBiomas(bool salvar)
	{
		string[] nomes={"altura","temperatura","umidade","biomas"};
		for(int k=0;k<4;k++)
		{
			using var img=Image.CreateEmpty(Lado,Lado,false,Image.Format.Rgb8);
			for(int i=0;i<biomas.Dados.Length;i++)
			{
				var c=clima.Dados[i];
				var cor=k switch {
					0=>Cor(mapa.Dados[i].Altitude),
					3=>CorBioma(i),
					_ when litoral.Dados[i]==Zona.Oceano=>FundoMar,
					1=>Gradiente((c.Temperatura+1)/2,true),
					_=>Gradiente(c.Umidade,false)
				};
				img.SetPixel(i%Lado,Lado-1-i/Lado,cor);
			}
			if(k<3) miniaturas[k]=ImageTexture.CreateFromImage(img);
			if(salvar && img.SavePng($"res://testes/etapa-16c/{nomes[k]}-{Semente}.png")!=Error.Ok)
				throw new IOException("Mapa de biomas");
		}
	}

	private void PainelBiomas()
	{
		void Texto(int x,int y,string s,int tam=18)=>
			DrawString(ThemeDB.FallbackFont,new(x,y),s,HorizontalAlignment.Left,-1,tam,new Color("F3F4EE"));
		Texto(728,100,"Bioma"); Texto(958,100,"Células");
		for(int i=0;i<contagem.Length;i++)
		{
			int y=135+i*30;
			DrawRect(new Rect2(728,y-15,22,16),Paleta[i]);
			Texto(764,y,((Bioma)i).ToString());
			Texto(958,y,contagem[i].ToString());
		}
		DrawRect(new Rect2(728,456,22,16),Cores[(int)Zona.Costa]);
		Texto(764,470,"Costa sobre a terra");
		string[] rotulos={"Altitude","Temperatura","Umidade"};
		for(int i=0;i<3;i++)
		{
			int x=718+i*113;
			Texto(x,537,rotulos[i],15);
			DrawTextureRect(miniaturas[i],new Rect2(x,552,104,104),false);
		}
		Texto(720,709,"256 × 256 células",16);
	}

	private static string HashBiomas(Biomas b)
	{
		using var bytes=new MemoryStream();
		using var w=new BinaryWriter(bytes);
		foreach(var a in b.Dados)
		{
			w.Write((byte)a.Tipo); w.Write(a.Densidade);
			w.Write(a.Carvalho); w.Write(a.Pinheiro); w.Write(a.Morta);
		}
		return Convert.ToHexString(SHA256.HashData(bytes.ToArray()));
	}

	private void ValidarBiomas()
	{
		void Caso(Bioma tipo,float t=0,float u=.4f,float z=55)
		{
			var a=Biomas.Avaliar(tipo==Bioma.Oceano,tipo==Bioma.Lago,tipo==Bioma.Rio,z,.6f,t,u,.7f,.5f,.5f,.5f);
			Conferir(a.Tipo==tipo,"Caso "+tipo);
		}
		Caso(Bioma.Oceano); Caso(Bioma.Lago); Caso(Bioma.Rio);
		Caso(Bioma.Neve,-.55f,.5f,85); Caso(Bioma.Montanha,0,.4f,82);
		Caso(Bioma.Deserto,.6f,.23f); Caso(Bioma.Selva,.4f,.7f);
		Caso(Bioma.Savana,.4f); Caso(Bioma.Taiga,-.35f);
		Caso(Bioma.Floresta,0,.56f); Caso(Bioma.Grama);
		int terra=contagem.Skip(3).Sum();
		int altas=0,neve=0,caosBaixo=0,densas=0;
		for(int i=0;i<biomas.Dados.Length;i++)
		{
			var a=biomas.Dados[i];
			var m=mapa.Dados[i];
			if((int)a.Tipo<3 || m.Altitude<77) continue;
			altas++;
			if(a.Tipo==Bioma.Neve) neve++;
			else if(m.Caos<=.32f) caosBaixo++;
			else if(a.Densidade>=.6f) densas++;
		}
		GD.Print($"altas={altas} nevePrioritaria={neve} caosBaixo={caosBaixo} densas={densas} montanha={contagem[(int)Bioma.Montanha]}");
		GD.Print(Invariant($"terra={terra} ({terra/65536.0:P2}) água={65536-terra} ({1-terra/65536.0:P2})"));
		foreach(var tipo in Enum.GetValues<Bioma>())
		{
			int n=contagem[(int)tipo];
			GD.Print(Invariant($"{tipo} {n} ({(double)n/((int)tipo<3?65536:terra):P2})"));
		}
		for(int i=0;i<biomas.Dados.Length;i++)
		{
			var a=biomas.Dados[i];
			Conferir(a.Densidade is >=0 and <=1 && a.Carvalho is >=0 and <=1 &&
				a.Pinheiro is >=0 and <=1 && a.Morta is >=0 and <=1,"Vegetação");
			Conferir((a.Tipo==Bioma.Oceano)==(litoral.Dados[i]==Zona.Oceano) &&
				(a.Tipo==Bioma.Lago)==(lagos.Ids[i]>=0) && (a.Tipo==Bioma.Rio)==(rios[i]!=null),"Água");
			if((int)a.Tipo<3 || a.Tipo==Bioma.Deserto)
				Conferir(a.Densidade+a.Carvalho+a.Pinheiro+a.Morta==0,"Área sem árvores");
		}
		GD.Print($"PASS 11 casos sintéticos, água e vegetação. Rede={rios.Canais.Length*Escalas.BlocosPorCelula} blocos nominais");
		var hash=HashBiomas(biomas);
		var tempos=new double[5];
		for(int j=0;j<5;j++)
		{
			long inicio=Stopwatch.GetTimestamp();
			var m=new Continentes(Semente);
			var l=new Litoral(m);
			var lag=new Lagos(m,l);
			var d=new Drenagem(m,l,lag);
			var r=new Rios(m,l,lag,d);
			var c=new Clima(m,l,d);
			var b=new Biomas(m,l,lag,r,c);
			tempos[j]=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
			Conferir(HashBiomas(b)==hash,"Repetição dos biomas");
		}
		GD.Print(Invariant($"mapa completo mediana5={tempos.Order().ElementAt(2):F3} ms pico={Process.GetCurrentProcess().PeakWorkingSet64} bytes"));
		GD.Print($"PASS biomas SHA256={hash}");
		if(Semente is >=0 and <=2)
			Conferir(contagem.All(n=>n>0) && contagem.Skip(3).Max()*2<=terra && destaque.Length>0,"Variedade");
	}
}
