using System.Text.Json;
using Taskboard.Domain;
using Taskboard.Services;

namespace Taskboard.Infrastructure;

public class JsonBoardRepository(string filePath) : IBoardRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

    private readonly string filePath = filePath;

    public Board Load() => File.Exists(filePath) ? ReadBoardFromFile() : Board.CreateDefault();

    public void Save(Board board)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        File.WriteAllText(filePath, JsonSerializer.Serialize(board, SerializerOptions));
    }

    private Board ReadBoardFromFile()
    {
        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<Board>(json, SerializerOptions) ?? Board.CreateDefault();
    }
}
