public static class Escalas
{
    public const int Mapa = 256, BlocosPorCelula = 4, Janela = 128;
    public const int Secao = 32, Altura = 160, Mar = 48;
    public const double VoxelFigura = 1.0 / 11;
    public const float PorteD=.75f, PorteBrumelo=.75f;
    // Os lotes continuam alinhados à planta das casas. Só muda a vertical.
    internal static float EscalaVertical(string tipo)=>tipo switch
    {
        "Chair_Wood" or "Table_Wood"=>.75f,
        "Bed_Wood" or "Bookshelf_Wood"=>.8f,
        _=>1f
    };
    public const int AlturaFigura = 25;
    public const int TroncoCarvalho = 11, CarvalhoMin = 15, CarvalhoMax = 22;
}
