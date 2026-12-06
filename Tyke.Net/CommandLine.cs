using System;
using System.Collections.Generic;

namespace Tyke.Net;

internal sealed class CommandLine
{
    private CommandLine()
    {
    }

    internal string ProgramName { get; private init; } = string.Empty;

    internal HashSet<string> Switches { get; } =
        new(StringComparer.OrdinalIgnoreCase);

    internal Dictionary<string, string> Parameters { get; } =
        new(StringComparer.OrdinalIgnoreCase);

    internal bool HasSwitch(string name) =>
        Switches.Contains(name);

    internal string? GetParameter(string name) =>
        Parameters.GetValueOrDefault(name);

    internal static CommandLine Parse(string[] args)
    {
        if (args.Length == 0)
            throw new InvalidOperationException("No program name specified.");

        var commandLine = new CommandLine
        {
            ProgramName = args[0]
        };

        foreach (var arg in args[1..])
        {
            if (!arg.StartsWith("--"))
            {
                throw new InvalidOperationException($"Invalid argument '{arg}'.");
            }

            if (arg.StartsWith("--p:", StringComparison.OrdinalIgnoreCase))
            {
                ParseParameter(commandLine, arg);
                continue;
            }

            commandLine.Switches.Add(arg[2..]);
        }

        return commandLine;
    }

    private static void ParseParameter(CommandLine commandLine, string argument)
    {
        var value = argument[4..];

        var separator = value.IndexOf(':');

        if (separator <= 0)
        {
            throw new InvalidOperationException($"Invalid parameter '{argument}'.");
        }

        var name = value[..separator];
        var parameterValue = value[(separator + 1)..];

        commandLine.Parameters.Add(
            name,
            parameterValue);
    }
}