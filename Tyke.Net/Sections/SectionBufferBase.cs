namespace Tyke.Net.Sections;

internal abstract class SectionBufferBase : SectionBase
{
    protected Data.DataBuffer Buffer;

    protected void ParseLength(string value)
    {
        var length = Tools.StringTools.GetPositiveNumber(value);
        if (length > 0)
        {
            Buffer = new Data.DataBuffer(length);
        }
    }
}