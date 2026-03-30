using ConsoleApp.Modules;
using System;

class Program
{
    static void Main()
    {
        int n = InputModule.ReadInt("Введите число: ");
        int[] arr = InputModule.ReadArray("Введите массив (5 чисел): ", 5);

        Console.WriteLine("Данные введены. Ждём обработки...");
    }
}