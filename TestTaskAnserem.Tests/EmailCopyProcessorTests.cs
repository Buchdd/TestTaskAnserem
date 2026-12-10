using TestTaskAnserem;

namespace TestTaskAnserem.Tests;

public class EmailCopyProcessorTests
{
    private readonly EmailCopyProcessor _processor = new(new CopyRulesConfig());

    [Fact]
    public void Example1_AddsReplacementAddress_WhenDomainMatchesAndNoException()
    {
        var email = new Email(
            from: "example@email.com",
            to: "q.qweshnikov@batut.com; w.petrov@alfa.com;",
            copy: "f.patit@buisness.com");

        var result = _processor.Process(email);

        Assert.Equal("f.patit@buisness.com; v.vladislavovich@alfa.com;", result);
    }

    [Fact]
    public void Example2_DoesNotAdd_WhenExceptionPresent()
    {
        var email = new Email(
            from: "example@email.com",
            to: "t.kogni@acl.com",
            copy: "i.ivanov@tbank.ru");

        var result = _processor.Process(email);

        Assert.Equal("i.ivanov@tbank.ru", result);
    }

    [Fact]
    public void Example3_RemovesReplacementAddresses_WhenExceptionPresent()
    {
        var email = new Email(
            from: "example@email.com",
            to: "t.kogni@acl.com; i.ivanov@tbank.ru",
            copy: "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru");

        var result = _processor.Process(email);

        Assert.Equal("e.gras@tbank.ru", result);
    }

    [Fact]
    public void Example4_DoesNothing_WhenNoRuleDomains()
    {
        var email = new Email(
            from: "example@email.com",
            to: "z.xcy@email.com",
            copy: "p.rivet@email.com");

        var result = _processor.Process(email);

        Assert.Equal("p.rivet@email.com", result);
    }

    [Fact]
    public void DoesNotDuplicate_WhenReplacementAlreadyInCopy()
    {
        // alfa.com присутствует (w.petrov@alfa.com в To), подстановка v.vladislavovich@alfa.com уже есть в Copy — дубля быть не должно
        var email = new Email(
            from: "example@email.com",
            to: "w.petrov@alfa.com",
            copy: "f.patit@buisness.com; v.vladislavovich@alfa.com");

        var result = _processor.Process(email);

        Assert.Equal("f.patit@buisness.com; v.vladislavovich@alfa.com;", result);
    }

    [Fact]
    public void DoesNotDuplicate_WhenReplacementAlreadyInTo()
    {
        // v.vladislavovich@alfa.com есть в To — в Copy он должен добавиться
        var email = new Email(
            from: "example@email.com",
            to: "w.petrov@alfa.com; v.vladislavovich@alfa.com",
            copy: "f.patit@buisness.com");

        var result = _processor.Process(email);

        Assert.Equal("f.patit@buisness.com; v.vladislavovich@alfa.com;", result);
    }

    [Fact]
    public void AddsReplacements_ForMultipleDomains_WhenNoExceptions()
    {
        // В письме есть и alfa.com, и tbank.ru, исключений нет -- должны добавиться адреса для обоих доменов
        var email = new Email(
            from: "example@email.com",
            to: "w.petrov@alfa.com; some@tbank.ru",
            copy: "f.patit@buisness.com");

        var result = _processor.Process(email);

        var parsed = Email.Parse(result);
        Assert.Contains("v.vladislavovich@alfa.com", parsed);
        Assert.Contains("t.tbankovich@tbank.ru", parsed);
        Assert.Contains("v.veronickovna@tbank.ru", parsed);
        Assert.Contains("f.patit@buisness.com", parsed);
    }

    [Fact]
    public void ExceptionForOneDomain_DoesNotBlockAnotherDomain()
    {
        // tbank.ru заблокирован исключением i.ivanov@tbank.ru, но alfa.com — без исключения, значит v.vladislavovich@alfa.com должен добавиться
        var email = new Email(
            from: "example@email.com",
            to: "i.ivanov@tbank.ru; w.petrov@alfa.com",
            copy: "f.patit@buisness.com; t.tbankovich@tbank.ru");

        var result = _processor.Process(email);

        var parsed = Email.Parse(result);
        Assert.DoesNotContain("t.tbankovich@tbank.ru", parsed);
        Assert.DoesNotContain("v.veronickovna@tbank.ru", parsed);
        Assert.Contains("v.vladislavovich@alfa.com", parsed);
        Assert.Contains("f.patit@buisness.com", parsed);
    }

    [Fact]
    public void AddsForVtb_WhenDomainPresentAndNoExceptions()
    {
        // vtb.ru: исключений нет, подстановка a.aleksandrov@vtb.ru должна добавиться
        var email = new Email(
            from: "example@email.com",
            to: "someone@vtb.ru",
            copy: "f.patit@buisness.com");

        var result = _processor.Process(email);

        var parsed = Email.Parse(result);
        Assert.Contains("a.aleksandrov@vtb.ru", parsed);
    }

    [Fact]
    public void EmptyCopyResult_IsEmptyString()
    {
        // Если после обработки в Copy остался один адрес — он пишется без ";"
        var email = new Email(
            from: "example@email.com",
            to: "t.kogni@acl.com; i.ivanov@tbank.ru",
            copy: "t.tbankovich@tbank.ru; v.veronickovna@tbank.ru");

        var result = _processor.Process(email);

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void MultipleDomains_WithExceptionOnOne_AddsOnlyUnblocked()
    {
        // В письме alfa.com и tbank.ru. Исключение tbank.ru — i.ivanov@tbank.ru в To.
        // Ожидаем: адреса tbank.ru не добавляются (и удаляются из Copy), v.vladislavovich@alfa.com добавляется.
        var email = new Email(
            from: "example@email.com",
            to: "w.petrov@alfa.com; i.ivanov@tbank.ru",
            copy: "e.gras@tbank.ru; t.tbankovich@tbank.ru");

        var result = _processor.Process(email);

        var parsed = Email.Parse(result);
        Assert.Contains("e.gras@tbank.ru", parsed);
        Assert.DoesNotContain("t.tbankovich@tbank.ru", parsed);
        Assert.Contains("v.vladislavovich@alfa.com", parsed);
    }
}