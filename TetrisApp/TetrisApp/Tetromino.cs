using System;

namespace TetrisApp;

public sealed class Tetromino
{
    private static readonly (int[,] Shape, ConsoleColor Color)[] Templates =
    {
        (new int[,] { { 1, 1, 1, 1 } }, ConsoleColor.Cyan),
        (new int[,] { { 1, 1 }, { 1, 1 } }, ConsoleColor.Yellow),
        (new int[,] { { 0, 1, 0 }, { 1, 1, 1 } }, ConsoleColor.Magenta),
        (new int[,] { { 0, 1, 1 }, { 1, 1, 0 } }, ConsoleColor.Green),
        (new int[,] { { 1, 1, 0 }, { 0, 1, 1 } }, ConsoleColor.Red),
        (new int[,] { { 1, 0, 0 }, { 1, 1, 1 } }, ConsoleColor.Blue),
        (new int[,] { { 0, 0, 1 }, { 1, 1, 1 } }, ConsoleColor.DarkYellow)
    };

    private Tetromino(int[,] shape, ConsoleColor color)
    {
        Shape = shape;
        Color = color;
    }

    public int[,] Shape { get; private set; }

    public ConsoleColor Color { get; }

    public int X { get; set; }

    public int Y { get; set; }

    public int Rows => Shape.GetLength(0);

    public int Columns => Shape.GetLength(1);

    public static Tetromino CreateRandom(Random random)
    {
        if (random == null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        var template = Templates[random.Next(Templates.Length)];
        return new Tetromino((int[,])template.Shape.Clone(), template.Color);
    }

    public int[,] GetRotatedClockwise()
    {
        int rows = Rows;
        int columns = Columns;
        var rotated = new int[columns, rows];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                rotated[c, rows - 1 - r] = Shape[r, c];
            }
        }

        return rotated;
    }

    public void ApplyShape(int[,] newShape)
    {
        if (newShape == null)
        {
            throw new ArgumentNullException(nameof(newShape));
        }

        Shape = newShape;
    }
}