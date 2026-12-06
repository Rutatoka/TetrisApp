using System;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace TetrisApp;

public sealed class Game
{
    private const int FieldLeft = 0;
    private const int FieldTop = 0;
    private const int PanelLeft = 25;
    private const int PanelWidth = 36;
    private const int LinesPerLevel = 10;
    private const int FrameDelayMs = 15;
    private const int MinDropIntervalMs = 80;

    private static readonly int[] LineScores = { 0, 100, 300, 500, 800 };

    private readonly Random _random = new Random();
    private readonly GameField _field = new GameField();
    private readonly Stopwatch _clock = new Stopwatch();

    private Tetromino _current;
    private Tetromino _next;
    private long _lastDropMs;
    private int _score;
    private int _lines;
    private int _level = 1;
    private bool _gameOver;
    private bool _quit;
    private bool _needsRedraw;

    public Game()
    {
        _current = Tetromino.CreateRandom(_random);
        _next = Tetromino.CreateRandom(_random);
    }

    public void Run()
    {
        Console.CursorVisible = false;

        try
        {
            while (!_quit)
            {
                PlayRound();

                if (_quit || !AskRestart())
                {
                    break;
                }
            }
        }
        finally
        {
            Console.CursorVisible = true;
            Console.ResetColor();
            Console.SetCursorPosition(0, FieldTop + _field.Height + 5);
        }
    }

    private void PlayRound()
    {
        Reset();
        Console.Clear();
        DrawControls();

        _clock.Restart();
        _lastDropMs = 0;
        _needsRedraw = true;

        while (!_gameOver && !_quit)
        {
            HandleInput();

            if (_gameOver || _quit)
            {
                break;
            }

            if (_clock.ElapsedMilliseconds - _lastDropMs >= GetDropIntervalMs())
            {
                _lastDropMs = _clock.ElapsedMilliseconds;
                StepDown();
            }

            if (_needsRedraw)
            {
                Render();
                _needsRedraw = false;
            }

            Thread.Sleep(FrameDelayMs);
        }

        Render();
    }

    private void Reset()
    {
        _field.Clear();
        _score = 0;
        _lines = 0;
        _level = 1;
        _gameOver = false;
        _current = Tetromino.CreateRandom(_random);
        _next = Tetromino.CreateRandom(_random);

        if (!_field.TrySpawn(_current))
        {
            _gameOver = true;
        }
    }

    private void HandleInput()
    {
        while (Console.KeyAvailable)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            switch (key.Key)
            {
                case ConsoleKey.LeftArrow:
                case ConsoleKey.A:
                    if (_field.TryMove(_current, -1, 0))
                    {
                        _needsRedraw = true;
                    }
                    break;

                case ConsoleKey.RightArrow:
                case ConsoleKey.D:
                    if (_field.TryMove(_current, 1, 0))
                    {
                        _needsRedraw = true;
                    }
                    break;

                case ConsoleKey.UpArrow:
                case ConsoleKey.W:
                case ConsoleKey.X:
                    if (_field.TryRotate(_current))
                    {
                        _needsRedraw = true;
                    }
                    break;

                case ConsoleKey.DownArrow:
                case ConsoleKey.S:
                    SoftDrop();
                    break;

                case ConsoleKey.Spacebar:
                    HardDrop();
                    break;

                case ConsoleKey.Escape:
                    _quit = true;
                    break;
            }

            if (_gameOver || _quit)
            {
                return;
            }
        }
    }

    private void StepDown()
    {
        if (_field.TryMove(_current, 0, 1))
        {
            _needsRedraw = true;
            return;
        }

        LockCurrentPiece();
    }

    private void SoftDrop()
    {
        if (_field.TryMove(_current, 0, 1))
        {
            _score += 1;
            _lastDropMs = _clock.ElapsedMilliseconds;
            _needsRedraw = true;
            return;
        }

        LockCurrentPiece();
    }

    private void HardDrop()
    {
        int distance = _field.HardDrop(_current);
        _score += distance * 2;
        LockCurrentPiece();
    }

    private void LockCurrentPiece()
    {
        _field.Lock(_current);

        int cleared = _field.ClearFullLines();
        if (cleared > 0)
        {
            _score += LineScores[Math.Min(cleared, LineScores.Length - 1)] * _level;
            _lines += cleared;
            _level = 1 + _lines / LinesPerLevel;
        }

        _current = _next;
        _next = Tetromino.CreateRandom(_random);

        if (!_field.TrySpawn(_current))
        {
            _gameOver = true;
        }

        _lastDropMs = _clock.ElapsedMilliseconds;
        _needsRedraw = true;
    }

    private int GetDropIntervalMs()
    {
        return Math.Max(MinDropIntervalMs, 700 - (_level - 1) * 60);
    }

    private void Render()
    {
        _field.Draw(_current, FieldLeft, FieldTop);
        DrawPanel();
    }

    private void DrawPanel()
    {
        WriteAt(PanelLeft, FieldTop, "T E T R I S", ConsoleColor.Cyan);
        WriteAt(PanelLeft, FieldTop + 2, "Счёт: " + _score);
        WriteAt(PanelLeft, FieldTop + 3, "Линии: " + _lines);
        WriteAt(PanelLeft, FieldTop + 4, "Уровень: " + _level);
        WriteAt(PanelLeft, FieldTop + 6, "Следующая:");

        for (int r = 0; r < 4; r++)
        {
            var line = new StringBuilder();

            for (int c = 0; c < 4; c++)
            {
                bool filled = r < _next.Rows && c < _next.Columns && _next.Shape[r, c] != 0;
                line.Append(filled ? "[]" : "  ");
            }

            WriteAt(PanelLeft, FieldTop + 7 + r, line.ToString(), _next.Color);
        }
    }

    private void DrawControls()
    {
        WriteAt(PanelLeft, FieldTop + 12, "Управление:");
        WriteAt(PanelLeft, FieldTop + 13, "Влево/Вправо - движение");
        WriteAt(PanelLeft, FieldTop + 14, "Вверх - поворот");
        WriteAt(PanelLeft, FieldTop + 15, "Вниз - ускорить падение");
        WriteAt(PanelLeft, FieldTop + 16, "Пробел - сбросить вниз");
        WriteAt(PanelLeft, FieldTop + 17, "Esc - выход");
    }

    private bool AskRestart()
    {
        int top = FieldTop + _field.Height + 3;

        WriteAt(0, top, "ИГРА ОКОНЧЕНА. Ваш счёт: " + _score, ConsoleColor.Red);
        WriteAt(0, top + 1, "R или Enter - начать заново, Esc - выход");

        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.R || key == ConsoleKey.Enter)
            {
                return true;
            }

            if (key == ConsoleKey.Escape)
            {
                return false;
            }
        }
    }

    private static void WriteAt(int left, int top, string text, ConsoleColor color = ConsoleColor.Gray)
    {
        Console.SetCursorPosition(left, top);
        Console.ForegroundColor = color;
        Console.Write(text.PadRight(PanelWidth));
        Console.ResetColor();
    }
}