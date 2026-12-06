using Repl;

while (true)
{
    Console.Write("> ");
    var command = Console.ReadLine()?.Trim() ?? "";

    // doing this so I can test operand/datfield comparisons 
    // copilot thinks they are the wrong way round

    if (command.StartsWith("&"))
    {
        var program = command[1..];

        var path = Tools.WriteControlFile(program);

        try
        {
            Tyke.Net.Tyke.Context = new();

            Tyke.Net.Tyke.Run([path]);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
    else
    {
        Console.WriteLine("Unknown command");
    }
}
