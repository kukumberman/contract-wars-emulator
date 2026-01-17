namespace Emulator.WebApi.Core.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public sealed class MyEndpointAttribute : Attribute
{
    public string StringParam { get; private set; }
    public MatchOption MatchOption { get; private set; }

    public MyEndpointAttribute(string text)
    {
        StringParam = text;
        MatchOption = MatchOption.Simple;
    }

    public MyEndpointAttribute(string text, MatchOption matchOption)
    {
        StringParam = text;
        MatchOption = matchOption;
    }
}

public enum MatchOption
{
    Simple,
    Regex,
}
