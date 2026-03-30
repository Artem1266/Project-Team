using System;

namespace ConsoleApp.Modules
{
    public static class InputModule
    {
        public static int ReadInt(string message)
        {
            Console.Write(message);
            return int.Parse(Console.ReadLine());
        }

        public static int[] ReadArray(string message, int length)
        {
            Console.WriteLine(message);
            int[] arr = new int[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            return arr;
        }
    }
}