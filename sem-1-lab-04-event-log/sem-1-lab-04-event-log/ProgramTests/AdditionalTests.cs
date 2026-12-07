using System;
using NUnit.Framework;

// Дополнительные тесты (необязательные): проверяют ветки GetServerStatus,
// которых нет в реальном журнале, и ещё пару граничных случаев.
// Данные здесь маленькие и написаны вручную, исходный журнал не подменяется.
[TestFixture]
public class AdditionalTests
{
    private static LogEntry MakeEntry(string timestamp, string level, string category, string message)
    {
        LogEntry entry = new LogEntry();
        entry.Timestamp = DateTime.Parse(timestamp, System.Globalization.CultureInfo.InvariantCulture);
        entry.Level = level;
        entry.Category = category;
        entry.Message = message;
        return entry;
    }

    [Test]
    public void GetServerStatus_ReturnsOkWhenThereAreNoErrors()
    {
        LogEntry[] entries =
        {
            MakeEntry("2026-09-01 10:00:00", "Info", "Server", "Всё хорошо"),
            MakeEntry("2026-09-01 10:01:00", "Warning", "Combat", "Предупреждение")
        };

        Assert.That(Program.GetServerStatus(entries), Is.EqualTo("Сервер работает штатно"));
    }

    [Test]
    public void GetServerStatus_ReturnsCheckNeededWhenOnlyErrorExists()
    {
        LogEntry[] entries =
        {
            MakeEntry("2026-09-01 10:00:00", "Info", "Server", "Старт"),
            MakeEntry("2026-09-01 10:01:00", "Error", "Database", "Ошибка")
        };

        Assert.That(Program.GetServerStatus(entries), Is.EqualTo("Есть ошибки: требуется проверка"));
    }

    [Test]
    public void GetServerStatus_FatalServerWinsEvenIfErrorComesAfterIt()
    {
        LogEntry[] entries =
        {
            MakeEntry("2026-09-01 10:00:00", "Fatal", "Server", "Остановлен"),
            MakeEntry("2026-09-01 10:01:00", "Error", "Database", "Ошибка")
        };

        Assert.That(Program.GetServerStatus(entries), Is.EqualTo("КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен"));
    }

    [Test]
    public void GetServerStatus_FatalFromOtherCategoryIsNotServerCritical()
    {
        LogEntry[] entries =
        {
            MakeEntry("2026-09-01 10:00:00", "Fatal", "Database", "Сбой базы")
        };

        Assert.That(Program.GetServerStatus(entries), Is.EqualTo("Есть ошибки: требуется проверка"));
    }

    [Test]
    public void FilterByDate_IgnoresTimeAndExcludesOtherDays()
    {
        LogEntry[] entries =
        {
            MakeEntry("2026-09-01 23:59:59", "Info", "Server", "Вчера"),
            MakeEntry("2026-09-02 00:00:00", "Info", "Server", "Начало дня"),
            MakeEntry("2026-09-02 23:59:59", "Info", "Server", "Конец дня"),
            MakeEntry("2026-09-03 00:00:00", "Info", "Server", "Завтра")
        };

        LogEntry[] result = Program.FilterByDate(entries, new DateTime(2026, 9, 2, 15, 30, 0));

        Assert.That(result, Has.Length.EqualTo(2));
        Assert.That(result[0].Message, Is.EqualTo("Начало дня"));
        Assert.That(result[1].Message, Is.EqualTo("Конец дня"));
    }

    [Test]
    public void Search_ReturnsEmptyArrayWhenNothingFound()
    {
        LogEntry[] entries =
        {
            MakeEntry("2026-09-01 10:00:00", "Info", "Server", "Обычное сообщение")
        };

        Assert.That(Program.Search(entries, "дракон"), Is.Empty);
    }
}
