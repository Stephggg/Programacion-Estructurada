using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Tipo\t\tTamaño en bytes");
        Console.WriteLine($"sbyte\t\t{sizeof(sbyte)}");
        Console.WriteLine($"byte\t\t{sizeof(byte)}");
        Console.WriteLine($"short\t\t{sizeof(short)}");
        Console.WriteLine($"ushort\t\t{sizeof(ushort)}");
        Console.WriteLine($"int\t\t{sizeof(int)}");
        Console.WriteLine($"uint\t\t{sizeof(uint)}");
        Console.WriteLine($"long\t\t{sizeof(long)}");
        Console.WriteLine($"ulong\t\t{sizeof(ulong)}");
        Console.WriteLine($"char\t\t{sizeof(char)}");
        Console.WriteLine($"float\t\t{sizeof(float)}");
        Console.WriteLine($"double\t\t{sizeof(double)}");
        Console.WriteLine($"decimal\t\t{sizeof(decimal)}");
        Console.WriteLine($"bool\t\t{sizeof(bool)}");
    }
}
