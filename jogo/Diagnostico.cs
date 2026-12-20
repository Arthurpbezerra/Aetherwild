using Godot;
using System;

public partial class Diagnostico : Node2D
{
    private const int Width = 480, Height = 270;
    private static readonly Color Left = new("16324f"), Right = new("40e0b0");

    public override void _Draw()
    {
        DrawRect(new Rect2(0, 0, Width / 2, Height), Left);
        DrawRect(new Rect2(Width / 2, 0, Width / 2, Height), Right);
    }

    public override async void _Ready()
    {
        try
        {
            if (Array.Exists(OS.GetCmdlineUserArgs(), arg => arg == "--teste"))
            {
                CheckScale(Escalas.Mapa, Escalas.BlocosPorCelula, Escalas.Secao);
                GD.Print("PASS C# escalas");
                GetTree().Quit();
                return;
            }

            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            var path = ProjectSettings.GlobalizePath("res://testes/etapa-0/diagnostico.png");
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
            using var frame = GetViewport().GetTexture().GetImage();
            if (frame.SavePng(path) != Error.Ok)
                throw new Exception("Falha ao salvar PNG");
            using var png = Image.LoadFromFile(path);
            if (png.GetWidth() != Width || png.GetHeight() != Height)
                throw new Exception($"Dimensões inesperadas: {png.GetSize()}");
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                var actual = png.GetPixel(x, y);
                if (actual.ToRgba32() != (x < Width / 2 ? Left : Right).ToRgba32())
                    throw new Exception($"Pixel ({x},{y}): {actual.ToHtml()}");
            }
            GD.Print($"PASS PNG {Width}x{Height}, {Width * Height} pixels, {path}");
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError(error.ToString());
            GetTree().Quit(1);
        }
    }

    private static void CheckScale(int map, int cell, int section)
    {
        if (map * cell != 1024 || Escalas.Janela != 4 * section ||
            Escalas.Altura != 5 * section || Escalas.Mar >= Escalas.Altura)
            throw new Exception("Escalas incompatíveis com a fase A");
    }
}
