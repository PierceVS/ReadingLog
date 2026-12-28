using System.Text.Json;

namespace ReadingLog;



public class BookStorage
{

  readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true, IncludeFields = true };

  private readonly string _jsonSaveFilePath = Path.Combine(AppContext.BaseDirectory, "saveFile.json");


  public List<BookEntry> Books { get; set; } = [];

  public void Save(List<BookEntry> books)
  {






    string jsonText = JsonSerializer.Serialize(books, jsonOptions);

    File.WriteAllText(_jsonSaveFilePath, jsonText);


  }


  public List<BookEntry> Load()
  {

    if (!File.Exists(_jsonSaveFilePath)) return [];

    else if (!string.IsNullOrWhiteSpace(File.ReadAllText(_jsonSaveFilePath)))
    {
      string jsonText = File.ReadAllText(_jsonSaveFilePath);
      return JsonSerializer.Deserialize<List<BookEntry>>(jsonText, jsonOptions) ?? [];
    }
    else return [];


  }











}



