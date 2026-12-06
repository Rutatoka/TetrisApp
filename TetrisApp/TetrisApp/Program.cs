using System;
using System.IO;
using System.Text;

namespace TetrisApp;

internal static class Program
{
    private const int MinWidth = 62;
    private const int MinHeight = 26;

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            if (!EnsureConsoleSize())
            {
                return;
            }

            new Game().Run();
        }
        catch (IOException ex)
        {
            Console.WriteLine("Ошибка консоли: " + ex.Message);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine("Окно консоли слишком маленькое: " + ex.Message);
        }
    }

    private static bool EnsureConsoleSize()
    {
        if (Console.WindowWidth >= MinWidth && Console.WindowHeight >= MinHeight)
        {
            return true;
        }

        Console.WriteLine(
            "Окно слишком маленькое. Нужно минимум " + MinWidth + "x" + MinHeight +
            ", сейчас " + Console.WindowWidth + "x" + Console.WindowHeight +
            ". Увеличьте окно и запустите игру заново. Нажмите любую клавишу.");
        Console.ReadKey(true);
        return false;
    }
}