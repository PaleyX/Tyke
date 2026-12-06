using JetBrains.Annotations;
using Tyke.Net.Data;

namespace Tyke.Net.Sections;

[UsedImplicitly]
[Section("listknife attribute")]
internal class SectionLkAttribute: SectionBase, IActionPut, IPostCompile
{
    private string _description;
    private DatafieldBase _field;
    private SectionLkDatabase _database;
    private SectionLkValuesBase _values;
    private string _group;

    private int _attributeId;
    private int _put;
    private int _nonEmpty;

    internal SectionLkAttribute() 
    {
        LinesParser = new SectionLines
        (
            this,
            new SectionLine("name", ParseName),
            new SectionLine("values", ParseValues, false),
            new SectionLine("description", ParseDescription),
            new SectionLine("value field", ParseValueField),
            new SectionLine("database", ParseDatabase),
            new SectionLine("group", ParseGroup, false)
        );
    }

    internal string Description => _description;
    internal string Group => _group;

    internal string TypeCode
    {
        get
        {
            return _field switch
            {
                DatafieldAlpha => "A",
                DatafieldBinary => "N",
                _ => throw new TykeRunTimeException("Unknown field type", Name)
            };
        }
    }

    internal string GetValueDescription(string value)
    {
        if (_values != null)
            return _values.GetDescription(value);

        return value;
    }

    public void PostCompile()
    {
        if (_database == null)
            return;

        _attributeId = _database.RegisterAttribute(this);
    }

    public void Put()
    {
        ++_put;

        // get value as string
        var value = _field.ToString();

        if (string.IsNullOrWhiteSpace(value))
            return;

        ++_nonEmpty;

        // put in listknife database section
        _database.AddAttributeValue(_attributeId, value);
    }

    internal override void ReportStatistics()
    {
        var stats = new Statistics("listknife attribute", this);

        stats.Add("Put", _put);
        stats.Add("Non-Empty", _nonEmpty);
        stats.Add("Attribute Id", _attributeId);
        stats.Add("Values", _database?.ValuesInAttribute(_attributeId));

        stats.Report();
    }

    private void ParseValues(string value)
    {
        _values = Symbols.SymbolTable.GetSymbol<SectionLkValuesBase>(value);
        if (_values == null)
            Errors.Error.ReportError("Expected ListKnife values section");
    }

    private void ParseDescription(string value)
    {
        _description = Tools.StringTools.GetQuotedString(value);
        Tools.StringTools.ValidateNonEmpty(value);
    }

    private void ParseValueField(string value)
    {
        _field = Symbols.SymbolTable.GetSymbol<DatafieldBase>(value);
    }

    private void ParseDatabase(string value)
    {
        _database = Symbols.SymbolTable.GetSymbol<SectionLkDatabase>(value);
        if (_database == null)
            Errors.Error.ReportError("Expected ListKnife database");
    }

    private void ParseGroup(string value)
    {
        _group = Tools.StringTools.GetQuotedString(value);
        Tools.StringTools.ValidateNonEmpty(_group);
    }
}