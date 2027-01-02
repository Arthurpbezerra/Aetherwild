using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using static MenuAventura;

public partial class Terreno
{
    private readonly Button abaPets=new(){Text="Pets",ToggleMode=true};
    private readonly HBoxContainer paginaPets=new(){Visible=false};

    private void OcultarPets()
    {
        abaPets.SetPressedNoSignal(false);
        paginaPets.Visible=false;
        LimparPrevia(paginaPets);
    }

    private void TrocarPet(EspeciePet especie)
    {
        if(animal?.Amigo!=true || !vinculos.LunecoDomado || vinculos.Ativo==especie)return;
        vinculos=vinculos with {Ativo=especie};
        celebracao=0;
        AvancarBrumelo(0);
    }

    private void MostrarPets()
    {
        confirmarDescarte=false;
        paginaFicha.Visible=paginaBolsa.Visible=paginaArtes.Visible=false;
        foreach(var aba in new[]{abaFicha,abaBolsa,abaArtes})aba.SetPressedNoSignal(false);
        abaPets.SetPressedNoSignal(true);
        paginaPets.Visible=true;
        LimparPrevia(paginaPets);
        paginaPets.AddThemeConstantOverride("separation",12);
        foreach(var especie in new[]{EspeciePet.Brumelo,EspeciePet.Luneco})
        {
            bool lua=especie==EspeciePet.Luneco;
            bool domado=animal?.Amigo==true && (!lua || vinculos.LunecoDomado);
            bool ativo=domado && vinculos.Ativo==especie;
            var dados=vinculos with {Ativo=especie};
            var coluna=new VBoxContainer{CustomMinimumSize=new(310,0)};
            coluna.AddThemeConstantOverride("separation",10);
            Quadro(paginaPets,coluna);
            coluna.AddChild(Texto(especie.ToString(),23,ativo?Ouro:Claro));
            coluna.AddChild(Texto(ativo?"Acompanhando":domado?"Em reserva":"Selvagem",17,ativo?Verde:Cinza));
            ExporModelo(coluna,new BrumeloVisual(especie).Retrato(domado),new(310,184),1.65f,.65f,true);
            var detalhe=Texto(domado?$"Vínculo {dados.Nivel}   ·   {(int)dados.Percurso}/{Companheiros.Limite} blocos\nReagrupa em {dados.Espera:0.##} s":
                lua?"Após o Brumelo, use G com uma erva e G de perto.":"Ofereça uma fruta com G na clareira.",16,Cinza);
            detalhe.AutowrapMode=TextServer.AutowrapMode.WordSmart;
            detalhe.CustomMinimumSize=new(300,66);
            coluna.AddChild(detalhe);
            var chamar=new Button{Text=ativo?"Ativo":domado?"Chamar "+especie:"Não domesticado",Disabled=ativo || !domado};
            Botao(chamar,domado && !ativo);
            coluna.AddChild(chamar);
            chamar.Pressed+=()=>{TrocarPet(especie);MostrarPets();};
        }
        avisoBolsa.Text=vinculos.LunecoDomado?"G alterna os pets no mundo e nas ruínas.":"F coleta frutas e ervas.";
    }
}
