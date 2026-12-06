using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Tyke.Net.Sections;

[UsedImplicitly]
[Section("listknife database")]
internal class SectionLkDatabase : SectionBase, IPreProcess, IPostProcess
{
    private string _directory;
    private string _prefix;
    private Data.DatafieldBinary _reference;
    private int _bitmapLength;
    private string _bitmapVersion;
    private string _databaseVersion;
    private int _fileSplit;
    private string _description;
    private int _currentAttrId = StartAttrId;

    private int _permUrn;
    private int _maxPermUrn;
    private int _tempUrn;
    private long _start = 1;

    private readonly Dictionary<int, SectionLkAttribute> _attributes = new();
    private readonly Dictionary<int, SectionLkFilter> _filters = new();

    private readonly Dictionary<ListKnife.AttributeValuePair, ListKnife.LkToken> _tokens = new();

    private Stream _tempStream;
    private Stream _dataStream;
    private Stream _transStream;

    private BinaryWriter _tempWriter;
    private BinaryWriter _dataWriter;
    private BinaryWriter _transWriter;

    private const int UniverseAttrId = 0;
    private const int FilterAttrId = 1;
    private const int StartAttrId = 2;

    internal SectionLkDatabase()
    {
        LinesParser = new SectionLines
        (
            this,
            new SectionLine("name", ParseName),
            new SectionLine("directory", ParseDirectory),
            new SectionLine("file name prefix", ParseFileNamePrefix),
            new SectionLine("reference field", ParseReferenceField),
            new SectionLine("bitmap length", ParseBitmapLength),
            new SectionLine("bitmap version", ParseBitmapVersion),
            new SectionLine("database version", ParseDatabaseVersion),
            new SectionLine("listknife description", ParseListknifeDescription),
            new SectionLine("file split", ParseFileSplit)
        );
    }

    internal int ValuesInAttribute(int attributeId)
    {
        var count = _tokens.Count(pair => pair.Key.AttributeId == attributeId);
        return count;
    }

    internal override void ReportStatistics()
    {
        var stats = new Statistics("listknife database", this);

        stats.Add("Max Perm Urn", _maxPermUrn);
        stats.Add("Max Temp Urn", _tempUrn);
        stats.Add("Filters", _filters.Count);
        stats.Add("Attributes", _attributes.Count);
        stats.Add("Values", _tokens.Count);

        stats.Report();
    }

    internal int RegisterAttribute(SectionLkAttribute attribute)
    {
        Debug.Assert(attribute != null);
        Debug.Assert(!string.IsNullOrWhiteSpace(attribute.Description));

        var x = _attributes.Values.FirstOrDefault(v => string.Compare(v.Description, attribute.Description, true) == 0);
        if (x != null)
        {
            Errors.Error.ReportError("Duplicate attribute description");
            return 0;
        }

        _attributes.Add(_currentAttrId, attribute);

        return _currentAttrId++;
    }

    internal int RegisterFilter(SectionLkFilter filter)
    {
        Debug.Assert(filter != null);

        var id = _filters.Count;

        var x = _filters.Values.FirstOrDefault(v => string.Compare(v.Description, filter.Description, true) == 0);
        if (x != null)
        {
            Errors.Error.ReportError("Duplicate filter description");
            return int.MinValue;
        }

        _filters.Add(id, filter);

        return id;
    }

    internal void AddAttributeValue(int attributeId, string value)
    {
        var urn = Convert.ToInt32(_reference.GetDWord());
        Universe(urn);

        AddToken(attributeId, value);
    }

    internal void AddFilterFlag(int filterId)
    {
        var urn = Convert.ToInt32(_reference.GetDWord());
        Universe(urn);

        AddToken(FilterAttrId, _filters[filterId].Description);
    }

    private void Universe(int urn)
    {
        if (urn != _permUrn)
        {
            SetUrn(urn);
            AddToken(UniverseAttrId, "Universe");
        }
    }

    internal int TempUrn => _tempUrn;

    internal int BitmapLength => _bitmapLength;

    internal BinaryWriter TempWriter => _tempWriter;

    private string TempPathname { get; set; }
    private string DataPathname { get; set; }
    private string TransPathname { get; set; }

    private void AddToken(int attributeId, string value)
    {
        var pair = new ListKnife.AttributeValuePair(attributeId, value);

        if (!_tokens.TryGetValue(pair, out var token))
        {
            token = new ListKnife.LkToken(this);
            _tokens.Add(pair, token);
        }

        token.AddPerson();
    }

    private void SetUrn(int permUrn)
    {
        if (permUrn == _permUrn)
            return;

        ++_tempUrn;
        _permUrn = permUrn;

        _maxPermUrn = Math.Max(_maxPermUrn, _permUrn);

        // add to translation vector
        _transWriter.Write(_permUrn);

        //TODO: is 10,000 appropriate?
        //      I tried it with 1 million and the 
        //      output was the same - needs more testing
        if (_tempUrn % 10_000 == 0)
        {
            ProcessOrphans();
        }
    }

    // this looks like it could eat up a lot of time, but I have measured it
    // and the time is negligible compared to the rest of the processing
    private void ProcessOrphans()
    {
        // make sure everything is written out
        foreach (var pair in _tokens.Where(pair => pair.Value.IsOrphaned(_tempUrn)))
        {
            pair.Value.RemoveOrphan();
        }
    }

    #region parsing
    private void ParseDirectory(string value)
    {
        _directory = Tools.StringTools.GetQuotedString(value);
        Tools.StringTools.ValidateNonEmpty(_directory);
    }

    private void ParseFileNamePrefix(string value)
    {
        _prefix = Tools.StringTools.GetQuotedString(value);
        Tools.StringTools.ValidateOneWord(_prefix);
    }

    private void ParseReferenceField(string value)
    {
        _reference = Symbols.SymbolTable.GetSymbol<Data.DatafieldBinary>(value);
    }

    private void ParseBitmapLength(string value)
    {
        _bitmapLength = Tools.StringTools.GetPositiveNumber(value);
        ListKnife.LkBuffer.IsValidBitmapBufferLength(_bitmapLength);
    }

    private void ParseBitmapVersion(string value)
    {
        _bitmapVersion = Tools.StringTools.GetQuotedString(value);
        Tools.StringTools.ValidateNonEmpty(_bitmapVersion);
    }

    private void ParseDatabaseVersion(string value)
    {
        _databaseVersion = Tools.StringTools.GetQuotedString(value);
        Tools.StringTools.ValidateNonEmpty(_databaseVersion);
    }

    private void ParseFileSplit(string value)
    {
        _fileSplit = Tools.StringTools.GetPositiveNumber(value);
        if (_fileSplit < 500)
            Errors.Error.SyntaxError("File Split cannot be less that 500");
    }

    private void ParseListknifeDescription(string value)
    {
        _description = Tools.StringTools.GetQuotedString(value);
        Tools.StringTools.ValidateNonEmpty(_description);
    }
    #endregion parsing

    public void PreProcess()
    {
        // create directory
        if (Directory.Exists(_directory))
        {
            //TODO: remove the directory delete
            //// for testing
            Directory.Delete(_directory, true);
            Console.WriteLine("---- DELETING DIRECTORY FOR TESTING ----");
            ////
            //throw new TykeRunTimeException("ListKnife directory already exists");
        }

        Directory.CreateDirectory(_directory);

        CreateListknifeFiles();
    }

    private void CreateListknifeFiles()
    {
        // temp data file
        try
        {
            TempPathname = Path.Combine(_directory, "temp.dat");
            _tempStream = new FileStream(TempPathname, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            _tempWriter = new BinaryWriter(_tempStream);
        }
        catch (Exception e)
        {
            throw new TykeRunTimeException("Error opening temp file: " + e.Message, Name);
        }

        // real data file
        try
        {
            DataPathname = Path.Combine(_directory, _prefix + "bm.dat");
            _dataStream = new FileStream(DataPathname, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            _dataWriter = new BinaryWriter(_dataStream);
        }
        catch (Exception e)
        {
            throw new TykeRunTimeException("Error opening data file: " + e.Message, Name);
        }

        // trans file
        try
        {
            TransPathname = Path.Combine(_directory, "trans.dat");
            _transStream = new FileStream(TransPathname, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            _transWriter = new BinaryWriter(_transStream);
        }
        catch (Exception e)
        {
            throw new TykeRunTimeException("Error opening trans file: " + e.Message, Name);
        }
    }

    public void PostProcess()
    {
        try
        {
            Console.WriteLine($"Consolidating: {Name}");
            var sw = Stopwatch.StartNew();
            Consolidate();
            var ts = sw.Elapsed;
            Console.WriteLine($"Completed in {ts.Hours:00}:{ts.Minutes:00}:{ts.Seconds:00}.{ts.Milliseconds / 10:00}");

        }
        catch (Exception e)
        {
            throw new TykeRunTimeException("Error consolidating database: " + e.Message, Name);
        }
    }

    private void Consolidate()
    {
        // Finish any writing
        foreach (var item in _tokens.Values)
        {
            item.ForceDump();
        }

        // Close and flush temp file
        _tempWriter.Flush();
        _tempWriter.Close();

        // start xml documents
        var attributesXml = new XDocument(
            new XElement("Attributes"));

        var valuesXml = new XDocument(
            new XElement("Values"));

        var attributeElement = attributesXml.Element("Attributes");
        var valuesElement = valuesXml.Element("Values");

        // group by AttributeId 
        var attributes = _tokens
            .GroupBy(x => x.Key.AttributeId)
            .OrderBy(g => g.Key);

        using (Stream stream = new FileStream(TempPathname, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            using (var reader = new BinaryReader(stream))
            {
                foreach (var attribute in attributes)
                {
                    //TODO: very clumsy - repeat code and only one filter allowed                 

                    var valueCount = attribute.Count();
                    var attributeId = attribute.Key;

                    switch (attributeId)
                    {
                        case UniverseAttrId:
                        {
                            Debug.Assert(valueCount == 1);
                            Debug.Assert(attribute.First().Key.Value == "Universe");

                            var token = attribute.First().Value;

                            attributeElement!.Add(GetAttributeElement(attributeId, "Universe", null, "A", false));
                            valuesElement!.Add(GetValueElement(token, attributeId, "Everybody", "Everybody"));

                            token.AppendData(reader, _dataWriter);

                            break;
                        }
                        case FilterAttrId:
                        {
                            Debug.Assert(valueCount == 1);

                            attributeElement!.Add(GetAttributeElement(attributeId, "Filter", null, "A", true));
                        
                            foreach (var (key, token) in attribute.OrderBy(x => x.Key.Value, StringComparer.Ordinal))
                            {
                                token.AppendData(reader, _dataWriter);
                                valuesElement!.Add(GetValueElement(token, attributeId, key.Value, key.Value));
                            }

                            break;
                        }
                        default:
                        {
                            var attr = _attributes[attributeId];

                            Console.WriteLine($"{attr.Description} - {valueCount:N0} values");
                            attributeElement!.Add(GetAttributeElement(attributeId, attr.Description, attr.Group, attr.TypeCode, false));

                            foreach (var (key, token) in attribute.OrderBy(x => x.Key.Value, StringComparer.Ordinal))
                            {
                                // must come before xml add so that the offset is correct
                                token.AppendData(reader, _dataWriter);
                                valuesElement!.Add(GetValueElement(token, attributeId, key.Value, attr.GetValueDescription(key.Value)));
                            }

                            break;
                        }
                    }
                }
            }
        }

        // close files
        _dataWriter.Flush();
        _dataWriter.Close();

        _transWriter.Flush();
        _transWriter.Close();

        //TODO: FileLength probably needs some work
        // try to find the original source to see how it should be calculated
        // if not - round up until it is divisible by 8
        var infoXml = new XDocument(
            new XElement("Info",
                new XElement("BitmapLength", BitmapLength),
                new XElement("BitmapVersion", _bitmapVersion),
                new XElement("DatabaseDescription", _description),
                new XElement("DatabaseVersion", _databaseVersion),
                new XElement("DataFile", Path.GetFileName(DataPathname)),
                new XElement("FileLength", (_tempUrn / 8) + 100),
                new XElement("FileSplit", _fileSplit),
                new XElement("MaxPermUrn", _maxPermUrn),
                new XElement("MaxTempUrn", _tempUrn),
                new XElement("PermTemp", "PermTemp.dat"),
                new XElement("TempPerm", "TempPerm.dat")));

        // write out xml
        attributesXml.Save(Path.Combine(_directory, "attributes.lki"));
        valuesXml.Save(Path.Combine(_directory, "values.lki"));
        infoXml.Save(Path.Combine(_directory, "info.lki"));

        // Translation files
        Console.WriteLine("Translations");
        var translators = new ListKnife.Translators(TransPathname, _directory, _maxPermUrn);
        translators.CreateTemp2Perm();
        translators.CreatePerm2Temp();
    }

    private static XElement GetAttributeElement(int attributeId, string name, string group, string type, bool system)
    {
        group ??= string.Empty;

        return new XElement("Attribute",
            new XAttribute("id", attributeId),
            new XAttribute("name", name),
            new XAttribute("group", group),
            new XAttribute("type", type),
            new XAttribute("system", system));
    }

    private XElement GetValueElement(ListKnife.LkToken token, int attributeId, string value, string description)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(description);

        var element = new XElement("Value",
            new XAttribute("id", attributeId),
            new XAttribute("value", value),
            new XAttribute("description", description),
            new XAttribute("tally", token.Tally),
            new XAttribute("start", _start),
            new XAttribute("number", token.BufferTally),
            new XAttribute("offset", token.StartOffset + 1)); //TODO - +1?

        _start += token.BufferTally;

        return element;
    }
}