using Tyke.Net;

namespace UnitTests;

public sealed class CommandLineTests
{
    [Fact]
    public void Parse_WithNoArguments_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => CommandLine.Parse([]));
    }

    [Fact]
    public void Parse_WithProgramNameOnly()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty"
        ]);

        Assert.Equal("Customers.ty", commandLine.ProgramName);
        Assert.Empty(commandLine.Switches);
        Assert.Empty(commandLine.Parameters);
    }

    [Fact]
    public void Parse_WithSingleSwitch()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty",
            "--test"
        ]);

        Assert.True(commandLine.HasSwitch("test"));
        Assert.Single(commandLine.Switches);
    }

    [Fact]
    public void Parse_WithMultipleSwitches()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty",
            "--test",
            "--debug",
            "--trace"
        ]);

        Assert.True(commandLine.HasSwitch("test"));
        Assert.True(commandLine.HasSwitch("debug"));
        Assert.True(commandLine.HasSwitch("trace"));

        Assert.Equal(3, commandLine.Switches.Count);
    }

    [Fact]
    public void Parse_WithSingleParameter()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty",
            "--p:A:10"
        ]);

        Assert.Equal("10",
            commandLine.GetParameter("A"));

        Assert.Single(commandLine.Parameters);
    }

    [Fact]
    public void Parse_WithMultipleParameters()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty",
            "--p:A:10",
            "--p:B:20",
            "--p:C:30"
        ]);

        Assert.Equal("10", commandLine.GetParameter("A"));
        Assert.Equal("20", commandLine.GetParameter("B"));
        Assert.Equal("30", commandLine.GetParameter("C"));

        Assert.Equal(3, commandLine.Parameters.Count);
    }

    [Fact]
    public void Parse_WithSwitchesAndParameters()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty",
            "--test",
            "--debug",
            "--p:A:10",
            "--p:B:20"
        ]);

        Assert.True(commandLine.HasSwitch("test"));
        Assert.True(commandLine.HasSwitch("debug"));

        Assert.Equal("10", commandLine.GetParameter("A"));
        Assert.Equal("20", commandLine.GetParameter("B"));
    }

    [Fact]
    public void Parse_ParameterValueMayContainColons()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty",
            "--p:ConnectionString:Data Source=Test;Mode=ReadWrite"
        ]);

        Assert.Equal(
            "Data Source=Test;Mode=ReadWrite",
            commandLine.GetParameter("ConnectionString"));
    }

    [Fact]
    public void Parse_Switches_AreCaseInsensitive()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty",
            "--TEST"
        ]);

        Assert.True(commandLine.HasSwitch("test"));
        Assert.True(commandLine.HasSwitch("TEST"));
        Assert.True(commandLine.HasSwitch("TeSt"));
    }

    [Fact]
    public void Parse_Parameters_AreCaseInsensitive()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty",
            "--p:Database:Customers.db"
        ]);

        Assert.Equal(
            "Customers.db",
            commandLine.GetParameter("database"));

        Assert.Equal(
            "Customers.db",
            commandLine.GetParameter("DATABASE"));

        Assert.Equal(
            "Customers.db",
            commandLine.GetParameter("Database"));
    }

    [Fact]
    public void Parse_GetParameter_ReturnsNull_WhenParameterDoesNotExist()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty"
        ]);

        Assert.Null(commandLine.GetParameter("Missing"));
    }

    [Fact]
    public void Parse_HasSwitch_ReturnsFalse_WhenSwitchDoesNotExist()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty"
        ]);

        Assert.False(commandLine.HasSwitch("test"));
    }

    [Fact]
    public void Parse_InvalidArgument_Throws()
    {
        Assert.Throws<InvalidOperationException>(
            () => CommandLine.Parse(
            [
                "Customers.ty",
                "invalid"
            ]));
    }

    [Theory]
    [InlineData("--p:")]
    [InlineData("--p:A")]
    [InlineData("--p::10")]
    public void Parse_InvalidParameter_Throws(
        string parameter)
    {
        Assert.Throws<InvalidOperationException>(
            () => CommandLine.Parse(
            [
                "Customers.ty",
                parameter
            ]));
    }

    [Fact]
    public void Parse_DuplicateSwitch_IsIgnored()
    {
        var commandLine = CommandLine.Parse(
        [
            "Customers.ty",
            "--test",
            "--test"
        ]);

        Assert.Single(commandLine.Switches);
    }

    [Fact]
    public void Parse_DuplicateParameter_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => CommandLine.Parse(
            [
                "Customers.ty",
                "--p:A:10",
                "--p:A:20"
            ]));
    }
}