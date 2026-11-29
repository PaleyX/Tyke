using JetBrains.Annotations;
using Tyke.Net.Data;

namespace Tyke.Net.Sections;

[UsedImplicitly]
[Section("postcode")]
internal class SectionPostcode : SectionBase, IActionDo
{
    private DatafieldAlpha _postcode;
    private DatafieldAlpha _output;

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
        //TODO
    }

    public void Do()
    {
        Tools.Postcodes.ToSortablePostcode(_postcode.AsReadOnlySpan(), _output.AsSpan());
    }

    //TODO: add this function to base class
    private void ParseName(string value)
    {
        Symbols.SymbolTable.AddSymbol(value, this);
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

