using System;
using System.Collections.Generic;
using Godot;
using Cubetuzas.Exploracao;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    // Um lote de pequenos prismas por efeito. Nenhum corpo físico nos fragmentos.
    private sealed record RastroArte(Arte Tipo,MultiMeshInstance3D No,float Raio,float Duracao)
    {
        internal float Idade;
    }
    private readonly List<RastroArte> rastros=new();
    private BoxMesh? cuboArte;
    private MultiMeshInstance3D LoteArte(int quantidade)
    {
        cuboArte??=new BoxMesh{Material=new StandardMaterial3D{
            VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded}};
        return new MultiMeshInstance3D{CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            Multimesh=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
                UseColors=true,Mesh=cuboArte,InstanceCount=quantidade}};
    }

    private void Incendiar(Node3D bola)
    {
        foreach(Node3D parte in bola.GetChildren())parte.Scale*=1.55f;
        if(!ComEfeito)return;
        var cauda=LoteArte(Completo?24:10);
        bola.AddChild(cauda);
        for(int i=0;i<cauda.Multimesh.InstanceCount;i++)
        {
            float t=i/(float)cauda.Multimesh.InstanceCount;
            float r=.17f*(1-t);
            var p=new Vector3(Mathf.Cos(i*2.4f)*r,Mathf.Sin(i*2.4f)*r,.1f-1.25f*t);
            cauda.Multimesh.SetInstanceTransform(i,new Transform3D(Basis.Identity.Scaled(new(r+.02f,r+.02f,.22f)),p));
            cauda.Multimesh.SetInstanceColor(i,new Color("FFF395").Lerp(new Color("DB3218"),t));
        }
        if(Completo)bola.AddChild(new OmniLight3D{LightColor=new Color("FF8A32"),OmniRange=3,LightEnergy=1.6f});
    }

    private void Rastro(Arte tipo,V centro,float raio,float duracao,V rumo=default)
    {
        if(!ComEfeito)return;
        int n=tipo switch {
            Arte.Perfurante=>1, Arte.Meteoro=>Completo?200:88, Arte.Tormenta=>Completo?90:45,
            Arte.Sismo or Arte.Fogo or Arte.Barreira or Arte.Escudo=>Completo?96:48,
            Arte.Veu=>Completo?12:6,_=>Completo?36:18};
        var no=LoteArte(n);
        AddChild(no);
        no.Position=MalhaGodot.World(centro);
        if(rumo.LengthSquared()>.01f)
        {
            var dir=MalhaGodot.World(rumo);
            no.Basis=Basis.LookingAt(dir,Math.Abs(dir.Y)>.99f?Vector3.Right:Vector3.Up,true);
        }
        var cor=new Color(tipo switch {
            Arte.Giro=>"A7EFFF",Arte.Avanco=>"76D3FF",Arte.Tormenta=>"D2AAFF",
            Arte.Sismo=>"DA883A",Arte.Salto=>"FFD383",Arte.Furia=>"FF422B",
            Arte.Rapido=>"FFD7FB",Arte.Veu=>"8973BA",Arte.Danca=>"E462FB",
            Arte.Leque=>"B7FE73",Arte.Perfurante=>"AEFFDA",Arte.Chuva=>"72DEA3",
            Arte.Teleporte=>"69C8FF",Arte.Meteoro=>"FF6342",Arte.Fogo=>"FF8527",
            Arte.Cura=>"76FFAE",Arte.Barreira=>"FFE283",_=>"FFCF53"});
        for(int i=0;i<n;i++)
            no.Multimesh.SetInstanceColor(i,i%4==0?cor.Lerp(Colors.White,.62f):cor);
        if(Completo && tipo is Arte.Meteoro or Arte.Fogo or Arte.Sismo or Arte.Cura)
            no.AddChild(new OmniLight3D{LightColor=cor,OmniRange=raio+2,LightEnergy=1.65f});
        rastros.Add(new(tipo,no,raio,duracao));
    }

    private static Vector3 Queda(float t)=>new Vector3(-4.8f,10,2.8f)*(1-t*t);

    private void AnimarRastros(float dt)
    {
        for(int k=rastros.Count-1;k>=0;k--)
        {
            var r=rastros[k];
            float t=(r.Idade+=dt)/r.Duracao;
            if(!ComEfeito || t>=1 || r.Tipo==Arte.Veu && habilidades.Veu<=0)
            {
                r.No.QueueFree();
                rastros.RemoveAt(k);
                continue;
            }
            if(r.Tipo is Arte.Barreira or Arte.Furia or Arte.Veu or Arte.Cura)
                r.No.Position=MalhaGodot.World(Jogador.Posicao);
            var lote=r.No.Multimesh;
            int n=lote.InstanceCount;
            float a=1-(1-t)*(1-t),s=Math.Min(1,(1-t)*4);
            if(r.No.GetChildCount()>0)
            {
                var luz=r.No.GetChild<OmniLight3D>(0);
                luz.LightEnergy=2.2f*s;
                luz.Position=r.Tipo==Arte.Meteoro?Queda(t):Vector3.Up*.7f;
            }
            for(int i=0;i<n;i++)
            {
                float u=i/(float)n,b=u*Mathf.Tau,q=i*2.4f;
                float z=(i%9)/9f;
                Vector3 Rad(float ang)=>new(Mathf.Cos(ang),0,Mathf.Sin(ang));
                var p=Rad(b)*r.Raio*a;
                var dim=Vector3.One*.11f;
                float incl=0,rot=-b;
                void Cor(string hex)=>lote.SetInstanceColor(i,new Color(hex));
                switch(r.Tipo)
                {
                    case Arte.Giro:
                        float arco=u*4.7f+t*8;
                        p=Rad(arco)*r.Raio*(.55f+.45f*a)+Vector3.Up*(.85f+.3f*Mathf.Sin(arco));
                        rot=-arco;dim=new(.04f+.28f*u,.08f,.85f);Cor(u>.8f?"FFFFFF":"5DE0FF");break;
                    case Arte.Tormenta:
                        int faixa=i%15;
                        float ang=(i/15)*Mathf.Tau/(n/15)+t*5.9f-faixa*.07f;
                        float dist=r.Raio*(.32f+.68f*a);
                        p=Rad(ang)*dist+Vector3.Up*(.55f+.9f*t+.16f*Mathf.Sin(3*ang));
                        rot=-ang;incl=.42f;
                        dim=faixa switch {0=>new(.14f,.12f,.9f),1=>new(.58f,.1f,.12f),
                            2=>new(.11f,.1f,.5f),_=>new(.21f*(15-faixa)/12,.055f,.36f)};
                        Cor(faixa switch {0=>"FCFFFF",1=>"FFC463",2=>"683792",<8=>"BB9CFB",_=>"725ACA"});
                        break;
                    case Arte.Avanco:
                        p=new((i%2==0?1:-1)*.45f,z+.3f,u*r.Raio*a);
                        dim=new(.04f,.04f,.7f);break;
                    case Arte.Sismo:
                        int ramo=i%8;
                        float passo=(i/8+1f)/(n/8);
                        float az=ramo*Mathf.Tau/8+.075f*Mathf.Sin(i*7);
                        p=Rad(az)*r.Raio*passo;rot=-az;
                        float onda=Mathf.Clamp((a-passo+.1f)*5,0,1);
                        if(i%3==0)
                        {
                            float h=onda*(1-onda)*4;
                            p.Y=h*(.65f+z);dim=new(.22f,.3f+.65f*h,.23f);incl=h*q;
                            Cor(i%2==0?"8A5141":"B56A3A");
                        }
                        else
                        {
                            p.Y=.06f;dim=new(r.Raio*12/n,.065f,.13f*(1.4f-passo));
                            Cor(onda<.65f?"FFF4A3":"FF771D");
                        }
                        dim*=onda;break;
                    case Arte.Salto:
                        p.Y=Mathf.Sin(t*Mathf.Pi)*(.45f+z);dim*=1.5f;incl=q+t*5;break;
                    case Arte.Furia:
                        p=Rad(q+t*8)*.53f+Vector3.Up*((z+r.Idade*1.5f)%1*1.6f);
                        dim=new(.06f,.23f,.06f);break;
                    case Arte.Rapido:
                        p=new(.15f*Mathf.Sin(b),.92f+.12f*Mathf.Cos(b),r.Raio*u*a);
                        dim=new(.04f,.05f,.39f);break;
                    case Arte.Veu:
                        float bruma=(z+t*2)%1;
                        p=Rad(q-t*3)*(.38f+.25f*bruma)+Vector3.Up*(.1f+bruma*1.25f);
                        dim=new(.035f,.16f,.045f);dim*=Mathf.Sin(bruma*Mathf.Pi);
                        incl=.58f;Cor(i%2==0?"7267A8":"C3B5DD");break;
                    case Arte.Danca:
                        float corte=(u*2%1-.5f)*2;
                        float rumo=(u<.5f?1:-1);
                        p=new(corte*r.Raio*.65f,1+rumo*corte*.84f,r.Raio*(.9f-t*1.5f)-corte*corte*.52f);
                        dim=new(.37f,.08f*(1.2f-Math.Abs(corte)),.18f);
                        Cor(Math.Abs(corte)<.35f?"FFF2FD":rumo>0?"FF50CB":"955DFA");break;
                    case Arte.Leque:
                        p=new((i%3-1)*.32f*u,0,u*2);dim=new(.04f,.04f,.16f);break;
                    case Arte.Perfurante:
                        p=new(0,0,r.Raio*.5f);dim=new(.085f,.085f,r.Raio);break;
                    case Arte.Chuva:
                        if(r.Raio==0)
                        {
                            float alt=7*t;
                            p=new Vector3(0,alt,alt*.42f)+Rad(q)*Mathf.Max(0,t-.55f)*3;
                            dim=new(.055f,.7f,.055f);incl=.4f;Cor("FFFFBA");
                            break;
                        }
                        p=Rad(q)*r.Raio*Mathf.Sqrt(u)+Vector3.Up*((6+z)*(1-t));
                        dim=new(.05f,.78f,.05f);incl=.11f;break;
                    case Arte.Teleporte:
                        p=Rad(b*3+t*6)*.6f+Vector3.Up*(u*2);dim=new(.1f,.3f,.1f);break;
                    case Arte.Meteoro:
                        // Núcleo facetado com fissuras de magma e cauda afilada contra a trajetória.
                        var eixo=Queda(0).Normalized();
                        float y=1-2*(u/.52f);
                        float fatia=Mathf.Sqrt(Math.Max(0,1-y*y));
                        var rocha=new Vector3(Mathf.Cos(q+t*4)*fatia,y,Mathf.Sin(q+t*4)*fatia);
                        p=Queda(t);
                        if(u<.52f)
                        {
                            bool lava=i%5==0 || i%7==0;
                            p+=rocha*(lava?.98f:.94f);
                            dim=Vector3.One*(Completo?.41f:.57f);
                            rot=q+t*4;incl=q-t*3;
                            Cor(lava?"FFCA47":i%3==0?"541F26":"281923");
                        }
                        else
                        {
                            float cauda=(u-.52f)/.48f;
                            p+=eixo*(cauda*7)+Rad(q)*((1-cauda)*1.32f);
                            dim=new(.27f,.9f,.28f);dim*=1-cauda*.83f;
                            rot=.53f;incl=.5f;
                            Cor(cauda<.2f?"FFF292":cauda<.5f?"FF9429":cauda<.8f?"FA4522":"963F31");
                        }
                        s=1;break;
                    case Arte.Fogo:
                        if(i%3==0)
                        {
                            p.Y=.12f;dim=new(.16f,.11f,.9f);Cor("FFC53D");
                        }
                        else
                        {
                            p*=.2f+.8f*z;p.Y=(.35f+z)*Mathf.Sin(Mathf.Pi*t)*r.Raio;
                            dim=new(.23f,.34f+z*.53f,.24f);incl=q;
                            Cor(t<.25f?"FFF29C":i%2==0?"FF8C21":"FC4222");
                        }
                        break;
                    case Arte.Escudo:
                        float esc=(u-.5f)*2.4f;
                        p=Rad(esc+Mathf.Pi/2)*r.Raio*a+Vector3.Up*(.92f+.7f*Mathf.Sin(q));
                        dim=new(.18f,.42f,.09f);rot=-esc;
                        Cor(i%3==0?"FFF2B0":"80BDE9");break;
                    case Arte.Cura:
                        p=Rad(b*3+t*3)*(.78f-.38f*t)+Vector3.Up*((z+t)%1*1.7f);
                        dim=new(.07f,.22f,.07f);
                        if(i<2){p=new(0,1.88f+.35f*t,0);dim=i==0?new(.58f,.14f,.14f):new(.14f,.58f,.14f);rot=0;Cor("ECFFE7");}
                        if(i>=n/2){p=Rad(b*2)*.88f+Vector3.Up*.08f;rot=-b*2;dim=new(.08f,.04f,.34f);}
                        break;
                    case Arte.Barreira:
                        float angulo=b*2+r.Idade*.75f;
                        float nivel=i%2==0?.15f:1.57f;
                        p=Rad(angulo)*r.Raio+Vector3.Up*nivel;
                        dim=new(.055f,.07f,.22f);rot=-angulo;
                        if(i%6==0){p.Y=.87f;dim=new(.07f,1.15f,.15f);Cor("FFDF8B");}
                        if(i%6==1){p.Y=1.08f;rot+=Mathf.Tau*2/n;dim=new(.08f,.14f,.56f);Cor("FFFFD3");}
                        break;
                }
                var baseLocal=new Basis(Vector3.Up,rot)*new Basis(Vector3.Right,incl);
                lote.SetInstanceTransform(i,new Transform3D(baseLocal*Basis.FromScale(dim*s+Vector3.One*.0001f),p));
            }
        }
    }
}
