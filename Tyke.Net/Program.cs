using System;

namespace Tyke.Net;

class Program
{
    public static int Main(string[] args)
    {
        // header
        Console.WriteLine("Tyke Control File Interpreter");
        Console.WriteLine("64 bit: {0}", Environment.Is64BitProcess.ToString());
        
        var result = Tyke.Run(args);

        Console.WriteLine("Finished...");

        return result;
    }
}