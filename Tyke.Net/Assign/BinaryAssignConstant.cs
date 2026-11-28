namespace Tyke.Net.Assign;

internal class BinaryAssignConstant : BinaryAssignBase
{
    internal BinaryAssignConstant(string element)
    {
        Constant = Tools.StringTools.Convert<uint>(element);
    }

    internal uint Constant { get; }
}