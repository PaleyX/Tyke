using JetBrains.Annotations;
//using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;

namespace Tyke.Net.Sections;

[UsedImplicitly]
[Section("sqlreader")]
internal class SectionSqlReader : SectionBase, ISectionBlock, IActionOpen, IActionRead, IActionClose
{
    private SectionSqlDatabase _database;
    private Data.OperandAlpha _query;
    private readonly List<Data.DatabaseColumn> _columns = [];
    private readonly List<Tuple<Data.DatafieldBase, string>> _parameters = [];

    private int _timeout = 360;
    private int _open;
    private int _read;
    private int _close;

    private DbCommand _command;
    private DbDataReader _reader;

    internal SectionSqlReader()
    {
        LinesParser = new SectionLines
        (
            this,
            new SectionLine("name", ParseName),
            new SectionLine("database", ParseDatabase),
            new SectionLine("query", ParseQuery),
            new SectionLine("timeout", ParseTimeout, required: false),
            new SectionLine("parameter", ParseParameter, false, false)
        );
    }
    public void Open()
    {
        if (_reader != null)
            throw new TykeRunTimeException("Attempt to open already open SqlReader", Name);

        try
        {
            _command = _database.GetConnection().CreateCommand();

            _command.CommandText = _query.ToString();
            _command.CommandTimeout = _timeout;

            if (_parameters.Count > 0)
                AddParameters();

            _reader = _command.ExecuteReader();

            ColumnMapping(_reader);

            ++_open;
        }
        catch (Exception e)
        {
            _reader?.Dispose();
            _command?.Dispose();

            _reader = null;
            _command = null;

            _database.ReleaseConnection();

            throw new TykeRunTimeException($"Cannot open SqlReader: {e.Message}", Name);
        }
    }
    public void Read()
    {
        try
        {
            var result = _reader.Read();
            if (result)
            {
                ++_read;
                SetDatafields();
            }

            Expressions.Indicators.IsEof = !result;
        }
        catch (Exception e)
        {
            throw new TykeRunTimeException($"Error reading SqlReader: {e.Message}", Name);
        }
    }

    public bool CanRead => true;

    public void Close()
    {
        if (_reader == null)
            throw new TykeRunTimeException("Attempt to close unopen SqlReader", Name);

        try
        {
            _reader.Dispose();
            _reader = null;

            _command?.Dispose();
            _command = null;

            _database.ReleaseConnection();
        }
        catch (Exception e)
        {
            throw new TykeRunTimeException($"Cannot close SqlReader: {e.Message}", Name);
        }

        ++_close;
    }

    internal override void ReportStatistics()
    {
        var stats = new Statistics("SqlReader", this);

        stats.Add("Opened", _open);
        stats.Add("Read", _read);
        stats.Add("Closed", _close);

        stats.Report();
    }
        
    private void ParseDatabase(string value)
    {
        _database = Symbols.SymbolTable.GetSymbol<SectionSqlDatabase>(value);
    }

    private void ParseQuery(string value)
    {
        _query = new Data.OperandAlpha();
        _query.SetFromToken(value);
    }

    private void ParseTimeout(string value)
    {
        if (!int.TryParse(value, out _timeout))
            Errors.Error.ReportError("Invalid timeout value");

        if(_timeout is < 10 or > 3600)
            Errors.Error.ReportError("Timeout value must be between 10 and 3600");
    }

    private void ParseParameter(string value)
    {
        // 3 values
        // <datafield> to <parameter name>

        var stack = new Parser.Tokeniser(value);

        // 3 tokens
        if (!stack.VerifyCount(3))
            return;

        // first is datafield
        var datafield = Symbols.SymbolTable.GetSymbol<Data.DatafieldBase>(stack.Pop());

        // to
        stack.VerifyAndPop("to");

        // parameter name - starts with @ 
        var parameter = stack.Pop();

        if (!parameter.StartsWith("@"))
            Errors.Error.SyntaxError("Parameter name must start with '@'");

        _parameters.Add(new Tuple<Data.DatafieldBase, string>(datafield, parameter));

    }

    public void ProcessBlockLine(string line)
    {  
        var pair = Tools.StringTools.SplitOnEquals(line);

        // first is data field
        var datafield = Symbols.SymbolTable.GetSymbol<Data.DatafieldBase>(pair.Item1);

        // second is quoted string
        var columnName = Tools.StringTools.GetQuotedString(pair.Item2);

        if (datafield != null && !string.IsNullOrWhiteSpace(columnName))
            _columns.Add(new Data.DatabaseColumn(datafield, columnName));
    }

    private void ColumnMapping(DbDataReader reader)
    {
        try
        {
            for (var ordinal = 0; ordinal < reader.FieldCount; ordinal++)
            {
                var name = reader.GetName(ordinal);

                var map = _columns.FirstOrDefault(
                    c => string.Equals(
                        c.MappedTo,
                        name,
                        StringComparison.OrdinalIgnoreCase));

                map?.SetMapping(ordinal, reader.GetFieldType(ordinal));
            }
        }
        catch (Exception e)
        {
            throw new TykeRunTimeException($"Error mapping columns: {e.Message}", Name);
        }

        var unmapped = _columns.Where(c => !c.IsMapped).ToList();

        if (unmapped.Count == 0)
            return;

        Errors.Error.NonTerminatingRuntimeError(
            $"Unmapped column(s) found opening SqlReader: {Name}");

        foreach (var column in unmapped)
        {
            Errors.Error.NonTerminatingRuntimeError(
                $"No mapping found for {column.MappedTo}");
        }

        throw new TykeRunTimeException(
            $"Unmapped columns found in SqlReader: {Name}",
            Name);
    }
    private void SetDatafields()
    {
        foreach (var column in _columns)
        {
            column.Set(_reader);
        }
    }

    private void AddParameters()
    {
        Debug.Assert(_command != null);

        throw new NotImplementedException(nameof(AddParameters));

        //foreach (var parameter in _parameters)
        //{
        //    switch(parameter.Item1.DatafieldType)
        //    {
        //        case Data.DatafieldBase.DatafieldTypes.Alpha:
        //            _command.Parameters.Add(parameter.Item2, SqlDbType.NVarChar);
        //            _command.Parameters[parameter.Item2].Value = (parameter.Item1 as Data.DatafieldAlpha).ToString();
        //            break;
        //        case Data.DatafieldBase.DatafieldTypes.Binary:
        //            _command.Parameters.Add(parameter.Item2, SqlDbType.Int);
        //            _command.Parameters[parameter.Item2].Value = Convert.ToInt32((parameter.Item1 as Data.DatafieldBinary).GetDWord());
        //            break;
        //        default:
        //            throw new TykeRunTimeException("Unknown datafield type", Name);
        //    }
        //}
    }
}