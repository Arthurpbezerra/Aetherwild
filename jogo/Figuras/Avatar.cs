using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

internal sealed class Avatar
{
	internal string Nome {get;init;}=string.Empty;
	internal enum PorteVisual { Original, CompactoD, MiniaturaB }
	private const float EscalaCompacta=Escalas.PorteD, EscalaMao=.80f;
	internal float CompensacaoPunho=>EscalaVisual==PorteVisual.Original?1f:1f/EscalaCompacta;
	internal PorteVisual EscalaVisual {get;private set;}
	internal void AplicarPorte(PorteVisual porte)
	{
		if(legado)return;
		EscalaVisual=porte;
		AjustarMao(false);
		AjustarMao(true);
		Raiz.Scale=Vector3.One*(porte==PorteVisual.Original?1f:EscalaCompacta);
		this[Osso.Cabeca].Scale=Vector3.One*(porte==PorteVisual.CompactoD?Mathf.Pow(.5f,1f/3):1f);
	}
	public readonly Node3D Raiz=new() { Name="Personagem" };
	private readonly Node3D[] nos=new Node3D[9];
	private readonly Vector3[] repouso=new Vector3[9];
	private readonly ShaderMaterial calca;
	public Passada Movimento {get; private set;}=new();
	public Node3D this[Osso id]=>nos[(int)id];

	private readonly bool legado;
	internal bool CaminhadaAnterior {get;init;}
	internal void Amostrar(float fase,bool corrida)
	{
		if(Natacao.Peso>0) Natacao=new();
		Movimento.Original=CaminhadaAnterior;
		Movimento.Amostrar(fase,corrida);
		Aplicar();
	}
	internal void ExibirPassada(Passada pose,Nado? nado=null)
	{
		Natacao=nado??new();
		Movimento=pose;
		Aplicar();
	}
	internal Nado Natacao {get; private set;}=new();
	private Node3D corpo=null!;

	public Marker3D EmpunhaduraD {get; private set;}=null!;
	public Marker3D EmpunhaduraE {get; private set;}=null!;
	public Marker3D Costas {get; private set;}=null!;

	private Marker3D Encaixar(Osso osso,string nome,Vector3 origem,Basis eixos)
	{
		var ponto=new Marker3D{Name=nome,Transform=new Transform3D(eixos,origem)};
		this[osso].AddChild(ponto);
		return ponto;
	}

	public Avatar(bool anterior=false,ModeloD? visual=null,bool iluminado=false,PorteVisual porte=PorteVisual.CompactoD)
	{
		calca=new() { Shader=GD.Load<Shader>(iluminado?"res://Figuras/CalcaSol.gdshader":"res://Figuras/Calca.gdshader") };
		legado=anterior;
		if(!anterior)
		{
			visual??=new();
			Movimento=new Passada{Proporcao=1+.04f*visual.DeltaPerna};
			MontarD(visual);
			AplicarPorte(porte);
			Aplicar();
			return;
		}
		var modelo=new Figura(n=>FileAccess.GetFileAsString($"res://Figuras/{n}.txt"));
		var paleta=modelo.Paleta(0);
		var tecido=new StandardMaterial3D {VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
		var escala=new Node3D { Scale=Vector3.One*(float)Escalas.VoxelFigura };
		Raiz.AddChild(escala);
		foreach(var p in modelo.Montar(false,false))
		{
			var pos=MalhaGodot.World(p.Pivo-new V(9,9,0));
			var no=new Node3D {Name=p.Osso.ToString(),Position=pos};
			nos[(int)p.Osso]=no;
			repouso[(int)p.Osso]=pos;
			escala.AddChild(no);
			no.AddChild(new MeshInstance3D {
				Position=MalhaGodot.World(p.Origem-p.Pivo),
				Mesh=MalhaGodot.Upload(Mesher.Build(p.Volume,paleta)),
				MaterialOverride=p.Osso==Osso.Calca ? calca : tecido
			});
		}
		Aplicar();
	}

	private readonly Porte?[] itens=new Porte?[2];
	private MeshInstance3D? amostra;
	internal Espada? EspadaExibida {get;private set;}

	internal void ExibirEspada(Espada? modelo)
	{
		if(modelo==EspadaExibida)return;
		amostra?.Free();
		amostra=null;
		EspadaExibida=modelo;
		foreach(var item in itens)
			if(item!=null)item.Suporte.Visible=modelo==null;
		if(modelo!=null)
		{
			amostra=modelo.Criar();
			EmpunhaduraD.AddChild(amostra);
		}
		Aplicar();
	}

	// Encaixe de inspeção. As duas mãos usam o mesmo referencial do cabo.
	private void ExporCabo(Espada espada,Vector3 centro)
	{
		var y=(espada.Dupla?new Vector3(-.75f,.54f,.39f):new Vector3(-.52f,.69f,.50f)).Normalized();
		var x=y.Cross(Vector3.Back).Normalized();
		var baseCabo=new Basis(x,y,x.Cross(y));
		var direita=centro+(espada.Dupla?new Vector3(-2.4f,1.6f,7.4f):new Vector3(-8.1f,-.6f,4.4f));
		this[Osso.MaoD].Transform=new Transform3D(baseCabo,direita)*EmpunhaduraD.Transform.AffineInverse();
		if(!espada.Dupla)return;
		var esquerda=direita-y*(Espada.Separacao*Espada.Unidade);
		this[Osso.MaoE].Transform=new Transform3D(baseCabo,esquerda)*EmpunhaduraE.Transform.AffineInverse();
	}
	internal void Desarmar(bool esquerda)
	{
		int i=esquerda?1:0;
		if(!esquerda)Tiro=null;
		itens[i]?.Suporte.Free();
		itens[i]=null;
	}
	internal void Equipar(bool esquerda,Porte item)=>itens[esquerda?1:0]=item;

	private Transform3D punhoD,punhoE;

	internal void PosarPunho(bool esquerda,Transform3D? pose)
	{
		var marcador=esquerda?EmpunhaduraE:EmpunhaduraD;
		var original=esquerda?punhoE:punhoD;
		// Repartir sempre do repouso, sem acumular rotações ao trocar de classe.
		marcador.Transform=pose??new Transform3D(original.Basis.Orthonormalized(),Vector3.Zero);
		AjustarMao(esquerda);
	}

	private void AjustarMao(bool esquerda)
	{
		// Só a geometria da mão encolhe em torno da pegada. A arma é irmã da mão.
		var mao=this[esquerda?Osso.MaoE:Osso.MaoD].GetChild<Node3D>(0);
		var marcador=esquerda?EmpunhaduraE:EmpunhaduraD;
		var original=esquerda?punhoE:punhoD;
		float tamanho=EscalaVisual==PorteVisual.Original?1f:EscalaMao;
		var local=original.Basis.Orthonormalized().Inverse().Scaled(Vector3.One*tamanho);
		mao.Transform=marcador.Transform*new Transform3D(local,Vector3.Zero)*original;
	}

	private ModeloD? modeloBase;
	private Traje traje;
	private readonly System.Collections.Generic.Dictionary<string,MeshInstance3D> pecasVisuais=new();

	internal void TrocarTraje(Traje novo)
	{
		if(modeloBase==null || traje==novo)return;
		// Manter nós, pivôs, material de iluminação e shader de caminhada.
		var temporario=modeloBase.Criar(traje:novo);
		try
		{
			foreach(var (nome,original) in pecasVisuais)
				original.Mesh=temporario.GetNode<Node3D>(nome).GetChild<MeshInstance3D>(0).Mesh;
			traje=novo;
		}
		finally {temporario.Free();}
	}

	private void MontarD(ModeloD modelo)
	{
		modeloBase=modelo;
		var escala=new Node3D { Scale=Vector3.One*(float)Escalas.VoxelFigura };
		Raiz.AddChild(escala);
		corpo=escala;
		var partes=modelo.Criar();
		void Vincular(Osso id,Vector3 pivo,params string[] nomes)
		{
			var osso=new Node3D{Name=id.ToString(),Position=pivo};
			escala.AddChild(osso);
			nos[(int)id]=osso;
			repouso[(int)id]=pivo;
			foreach(var nome in nomes)
			{
				var parte=partes.GetNode<Node3D>(nome);
				pecasVisuais[nome]=parte.GetChild<MeshInstance3D>(0);
				parte.Reparent(osso,false);
				parte.Position-=pivo;
				if(id==Osso.Calca) parte.GetChild<MeshInstance3D>(0).MaterialOverride=calca;
			}
		}
		float delta=modelo.DeltaPerna*.5f;
		Vincular(Osso.Cabeca,new(0,13+delta+modelo.Pescoco*.5f,0),"Cabeca");
		Vincular(Osso.Peito,new(0,8+delta,0),"Roupa","Mochila");
		Vincular(Osso.Calca,Vector3.Zero,"Calca");
		calca.SetShaderParameter("modelo_d",true);
		calca.SetShaderParameter("cintura",14f+modelo.DeltaPerna);
		foreach(int lado in new[]{-1,1})
		{
			Vincular(lado<0?Osso.PeD:Osso.PeE,new(lado*2.25f,2,0),$"Bota{lado}");
			Vincular(lado<0?Osso.OmbroD:Osso.OmbroE,new(lado*(modelo.Robusto?7.5f:6.5f),11+delta,0),$"Manga{lado}");
			var punho=partes.GetNode<Node3D>($"Mao{lado}");
			var centro=punho.Transform*(Vector3.Up*3);
			Vincular(lado<0?Osso.MaoD:Osso.MaoE,centro,punho.Name);
		}
		// Eixos do punho sem a escala de meia célula. +Y acompanha o cabo.
		Basis Eixos(Osso id)=>this[id].GetChild<Node3D>(0).Basis.Orthonormalized();
		punhoD=this[Osso.MaoD].GetChild<Node3D>(0).Transform;
		punhoE=this[Osso.MaoE].GetChild<Node3D>(0).Transform;
		EmpunhaduraD=Encaixar(Osso.MaoD,"EmpunhaduraD",Vector3.Zero,Eixos(Osso.MaoD));
		EmpunhaduraE=Encaixar(Osso.MaoE,"EmpunhaduraE",Vector3.Zero,Eixos(Osso.MaoE));
		Costas=Encaixar(Osso.Peito,"Costas",new(0,1.5f,-7),Basis.Identity);
		partes.Free();
	}

	public void Reiniciar(float angulo)
	{
		Raiz.Rotation=new Vector3(0,angulo,0);
		Movimento=new Passada{Proporcao=Movimento.Proporcao,Variante=Movimento.Variante};
		Natacao=new();
		Aplicar();
	}

	public void Avancar(V deslocamento,bool chao,float dt,float corrida=0,bool nadando=false,float vertical=0,float? mira=null)
	{
		float distancia=new Vector2(deslocamento.X,deslocamento.Y).Length();
		if(mira.HasValue || distancia>.00001f)
		{
			float rumo=mira??Mathf.Atan2(deslocamento.X,-deslocamento.Y);
			Raiz.Rotation=new Vector3(0,Mathf.RotateToward(Raiz.Rotation.Y,rumo,dt*(mira.HasValue?Mathf.Max(18,Mathf.Pi/RitmoGolpe.Inicio):15)),0);
		}
		if(!legado && dt>0) Natacao.Avancar(nadando,distancia/dt,vertical,dt);
		Movimento.Avancar(nadando?0:distancia,chao || nadando,dt,nadando?0:deslocamento.Z,corrida);
		Aplicar();
	}

	internal Espada? EspadaAtiva {get;set;}
	internal TransicaoCombo Ligacao {get;set;}
	internal GestoArte? ArteAtiva {get;set;}
	internal float TempoCorte {get;set;}=-1;

	internal TiroVisual? Tiro {get;set;}
	internal float TempoTiro {get;set;}=-1;
	internal float AnguloTiro {get;set;}
	internal PerfilDisparo? PerfilTiro=>Arma switch {
		ItemInicial.Arco=>BalanceamentoCombate.Arco,ItemInicial.Cajado=>BalanceamentoCombate.Cajado,_=>null
	};
	internal ModeloArma? ModeloTeste {get;set;}
	internal bool Dupla=>EspadaAtiva?.Dupla==true || ModeloTeste?.Grande==true;
	internal PerfilCombate Perfil=>BalanceamentoCombate.Obter(Arma,Escudo,Dupla);
	internal ItemInicial? Arma=>itens[0]?.Tipo;
	internal bool Escudo=>itens[1]?.Tipo==ItemInicial.Escudo;
	internal bool Guarda {get;set;}
	internal bool GolpeEsquerdo {get;set;}

	internal Lamina Fio()
	{
		var t=(GolpeEsquerdo?EmpunhaduraE:EmpunhaduraD).GlobalTransform;
		V Ponto(Vector3 local)
		{
			var p=t*local;
			return new(p.X,-p.Z,p.Y);
		}
		// Arestas em coordenadas da grade esculpida em Equipamento.
		if(Arma==ItemInicial.Machado)
		{
			int x=-(ModeloTeste?.Raio??7), y=ModeloTeste?.Centro??15, h=ModeloTeste?.Gume??5;
			// O Battleaxe tem dois gumes. No retorno, o oposto passa à frente.
			if(Dupla && TempoCorte>=0 && RitmoGolpe.Tipo==Golpe.HorizontalEsquerdo && ArteAtiva==null)x=-x;
			return new(Ponto(new Vector3(x,y-h,0)*ModeloArma.UnidadeMachado),Ponto(new Vector3(x,y+h,0)*ModeloArma.UnidadeMachado),Dupla);
		}
		if(Arma==ItemInicial.Adaga)
			return new(Ponto(new Vector3(0,6,0)*.43f),Ponto(new Vector3(0,ModeloTeste?.Ponta??18,0)*.43f));
		return new(Ponto(EspadaAtiva!.BaseFio),Ponto(EspadaAtiva.PontaFio));
	}

	internal RitmoCorte RitmoGolpe { get;set; }=RitmoCorte.Leve;

	internal void Reaplicar()=>Aplicar();

	// Aplicar após a pose normal. O próximo Aplicar restaura a base sem girar a câmera.
	internal void PosarEsquiva(PassoDefensivo passo,float tempo)
	{
		if(legado || tempo<=0 || tempo>=passo.Fim)return;
		float u=passo.Fracao(tempo);
		float saida=passo.Dash?Mathf.Clamp((tempo-passo.Duracao)/passo.Recuperacao,0,1):Mathf.Clamp((u-.72f)/.28f,0,1);
		float peso=Mathf.SmoothStep(0,1,Mathf.Min(1,u*4))*(1-Mathf.SmoothStep(0,1,saida));
		float giro=passo.Dash?.68f*peso:Mathf.Tau*u*u*(3-2*u);
		float dobra=passo.Dash?0:Mathf.Sin(u*Mathf.Pi);
		var eixo=new Basis(Vector3.Right,giro);
		var centro=Vector3.Up*12;
		var escala=new Vector3(1,1-.27f*dobra,1);
		var pose=eixo*Basis.FromScale(escala);
		float y=12-1.5f*dobra+(passo.Dash?12*(Mathf.Cos(giro)-1)+2*Mathf.Sin(giro):0);
		corpo.Transform=new Transform3D(pose,(Vector3.Up*y-pose*centro)).Scaled(Vector3.One*(float)Escalas.VoxelFigura);
		foreach(var mao in new[]{Osso.MaoE,Osso.MaoD})
		{
			var no=this[mao];
			no.Position=no.Position.Lerp(new(no.Position.X*.68f,10,passo.Dash?-5:5),peso);
		}
	}

	private void Aplicar()
	{
		var d=Movimento.Pe(false);
		var e=Movimento.Pe(true);
		var direito=new Vector3(d.X,d.Y,d.Z).Lerp(Natacao.Pe(false),Natacao.Peso);
		var esquerdo=new Vector3(e.X,e.Y,e.Z).Lerp(Natacao.Pe(true),Natacao.Peso);
		if(!legado)
		{
			var rotacao=new Basis(Vector3.Right,Natacao.Angulo)*new Basis(Vector3.Up,Natacao.Rolagem);
			var pivo=Vector3.Up*12;
			float unidade=(float)Escalas.VoxelFigura;
			// Na superfície, manter o pivô do nado na altura física de flutuação.
			float flutuar=12*(CompensacaoPunho-1)*Natacao.Peso;
			corpo.Transform=new Transform3D(rotacao.Scaled(Vector3.One*unidade),
				(pivo-rotacao*pivo+Vector3.Up*(flutuar+.32f*Natacao.Peso*Mathf.Sin(Natacao.Fase)))*unidade);
		}
		float aereo=Movimento.Aereo*(1-Natacao.Peso);
		float pouso=Movimento.Pouso*(1-Natacao.Peso);
		Vector3 NoAr(Vector3 pe,bool esquerda)
		{
			var alvo=Movimento.PeAereo(esquerda);
			return pe.Lerp(new Vector3(alvo.X,alvo.Y,alvo.Z),aereo);
		}
		direito=NoAr(direito,false);
		esquerdo=NoAr(esquerdo,true);
		float peso=Movimento.Peso;
		float fase=Movimento.Fase*Mathf.Tau;
		float ar=Mathf.Sin(Movimento.Tempo*Mathf.Tau/3)*(1-peso);
		float andar=legado || CaminhadaAnterior ? 0 : peso*(1-Movimento.Corrida)*(1-Natacao.Peso);
		float corrida=legado || CaminhadaAnterior ? 0 : peso*Movimento.Corrida*(1-Natacao.Peso);
		float alto=.18f*ar-.32f*peso*Mathf.Cos(2*fase);
		alto+=andar*(.12f*Mathf.Cos(2*fase)-.12f*Mathf.Sin(2*fase));
		// Pico de elevação na suspensão, compressão na recepção do peso.
		alto+=corrida*(.32f*Mathf.Cos(2*fase)-.46f*Mathf.Sin(2*fase)-.08f);
		// O pé livre ainda está atrás do quadril na passagem central.
		// A curva tem velocidade nula nos dois extremos e não altera o apoio.
		float recuo=2.3f*andar*Movimento.Proporcao*Mathf.Pow(Mathf.Sin(fase),2);
		if(Movimento.Fase<.5f) esquerdo.Z-=recuo;
		else direito.Z-=recuo;
		alto-=1.1f*pouso+.35f*aereo;
		var arte=ArteAtiva.GetValueOrDefault();
		float pesoArte=arte.Peso*(1-Natacao.Peso);
		alto+=pesoArte*arte.Altura;
		direito+=new Vector3(0,2,1)*arte.Joelhos*pesoArte;
		esquerdo+=new Vector3(0,1,-1)*arte.Joelhos*pesoArte;
		var subida=Vector3.Up*alto;
		this[Osso.PeD].Position=repouso[(int)Osso.PeD]+direito;
		this[Osso.PeE].Position=repouso[(int)Osso.PeE]+esquerdo;
		// Girar a bota sobre a aresta apoiada, sem deslocar o ponto de contato.
		float Bota(Osso id,bool esquerda,ref Vector3 deslocamento)
		{
			if(legado) return 0;
			float angulo=Mathf.Lerp((andar+corrida)*Movimento.Inclinacao(esquerda),Movimento.BotaAerea(esquerda),aereo);
			var giro=new Basis(Vector3.Right,angulo);
			var apoio=new Vector3(0,-2,angulo<0?-2.5f:3.5f);
			var tornozelo=Vector3.Up;
			var parte=this[id].GetChild<Node3D>(0);
			parte.Transform=new Transform3D(giro.Scaled(Vector3.One*.5f),
				apoio-giro*(apoio+repouso[(int)id]));
			deslocamento+=apoio+giro*(tornozelo-apoio)-tornozelo;
			return angulo;
		}
		float ad=Bota(Osso.PeD,false,ref direito);
		float ae=Bota(Osso.PeE,true,ref esquerdo);
		calca.SetShaderParameter("passo",new Vector3(ad,ae,andar+.4f*corrida));
		calca.SetShaderParameter("pe_d",direito);
		calca.SetShaderParameter("pe_e",esquerdo);
		calca.SetShaderParameter("quadril",alto);
		float correr=Movimento.Corrida;
		var peito=new Basis(Vector3.Right,Mathf.DegToRad((2+8*correr)*peso+(Movimento.Agil?15:5)*corrida+aereo*(16-9*Movimento.Queda)+11*pouso))*
			new Basis(Vector3.Up,(.07f+.05f*correr)*peso*Mathf.Cos(fase));
		if(pesoArte>0)peito=Basis.Identity.Slerp(arte.Tronco,pesoArte)*peito;
		var ritmo=RitmoGolpe;
		bool machado=Arma==ItemInicial.Machado;
		bool adagas=Arma==ItemInicial.Adaga;
		bool dupla=Dupla;
		float pesoCorte=ritmo.Peso(TempoCorte);
		float unir=ArteAtiva==null && !Guarda?Ligacao.Peso:0;
		var troncoBase=peito;
		if(pesoCorte>0)
		{
			var gesto=GestoEspada.Tronco(ritmo,TempoCorte,dupla);
			if(adagas)gesto=new Basis(Vector3.Up,(GolpeEsquerdo?-.32f:.32f)*pesoCorte)*gesto;
			peito=gesto*peito;
		}
		if(unir>0)
		{
			peito=peito.Slerp(Ligacao.Tronco(dupla,adagas)*troncoBase,unir);
			pesoCorte=Mathf.Lerp(pesoCorte,1,unir);
		}
		var cabo=EspadaAtiva==null && !machado?Transform3D.Identity:
			GestoEspada.Cabo(dupla,ritmo,TempoCorte,ar,Mathf.Cos(fase)*(peso+andar+corrida),machado,Escudo);
		if(unir>0 && !adagas)cabo=cabo.InterpolateWith(Ligacao.Cabo(dupla,machado,Escudo),unir);
		if(pesoArte>0 && (machado || EspadaAtiva!=null))
		{
			var empunhar=arte.Direita;
			if(dupla && !machado)
				empunhar.Origin+=empunhar.Basis.Y*(Espada.Separacao*Espada.Unidade*CompensacaoPunho*.5f);
			cabo=cabo.InterpolateWith(empunhar,pesoArte);
		}
		if(machado)
		{
			// O fio do machado está no lado -X. A segunda mão fica antes da cabeça.
			cabo.Basis*=new Basis(Vector3.Up,Mathf.Pi);
			if(dupla)
			{
				var modeloMachado=ModeloTeste!;
				// Pivô entre os punhos. Na batida, a mão de trás puxa o cabo.
				cabo.Origin-=cabo.Basis.Y*CompensacaoPunho*(modeloMachado.SeparacaoMaos*.5f+.6f*pesoCorte);
				float ponta=(modeloMachado.Centro+modeloMachado.Gume)*ModeloArma.UnidadeMachado;
				float queda=ponta*Mathf.Min(0,cabo.Basis.Y.Y)-modeloMachado.Raio*ModeloArma.UnidadeMachado*Mathf.Abs(cabo.Basis.X.Y);
				cabo.Origin.Y=Mathf.Max(cabo.Origin.Y,1-repouso[(int)Osso.Peito].Y-alto-queda*CompensacaoPunho);
			}
		}
		cabo.Origin+=new Vector3(0,.85f,1.25f)*aereo*(1-pesoCorte);
		if(machado && arte.Batida>0)
		{
			float raio=(ModeloTeste?.Raio??7)*ModeloArma.UnidadeMachado*CompensacaoPunho;
			float apoio=raio-repouso[(int)Osso.Peito].Y-alto;
			cabo.Origin.Y=Mathf.Lerp(cabo.Origin.Y,apoio,arte.Batida*pesoArte);
		}
		var centro=repouso[(int)Osso.Peito];
		this[Osso.Peito].Transform=new Transform3D(peito,centro+subida);
		this[Osso.Cabeca].Position=centro+subida+peito*(repouso[(int)Osso.Cabeca]-centro);
		this[Osso.Cabeca].Rotation=new Vector3(arte.Cabeca*pesoArte+.024f*ar-.65f*Natacao.Angulo+.14f*aereo*(2*Movimento.Queda-1)+.08f*pouso,.028f*peso*Mathf.Cos(fase),0);

		void Braco(Osso ombro,Osso mao,float sentido)
		{
			var pos=centro+subida+peito*(repouso[(int)ombro]-centro);
			var rot=peito*new Basis(Vector3.Right,sentido*((legado?.52f:.10f+.09f*correr)*peso+.29f*andar+.38f*corrida)*Mathf.Cos(fase)+.035f*ar+Movimento.BracoAereo(mao==Osso.MaoE)*(1-Natacao.Peso));
			this[ombro].Transform=new Transform3D(rot,pos);
			if(legado)
			{
				this[mao].Transform=new Transform3D(rot,pos+rot*(repouso[(int)mao]-repouso[(int)ombro]));
				return;
			}
			var delta=Movimento.Mao(mao==Osso.MaoE);
			var trajeto=new Vector3(delta.X,delta.Y,delta.Z).Lerp(Natacao.Mao(mao==Osso.MaoE),Natacao.Peso);
			float balanco=-sentido*Mathf.Cos(fase);
			trajeto+=andar*new Vector3(-sentido*.24f,.28f*balanco*balanco,.80f*balanco-2.05f);
			trajeto+=corrida*new Vector3(-sentido*.48f,.34f+.40f*balanco,.78f*balanco-1.48f);
			var giro=new Basis(Vector3.Right,-.11f*(trajeto.Z+2.05f*andar+1.48f*corrida));
			var item=itens[mao==Osso.MaoE?1:0];
			if(item!=null) item.Liberar(this,Natacao.Peso,mao==Osso.MaoE?punhoE:punhoD);
			item?.Animar(ref giro,ref trajeto,ar,andar,corrida,balanco,Natacao.Peso,Movimento.Variante);
			var origem=repouso[(int)mao]+subida+trajeto;
			var pose=new Transform3D(giro,origem);
			// A mão de apoio acompanha a manga já deslocada pelo tronco.
			// O vetor local inclui a dobra sugerida do cotovelo, sem alongar o braço.
			void Apoiar(Transform3D alvo,float peso)
			{
				pose=pose.InterpolateWith(alvo,peso);
				var rumo=(alvo.Origin-pos).Normalized();
				var manga=new Basis(new Quaternion(peito*Vector3.Down,rumo))*peito;
				this[ombro].Basis=rot.Slerp(manga,.78f*peso);
			}
			Transform3D EsperaAdaga()
			{
				var eixo=peito*new Vector3(-sentido*.18f,.24f,1).Normalized();
				var fio=eixo.Cross(peito*Vector3.Up).Normalized();
				return new Transform3D(new Basis(fio,eixo,fio.Cross(eixo)),
					pos+peito*new Vector3(-sentido*.65f,-3.35f,4.6f));
			}
			bool direita=mao==Osso.MaoD;
			if(pesoArte>0 && !((machado || EspadaAtiva!=null) && (direita || dupla)))
			{
				var alvo=direita?arte.Direita:arte.Esquerda;
				if(!direita && machado && arte.Tipo is Arte.Sismo or Arte.Salto)
					alvo=new(cabo.Basis,cabo.Origin+cabo.Basis.Y*3.7f);
				if(!direita && Arma==ItemInicial.Arco && Tiro!=null)
					alvo.Origin=arte.Direita.Origin+alvo.Basis*new Vector3(0,.65f,-Tiro.Puxada(arte.Corda))*CompensacaoPunho;
				alvo.Origin+=centro+subida;
				var encaixe=direita?EmpunhaduraD:EmpunhaduraE;
				pose=pose.InterpolateWith(alvo*encaixe.Transform.AffineInverse(),pesoArte);
				var eixo=alvo.Origin-pos;
				var manga=new Basis(Vector3.Up,Mathf.Atan2(eixo.X,eixo.Z))*
					new Basis(Vector3.Right,-Mathf.Atan2(new Vector2(eixo.X,eixo.Z).Length(),-eixo.Y));
				this[ombro].Basis=rot.Slerp(manga,.8f*pesoArte);
			}
			else if(Tiro!=null && PerfilTiro is {} perfil && TempoTiro>=0 && Natacao.Peso==0 &&
			   (direita || Arma==ItemInicial.Arco))
			{
				var alvo=Tiro.Punho(direita,TempoTiro,AnguloTiro,CompensacaoPunho);
				alvo.Origin+=centro+subida;
				var encaixe=direita?EmpunhaduraD:EmpunhaduraE;
				float puxar=TiroVisual.Peso(perfil,TempoTiro);
				pose=pose.InterpolateWith(alvo*encaixe.Transform.AffineInverse(),puxar);
				this[ombro].Basis=rot.Slerp(peito*new Basis(Vector3.Right,-1.08f),puxar);
			}
			else if(!direita && Escudo && Guarda && Natacao.Peso==0)
			{
				var alvo=new Transform3D(Basis.Identity,centro+subida+new Vector3(1.9f,2.1f,7.5f));
				pose=alvo*EmpunhaduraE.Transform.AffineInverse();
				this[ombro].Basis=peito*new Basis(Vector3.Right,-1.05f);
			}
			else if(adagas && ritmo.Peso(TempoCorte)>0 && direita!=GolpeEsquerdo)
			{
				var alvo=GestoEspada.Estocar(ritmo,TempoCorte,!direita);
				alvo.Origin+=centro+subida;
				var encaixe=direita?EmpunhaduraD:EmpunhaduraE;
				float estocada=ritmo.Peso(TempoCorte);
				Apoiar(alvo*encaixe.Transform.AffineInverse(),estocada);
			}
			else if((machado || EspadaAtiva!=null) && (direita || dupla) && Natacao.Peso<1)
			{
				var alvo=cabo;
				alvo.Origin+=centro+subida;
				if(!direita)alvo.Origin+=cabo.Basis.Y*CompensacaoPunho*(machado?ModeloTeste!.SeparacaoMaos:-Espada.Separacao*Espada.Unidade);
				var encaixe=direita?EmpunhaduraD:EmpunhaduraE;
				var empunhar=alvo*encaixe.Transform.AffineInverse();
				float firme=1-Passada.Suave(Natacao.Peso);
				pose=firme==1?empunhar:pose.InterpolateWith(empunhar,firme);
				var eixo=alvo.Origin-pos;
				float erguer=Mathf.Atan2(eixo.Z,-eixo.Y);
				var manga=new Basis(Vector3.Up,Mathf.Atan2(eixo.X,eixo.Z))*new Basis(Vector3.Right,-erguer);
				this[ombro].Basis=rot.Slerp(manga,firme*(dupla?.72f:.30f+.48f*Mathf.Max(pesoCorte,pesoArte)));
			}
			else if(adagas && pesoCorte>0)
			{
				var encaixe=direita?EmpunhaduraD:EmpunhaduraE;
				Apoiar(EsperaAdaga()*encaixe.Transform.AffineInverse(),pesoCorte);
			}
			else if(!direita && Arma==ItemInicial.Cajado && TempoTiro>=0 && Natacao.Peso==0)
			{
				var magia=BalanceamentoCombate.Cajado;
				float soltar=Mathf.SmoothStep(magia.Preparo*.72f,magia.Soltura+.06f,TempoTiro);
				var palma=peito*new Basis(Vector3.Right,-.6f-.45f*soltar)*new Basis(Vector3.Forward,.5f);
				var gesto=new Vector3(-2.3f,-1.7f,4.3f).Lerp(new(-1.2f,-.8f,7.3f),soltar);
				Apoiar(new(palma,pos+peito*gesto),TiroVisual.Peso(magia,TempoTiro));
			}
			else if(!direita && !dupla && pesoCorte>0 && (machado || EspadaAtiva!=null))
			{
				float u=ritmo.Arco(TempoCorte);
				if(unir>0)u=Mathf.Lerp(u,1-Ligacao.Progresso,unir);
				float meio=4*u*(1-u);
				if(Escudo)
				{
					// Abrir espaço para a lâmina e recuperar a cobertura entre golpes.
					var guarda=peito*new Basis(Vector3.Up,.24f+.2f*meio);
					var ponto=pos+peito*new Vector3(.5f+1.3f*meio,-1.9f-.65f*meio,5.6f-2.2f*meio);
					Apoiar(new Transform3D(guarda,ponto)*EmpunhaduraE.Transform.AffineInverse(),pesoCorte);
				}
				else
				{
					float recuo=machado?4.7f:3.6f;
					var ponto=pos+peito*new Vector3(.65f+.55f*meio,-4.15f-.75f*meio,3.45f-recuo*u);
					var punho=peito*new Basis(Vector3.Right,-.52f+.68f*u)*new Basis(Vector3.Forward,.24f);
					Apoiar(new(punho,ponto),pesoCorte);
				}
			}
			if(unir>0 && adagas)
			{
				var encaixe=direita?EmpunhaduraD:EmpunhaduraE;
				var baseMao=EsperaAdaga();
				baseMao.Origin-=centro+subida;
				var alvo=Ligacao.Adaga(!direita,baseMao);
				alvo.Origin+=centro+subida;
				var alvoMao=alvo*encaixe.Transform.AffineInverse();
				Apoiar(alvoMao,unir);
			}
			// Ampliar em torno da empunhadura para preservar o ponto de contato.
			if(EscalaVisual!=PorteVisual.Original)
			{
				var pivoMao=(direita?EmpunhaduraD:EmpunhaduraE).Position;
				pose.Origin+=pose.Basis*pivoMao*(1-CompensacaoPunho);
				pose.Basis=pose.Basis.Scaled(Vector3.One*CompensacaoPunho);
			}
			this[mao].Transform=pose;
			item?.Recolher(this,mao,Natacao.Peso);
		}
		Braco(Osso.OmbroD,Osso.MaoD,1);
		Braco(Osso.OmbroE,Osso.MaoE,-1);
		Tiro?.Atualizar(Natacao.Peso>0?-1:ArteAtiva?.Corda??TempoTiro,ArteAtiva?.Tipo);
		if(EspadaExibida is {} modelo)ExporCabo(modelo,centro+subida);
	}
}
