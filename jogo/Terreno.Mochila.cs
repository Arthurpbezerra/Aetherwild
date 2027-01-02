using System;
using System.Linq;
using System.Collections.Generic;
using Godot;
using Cubetuzas.Figuras;
using Cubetuzas.Exploracao;
using static MenuAventura;
using static Cubetuzas.Exploracao.Inventario;

public partial class Terreno
{
    private readonly Dictionary<LocalItem,Button> encaixes=new();
    private readonly Dictionary<Recurso,Button> materiais=new();
    private readonly Button receberKit=new(){Text="Receber kit de teste",TooltipText="13 peças permanentes, uma vez por partida. Use P para salvar."};
    private readonly Button vestirTeste=new(){Text="Testar armaduras",TooltipText="Quatro trajes de cinco peças e um colar. Requer 21 vagas."};
    private readonly Button ocultarElmo=new(){Text="Ocultar capacete",ToggleMode=true};
    private readonly Button botaoRaridades=new(){Text="Testar raridades",TooltipText="Receber 10 armas e escudos de nível 5 uma vez por partida."};
    private readonly Button devolver=new(){Text="Devolver empréstimo"};
    private readonly Button trocarAnel=new();
    private readonly RichTextLabel diferenca=new(){BbcodeEnabled=true,FitContent=true,ScrollActive=false};
    private readonly SubViewport vitrineBolsa=new(){Size=new(228,316),OwnWorld3D=true,TransparentBg=true,
        RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled};
    private Avatar? manequim;
    private Guid? pecaSelecionada;
    private Recurso? recursoSelecionado;
    private LocalItem dedo=LocalItem.Anel1;
    private Exemplar? Escolhida=>Bolsa.Pecas.FirstOrDefault(p=>p.Id==pecaSelecionada);
    private static string Titulo(LocalItem l)=>l switch {
        LocalItem.Principal=>"Principal",LocalItem.Secundaria=>"Secundária",LocalItem.Calcas=>"Calças",
        LocalItem.Anel1=>"Anel 1",LocalItem.Anel2=>"Anel 2",_=>l.ToString()};
    private Texture2D Desenho(string nome)
    {
        if(!icones.TryGetValue(nome,out var textura))icones[nome]=textura=Icone(nome,3);
        return textura;
    }

    private static string IconePeca(Exemplar p)=>Modelo(p).Categoria?.ToString()??Modelo(p).Encaixe?.ToString()??"Anel";
    private static Color CorRaridade(Raridade? grau)=>new(grau switch {
        Raridade.Incomum=>"87EE98",Raridade.Raro=>"68BBFF",Raridade.Epico=>"DB94FF",
        Raridade.Lendario=>"FFAC46",_=>"FFFFFF"});
    private static Color CorPeca(Exemplar p)=>Modelo(p).Estilo switch {
        EstiloArmadura.Leve=>new Color("8DF6AE"),EstiloArmadura.Medio=>new Color("FFAC70"),
        EstiloArmadura.Pesado=>new Color("AECFFF"),EstiloArmadura.Mistico=>new Color("DA98FF"),_=>CorRaridade(p.Raridade)};

    private void PrepararGrade()
    {
        var corpo=new HBoxContainer();
        paginaBolsa.AddChild(corpo);
        corpo.AddThemeConstantOverride("separation",14);
        var figura=new HBoxContainer();
        Quadro(corpo,figura);
        void Lado(params LocalItem[] locais)
        {
            var lista=new VBoxContainer();
            figura.AddChild(lista);
            foreach(var l in locais)
            {
                var b=encaixes[l]=Espaco(l,null);
                lista.AddChild(b);
            }
        }
        Lado(LocalItem.Capacete,LocalItem.Peitoral,LocalItem.Luvas,LocalItem.Calcas,LocalItem.Botas);
        var meio=new VBoxContainer();
        figura.AddChild(meio);
        var quadro=new SubViewportContainer{CustomMinimumSize=vitrineBolsa.Size};
        meio.AddChild(quadro);
        quadro.AddChild(vitrineBolsa);
        vitrineBolsa.AddChild(new Camera3D{Projection=Camera3D.ProjectionType.Orthogonal,
            Size=3.6f,Position=new(0,.89f,7),Current=true});
        var giro=new HSlider{MinValue=-180,MaxValue=180,Value=18,TooltipText="Girar personagem"};
        meio.AddChild(giro);
        giro.ValueChanged+=v=>{
            if(manequim==null)return;
            manequim.Raiz.RotationDegrees=new(0,(float)v,0);
            vitrineBolsa.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
        };
        Lado(LocalItem.Principal,LocalItem.Secundaria,LocalItem.Anel1,LocalItem.Anel2,LocalItem.Colar);
        var mochila=new VBoxContainer();
        Quadro(corpo,mochila);
        var topo=new HBoxContainer();
        mochila.AddChild(topo);
        ocupacao.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
        topo.AddChild(ocupacao);
        foreach(var b in new[]{receberKit,botaoRaridades,devolver}){Botao(b);topo.AddChild(b);}
        botaoRaridades.Pressed+=()=>{
            if(UsaPerfil)return;
            string erro=Bolsa.ReceberArmas();
            AtualizarBolsa(erro==""?"Mostruário recebido. Cores indicam raridade. P para salvar.":erro);
            celulas[0].GrabFocus();
        };
        receberKit.Pressed+=()=>{
            if(UsaPerfil)return;
            var erro=Bolsa.ReceberKit();
            AtualizarBolsa(erro==""?"Kit recebido. Selecione uma peça e use Equipar. P salva a partida.":erro);
            celulas[0].GrabFocus();
        };
        devolver.Pressed+=()=>{DevolverEquipamento();Personagem.Reaplicar();AtualizarBolsa();abaBolsa.GrabFocus();};
        var trajes=new HBoxContainer();
        mochila.AddChild(trajes);
        foreach(var b in new[]{vestirTeste,ocultarElmo}){Botao(b);trajes.AddChild(b);}
        vestirTeste.Pressed+=()=>{
            if(UsaPerfil)return;
            string erro=Bolsa.ReceberArmaduras();
            AtualizarBolsa(erro==""?"Trajes e colar recebidos. Role a grade para ver todas as peças.":erro);
            var primeira=Bolsa.Pecas.FirstOrDefault(p=>Modelo(p).Encaixe!=null);
            if(primeira?.Celula is int n)celulas[n].GrabFocus();
        };
        ocultarElmo.Toggled+=ocultar=>{
            Bolsa.OcultarElmo=ocultar;
            Personagem.TrocarTraje(Bolsa.Aparato);
            AtualizarBolsa("Preferência atualizada. P para salvar.");
        };
        var rolagem=new ScrollContainer{CustomMinimumSize=new(470,242),FollowFocus=true,
            HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};
        mochila.AddChild(rolagem);
        var grade=new GridContainer{Columns=7};
        rolagem.AddChild(grade);
        for(int i=0;i<celulas.Length;i++)
            grade.AddChild(celulas[i]=Espaco(LocalItem.Mochila,i));
        var pilhasVisuais=new HBoxContainer();
        mochila.AddChild(pilhasVisuais);
        pilhasVisuais.AddChild(Texto("Recursos",16,Cinza));
        foreach(var tipo in Enum.GetValues<Recurso>())
        {
            var b=materiais[tipo]=new Button{Icon=Desenho(tipo.ToString())};
            Botao(b);
            pilhasVisuais.AddChild(b);
            b.Pressed+=()=>{recursoSelecionado=tipo;pecaSelecionada=null;DetalharBolsa();};
        }
        var info=new VBoxContainer();
        Quadro(paginaBolsa,info);
        descricaoItem.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        descricaoItem.CustomMinimumSize=new(0,26);
        info.AddChild(descricaoItem);
        diferenca.AddThemeFontSizeOverride("normal_font_size",17);
        info.AddChild(diferenca);
        var acoes=new HBoxContainer();
        info.AddChild(acoes);
        foreach(var b in new[]{trocarAnel,consumirItem,equiparItem,descartarItem})
        {
            Botao(b,b==equiparItem);
            acoes.AddChild(b);
        }
        trocarAnel.Pressed+=()=>{dedo=dedo==LocalItem.Anel1?LocalItem.Anel2:LocalItem.Anel1;DetalharBolsa();};
        equiparItem.Pressed+=()=>{if(Escolhida is {} p)Transferir(p,Destino(p),null);};
        consumirItem.Pressed+=()=>RemoverUnidade(false);
        descartarItem.Pressed+=()=>RemoverUnidade(true);
    }

    private Button Espaco(LocalItem local,int? pos)
    {
        bool grade=pos.HasValue;
        var b=new Button{CustomMinimumSize=grade?new(60,57):new(106,65),
            IconAlignment=HorizontalAlignment.Center,VerticalIconAlignment=VerticalAlignment.Top,
            TextureFilter=CanvasItem.TextureFilterEnum.Nearest,ToggleMode=true};
        b.AddThemeFontSizeOverride("font_size",15);
        b.AddThemeStyleboxOverride("normal",Caixa("101A22","45535B",2,2));
        foreach(var modo in new[]{"hover","pressed","hover_pressed","focus"})
            b.AddThemeStyleboxOverride(modo,Caixa("403726",Ouro,2,2,2));
        if(!grade)
        {
            var legenda=Texto(Titulo(local),15,Cinza);
            legenda.HorizontalAlignment=HorizontalAlignment.Center;
            legenda.MouseFilter=Control.MouseFilterEnum.Ignore;
            legenda.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.BottomWide);
            legenda.OffsetTop=-24;
            b.AddChild(legenda);
        }
        Exemplar? Aqui()=>grade?Bolsa.Pecas.FirstOrDefault(i=>i.Celula==pos):Bolsa.Em(local);
        Exemplar? Alvo()=>Aqui()??(local==LocalItem.Secundaria && Bolsa.ReservaSegunda?Bolsa.Em(LocalItem.Principal):null);
        void Rapido(Exemplar item)
        {
            if(Modelo(item).Anel && item.Local==LocalItem.Mochila && pecaSelecionada!=item.Id)
                dedo=Bolsa.Em(LocalItem.Anel1)==null?LocalItem.Anel1:LocalItem.Anel2;
            Transferir(item,Destino(item),null);
        }
        bool duplo=false;
        Guid? primeiro=null;
        b.GuiInput+=evento=>{
            if(evento is not InputEventMouseButton {Pressed:true} mouse)return;
            if(mouse.ButtonIndex==MouseButton.Left)
            {
                duplo=mouse.DoubleClick;
                if(!duplo)primeiro=Alvo()?.Id;
            }
            else if(mouse.ButtonIndex==MouseButton.Right && Alvo() is {} item)
            {
                b.AcceptEvent();
                Rapido(item);
            }
        };
        b.Pressed+=()=>{
            var p=Alvo();
            if(duplo)
            {
                duplo=false;
                // Um primeiro clique em encaixe vazio já pode ter equipado a peça.
                if(p!=null && p.Id==primeiro)Rapido(p);
                else DetalharBolsa();
                return;
            }
            if(p==null && !grade && Escolhida is {Local:LocalItem.Mochila} origem)
            {
                Transferir(origem,local,null);
                return;
            }
            pecaSelecionada=p?.Id;
            recursoSelecionado=null;
            if(p!=null && Modelo(p).Anel)dedo=Bolsa.Em(LocalItem.Anel1)==null?LocalItem.Anel1:LocalItem.Anel2;
            DetalharBolsa();
        };
        Variant Arrastar(Vector2 ponto)
        {
            duplo=false;
            if(Aqui() is not {} p)return default;
            confirmarDescarte=false;
            DetalharBolsa();
            b.SetDragPreview(new TextureRect{Texture=b.Icon,MouseFilter=Control.MouseFilterEnum.Ignore});
            return p.Id.ToString();
        }
        Exemplar? Origem(Variant v)=>Guid.TryParse(v.AsString(),out var id)?
            Bolsa.Pecas.FirstOrDefault(i=>i.Id==id):null;
        b.SetDragForwarding(Callable.From<Vector2,Variant>(Arrastar),
            Callable.From<Vector2,Variant,bool>((_,v)=>Origem(v) is {} p && Bolsa.Mover(p.Id,local,pos,false)==""),
            Callable.From<Vector2,Variant>((_,v)=>{if(Origem(v) is {} p)Transferir(p,local,pos);}));
        return b;
    }

    private void Transferir(Exemplar p,LocalItem local,int? pos)
    {
        string erro=Bolsa.Mover(p.Id,local,pos);
        if(erro!=""){DetalharBolsa();avisoBolsa.Text=erro;return;}
        if(p.Local!=LocalItem.Mochila || local!=LocalItem.Mochila)
        {
            if(Modelo(p).Categoria==null)
            {
                RecalcularAtributos(true);
                Personagem.TrocarTraje(Bolsa.Aparato);
            }
            else
            {
                emprestada=manual=false;
                Bolsa.Vestir(Personagem);
            }
            Personagem.Reaplicar();
            IluminarFigura(Personagem.Raiz);
        }
        recursoSelecionado=null;
        pecaSelecionada=p.Id;
        AtualizarBolsa("Equipamento atualizado. P para salvar.");
        if(Escolhida is {} atual)
            (atual.Celula is int n?celulas[n]:encaixes[atual.Local]).GrabFocus();
    }

    private void AtualizarBolsa(string aviso="")
    {
        pilhas.Clear();
        pilhas.AddRange(Bolsa.Pilhas());
        ocupacao.Text=$"Mochila   {Bolsa.Pecas.Count(i=>i.Local==LocalItem.Mochila)} / {Capacidade}   ·   {Bolsa.Moedas} moedas";
        vestirTeste.Visible=!UsaPerfil && !Bolsa.KitArmaduras;
        ocultarElmo.SetPressedNoSignal(Bolsa.OcultarElmo);
        ocultarElmo.Text=Bolsa.OcultarElmo?"Mostrar capacete":"Ocultar capacete";
        receberKit.Visible=!UsaPerfil && !Bolsa.KitRecebido;
        botaoRaridades.Visible=!UsaPerfil && !Bolsa.MostruarioArmas;
        devolver.Visible=emprestada;
        foreach(var (tipo,b) in materiais)
        {
            b.Visible=Bolsa.Quantidade(tipo)>0;
            b.Text=$"{tipo} ×{Bolsa.Quantidade(tipo)}";
        }
        void Pintar(Button b,Exemplar? p)
        {
            string nome=p==null?"":IconePeca(p);
            b.Icon=p==null?null:Desenho(nome);
            b.TooltipText=p==null?"":$"{Modelo(p).Nome}   ·   Nv. {p.Nivel}   ·   {p.Raridade}\nClique direito ou duplo clique para {(p.Local==LocalItem.Mochila?"equipar":"retirar")}";
            if(p!=null)foreach(var bonus in p.Bonus)b.TooltipText+=$"   +{bonus.Valor} {bonus.Tipo}";
            b.Text="";
            var cor=CorRaridade(p?.Raridade);
            b.AddThemeColorOverride("icon_normal_color",p==null?cor:CorPeca(p));
            var borda=p==null?"45535B":cor.ToHtml(false);
            b.AddThemeStyleboxOverride("normal",Caixa("101A22",borda,2,2));
        }
        for(int i=0;i<celulas.Length;i++)Pintar(celulas[i],Bolsa.Pecas.FirstOrDefault(p=>p.Celula==i));
        foreach(var (l,b) in encaixes)Pintar(b,Bolsa.Em(l));
        if(Bolsa.ReservaSegunda)encaixes[LocalItem.Secundaria].Text="2 mãos";
        if(manequim==null)
        {
            manequim=new Avatar(visual:VisualInicial?.Montar(),porte:Personagem.EscalaVisual);
            vitrineBolsa.AddChild(manequim.Raiz);
            manequim.Raiz.RotationDegrees=new(0,18,0);
        }
        Bolsa.Vestir(manequim);
        manequim.Reaplicar();
        vitrineBolsa.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
        if(Escolhida==null && recursoSelecionado==null && pilhas.Count>0)recursoSelecionado=pilhas[0].Tipo;
        DetalharBolsa();
        avisoBolsa.Text=aviso;
    }

    private LocalItem Destino(Exemplar p)=>p.Local!=LocalItem.Mochila?LocalItem.Mochila:
        Modelo(p).Encaixe is {} encaixe?encaixe:Modelo(p).Anel?dedo:Modelo(p).Categoria==ItemInicial.Escudo?LocalItem.Secundaria:LocalItem.Principal;

    private float MediaBase(Inventario inv)
    {
        if(inv.Em(LocalItem.Principal) is not {} p)return 0;
        var modelo=Modelo(p);
        var visual=modelo.Visual!;
        float dano=visual.Disparo?.Dano??BalanceamentoCombate.Obter(modelo.Categoria,
            inv.Equipado?.Esquerda==ItemInicial.Escudo,modelo.DuasMaos).Dano;
        return dano*(modelo.Categoria==ItemInicial.Cajado?atributos.Magico:atributos.Fisico)*inv.PerfilArmas.Potencia;
    }

    private string Comparar(Exemplar p,Inventario? simulacao=null)
    {
        var m=Modelo(p);
        var local=Destino(p);
        var anterior=p.Local==LocalItem.Mochila?Bolsa.Em(local):null;
        string Valor(string titulo,float atual,float antes)
        {
            float d=atual-antes;
            string cor=d>0?Verde:"FF887C";
            return $"{titulo} {atual:0.##}"+(d==0 || (anterior==null && simulacao==null)?"":$" [color=#{cor}]({d:+0.##;-0.##})[/color]");
        }
        var partes=new List<string>();
        if(anterior!=null)partes.Add("vs. "+Modelo(anterior).Nome);
        if(anterior!=null || simulacao==null)partes.Add(Valor("Nv.",p.Nivel,anterior?.Nivel??0));
        if(m.Categoria!=null)
        {
            var previa=simulacao??Bolsa.Prever(p,local);
            var stats=previa.PerfilArmas;
            float media=MediaBase(previa);
            partes.Add(Valor("Dano médio",media,MediaBase(Bolsa)));
            partes.Add($"{media*(1-Armas.Dispersao):0.##}–{media*(1+Armas.Dispersao):0.##}");
            partes.Add(Valor("Ritmo ×",stats.Ritmo(atributos.Ritmo),Bolsa.PerfilArmas.Ritmo(atributos.Ritmo)));
            partes.Add(Valor("Crítico %",100*stats.Chance,100*Bolsa.PerfilArmas.Chance));
            partes.Add(Valor("Crítico ×",stats.Multiplicador,Bolsa.PerfilArmas.Multiplicador));
        }
        // A guarda do escudo só bloqueia contatos frontais. Não é defesa passiva.
        if(m.Categoria!=null)
        {
            bool guarda=Bolsa.Equipado?.Esquerda==ItemInicial.Escudo;
            bool nova=m.Categoria==ItemInicial.Escudo ||
                (guarda && m.Categoria==ItemInicial.Espada && !m.DuasMaos);
            partes.Add("Defesa frontal em guarda "+(nova?"100%":"0%"));
            if(p.Local==LocalItem.Mochila && nova!=guarda)
                partes.Add(nova?"[color=#99DBB7]+ bloqueio[/color]":"[color=#FF887C]- bloqueio[/color]");
        }
        var antes=anterior?.Bonus??[];
        foreach(var tipo in p.Bonus.Concat(antes).Select(b=>b.Tipo).Distinct())
            partes.Add(Valor(tipo==BonusItem.Forca?"Força":tipo.ToString(),
                p.Bonus.Where(b=>b.Tipo==tipo).Sum(b=>b.Valor),antes.Where(b=>b.Tipo==tipo).Sum(b=>b.Valor)));
        if(m.Categoria==null)
        {
            var simulada=(simulacao??Bolsa.Prever(p,local)).ComTraje(Atributos.Calcular(ClasseInicial,progressao.Nivel,investidos));
            partes.Add(Valor("Armadura",m.Defesa,anterior==null?0:Modelo(anterior).Defesa));
            partes.Add(Valor("Defesa total %",(1-simulada.DanoRecebido)*100,(1-atributos.DanoRecebido)*100));
            if(simulada.VidaMaxima!=atributos.VidaMaxima)partes.Add(Valor("Vida máx.",simulada.VidaMaxima,atributos.VidaMaxima));
            if(simulada.ManaMaxima!=atributos.ManaMaxima)partes.Add(Valor("Mana máx.",simulada.ManaMaxima,atributos.ManaMaxima));
            if(simulada.StaminaMaxima!=atributos.StaminaMaxima)partes.Add(Valor("Stamina máx.",simulada.StaminaMaxima,atributos.StaminaMaxima));
        }
        string efeito=Armas.Descricao(Armas.Efeito(p));
        return string.Join("   ·   ",partes)+(efeito==""?"":"\n[color=#FFAC46]"+efeito+"[/color]");
    }

    private void DetalharBolsa()
    {
        confirmarDescarte=false;
        descartarItem.Text="Descartar";
        var p=Escolhida;
        for(int i=0;i<celulas.Length;i++)celulas[i].SetPressedNoSignal(p?.Celula==i);
        foreach(var (l,b) in encaixes)b.SetPressedNoSignal(p?.Local==l);
        consumirItem.Visible=recursoSelecionado!=null;
        descartarItem.Visible=consumirItem.Visible || p?.Local==LocalItem.Mochila;
        equiparItem.Visible=p!=null;
        trocarAnel.Visible=false;
        avisoBolsa.Text=emprestada?"Prévia do conjunto próprio. Trocar equipamento encerra o empréstimo.":"";
        if(p!=null)
        {
            var m=Modelo(p);
            var destino=Destino(p);
            trocarAnel.Visible=m.Anel && p.Local==LocalItem.Mochila;
            trocarAnel.Text="Destino   "+Titulo(dedo);
            equiparItem.Text=p.Local==LocalItem.Mochila?"Equipar":"Retirar";
            string requisito=m.Encaixe is {} slot?Titulo(slot):m.Anel?"Anel 1 ou 2":m.DuasMaos?"Duas mãos":m.Categoria switch {
                ItemInicial.Escudo=>"Espada de uma mão",ItemInicial.Adaga=>"Par do mesmo modelo",_=>"Mão principal"};
            descricaoItem.Text=$"{m.Nome}    ·    {p.Raridade}    ·    {requisito}    ·    {m.Descricao}";
            diferenca.Text=Comparar(p);
            string erro=Bolsa.Mover(p.Id,destino,null,false);
            equiparItem.Disabled=erro!="";
            if(erro!="")avisoBolsa.Text=erro;
        }
        else
        {
            descricaoItem.Text=recursoSelecionado is {} t?$"{t} ×{Bolsa.Quantidade(t)}":
                "Selecione uma peça ou arraste para o espaço desejado.";
            diferenca.Text=recursoSelecionado switch {
                Recurso.Fruta=>"Ofereça ao Brumelo com G durante a exploração.",
                Recurso.Erva=>"Erva colhida no campo.",
                _=>"Use a roda do mouse para percorrer a mochila. A ficha C inclui os bônus das peças vestidas."};
        }
    }

    private void RemoverUnidade(bool descartar)
    {
        if(!BolsaAberta || !paginaBolsa.Visible)return;
        if(descartar && !confirmarDescarte)
        {
            confirmarDescarte=true;
            descartarItem.Text="Confirmar descarte";
            avisoBolsa.Text="Pressione Esc para cancelar.";
            return;
        }
        if(recursoSelecionado is {} t)
        {
            if(!Bolsa.Consumir(t))return;
        }
        else if(!descartar || Escolhida is not {} p || !Bolsa.Descartar(p.Id))return;
        pecaSelecionada=null;
        recursoSelecionado=null;
        AtualizarBolsa(descartar?"Descarte concluído.":"Recurso consumido.");
        fecharBolsa.GrabFocus();
    }
}
