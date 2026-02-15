using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        string[] menu = { "CPU Terhelés", "RAM Terhelés", "Kilépés" };
        int index = 0;
        Console.CursorVisible = false;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Használat: [Nyilak] - Mozgás, [Enter] - Választás\n");

            for (int i = 0; i < menu.Length; i++)
            {
                if (i == index)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($" << {menu[i]} >> ");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"    {menu[i]}    ");
                }
            }

            var gomb = Console.ReadKey(true).Key;

            if (gomb == ConsoleKey.DownArrow) index = (index + 1) % menu.Length;
            else if (gomb == ConsoleKey.UpArrow) index = (index - 1 + menu.Length) % menu.Length;
            else if (gomb == ConsoleKey.Enter)
            {
                if (index == 0) CpuStart();
                else if (index == 1) RamStart();
                else return;
            }
        }
    }

    static void CpuStart()
    {
        Console.Clear();
        Console.WriteLine("CPU pörgetése... (Ctrl+C = Kilépés)");
        Parallel.For(0, Environment.ProcessorCount, i =>
        {
            while (true)
            {
                double x = 999.9;
                x = Math.Sqrt(x) * Math.Sin(x);
            }
        });
    }

    static void RamStart()
    {
        Console.Clear();
        Console.WriteLine("RAM töltése... (Ctrl+C = Kilépés)");
        var lista = new List<byte[]>();
        try
        {
            while (true)
            {
                byte[] tomb = new byte[100 * 1024 * 1024];
                for (int i = 0; i < tomb.Length; i += 4096) tomb[i] = 1;
                lista.Add(tomb);
            }
        }
        catch (OutOfMemoryException)
        {
            Console.WriteLine("\nMEGTELT A MEMÓRIA!");
            System.Threading.Thread.Sleep(-1);
        }
    }
}