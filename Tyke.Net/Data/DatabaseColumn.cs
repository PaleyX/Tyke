using System;
using System.Data.Common;

namespace Tyke.Net.Data;

internal class DatabaseColumn
{
    private readonly DatafieldBase _datafield;
    private int _ordinal;

    internal DatabaseColumn(DatafieldBase datafield, string mappedTo)
    {
        _datafield = datafield;
        MappedTo = mappedTo;

        IsMapped = false;
    }

    internal string MappedTo { get; }

    internal bool IsMapped
    {
        get;
        private set;
    }

    internal void SetMapping(int ordinal, Type fieldType)
    {
        IsMapped = true;

        _ordinal = ordinal;

        if (fieldType == typeof(string))
        {
            if (_datafield is not DatafieldAlpha)
            {
                Errors.Error.ReportError($"Cannot map database type to datafield type on {_datafield.Name}");
            }

            return;
        }

        if (fieldType == typeof(long) ||
            fieldType == typeof(int) ||
            fieldType == typeof(short) ||
            fieldType == typeof(byte))
        {
            if (_datafield is not DatafieldBinary)
            {
                Errors.Error.ReportError($"Cannot map database type to datafield type on {_datafield.Name}");
            }

            return;
        }

        Errors.Error.SyntaxError($"Unsupported data type: {fieldType.Name}");
    }

    internal void Set(DbDataReader reader)
    {
        switch (_datafield)
        {
            case DatafieldAlpha alpha:
            {
                if (reader.IsDBNull(_ordinal))
                {
                    alpha.Set("");
                }
                else
                {
                    alpha.Set(reader.GetString(_ordinal));
                }

                return;
            }
            case DatafieldBinary binary:
            {
                if (reader.IsDBNull(_ordinal))
                {
                    binary.SetMax();
                }
                else
                {
                    binary.Set(Convert.ToUInt32(reader.GetValue(_ordinal)));
                }

                return;
            }
            default:
                throw new TykeRunTimeException($"Unsupported datafield type {_datafield.GetType().Name}");
        }
    }
}