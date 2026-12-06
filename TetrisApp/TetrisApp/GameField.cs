using System;

namespace TetrisApp;

public sealed class GameField
{
    private readonly int[,] _cells;
    private readonly ConsoleColor[,] _colors;

    public GameField(int width = 10, int height = 20)
    {
        if (width < 4 || height < 4)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Field is too small.");
        }

        Width = width;
        Height = height;
        _cells = new int[height, width];
        _colors = new ConsoleColor[height, width];
    }

    public int Width { get; }

    public int Height { get; }

    public void Clear()
    {
        Array.Clear(_cells, 0, _cells.Length);
        Array.Clear(_colors, 0, _colors.Length);
    }

    public bool IsPositionValid(int[,] shape, int x, int y)
    {
        if (shape == null)
        {
            throw new ArgumentNullException(nameof(shape));
        }

        for (int r = 0; r < shape.GetLength(0); r++)
        {
            for (int c = 0; c < shape.GetLength(1); c++)
            {
                if (shape[r, c] == 0)
                {
                    continue;
                }

                int fieldX = x + c;
                int fieldY = y + r;

                if (fieldX < 0 || fieldX >= Width || fieldY >= Height)
                {
                    return false;
                }

                if (fieldY < 0)
                {
                    continue;
                }

                if (_cells[fieldY, fieldX] != 0)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public bool TrySpawn(Tetromino piece)
    {
        if (piece == null)
        {
            throw new ArgumentNullException(nameof(piece));
        }

        piece.X = (Width - piece.Columns) / 2;
        piece.Y = 0;
        return IsPositionValid(piece.Shape, piece.X, piece.Y);
    }

    public bool TryMove(Tetromino piece, int dx, int dy)
    {
        if (piece == null)
        {
            throw new ArgumentNullException(nameof(piece));
        }

        if (!IsPositionValid(piece.Shape, piece.X + dx, piece.Y + dy))
        {
            return false;
        }

        piece.X += dx;
        piece.Y += dy;
        return true;
    }

    public bool TryRotate(Tetromino piece)
    {
        if (piece == null)
        {
            throw new ArgumentNullException(nameof(piece));
        }

        int[,] rotated = piece.GetRotatedClockwise();
        int[] kicks = { 0, -1, 1, -2, 2 };

        foreach (int kick in kicks)
        {
            if (IsPositionValid(rotated, piece.X + kick, piece.Y))
            {
                piece.ApplyShape(rotated);
                piece.X += kick;
                return true;
            }
        }

        return false;
    }

    public int HardDrop(Tetromino piece)
    {
        int distance = 0;
        while (TryMove(piece, 0, 1))
        {
            distance++;
        }

        return distance;
    }

    public void Lock(Tetromino piece)
    {
        if (piece == null)
        {
            throw new ArgumentNullException(nameof(piece));
        }

        for (int r = 0; r < piece.Rows; r++)
        {
            for (int c = 0; c < piece.Columns; c++)
            {
                if (piece.Shape[r, c] == 0)
                {
                    continue;
                }

                int fieldX = piece.X + c;
                int fieldY = piece.Y + r;

                if (fieldX >= 0 && fieldX < Width && fieldY >= 0 && fieldY < Height)
                {
                    _cells[fieldY, fieldX] = 1;
                    _colors[fieldY, fieldX] = piece.Color;
                }
            }
        }
    }

    public int ClearFullLines()
    {
        int cleared = 0;

        for (int y = Height - 1; y >= 0; y--)
        {
            if (IsRowFull(y))
            {
                RemoveRow(y);
                cleared++;
                y++;
            }
        }

        return cleared;
    }

    public void Draw(Tetromino current, int left, int top)
    {
        if (current == null)
        {
            throw new ArgumentNullException(nameof(current));
        }

        string border = "+" + new string('-', Width * 2) + "+";

        Console.ResetColor();
        Console.SetCursorPosition(left, top);
        Console.Write(border);

        for (int y = 0; y < Height; y++)
        {
            Console.SetCursorPosition(left, top + 1 + y);
            Console.ResetColor();
            Console.Write('|');

            for (int x = 0; x < Width; x++)
            {
                if (PieceOccupies(current, x, y))
                {
                    Console.ForegroundColor = current.Color;
                    Console.Write("[]");
                }
                else if (_cells[y, x] != 0)
                {
                    Console.ForegroundColor = _colors[y, x];
                    Console.Write("[]");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(" .");
                }
            }

            Console.ResetColor();
            Console.Write('|');
        }

        Console.SetCursorPosition(left, top + 1 + Height);
        Console.Write(border);
        Console.ResetColor();
    }

    private static bool PieceOccupies(Tetromino piece, int x, int y)
    {
        int r = y - piece.Y;
        int c = x - piece.X;

        return r >= 0 && r < piece.Rows
            && c >= 0 && c < piece.Columns
            && piece.Shape[r, c] != 0;
    }

    private bool IsRowFull(int row)
    {
        for (int x = 0; x < Width; x++)
        {
            if (_cells[row, x] == 0)
            {
                return false;
            }
        }

        return true;
    }

    private void RemoveRow(int row)
    {
        for (int y = row; y > 0; y--)
        {
            for (int x = 0; x < Width; x++)
            {
                _cells[y, x] = _cells[y - 1, x];
                _colors[y, x] = _colors[y - 1, x];
            }
        }

        for (int x = 0; x < Width; x++)
        {
            _cells[0, x] = 0;
            _colors[0, x] = ConsoleColor.Gray;
        }
    }
}