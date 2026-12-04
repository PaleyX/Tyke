using JetBrains.Annotations;
//using Microsoft.Data.SqlClient;
using System;
using System.Data.Common;
using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace Tyke.Net.Sections;

[UsedImplicitly]
[Section("sqldatabase")]
internal class SectionSqlDatabase : SectionBase
{
    private enum Provider
    {
        SqlServer,
        Sqlite
    }

    private Provider _provider = Provider.SqlServer;
    private string _connectionString;
    private DbConnection _connection;
    private int _refCount;

    internal SectionSqlDatabase()
    {
        LinesParser = new SectionLines
        (
            this,
            new SectionLine("name", ParseName),
            new SectionLine("type", ParseType),
            new SectionLine("connection string", ParseConnectionString)
        );
    }

    internal override void ReportStatistics()
    {
        // Nowt
    }

    internal DbConnection GetConnection()
    {
        if (_refCount == 0)
        {
            Debug.Assert(_connection == null);

            try
            {
                DbProviderFactory factory = _provider switch
                {
                    Provider.SqlServer => SqlClientFactory.Instance,
                    Provider.Sqlite => Microsoft.Data.Sqlite.SqliteFactory.Instance,
                    _ => throw new TykeRunTimeException("Unknown database provider", Name)
                };

                _connection = factory.CreateConnection();
                _connection.ConnectionString = _connectionString;
                _connection.Open();
            }
            catch (Exception e)
            {
                throw new TykeRunTimeException("Error opening SqlDatabase connection" + e.Message, Name);
            }
        }

        ++_refCount;

        return _connection;
    }

    internal void ReleaseConnection()
    {
        if (_refCount <= 0)
            throw new TykeRunTimeException("Ref count error releasing connection", Name);

        --_refCount;

        if (_refCount == 0)
        {
            _connection.Close();
            _connection = null;
        }
    }

    private void ParseConnectionString(string value)
    {
        _connectionString = Tools.StringTools.GetQuotedString(value);
    }

    private void ParseType(string value)
    {
        _provider = value.ToLowerInvariant() switch
        {
            "sqlserver" => Provider.SqlServer,
            "sqlite" => Provider.Sqlite,
            _ => throw new TykeRunTimeException($"Unknown database type: {value}&", Name)
        };
    }
}