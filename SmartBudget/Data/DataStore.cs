using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartBudget.Data;

public static class DataStore
{
    // C:\Users\<ad>\AppData\Roaming\SmartBudget\data.json
    private static readonly string Folder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SmartBudget");

    public static readonly string FilePath = Path.Combine(Folder, "data.json");

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,                              // fayl oxunaqlı olsun
        Converters = { new JsonStringEnumConverter() }     // enum-lar mətn kimi: "Expense", "Income"
    };

    public static AppData Data { get; private set; } = new();

    // Proqram açılanda bir dəfə çağırılır
    public static void Load()
    {
        if (!File.Exists(FilePath))
        {
            Data = new AppData();
            return;
        }

        string json = File.ReadAllText(FilePath);
        Data = JsonSerializer.Deserialize<AppData>(json, Options) ?? new AppData();
    }

    // Hər dəyişiklikdən sonra çağırılır
    public static void Save()
    {
        Directory.CreateDirectory(Folder);

        // Əvvəlcə müvəqqəti fayla yazırıq, sonra əvəz edirik.
        // Yazma zamanı proqram bağlansa belə, köhnə fayl korlanmır.
        string temp = FilePath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(Data, Options));
        File.Move(temp, FilePath, overwrite: true);
    }

    // Növbəti Id: siyahıdakı ən böyük Id + 1
    public static int NextId<T>(IEnumerable<T> items, Func<T, int> getId) =>
        items.Any() ? items.Max(getId) + 1 : 1;
}