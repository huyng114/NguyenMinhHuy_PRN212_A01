using BusinessObjects;
using DataAccessObjects;
using Repositories.Interfaces;

namespace Repositories
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        public List<RoomType> GetAll() => RoomTypeDAO.Instance.GetAll();
        public RoomType? GetById(int id) => RoomTypeDAO.Instance.GetById(id);
    }
}
