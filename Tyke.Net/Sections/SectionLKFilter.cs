using JetBrains.Annotations;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Tyke.Net.Sections;

[UsedImplicitly]
[Section("listknife filter")]
internal class SectionLkFilter : SectionBase, ISectionBlock, IActionPut, IPostCompile
{
    private string _description;
    private SectionLkDatabase _database;
    private readonly List<Data.DatafieldBase> _fields = [];
    private byte[] _buffer;
    private int _filterId = int.MinValue;

    private int _put;
    private int _added;

    internal SectionLkFilter()
    {
        LinesParser = new SectionLines
        (
            this,
            new SectionLine("name", ParseName),
            new SectionLine("description", ParseDescription),
            new SectionLine("database", ParseDatabase)
        );
    }

    internal string Description => _description;

    public void Put()
    {
        ++_put;

        // first
        if (_put == 1)
        {
            CopyBuffer();
            _database.AddFilterFlag(_filterId);
            ++_added;
            return;
        }

        // compare with fields
        var offset = 0;
        var result = 0;
        foreach (var datafield in _fields)
        {
            result = datafield.CompareWithBuffer(_buffer, offset);
            if (result != 0)
                break;

            offset += datafield.Length;
        }

        if(result != 0)
        {
            CopyBuffer();
            _database.AddFilterFlag(_filterId);
            ++_added;
        }
    }

    internal override void ReportStatistics()
    {
        var stats = new Statistics("listknife filter", this);

        stats.Add("Description", _description);
        stats.Add("Put", _put);
        stats.Add("Added", _added);

        stats.Report();
    }

    public void PostCompile()
    {
        if (_fields.Count == 0)
        {
            Errors.Error.ReportError("no filter fields declared");
            return;
        }

        // create buffer of length of all fields
        _buffer = new byte[_fields.Sum(f => f.Length)];
    }

    private void CopyBuffer()
    {
        Debug.Assert(_buffer != null);

        int i = 0;

        foreach (var datafield in _fields)
        {
            datafield.CopyToBuffer(_buffer, i);
            i += datafield.Length;
        }
    }

    private void ParseDescription(string value)
    {
        _description = Tools.StringTools.GetQuotedString(value);
        Tools.StringTools.ValidateNonEmpty(value);
    }

    private void ParseDatabase(string value)
    {
        _database = Symbols.SymbolTable.GetSymbol<SectionLkDatabase>(value);
        if (_database == null)
            Errors.Error.ReportError("Expected ListKnife database");
        else
            _filterId = _database.RegisterFilter(this);
    }

    public void ProcessBlockLine(string line)
    {

        // one datafield
        var stack = new Parser.Tokeniser(line);

        // just one
        if (!stack.VerifyCount(1))
            return;

        // must be a datafield
        var datafield = Symbols.SymbolTable.GetSymbol<Data.DatafieldBase>(stack.Pop());
        if (datafield != null)
            _fields.Add(datafield);
    }
}