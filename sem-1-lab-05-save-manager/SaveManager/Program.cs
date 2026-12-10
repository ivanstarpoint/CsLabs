
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

public class Position
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class SaveEntry
{
    [JsonProperty("name")]
    public string Name { get; set; } = "";

    [JsonProperty("file")]
    public string FileName { get; set; } = "";

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class SaveData
{
    public string Character { get; set; } = "";
    public string Map { get; set; } = "";
    public Position Position { get; set; } = new Position();
    public int Health { get; set; }
    public List<string> Inventory { get; set; } = new List<string>();
}

public class Program
{
    private static readonly JsonSerializerSettings JsonSettings =
        new JsonSerializerSettings
        {
            DateFormatString = "yyyy-MM-dd'T'HH:mm:ss"
        };

    // Загрузка списка сохранений
    public static List<SaveEntry>? LoadIndex(string indexPath)
    {
        try
        {
            if (!File.Exists(indexPath))
            {
                Console.WriteLine("Файл индекса не найден.");
                return null;
            }

            string json = File.ReadAllText(indexPath);
            return JsonConvert.DeserializeObject<List<SaveEntry>>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка загрузки индекса: " + ex.Message);
            return null;
        }
    }

    // Загрузка одного сохранения
    public static SaveData? LoadSave(string savesDirectory, SaveEntry entry)
    {
        string savePath = Path.Combine(savesDirectory, entry.FileName);

        try
        {
            if (!File.Exists(savePath))
            {
                Console.WriteLine("Файл сохранения не найден.");
                return null;
            }

            string json = File.ReadAllText(savePath);
            return JsonConvert.DeserializeObject<SaveData>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка загрузки сохранения: " + ex.Message);
            return null;
        }
    }

    // Вывод данных сохранения
    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine("===== ДАННЫЕ СОХРАНЕНИЯ =====");
        Console.WriteLine("Название: " + entry.Name);
        Console.WriteLine("Персонаж: " + save.Character);
        Console.WriteLine("Карта: " + save.Map);
        Console.WriteLine("Координата X: " + save.Position.X);
        Console.WriteLine("Координата Y: " + save.Position.Y);
        Console.WriteLine("Здоровье: " + save.Health);
        Console.WriteLine("Инвентарь:");

        foreach (string item in save.Inventory)
        {
            Console.WriteLine("- " + item);
        }

        Console.WriteLine("=============================");
    }

    // Поиск сохранения по имени без учета регистра
    public static SaveEntry? FindByName(List<SaveEntry> entries, string name)
    {
        foreach (SaveEntry entry in entries)
        {
            if (string.Equals(
                entry.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return entry;
            }
        }

        return null;
    }

    // Запись данных сохранения в файл
    public static void SaveGame(
        string savesDirectory, SaveEntry entry, SaveData save)
    {
        Directory.CreateDirectory(savesDirectory);

        string savePath = Path.Combine(savesDirectory, entry.FileName);

        JsonSerializerSettings settings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            DateFormatString = "yyyy-MM-dd'T'HH:mm:ss"
        };

        string json = JsonConvert.SerializeObject(
            save, Formatting.Indented, settings);

        File.WriteAllText(savePath, json, Encoding.UTF8);

        Console.WriteLine("Сохранение успешно записано.");
    }

    // Запись индекса
    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        string json = JsonConvert.SerializeObject(
            entries, Formatting.Indented, JsonSettings);

        File.WriteAllText(indexPath, json, Encoding.UTF8);

        Console.WriteLine("Индекс успешно сохранён.");
    }

    // Создание резервной копии
    public static void CreateBackup(
        string savesDirectory,
        string backupsDirectory,
        SaveEntry entry)
    {
        string savePath = Path.Combine(savesDirectory, entry.FileName);
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);

        try
        {
            if (!File.Exists(savePath))
            {
                Console.WriteLine("Исходное сохранение не найдено.");
                return;
            }

            Directory.CreateDirectory(backupsDirectory);
            File.Copy(savePath, backupPath, true);

            Console.WriteLine("Резервная копия успешно создана.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка создания копии: " + ex.Message);
        }
    }

    // Восстановление резервной копии
    public static void RestoreBackup(
        string savesDirectory,
        string backupsDirectory,
        SaveEntry entry)
    {
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);
        string savePath = Path.Combine(savesDirectory, entry.FileName);

        try
        {
            if (!File.Exists(backupPath))
            {
                Console.WriteLine(
                    "Резервная копия не найдена. Сохранение не изменено.");
                return;
            }

            Directory.CreateDirectory(savesDirectory);
            File.Copy(backupPath, savePath, true);

            Console.WriteLine(
                "Сохранение успешно восстановлено из резервной копии.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка восстановления: " + ex.Message);
        }
    }

    // Удаление сохранения и записи из индекса
    public static void DeleteSave(
        string savesDirectory,
        SaveEntry entry,
        List<SaveEntry> entries,
        string indexPath)
    {
        string savePath = Path.Combine(savesDirectory, entry.FileName);

        try
        {
            if (File.Exists(savePath))
            {
                File.Delete(savePath);
                Console.WriteLine("Файл сохранения удалён.");
            }
            else
            {
                Console.WriteLine(
                    "Файл сохранения не найден. Удаляем запись из индекса.");
            }

            entries.Remove(entry);
            SaveIndex(indexPath, entries);

            Console.WriteLine("Запись удалена из индекса.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка удаления: " + ex.Message);
        }
    }

    // Поиск сохранения для выбранной операции
    private static SaveEntry? AskForSave(List<SaveEntry> entries)
    {
        Console.Write("Введите название сохранения: ");
        string name = Console.ReadLine() ?? "";

        SaveEntry? entry = FindByName(entries, name);

        if (entry == null)
        {
            Console.WriteLine("Сохранение не найдено.");
        }

        return entry;
    }

    // Показать все сохранения
    private static void ShowAllSaves(List<SaveEntry> entries)
    {
        Console.WriteLine("\n=== СПИСОК СОХРАНЕНИЙ ===");

        if (entries.Count == 0)
        {
            Console.WriteLine("Сохранений нет.");
            return;
        }

        foreach (SaveEntry entry in entries)
        {
            Console.WriteLine(
                entry.Name + " - " + entry.FileName +
                " - " + entry.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ss"));
        }
    }

    // Просмотр одного сохранения
    private static void ViewSave(
        List<SaveEntry> entries, string savesDirectory)
    {
        SaveEntry? entry = AskForSave(entries);

        if (entry == null)
            return;

        SaveData? save = LoadSave(savesDirectory, entry);

        if (save != null)
        {
            PrintSave(entry, save);
        }
    }

    // Редактирование сохранения
    private static void EditSave(
        List<SaveEntry> entries,
        string savesDirectory,
        string indexPath)
    {
        SaveEntry? entry = AskForSave(entries);

        if (entry == null)
            return;

        SaveData? save = LoadSave(savesDirectory, entry);

        if (save == null)
            return;

        Console.WriteLine("\nОставьте поле пустым, если не хотите его менять.");

        Console.Write("Новая карта (" + save.Map + "): ");
        string map = Console.ReadLine() ?? "";

        if (map != "")
            save.Map = map;

        Console.Write("Новая координата X (" + save.Position.X + "): ");
        string xText = Console.ReadLine() ?? "";

        if (xText != "")
        {
            if (int.TryParse(xText, out int x))
                save.Position.X = x;
            else
                Console.WriteLine("Некорректное число. Координата не изменена.");
        }

        Console.Write("Новая координата Y (" + save.Position.Y + "): ");
        string yText = Console.ReadLine() ?? "";

        if (yText != "")
        {
            if (int.TryParse(yText, out int y))
                save.Position.Y = y;
            else
                Console.WriteLine("Некорректное число. Координата не изменена.");
        }

        Console.Write("Новое здоровье (" + save.Health + "): ");
        string healthText = Console.ReadLine() ?? "";

        if (healthText != "")
        {
            if (int.TryParse(healthText, out int health))
                save.Health = health;
            else
                Console.WriteLine("Некорректное число. Здоровье не изменено.");
        }

        Console.WriteLine("Текущий инвентарь: " +
            string.Join(", ", save.Inventory));

        Console.Write("Новый инвентарь через запятую: ");
        string inventoryText = Console.ReadLine() ?? "";

        if (inventoryText != "")
        {
            save.Inventory.Clear();

            string[] items = inventoryText.Split(',');

            foreach (string item in items)
            {
                string trimmedItem = item.Trim();

                if (trimmedItem != "")
                    save.Inventory.Add(trimmedItem);
            }
        }

        entry.UpdatedAt = DateTime.Now;

        try
        {
            SaveGame(savesDirectory, entry, save);
            SaveIndex(indexPath, entries);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка сохранения изменений: " + ex.Message);
        }
    }

    // Главное меню программы
    public static void Main()
    {
        string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

        string indexPath = Path.Combine(baseDirectory, "index.json");
        string savesDirectory = Path.Combine(baseDirectory, "saves");
        string backupsDirectory = Path.Combine(baseDirectory, "backups");

        Directory.CreateDirectory(savesDirectory);
        Directory.CreateDirectory(backupsDirectory);

        List<SaveEntry>? entries = LoadIndex(indexPath);

        if (entries == null)
        {
            Console.WriteLine("Не удалось загрузить индекс.");
            return;
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== МЕНЕДЖЕР СОХРАНЕНИЙ ==========");
            Console.WriteLine("1. Показать список сохранений");
            Console.WriteLine("2. Посмотреть данные сохранения");
            Console.WriteLine("3. Изменить сохранение");
            Console.WriteLine("4. Создать резервную копию");
            Console.WriteLine("5. Восстановить резервную копию");
            Console.WriteLine("6. Удалить сохранение");
            Console.WriteLine("0. Выход");
            Console.WriteLine("=========================================");

            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    ShowAllSaves(entries);
                    break;

                case "2":
                    ViewSave(entries, savesDirectory);
                    break;

                case "3":
                    EditSave(entries, savesDirectory, indexPath);
                    break;

                case "4":
                    {
                        SaveEntry? entry = AskForSave(entries);

                        if (entry != null)
                        {
                            CreateBackup(
                                savesDirectory, backupsDirectory, entry);
                        }

                        break;
                    }

                case "5":
                    {
                        SaveEntry? entry = AskForSave(entries);

                        if (entry != null)
                        {
                            RestoreBackup(
                                savesDirectory, backupsDirectory, entry);
                        }

                        break;
                    }

                case "6":
                    {
                        SaveEntry? entry = AskForSave(entries);

                        if (entry != null)
                        {
                            Console.Write(
                                "Вы уверены, что хотите удалить сохранение? (да/нет): ");

                            string answer = Console.ReadLine() ?? "";

                            if (answer.Equals(
                                "да", StringComparison.OrdinalIgnoreCase))
                            {
                                DeleteSave(
                                    savesDirectory, entry, entries, indexPath);
                            }
                            else
                            {
                                Console.WriteLine("Удаление отменено.");
                            }
                        }

                        break;
                    }

                case "0":
                    running = false;
                    Console.WriteLine("Программа завершена.");
                    break;

                default:
                    Console.WriteLine("Неизвестная команда. Попробуйте ещё раз.");
                    break;
            }
        }
    }
}
