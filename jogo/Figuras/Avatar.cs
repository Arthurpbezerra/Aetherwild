using Godot;
using Cubetuzas.Figuras;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

internal sealed class Avatar
{
	public readonly Node3D Raiz=new() { Name="Personagem" };
	private readonly Node3D[] nos=new Node3D[9];
	private readonly Vector3[] repouso=new Vector3[9];
	private readonly ShaderMaterial calca=new() { Shader=GD.Load<Shader>("res://Figuras/Calca.gdshader") };
	public Passada Movimento {get; private set;}=new();
	public Node3D this[Osso id]=>nos[(int)id];

	private readonly bool legado;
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

	public Avatar(bool anterior=false,ModeloD? visual=null)
	{
		legado=anterior;
		if(!anterior)
		{
			MontarD(visual??new());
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

	private void MontarD(ModeloD modelo)
	{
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
				parte.Reparent(osso,false);
				parte.Position-=pivo;
				if(id==Osso.Calca) parte.GetChild<MeshInstance3D>(0).MaterialOverride=calca;
			}
		}
		Vincular(Osso.Cabeca,new(0,13,0),"Cabeca");
		Vincular(Osso.Peito,new(0,8,0),"Roupa","Mochila");
		Vincular(Osso.Calca,Vector3.Zero,"Calca");
		calca.SetShaderParameter("modelo_d",true);
		foreach(int lado in new[]{-1,1})
		{
			Vincular(lado<0?Osso.PeD:Osso.PeE,new(lado*2.25f,2,0),$"Bota{lado}");
			Vincular(lado<0?Osso.OmbroD:Osso.OmbroE,new(lado*6.5f,11,0),$"Manga{lado}");
			var punho=partes.GetNode<Node3D>($"Mao{lado}");
			var centro=punho.Transform*(Vector3.Up*3);
			Vincular(lado<0?Osso.MaoD:Osso.MaoE,centro,punho.Name);
		}
		// Eixos do punho sem a escala de meia célula. +Y acompanha o cabo.
		Basis Eixos(Osso id)=>this[id].GetChild<Node3D>(0).Basis.Orthonormalized();
		EmpunhaduraD=Encaixar(Osso.MaoD,"EmpunhaduraD",Vector3.Zero,Eixos(Osso.MaoD));
		EmpunhaduraE=Encaixar(Osso.MaoE,"EmpunhaduraE",Vector3.Zero,Eixos(Osso.MaoE));
		Costas=Encaixar(Osso.Peito,"Costas",new(0,1.5f,-7),Basis.Identity);
		partes.Free();
	}

	public void Reiniciar(float angulo)
	{
		Raiz.Rotation=new Vector3(0,angulo,0);
		Movimento=new();
		Natacao=new();
		Aplicar();
	}

	public void Avancar(V deslocamento,bool chao,float dt,float corrida=0,bool nadando=false,float vertical=0)
	{
		float distancia=new Vector2(deslocamento.X,deslocamento.Y).Length();
		if(distancia>.00001f)
		{
			float rumo=Mathf.Atan2(deslocamento.X,-deslocamento.Y);
			Raiz.Rotation=new Vector3(0,Mathf.RotateToward(Raiz.Rotation.Y,rumo,dt*15),0);
		}
		if(!legado && dt>0) Natacao.Avancar(nadando,distancia/dt,vertical,dt);
		Movimento.Avancar(nadando?0:distancia,chao || nadando,dt,nadando?0:deslocamento.Z,corrida);
		Aplicar();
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
			corpo.Transform=new Transform3D(rotacao.Scaled(Vector3.One*unidade),
				(pivo-rotacao*pivo+Vector3.Up*(.32f*Natacao.Peso*Mathf.Sin(Natacao.Fase)))*unidade);
		}
		float peso=Movimento.Peso;
		float fase=Movimento.Fase*Mathf.Tau;
		float ar=Mathf.Sin(Movimento.Tempo*Mathf.Tau/3)*(1-peso);
		float alto=.18f*ar-.32f*peso*Mathf.Cos(2*fase);
		var subida=Vector3.Up*alto;
		this[Osso.PeD].Position=repouso[(int)Osso.PeD]+direito;
		this[Osso.PeE].Position=repouso[(int)Osso.PeE]+esquerdo;
		calca.SetShaderParameter("pe_d",direito);
		calca.SetShaderParameter("pe_e",esquerdo);
		calca.SetShaderParameter("quadril",alto);
		float correr=Movimento.Corrida;
		var peito=new Basis(Vector3.Right,Mathf.DegToRad(2+8*correr)*peso)*
			new Basis(Vector3.Up,(.07f+.05f*correr)*peso*Mathf.Cos(fase));
		var centro=repouso[(int)Osso.Peito];
		this[Osso.Peito].Transform=new Transform3D(peito,centro+subida);
		this[Osso.Cabeca].Position=centro+subida+peito*(repouso[(int)Osso.Cabeca]-centro);
		this[Osso.Cabeca].Rotation=new Vector3(.024f*ar-.65f*Natacao.Angulo,.028f*peso*Mathf.Cos(fase),0);

		void Braco(Osso ombro,Osso mao,float sentido)
		{
			var pos=centro+subida+peito*(repouso[(int)ombro]-centro);
			var rot=peito*new Basis(Vector3.Right,sentido*(legado?.52f:.10f+.09f*correr)*peso*Mathf.Cos(fase)+.035f*ar);
			this[ombro].Transform=new Transform3D(rot,pos);
			if(legado)
			{
				this[mao].Transform=new Transform3D(rot,pos+rot*(repouso[(int)mao]-repouso[(int)ombro]));
				return;
			}
			var delta=Movimento.Mao(mao==Osso.MaoE);
			var trajeto=new Vector3(delta.X,delta.Y,delta.Z).Lerp(Natacao.Mao(mao==Osso.MaoE),Natacao.Peso);
			var giro=new Basis(Vector3.Right,-.11f*trajeto.Z);
			var origem=repouso[(int)mao]+subida+trajeto;
			this[mao].Transform=new Transform3D(giro,origem);
		}
		Braco(Osso.OmbroD,Osso.MaoD,1);
		Braco(Osso.OmbroE,Osso.MaoE,-1);
	}
}
