using BusinessObjects;
using Repositories;
using Repositories.Interfaces;

namespace Services
{
    public class RoomTypeService
    {
        private readonly IRoomTypeRepository repo = new RoomTypeRepository();

        public List<RoomType> GetAll() => repo.GetAll();
        public RoomType? GetById(int id) => repo.GetById(id);
    }
}
