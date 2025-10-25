using BusinessObjects;

namespace Repositories.Interfaces
{
    public interface IRoomTypeRepository
    {
        List<RoomType> GetAll();
        RoomType? GetById(int id);
    }
}
