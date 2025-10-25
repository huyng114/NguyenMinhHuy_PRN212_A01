using BusinessObjects;

namespace DataAccessObjects
{
    public class RoomInformationDAO
    {
        private static RoomInformationDAO instance;
        public static RoomInformationDAO Instance => instance ??= new RoomInformationDAO();
        private readonly InMemoryContext db = new();

        public List<RoomInformation> GetAll() => db.Rooms.ToList();

        public RoomInformation? GetById(int id) =>
            db.Rooms.FirstOrDefault(r => r.RoomID == id);

        public void Add(RoomInformation r)
        {
            r.RoomID = db.Rooms.Max(x => x.RoomID) + 1;
            db.Rooms.Add(r);
        }

        public void Update(RoomInformation r)
        {
            var old = db.Rooms.FirstOrDefault(x => x.RoomID == r.RoomID);
            if (old == null) return;
            old.RoomNumber = r.RoomNumber;
            old.RoomDescription = r.RoomDescription;
            old.RoomMaxCapacity = r.RoomMaxCapacity;
            old.RoomStatus = r.RoomStatus;
            old.RoomPricePerDate = r.RoomPricePerDate;
            old.RoomTypeID = r.RoomTypeID;
        }

        public void Delete(int id)
        {
            var r = db.Rooms.FirstOrDefault(x => x.RoomID == id);
            if (r != null) db.Rooms.Remove(r);
        }

        public List<RoomInformation> Search(string keyword)
        {
            keyword = keyword?.Trim().ToLower() ?? "";
            return db.Rooms.Where(r =>
                r.RoomNumber.ToLower().Contains(keyword) ||
                (r.RoomDescription ?? "").ToLower().Contains(keyword)
            ).ToList();
        }
    }
}
