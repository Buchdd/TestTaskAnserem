namespace TestTaskAnserem;

public class EmailCopyProcessor
{
    private readonly CopyRulesConfig _config;

    public EmailCopyProcessor(CopyRulesConfig config)
    {
        _config = config;
    }

    public string Process(Email email)
    {
        var toAddresses = Email.Parse(email.To);
        var copyAddresses = Email.Parse(email.Copy);

        // Находим домены из правила, которые присутствуют в To или Copy
        var presentDomains = new List<string>();
        var allAddresses = new List<string>();
        allAddresses.AddRange(toAddresses);
        allAddresses.AddRange(copyAddresses);

        foreach (var address in allAddresses)
        {
            var domain = Email.GetDomain(address);
            if (_config.Domains.Contains(domain) && !presentDomains.Contains(domain))
                presentDomains.Add(domain);
        }

        if (presentDomains.Count == 0)
            return email.Copy;

        // Определяем, для каких доменов сработало исключение
        var domainsWithException = new List<string>();

        foreach (var domain in presentDomains)
        {
            if (!_config.Exceptions.TryGetValue(domain, out var exceptions))
                continue;

            if (exceptions.Count == 0)
                continue;
            
            foreach (var address in allAddresses)
            {
                if (exceptions.Contains(address))
                {
                    domainsWithException.Add(domain);
                    break;
                }
            }
        }

        // Удаляем из Copy подставляемые адреса для доменов, где сработало исключение
        var resultCopy = new List<string>();

        foreach (var address in copyAddresses)
        {
            var domain = Email.GetDomain(address);
            
            if (!domainsWithException.Contains(domain))
            {
                resultCopy.Add(address);
                continue;
            }

            var replacementsForDomain = _config.ReplacementAddresses[domain];
            if (!replacementsForDomain.Contains(address))
                resultCopy.Add(address);
        }

        // Добавляем подставляемые адреса для доменов без исключения (без дублей)
        foreach (var domain in presentDomains)
        {
            if (domainsWithException.Contains(domain))
                continue;

            foreach (var replacement in _config.ReplacementAddresses[domain])
            {
                if (!resultCopy.Contains(replacement))
                    resultCopy.Add(replacement);
            }
        }

        return Email.Join(resultCopy);
    }
}