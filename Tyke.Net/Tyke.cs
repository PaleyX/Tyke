using System;
using System.Diagnostics;
using System.Linq;
using Tyke.Net.Sections;

namespace Tyke.Net;

internal static class Tyke
{
    internal static Context Context = new();
    private static Process.Process _process;

    internal static int Run(string[] args)
    {
        Context.CommandLine = CommandLine.Parse(args);

        if (Context.CommandLine.ProgramName is null)
        {
            Console.WriteLine("No control file specified");
            return -1;
        }

        _process = null;

        var result = 0;

        // open control file
        try
        {
            Parser.TykeFile.Open(Context.CommandLine.ProgramName);

            for (; ; )
            {
                var line = Parser.TykeFile.GetLine();
                if (line == null)
                    break;

                // special sections
                if (line == "datafields")
                {
                    Data.Datafields.Compile();
                    continue;
                }

                if (line == "process")
                {
                    if (_process != null)
                    {
                        Errors.Error.ReportError("Only one process section allowed");
                        break;
                    }

                    _process = new Process.Process();
                    _process.Compile();

                    continue;
                }

                // named stuff
                var stack = new Parser.Tokeniser(line);
                switch (stack.Peek())
                {
                    case "procedure":
                        ParseProcedure(stack);
                        continue;
                }

                // has to be a section
                ParseSection(line);
            }
        }
        catch (Exception e)
        {
            Errors.Error.ReportError("Error running Tyke.Net: " + e.Message);
        }
        finally
        {
            Parser.TykeFile.Close();
        }

        if (Errors.Error.HasErrors)
        {
            Console.WriteLine($"{Errors.Error.ErrorCount} Errors found");

            result = Errors.Error.ErrorCount;
        }
        else
        {
            Console.WriteLine("No errors found during compile");

            if (Symbols.Linker.RunLinker(_process))
            {
                RunMain();
            }
        }

        return result;
    }

    private static void ParseSection(string line)
    {
        // normal sections
        var section = Tools.AttributeTools.GetSection(line);
        if (section is null)
        {
            Errors.Error.ReportError($"Unknown section header: {line}");
        }

        if (section != null)
        {
            section.Compile();

            if (section is IPostCompile post)
            {
                post.PostCompile();
            }
        }
    }

    private static void ParseProcedure(Parser.Tokeniser stack)
    {
        // 2 tokens
        if (!stack.VerifyCount(2))
            return;

        // procedure
        stack.VerifyAndPop("procedure");

        // procedure name
        var name = stack.Pop();

        var procedure = new Process.ProcessProcedure(name);
        procedure.Compile();
    }

    private static void RunMain()
    {
        if (_process == null)
        {
            Errors.Error.ReportError("No process section");
            return;
        }

        var watch = Stopwatch.StartNew();

        try
        {
            // pre process
            foreach (var section in Symbols.SymbolTable.GetSections().OfType<IPreProcess>())
            {
                section.PreProcess();
            }

            // run
            _process.Run();

            // post process
            foreach (var section in Symbols.SymbolTable.GetSections().OfType<IPostProcess>())
            {
                section.PostProcess();
            }
        }
        catch (Exception e)
        {
            Errors.Error.ReportError("Runtime error: " + e.Message);
        }

        watch.Stop();

        var ts = watch.Elapsed;
        var elapsedTime = $"{ts.Hours:00}:{ts.Minutes:00}:{ts.Seconds:00}.{ts.Milliseconds / 10:00}";
        Console.WriteLine("RunTime " + elapsedTime);

        ReportStatistics();
    }

    private static void ReportStatistics()
    {
        var sections = Symbols.SymbolTable.GetSections();

        foreach (var section in sections)
        {
            section.ReportStatistics();
        }
    }
}