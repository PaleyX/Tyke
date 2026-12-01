namespace Tyke.Net.Sections;

internal abstract class SectionLkValuesBase : SectionBase
{
    internal abstract string GetDescription(string value);

    internal override void ReportStatistics()
    {
        // nowt
    }
}