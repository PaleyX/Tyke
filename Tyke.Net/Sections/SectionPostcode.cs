using JetBrains.Annotations;
using Tyke.Net.Data;

namespace Tyke.Net.Sections;

[UsedImplicitly]
[Section("postcode")]
internal class SectionPostcode : SectionBase, IActionDo
{
    private DatafieldAlpha _postcode;
    private DatafieldAlpha _output;
    private int _do;
    private int _nonEmpty;

    internal SectionPostcode()
    {
    LinesParser = new SectionLines
        (
            this,
            new SectionLine("name", ParseName),
            new SectionLine("postcode field", ParsePostcodeField),
            new SectionLine("output field", ParseOutputField)
        );
    }

    internal override void ReportStatistics()
    {
        var stats = new Statistics("Postcode", this);

        stats.Add("Do", _do);
        stats.Add("Non-Empty", _nonEmpty);

        stats.Report();
    }

    public void Do()
    {
        ++_do;

        var postcode = _postcode.AsReadOnlySpan();
        var output = _output.AsSpan();

        if (postcode.IsSpaces())
        {
            output.Fill((byte)' ');
            return;
        }

        ++_nonEmpty;

        Tools.Postcodes.ToSortablePostcode(postcode, output);
    }

    private void ParsePostcodeField(string value)
    {
        _postcode = Symbols.SymbolTable.GetSymbol<DatafieldAlpha>(value);
    }

    private void ParseOutputField(string value)
    {
        _output = Symbols.SymbolTable.GetSymbol<DatafieldAlpha>(value);
        if (_output is { Length: < 8 })
        {
            Errors.Error.ReportError("Field length must be at least 8");
        }
    }
}

