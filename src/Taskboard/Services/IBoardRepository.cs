using Taskboard.Domain;

namespace Taskboard.Services;

public interface IBoardRepository
{
    Board Load();

    void Save(Board board);
}
