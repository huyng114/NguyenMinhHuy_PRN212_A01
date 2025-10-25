using BusinessObjects;

namespace DataAccessObjects
{
    public class RoomTypeDAO
    {
        private static RoomTypeDAO instance;
        public static RoomTypeDAO Instance => instance ??= new RoomTypeDAO();
        private readonly InMemoryContext db = new();

        public List<RoomType> GetAll() => db.RoomTypes.ToList();
        public RoomType? GetById(int id) => db.RoomTypes.FirstOrDefault(x => x.RoomTypeID == id);
    }
}
