using System;
using System.Linq;
using Godot;
using Cubetuzas.Figuras;
using Cubetuzas.Exploracao;

public partial class Laboratorio : Node3D
{
	private const float U=(float)Escalas.VoxelFigura;
	private readonly Control tela=new(){Size=new(1152,768)};
	private readonly Camera3D camera=new(){Projection=Camera3D.ProjectionType.Orthogonal,Position=new(0,14.8f*U,6)};
	private readonly HSlider tempo=new(){MinValue=0,MaxValue=1000,Step=1};
	private readonly OptionButton modelo=new(),vista=new(),ritmo=new(),modo=new(),classe=new();
	private readonly Label referencia=new();
	private readonly Label etapa=new(),estado=new();
	private Button pausa=null!;
	private Avatar anterior=null!,atual=null!;
	private float fase,faseReferencia;
	private VariantePassada variante=VariantePassada.Agil;
	private bool ensaioAnterior;
	private Button trocar=null!;
	private bool Comparando=>ensaioAnterior && !Transicao && variante!=VariantePassada.Atual;
	private void AlternarPassada()
	{
		if(Transicao || !ensaioAnterior)return;
		variante=atual.Movimento.Alternativa(OS.GetCmdlineUserArgs().Contains("--validar-24x"));
		Montar();
	}
	private bool parado,sincronizando;
	private readonly float[] velocidades=[.1f,.25f,.5f,1,1.5f];
	private PainelGolpes painelGolpes=null!;
	private float CicloGolpe=>.40f+Math.Max(painelGolpes.Ajuste.Calcular(anterior.EspadaAtiva!.Dupla).Duracao,
		painelGolpes.Ajuste.Calcular(atual.EspadaAtiva!.Dupla).Duracao);
	private bool Golpes=>modo.Selected==6;
	private bool Vitrine=>modo.Selected==7;
	private readonly OptionButton espadaEsquerda=new(),espadaDireita=new();
	private readonly Label dica=new();
	private Control[] botoesTempo=[];
	private bool Corrida=>modo.Selected==1;
	private bool Transicao=>modo.Selected>=2;
	private static void Especial(Avatar a,int modo,int quadro)
	{
		var pose=new Passada{Proporcao=a.Movimento.Proporcao};
		var agua=new Nado();
		const float dt=1f/60;
		for(int i=0;i<=quadro;i++)
		{
			bool nadando=modo==4 && i>=36 && i<180;
			bool salto=modo==3 && i>=65 && i<119;
			bool queda=modo==9 && i>=45 && i<165;
			float vertical=salto?10-22*(i-65)*dt:queda?-Math.Min(32,22*(i-44)*dt):0;
			bool andando=modo==3 && i>=30 && i<180 || modo==9 && i<45;
			pose.Avancar(andando?Corpo.Caminhada*dt:0,!salto && !queda,dt,vertical*dt);
			agua.Avancar(nadando,nadando?3:0,i>=105 && i<135?-2:0,dt);
		}
		a.ExibirPassada(pose,agua);
	}
	private readonly OptionButton arsenal=new();
	private readonly Label tituloClasse=new();
	private Rastro? rastro;
	private bool Combos=>modo.Selected==10;
	private readonly System.Collections.Generic.List<(RitmoCorte Ritmo,bool Esquerda)> serie=new();
	private float cicloCombo;
	private int marchaCombo;

	// Reconstituir a distância até a posição da barra, inclusive ao arrastar para trás.
	private void PassadaCombo(Avatar a)
	{
		referencia.Text=marchaCombo switch {1=>"CAMINHADA",2=>"CORRIDA",_=>"REPOUSO"};
		var pose=new Passada{Proporcao=a.Movimento.Proporcao};
		if(marchaCombo!=0)
		{
			bool corrida=marchaCombo==2;
			float velocidade=corrida?pose.VelocidadeCorrida:Corpo.Caminhada;
			float tempoTotal=fase*cicloCombo;
			float t=tempoTotal-.6f;
			float equivalente=tempoTotal;
			if(a==atual)
			{
				foreach(var (ritmo,_) in serie)
				{
					if(t<=0)break;
					equivalente-=ritmo.TempoPerdido(t);
					t-=ritmo.Duracao;
				}
				float fator=a.RitmoGolpe.Mobilidade(a.TempoCorte);
				etapa.Text+=$"   ·   {velocidade*fator:0.##} bl/s";
			}
			pose.Amostrar(0,corrida);
			pose.Amostrar(velocidade*equivalente/(U*pose.Comprimento)%1,corrida);
		}
		a.ExibirPassada(pose);
	}

	private void PrepararCombo()
	{
		serie.Clear();
		cicloCombo=.95f+(atual.PerfilTiro?.Ciclo??0);
		fase=0;
		var combo=new Combo();
		var corte=new CorteEspada();
		while(atual.Arma is {} arma && combo.Solicitar(corte,arma,atual.Escudo,atual.Dupla,painelGolpes.Ajuste,false))
		{
			if(serie.Count==2*atual.Perfil.Serie.Length)break;
			serie.Add((corte.Ritmo,combo.Esquerda));
			cicloCombo+=corte.Ritmo.Duracao;
			corte.Avancar(corte.Ritmo.Duracao);
		}
		referencia.Text="REPOUSO";
		estado.Text=$"{IndicePar+1}/36   ·   {arsenal.Text.ToUpperInvariant()}";
	}

	private int IndicePar=>modelo.Selected*6+(int)ModeloArma.Catalogo[arsenal.Selected].Classe;

	private void PosarCombo()
	{
		atual.Ligacao=default;
		float t=fase*cicloCombo-.6f;
		if(atual.PerfilTiro is {} p)
		{
			atual.TempoTiro=t>=0 && t<p.Ciclo?t:-1;
			etapa.Text=atual.TempoTiro<0?"Repouso":t<p.Preparo?"Preparar":t<p.Soltura?"Sustentar":
				t<p.Soltura+.07f?"Soltar":"Retornar";
			return;
		}
		atual.Guarda=atual.Escudo && t<0;
		atual.TempoCorte=-1;
		etapa.Text=atual.Guarda?"Guarda frontal":"Repouso";
		for(int i=0;t>=0 && i<serie.Count;i++)
		{
			var (ritmo,esquerda)=serie[i];
			if(t<ritmo.Duracao)
			{
				atual.GolpeEsquerdo=esquerda;
				atual.TempoCorte=t;
				atual.RitmoGolpe=ritmo;
				if(t>=ritmo.Fim && i+1<serie.Count)
					atual.Ligacao=TransicaoCombo.Amostrar(ritmo,serie[i+1].Ritmo,esquerda,serie[i+1].Esquerda,t-ritmo.Fim);
				else if(t<ritmo.Inicio && i>0)
				{
					var anterior=serie[i-1];
					atual.Ligacao=TransicaoCombo.Amostrar(anterior.Ritmo,ritmo,anterior.Esquerda,esquerda,
						anterior.Ritmo.Duracao-anterior.Ritmo.Fim+t);
				}
				string mao=atual.Dupla?"Duas mãos":esquerda?"Esquerda":"Direita";
				etapa.Text=$"{i+1}/{serie.Count}   ·   {mao}   ·   {ritmo.Fase(t)}";
				break;
			}
			t-=ritmo.Duracao;
		}
	}

	private bool Defesas=>modo.Selected==8;
	private const float CicloDefesa=2;
	private float Frequencia=>Combos?1/cicloCombo:Defesas?1/CicloDefesa:Golpes?1/CicloGolpe:modo.Selected==5?1f/3:Transicao?.25f:(Corrida?atual.Movimento.VelocidadeCorrida:Corpo.Caminhada)/(U*atual.Movimento.Comprimento);

	// Reproduzir os mesmos comandos a 60 Hz, inclusive ao arrastar a barra para trás.
	private static Passada Sequencia(Avatar a,int quadro)
	{
		var pose=new Passada{Original=a.CaminhadaAnterior,Proporcao=a.Movimento.Proporcao,Variante=a.Movimento.Variante};
		float rampa=0;
		const float dt=1f/60;
		for(int i=0;i<=quadro;i++)
		{
			bool andando=i>=30 && i<210;
			bool shift=i>=75 && i<150;
			rampa=a.CaminhadaAnterior?Mathf.MoveToward(rampa,shift?1:0,6*dt):Passada.Rampa(rampa,shift,dt);
			float fator=a.CaminhadaAnterior?rampa:Passada.Suave(rampa);
			pose.Avancar(andando?Mathf.Lerp(Corpo.Caminhada,a.CaminhadaAnterior?8:pose.VelocidadeCorrida,fator)*dt:0,true,dt,0,fator);
		}
		return pose;
	}

	private void Montar()
	{
		rastro?.Limpar();
		classe.Visible=!Combos;
		arsenal.Visible=Combos;
		tituloClasse.Text=Combos?"ARSENAL":"CLASSE";
		if(Defesas){fase=0;vista.Select(1);}
		if(modo.Selected==6 || Vitrine)
		{
			classe.Selected=(int)Classe.Aventureiro+1;
			fase=0;
		}
		if((Vitrine || Golpes) && !espadaEsquerda.Visible)vista.Select(0);
		classe.Disabled=modo.Selected==6 || Vitrine;
		ritmo.Disabled=Vitrine;
		if(!Golpes)painelGolpes.Painel.Hide();
		espadaEsquerda.Visible=espadaDireita.Visible=Vitrine || Golpes;
		foreach(var b in botoesTempo)b.Visible=!Vitrine && !Golpes;
		dica.Text=Combos?"N  Próximo par   ·   L  Movimento   ·   Espaço  Pausa   ·   Setas  Quadro":Defesas?"Resposta aos 0,62 s   ·   Espaço  Pausa   ·   Setas  Quadro   ·   Arraste para comparar as duas saídas":Vitrine?"Escolha as duas espadas   ·   Arraste a barra para girar   ·   Setas para ajuste fino":
			Golpes?"Z  Ajustes   ·   C  Próximo golpe   ·   Espaço  Pausa   ·   Setas  Quadro   ·   Arraste para rever":
			"Espaço para pausar   ·   Setas para avançar ou voltar um quadro   ·   Arraste a barra para examinar a passada";
		Ajustar();
		anterior?.Raiz.Free();
		atual?.Raiz.Free();
		var visual=Aparencia.Modelos[modelo.Selected].Visual;
		anterior=new Avatar(visual:visual.Montar()){CaminhadaAnterior=!Comparando && classe.Selected==0 && modo.Selected<3};
		atual=new Avatar(visual:visual.Montar());
		if(ensaioAnterior)anterior.Movimento.Variante=VariantePassada.Atual;
		if(!Transicao)atual.Movimento.Variante=variante;
		if(Vitrine)
		{
			anterior.ExibirEspada(Espada.Catalogo[espadaEsquerda.Selected]);
			atual.ExibirEspada(Espada.Catalogo[espadaDireita.Selected]);
		}
		else if(Golpes)
		{
			var kit=Equipamento.Inicial(Classe.Aventureiro);
			kit.Vestir(anterior,Espada.Catalogo[espadaEsquerda.Selected]);
			kit.Vestir(atual,Espada.Catalogo[espadaDireita.Selected]);
		}
		else if(Combos)
		{
			var escolha=ModeloArma.Catalogo[arsenal.Selected];
			escolha.Vestir(anterior);
			escolha.Vestir(atual);
		}
		else if(classe.Selected>0)
		{
			var kit=Equipamento.Inicial((Classe)(classe.Selected-1));
			kit.Vestir(atual);
			if(Comparando || Defesas)kit.Vestir(anterior);
		}
		trocar.Visible=ensaioAnterior && !Transicao;
		trocar.Text="T   ·   Alternar passada";
		referencia.Text=anterior.CaminhadaAnterior?"ANTERIOR":"MÃOS LIVRES";
		AddChild(anterior.Raiz);
		AddChild(atual.Raiz);
		if(Combos)PrepararCombo();
		anterior.Raiz.Position=Vector3.Left*19*U;
		atual.Raiz.Position=Vector3.Right*19*U;
		Mostrar(fase);
	}

	private void AvancarTempo(float segundos)
	{
		if(Comparando)
			faseReferencia=Mathf.PosMod(faseReferencia+segundos*(Corrida?8:Corpo.Caminhada)/(U*anterior.Movimento.Comprimento),1);
		Mostrar(fase+segundos*Frequencia,true);
	}

	private void Mostrar(float ponto,bool continuo=false)
	{
		if(Vitrine)
		{
			fase=Math.Clamp(ponto,0,1);
			float angulo=(vista.Selected switch {0=>0,1=>90,_=>180})+360*fase;
			foreach(var a in new[]{anterior,atual})
			{
				a.Raiz.Position=Vector3.Right*(a==anterior?-29:29)*U;
				a.Raiz.RotationDegrees=new(0,angulo,0);
			}
			referencia.Text=anterior.EspadaExibida!.Titulo;
			estado.Text=atual.EspadaExibida!.Titulo;
			etapa.Text=$"Comprimento total   ·   {anterior.EspadaExibida.Comprimento}%    /    {atual.EspadaExibida.Comprimento}% da altura padrão";
			sincronizando=true;
			tempo.Value=fase*1000;
			sincronizando=false;
			return;
		}
		fase=Mathf.PosMod(ponto,1);
		if(!continuo)faseReferencia=fase;
		if(Defesas){MostrarDefesas();return;}
		if(Combos)PosarCombo();
		foreach(var a in new[]{anterior,atual})
		{
			if(Combos)PassadaCombo(a);
			else if(modo.Selected==6)
			{
				a.RitmoGolpe=painelGolpes.Ajuste.Calcular(a.EspadaAtiva!.Dupla);
				a.TempoCorte=fase*CicloGolpe-.15f;
				a.Amostrar(fase*Mathf.Max(1,Mathf.Round(CicloGolpe*2.75f))%1,false);
			}
			else if(modo.Selected>=3) Especial(a,modo.Selected,(int)(fase*(modo.Selected==5?180:240)+.0001f));
			else if(Transicao) a.ExibirPassada(Sequencia(a,(int)(fase*240+.0001f)));
			else a.Amostrar(Comparando && a==anterior?faseReferencia:fase,Corrida);
			float salto=modo.Selected==3?Math.Clamp((fase*240-65)/54,0,1):0;
			var pos=(a==atual?Vector3.Right:Vector3.Left)*(Golpes || Combos?34:19)*U;
			pos.Y=4*U*Mathf.Sin(Mathf.Pi*salto);
			if(modo.Selected==9)pos.Y=4*U*(1-Mathf.Pow(Mathf.Clamp((fase*240-45)/120,0,1),2));
			if(vista.Selected==3)
			{
				// Manter a câmera voltada para a mochila mesmo no mergulho.
				a.Raiz.Basis=new Basis(Vector3.Up,Mathf.Pi)*new Basis(Vector3.Right,-a.Natacao.Angulo);
				var centro=Vector3.Up*(12*U);
				pos+=centro-a.Raiz.Basis*centro;
			}
			a.Raiz.Position=pos;
			if(vista.Selected!=3) a.Raiz.RotationDegrees=new(0,vista.Selected switch {0=>0,1=>90,_=>180},0);
		}
		sincronizando=true;
		tempo.Value=fase*1000;
		sincronizando=false;
		if(Combos)
		{
			if(atual.TempoCorte>=atual.RitmoGolpe.Inicio && atual.TempoCorte<atual.RitmoGolpe.Fim)
			{
				rastro??=new Rastro(this);
				rastro.Amostrar(atual.Fio(),atual.TempoCorte);
				rastro.Desenhar(.62f);
			}
			else rastro?.Limpar();
			return;
		}
		string pose=Transicao?((int)(fase*240) switch {
			<30=>"Repouso", <75=>"Caminhada", <90=>"Acelerando", <150=>"Corrida",
			<165=>"Desacelerando", <210=>"Caminhada", _=>"Parada"
		}):Corrida?(fase%.5f>=atual.Movimento.Apoio?"Suspensão":"Apoio"):((int)(fase*4)) switch {
			0=>"Apoio direito",1=>"Passagem esquerda",2=>"Apoio esquerdo",_=>"Passagem direita"};
		int quadro=(int)(fase*240+.0001f);
		if(modo.Selected==3) pose=quadro switch {<30=>"Repouso",<65=>"Caminhada",<72=>"Impulso",<89=>"Subida",<96=>"Ápice",<119=>"Queda",<133=>"Pouso",<180=>"Caminhada",_=>"Repouso"};
		if(modo.Selected==9) pose=quadro switch {<45=>"Saída da borda",<165=>"Queda livre",<179=>"Pouso",_=>"Repouso"};
		if(modo.Selected==4) pose=quadro switch {<36=>"Margem",<51=>"Recolhendo",<105=>"Natação",<135=>"Mergulho",<180=>"Natação",<195=>"Retomando",_=>"Margem"};
		if(modo.Selected==5) pose="Respiração";
		if(Golpes)
		{
			static string Rotulo(Avatar avatar)=>avatar.EspadaAtiva!.Titulo+"   ·   "+avatar.RitmoGolpe.Fase(avatar.TempoCorte);
			referencia.Text=Rotulo(anterior);
			estado.Text=Rotulo(atual);
			etapa.Text=$"{painelGolpes.Nome}   ·   {painelGolpes.Ajuste.AttackSpeed:0.00}×   ·   {fase*CicloGolpe*1000:0} ms   ·   {fase*100:0.0}%";
			return;
		}
		if(Comparando)
		{
			string Medida(Avatar a)
			{
				float ciclo=U*a.Movimento.Comprimento;
				float v=Corrida?a.Movimento.VelocidadeCorrida:Corpo.Caminhada;
				return $"{a.Movimento.Nome}   ·   {v} bl/s   ·   {2*v/ciclo:F2} passos/s";
			}
			referencia.Text=Medida(anterior);
			estado.Text=Medida(atual);
			etapa.Text=$"A   {faseReferencia:P0}      /      {atual.Movimento.Nome}   {fase:P0}    ·    {pose}    ·    {(Corrida && atual.Movimento.Agil?$"8 vs {Corpo.Corrida} blocos/s":Corrida?"8 blocos/s":$"{Corpo.Caminhada} blocos/s")}";
			return;
		}
		etapa.Text=$"{pose}    ·    {fase*100:0.0}%";
		estado.Text=modo.Text.ToUpperInvariant()+"   /   "+(classe.Selected>0?classe.Text:"ATUAL")+(!Transicao?(Corrida?$"   ·   {atual.Movimento.VelocidadeCorrida} bl/s":$"   ·   {Corpo.Caminhada} bl/s"):"");
	}

	private void MostrarDefesas()
	{
		float t=fase*CicloDefesa;
		float tempoAcao=t-.62f;
		string Exibir(Avatar a,bool dash)
		{
			var passo=new PassoDefensivo(dash);
			a.ExibirPassada(new Passada{Proporcao=a.Movimento.Proporcao});
			a.PosarEsquiva(passo,tempoAcao);
			float angulo=vista.Selected switch {0=>0,1=>Mathf.Pi/2,_=>Mathf.Pi};
			a.Raiz.Rotation=new(0,angulo,0);
			float d=passo.Percurso(tempoAcao);
			a.Raiz.Position=Vector3.Right*(dash?34:-34)*U+a.Raiz.Basis.Z*(d-passo.Distancia/2);
			return $"{(dash?"Dash":"Rolamento")}  ·  {d:0.00} bl  ·  {passo.Fase(tempoAcao)}";
		}
		referencia.Text=Exibir(anterior,false);
		estado.Text=Exibir(atual,true);
		string sinal=t<Cascardo.Aviso?"Preparo":t<Cascardo.Aviso+Cascardo.Janela?"INVESTIDA":"Recuperação";
		etapa.Text=$"{t:0.00} s  ·  Cascardo  {sinal}  ·  Rolamento  0,45 s / pico {new PassoDefensivo(false).Pico:F1} bl/s  ·  Dash  0,18 s / pico {new PassoDefensivo(true).Pico:F1} bl/s";
		sincronizando=true;
		tempo.Value=fase*1000;
		sincronizando=false;
	}

	private void Pausar(bool valor)
	{
		parado=valor;
		pausa.Text=parado?"Continuar":"Pausar";
	}

	private void Quadro(int sentido)
	{
		Pausar(true);
		AvancarTempo(sentido/60f);
	}

	public override void _Process(double delta)
	{
		if(!Vitrine && !parado) AvancarTempo((float)delta*velocidades[ritmo.Selected]);
	}

	public override void _UnhandledKeyInput(InputEvent e)
	{
		if(e is not InputEventKey {Pressed:true} k) return;
		if(Combos && !k.Echo && k.Keycode==Key.N)
		{
			int par=(IndicePar+1)%36;
			modelo.Select(par/6);
			arsenal.Select(Array.FindIndex(ModeloArma.Catalogo,m=>(int)m.Classe==par%6));
			Montar();
			return;
		}
		if(Combos && !k.Echo && k.Keycode==Key.L)
		{
			marchaCombo=(marchaCombo+1)%3;
			Mostrar(fase);
			return;
		}
		if(Golpes && !k.Echo)
		{
			if(k.Keycode==Key.Z)painelGolpes.Painel.Visible=!painelGolpes.Aberto;
			if(k.Keycode==Key.Escape)painelGolpes.Painel.Hide();
			if(k.Keycode==Key.C)painelGolpes.Proximo();
		}
		if(Vitrine)
		{
			if(k.Keycode is Key.Left or Key.Right)Mostrar(Mathf.PosMod(fase+(k.Keycode==Key.Left?-1:1)/72f,1));
			return;
		}
		switch(k.Keycode)
		{
			case Key.T when !k.Echo: AlternarPassada(); break;
			case Key.Space when !k.Echo: Pausar(!parado); break;
			case Key.Left: Quadro(-1); break;
			case Key.Right: Quadro(1); break;
		}
	}

	private void Item(Control c,int x,int y,int w,int h)
	{
		tela.AddChild(c);
		c.Position=new(x,y);
		c.Size=new(w,h);
		c.FocusMode=Control.FocusModeEnum.None;
		if(c is Button b)
		{
			b.MouseDefaultCursorShape=Control.CursorShape.PointingHand;
		}
	}

	private void Legenda(Label l,string texto,int x,int y,int w,int tamanho,string cor)
	{
		l.Text=texto;
		l.HorizontalAlignment=HorizontalAlignment.Center;
		l.AddThemeFontSizeOverride("font_size",tamanho);
		l.AddThemeColorOverride("font_color",new Color(cor));
		Item(l,x,y,w,28);
	}

	private Button Botao(string texto,int x,int y,int w,Action acao)
	{
		var b=new Button{Text=texto};
		Item(b,x,y,w,40);
		b.Pressed+=acao;
		return b;
	}

	private void Lista(OptionButton b,int x,int w,string[] opcoes,int inicial,Action mudar)
	{
		foreach(string nome in opcoes) b.AddItem(nome);
		b.Select(inicial);
		Item(b,x,69,w,41);
		b.ItemSelected+=_=>mudar();
	}

	private void Ajustar()
	{
		var size=GetViewport().GetVisibleRect().Size;
		if(size.X<=0 || size.Y<=0) return;
		float escala=Math.Min(size.X/1152,size.Y/768);
		tela.Scale=Vector2.One*escala;
		tela.Position=(size-tela.Size*escala)/2;
		float altura=Combos?94:Defesas?92:Golpes?94:Vitrine?78:59.2f;
		camera.Size=altura*U*size.Y/(768*escala);
		camera.Position=new(0,altura*.25f*U,6);
	}

	public override void _Ready()
	{
		RenderingServer.SetDefaultClearColor(new Color(MenuCedro.Fundo));
		tela.Theme=MenuCedro.Tema(16);
		AddChild(camera);
		var camada=new CanvasLayer();
		AddChild(camada);
		camada.AddChild(tela);
		Legenda(new(),"A E T H E R W I L D    /    Laboratório de animações",0,8,1152,22,"F4F6EE");
		Legenda(new(),"APARÊNCIA",40,42,224,13,"A5BACD");
		Legenda(tituloClasse,"CLASSE",276,42,230,13,"A5BACD");
		Legenda(new(),"VISTA",518,42,158,13,"A5BACD");
		Legenda(new(),"MOVIMENTO",688,42,236,13,"A5BACD");
		Legenda(new(),"VELOCIDADE",936,42,172,13,"A5BACD");
		Lista(modelo,40,224,Aparencia.Modelos.Select(m=>m.Nome).ToArray(),1,Montar);
		Lista(classe,276,230,["Sem equipamento",..Enum.GetNames<Classe>()],3,Montar);
		Lista(arsenal,276,230,ModeloArma.Catalogo.Select(m=>m.Nome).ToArray(),0,Montar);
		arsenal.FitToLongestItem=false;
		Lista(vista,518,158,["Frente","Perfil","Costas","Mochila"],1,()=>Mostrar(fase));
		Lista(modo,688,236,["Caminhada","Corrida","Transições","Salto","Natação","Repouso","Corte de espada","Comparar espadas","Esquiva × dash","Queda livre","Ataques e combos"],1,Montar);
		Lista(ritmo,936,172,["0,1×","0,25×","0,5×","1×","1,5×"],2,()=>{});
		Legenda(referencia,"ANTERIOR",104,129,400,16,"A5BACD");
		Legenda(estado,"",648,129,400,16,"6AE3CB");
		Item(new ColorRect{Color=new("30485D")},575,139,2,437);
		Item(new ColorRect{Color=new("647C8B")},72,576,1008,2);
		Legenda(etapa,"",0,591,1152,17,"FFCF83");
		trocar=Botao("T   ·   Alternar passada",466,165,220,AlternarPassada);
		Item(tempo,100,622,952,26);
		tempo.ValueChanged+=v=>{if(!sincronizando){if(!Vitrine)Pausar(true);Mostrar((float)v/1000);}};
		int inicioBotoes=tela.GetChildCount();
		Botao("←  Quadro",110,670,148,()=>Quadro(-1));
		pausa=Botao("Pausar",270,670,144,()=>Pausar(!parado));
		Botao("Quadro  →",426,670,148,()=>Quadro(1));
		for(int i=0;i<4;i++)
		{
			int j=i;
			Botao((25*j)+"%",602+112*j,670,102,()=>{Pausar(true);Mostrar(j*.25f);});
		}
		botoesTempo=tela.GetChildren().Skip(inicioBotoes).Cast<Control>().ToArray();
		Legenda(dica,"",0,724,1152,15,"AEC1D1");
		var modelos=Espada.Catalogo.Select(m=>m.Titulo).ToArray();
		void Seletor(OptionButton lista,Avatar a)
		{
			if(Golpes)Equipamento.Inicial(Classe.Aventureiro).Vestir(a,Espada.Catalogo[lista.Selected]);
			else a.ExibirEspada(Espada.Catalogo[lista.Selected]);
			Mostrar(fase);
		}
		Lista(espadaEsquerda,110,350,modelos,0,()=>Seletor(espadaEsquerda,anterior));
		Lista(espadaDireita,692,350,modelos,2,()=>Seletor(espadaDireita,atual));
		espadaEsquerda.Position=new(110,670);
		espadaDireita.Position=new(692,670);
		painelGolpes=new PainelGolpes(()=>Mostrar(fase),()=>painelGolpes.Painel.Hide());
		tela.AddChild(painelGolpes.Painel);
		painelGolpes.Painel.Position=new(431,152);
		GetViewport().SizeChanged+=Ajustar;
		Ajustar();

		ensaioAnterior=OS.GetCmdlineUserArgs().Any(s=>s is "--validar-24w" or "--validar-24x" or "--validar-24x.1");
		if(ensaioAnterior)variante=VariantePassada.Atual;
		if(OS.GetCmdlineUserArgs().Contains("--validar-18b3")) classe.Select(0);
		Montar();
		if(OS.GetCmdlineUserArgs().Any(s=>s is "--validar-24w" or "--validar-24x" or "--validar-24x.1"))MedirPassada();
		if(OS.GetCmdlineUserArgs().Any(s=>s is "--validar-18c2" or "--validar-24y")) ValidarPorte();

		if(OS.GetCmdlineUserArgs().Contains("--validar-18b3")) Validar();
	}
}
