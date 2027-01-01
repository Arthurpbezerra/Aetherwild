using System;
using System.Collections.Generic;
using Godot;
using Cubetuzas.WorldGen;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private readonly Dictionary<Entrada,Node3D> portais=new();
    private readonly Dictionary<string,ArrayMesh> ornamentos=new();

    private ArrayMesh Ornamento(string nome)
    {
        if(ornamentos.TryGetValue(nome,out var recurso))return recurso;
        string arquivo=nome=="Lanterna"?"Architecture/Lantern_Amber_01":"Ruins/"+nome;
        return ornamentos[nome]=GD.Load<ArrayMesh>($"res://Assets/{arquivo}.vox")
            ??throw new InvalidOperationException("Reimporte "+arquivo);
    }

    // A origem é o centro do vão, no piso, com a frente voltada para +Z local.
    private Node3D Limiar(Node3D pai,Vector3 baseArco,bool retorno)
    {
        var raiz=new Node3D{Position=baseArco,Rotation=new(0,retorno?Mathf.Pi:0,0)};
        pai.AddChild(raiz);
        raiz.AddChild(new MeshInstance3D{Mesh=Ornamento("Gate"),Position=Vector3.Back});
        var brilho=new ShaderMaterial{Shader=GD.Load<Shader>("res://Limiar.gdshader")};
        brilho.SetShaderParameter("retorno",retorno);
        raiz.AddChild(new MeshInstance3D{
            Mesh=new QuadMesh{Size=new(4,4.625f)},MaterialOverride=brilho,Position=new(0,2.3125f,1.21f),
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        raiz.AddChild(new OmniLight3D{Position=new(0,1.8f,2.2f),OmniRange=5,LightEnergy=2.4f,
            LightColor=new(retorno?"FFAC43":"3FFFD8"),DistanceFadeEnabled=true,DistanceFadeBegin=20,DistanceFadeLength=12});
        foreach(int lado in new[]{-1,1})
            raiz.AddChild(new MeshInstance3D{Mesh=Ornamento("Lanterna"),Position=new(lado*3.05f,0,2.38f)});
        return raiz;
    }

    private void AtualizarPortais()
    {
        if(vila==null || DentroRuina || Automatico)return;
        foreach(var r in vila.Ruinas)
        {
            bool perto=Mundo.Residente(r.X,r.Y+1);
            if(!portais.TryGetValue(r,out var no))
            {
                if(!perto)continue;
                no=Limiar(this,MalhaGodot.World(new V(r.X+.5f,r.Y+1,r.Piso+1)),false);
                portais.Add(r,no);
            }
            no.Visible=perto;
        }
    }

    private void DecorarRuina(Ruinas mapa)
    {
        var lotes=new Dictionary<string,List<Transform3D>>();
        void Por(string nome,Vector3 p,float giro=0,float altura=1)
        {
            if(!lotes.TryGetValue(nome,out var grupo))lotes[nome]=grupo=new();
            // Envolver a colisão sem compartilhar faces com a cantaria.
            float largura=nome=="Column"?1.08f:nome=="LintelWide"?1.035f:1;
            var escala=new Vector3(largura,altura,largura);
            grupo.Add(new(new Basis(Vector3.Up,giro).Scaled(escala),p));
        }
        foreach(var s in mapa.Salas)
        {
            var centro=MalhaGodot.World(s.Centro);
            float raio=s.Raio+.5f;
            if(s.Tipo==TipoSala.Entrada)Limiar(saloes!,centro+Vector3.Back*raio,true);
            bool grande=s.Tipo==TipoSala.Saguao;
            for(int x=-s.Raio;x<=s.Raio;x++)
            for(int z=-s.Raio;z<=s.Raio;z++)
            {
                if(Ruinas.Pilar(s,Math.Abs(x),Math.Abs(z)))
                    Por("Column",centro+new Vector3(x,0,z),0,grande?2:s.Tipo==TipoSala.Arena?1.375f:1);
                if(grande && Math.Abs(x)+Math.Abs(z)==7)
                    Por("Crown",centro+new Vector3(x,-.043f,z));
            }
            if(grande)
            {
                // Lustre escalonado acima do cruzamento.
                var bronze=new StandardMaterial3D{AlbedoColor=new Color("BD8141"),Metallic=.45f};
                var haste=new BoxMesh{Material=bronze,Size=new(.09f,1,.09f)};
                for(int k=0;k<8;k++)
                {
                    float h=k%2==0?7:8.5f;
                    var p=centro+Vector3.Right.Rotated(Vector3.Up,k*Mathf.Pi/4)*5;
                    Por("Lanterna",p+Vector3.Up*h);
                    saloes!.AddChild(new MeshInstance3D{Mesh=haste,Position=p+Vector3.Up*((16+h)/2),Scale=new(1,16-h,1)});
                }
            }
            for(int i=0;i<4;i++)
            {
                float giro=i*Mathf.Pi/2;
                var normal=Vector3.Back.Rotated(Vector3.Up,giro);
                var lado=Vector3.Right.Rotated(Vector3.Up,giro);
                var parede=centro-normal*raio;
                if(s.Tipo==TipoSala.Entrada && i==2)continue;
                if(mapa.Mundo.Ler(Mathf.FloorToInt(parede.X-normal.X*.5f),
                    Mathf.FloorToInt(-parede.Z+normal.Z*.5f),s.Z+1)!=0)
                    Por("Relief",parede+normal*.31f,giro);
                foreach(int sinal in new[]{-1,1})
                {
                    for(float d=7;d<=raio-3;d+=5)
                        Por("Relief",parede+normal*.34f+lado*(sinal*d),giro);
                    Por("Lanterna",parede+normal*1.15f+lado*(sinal*5.35f),giro);
                    if(raio>16)Por("Lanterna",parede+normal*1.15f+lado*(sinal*14.5f),giro);
                }
            }
            if(s.Tipo==TipoSala.Arena)
            {
                for(int u=-13;u<=13;u++)
                for(int v=-13;v<=13;v++)
                    if(Math.Abs(u)+Math.Abs(v)==13)Por("Crown",centro+new Vector3(u,-.043f,v));
            }
            if(s.Pai<0)continue;
            var anterior=mapa.Salas[s.Pai];
            var origem=MalhaGodot.World(anterior.Centro);
            var eixo=centro-origem;
            eixo.Y=0;
            eixo=eixo.Normalized();
            float angulo=Mathf.Atan2(eixo.X,eixo.Z);
            Por("LintelWide",origem+eixo*(anterior.Raio+1.015f),angulo);
            Por("LintelWide",centro-eixo*(s.Raio+1.015f),angulo+Mathf.Pi);
            var fim=s;
            while(fim.Tipo==TipoSala.Salao)fim=Array.Find(mapa.Salas,t=>mapa.Salas[t.Pai<0?0:t.Pai]==fim)!;
            string tipo=fim.Tipo switch {TipoSala.Segredo=>"Fern",TipoSala.Tesouro=>"Amber",TipoSala.Saguao=>"Crown",_=>"Jade"};
            // Pares de lanternas nos patamares, afastados dos pilares e dos degraus.
            foreach(int j in new[]{anterior.Raio+4,Ruinas.Passo-s.Raio-4})
            {
                if(j>=Ruinas.Passo/2-1 && j<=Ruinas.Passo/2+3)continue;
                var patamar=origem+eixo*j;
                patamar.Y=Ruinas.Altura(anterior,s,j);
                foreach(int sinal in new[]{-1,1})
                    Por("Lanterna",patamar+eixo.Cross(Vector3.Up)*(sinal*3.94f),angulo);
            }
            for(int j=anterior.Tipo==TipoSala.Saguao?8:anterior.Raio-2;j<=Ruinas.Passo-(grande?8:s.Raio-2);j++)
            {
                var p=origem+eixo*j;
                p.Y=Ruinas.Altura(anterior,s,j)-.043f;
                Por(tipo,p,angulo);
            }
        }
        foreach(var (nome,grupo) in lotes)
        {
            var lote=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=Ornamento(nome),
                InstanceCount=grupo.Count};
            for(int i=0;i<grupo.Count;i++)lote.SetInstanceTransform(i,grupo[i]);
            saloes!.AddChild(new MultiMeshInstance3D{Multimesh=lote});
        }
    }
}
