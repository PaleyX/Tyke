using Tyke.Net;
using Tyke.Net.Data;
using Tyke.Net.Tools;

namespace UnitTests;

[Collection("Non-Parallel Collection")]
public class PostcodeTests
{
    public PostcodeTests()
    {
        Tyke.Net.Tyke.Context = new Context { ThrowOnError = true };
    }

    [Theory]
    [InlineData("LS2 9JJ", "LS 2 9JJ")]
    [InlineData("LS9 9JJ", "LS 9 9JJ")]
    [InlineData("LS10 9JJ", "LS10 9JJ")]
    [InlineData("LS28 8PW", "LS28 8PW")]

    [InlineData("E1 9JJ", "E  1 9JJ")]
    [InlineData("E9 9JJ", "E  9 9JJ")]
    [InlineData("E10 9JJ", "E 10 9JJ")]
    [InlineData("E98 9JJ", "E 98 9JJ")]

    [InlineData("E1W 9JJ", "E  1W9JJ")]
    [InlineData("EC1A 1BB", "EC 1A1BB")]
    [InlineData("SW1A 1AA", "SW 1A1AA")]
    [InlineData("W1A 0AX", "W  1A0AX")]

    [InlineData("M1 1AA", "M  1 1AA")]
    [InlineData("M60 1NW", "M 60 1NW")]
    [InlineData("B1 1AA", "B  1 1AA")]
    [InlineData("B33 8TH", "B 33 8TH")]

    [InlineData("CR2 6XH", "CR 2 6XH")]
    [InlineData("DN55 1PT", "DN55 1PT")]
    [InlineData("L1 8JQ", "L  1 8JQ")]
    [InlineData("L69 3BX", "L 69 3BX")]

    [InlineData("SE1 2AA", "SE 1 2AA")]
    [InlineData("SE19 3QQ", "SE19 3QQ")]
    [InlineData("SE21 7AA", "SE21 7AA")]
    [InlineData("SE28 8AA", "SE28 8AA")]
    public void Postcodes_Format_Correctly(string postcode, string expected)
    {
        var buffer = new DataBuffer(1024);

        var input = new DatafieldAlpha(buffer, "a", "1", "8");
        var output = new DatafieldAlpha(buffer, "b", "100", "8");

        input.Set(postcode);

        Postcodes.ToSortablePostcode(input.AsReadOnlySpan(), output.AsSpan());

        Assert.Equal(expected, output.ToString());
    }
}
