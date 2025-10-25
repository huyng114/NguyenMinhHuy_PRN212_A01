using BusinessObjects;
using DataAccessObjects;
using Repositories.Interfaces;

namespace Repositories
{
    public class RoomRepository : IRoomRepository
    {
        public List<RoomInformation> GetAll() => RoomInformationDAO.Instance.GetAll();
        public RoomInformation? GetById(int id) => RoomInformationDAO.Instance.GetById(id);
        public void Add(RoomInformation r) => RoomInformationDAO.Instance.Add(r);
        public void Update(RoomInformation r) => RoomInformationDAO.Instance.Update(r);
        public void Delete(int id) => RoomInformationDAO.Instance.Delete(id);
        public List<RoomInformation> Search(string keyword) => RoomInformationDAO.Instance.Search(keyword);
    }
}
