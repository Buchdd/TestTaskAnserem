namespace TestTaskAnserem;

public class Email
{
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string Copy { get; set; } = string.Empty;
    public string BlindCopy { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;

    public Email() { }

    public Email(string from, string to, string copy, string blindCopy = "", string title = "", string body = "")
    {
        From = from;
        To = to;
        Copy = copy;
        BlindCopy = blindCopy;
        Title = title;
        Body = body;
    }

    // Разбор строки в список адресов
    public static List<string> Parse(string addresses)
    {
        var result = new List<string>();
        var parts = addresses.Split(';');

        foreach (var part in parts)
        {
            var trimmed = part.Trim();
            if (trimmed.Length == 0)
                continue;
            result.Add(trimmed);
        }

        return result;
    }

    // Сборка списка обратно в строку: один адрес — без ";" и пробелов, несколько — через "; "
    public static string Join(IEnumerable<string> addresses)
    {
        var list = addresses.ToList();
        if (list.Count == 0) return string.Empty;
        if (list.Count == 1)
            return list[0];
        else
            return string.Join("; ", list) + ";";
    }

    // Домен адреса
    public static string GetDomain(string email)
    {
        return email[(email.LastIndexOf('@') + 1)..].ToLowerInvariant();
    }

    public override string ToString()
    {
        return $"From: {From}\nTo: {To}\nCopy: {Copy}\nBlindCopy: {BlindCopy}\nTitle: {Title}\nBody: {Body}";
    }
}