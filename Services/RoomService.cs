using BusinessObjects;
using Repositories;
using Repositories.Interfaces;

namespace Services
{
    public class RoomService
    {
        private readonly IRoomRepository repo = new RoomRepository();

        public List<RoomInformation> GetAll() => repo.GetAll();

        public RoomInformation? GetById(int id) => repo.GetById(id);

        public void Add(RoomInformation r)
        {
            if (string.IsNullOrWhiteSpace(r.RoomNumber))
                throw new ArgumentException("Room number cannot be empty");
            if (r.RoomPricePerDate <= 0)
                throw new ArgumentException("Room price must be positive");
            repo.Add(r);
        }

        public void Update(RoomInformation r)
        {
            if (r.RoomID <= 0)
                throw new ArgumentException("Invalid room ID");
            repo.Update(r);
        }

        public void Delete(int id) => repo.Delete(id);

        public List<RoomInformation> Search(string keyword) => repo.Search(keyword);
    }
}
