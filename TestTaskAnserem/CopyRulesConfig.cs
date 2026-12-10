namespace TestTaskAnserem;

public class CopyRulesConfig
{
    public List<string> Domains { get; init; } = new()
    {
        "tbank.ru",
        "alfa.com",
        "vtb.ru"
    };

    public Dictionary<string, List<string>> Exceptions { get; init; } = new()
    {
        ["tbank.ru"] = new() { "i.ivanov@tbank.ru" },
        ["alfa.com"] = new() { "s.sergeev@alfa.com", "a.andreev@alfa.com" },
        ["vtb.ru"] = new()
    };

    public Dictionary<string, List<string>> ReplacementAddresses { get; init; } = new()
    {
        ["tbank.ru"] = new() { "t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru" },
        ["alfa.com"] = new() { "v.vladislavovich@alfa.com" },
        ["vtb.ru"] = new() { "a.aleksandrov@vtb.ru" }
    };
}