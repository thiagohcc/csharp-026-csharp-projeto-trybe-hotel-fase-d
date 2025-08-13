using TrybeHotel.Models;
using TrybeHotel.Dto;

namespace TrybeHotel.Repository
{
    public class RoomRepository : IRoomRepository
    {
        protected readonly ITrybeHotelContext _context;
        public RoomRepository(ITrybeHotelContext context)
        {
            _context = context;
        }

        // 7. Refatore o endpoint GET /room
        public IEnumerable<RoomDto> GetRooms(int HotelId)
        {
            var rooms = _context.Rooms
                .Where(r => r.HotelId == HotelId)
                .Select(r => new RoomDto
                {
                    RoomId = r.RoomId,
                    Name = r.Name,
                    Capacity = r.Capacity,
                    Image = r.Image,
                    Hotel = new HotelDto
                        {
                            HotelId = r.HotelId,
                            Name = r.Hotel!.Name,
                            Address = r.Hotel.Address,
                            CityId = r.Hotel.CityId,
                            CityName = r.Hotel.City!.Name,
                            State = r.Hotel.City.State
                        }
                }).ToList();
                return rooms;
        }

        // 8. Refatore o endpoint POST /room
        public RoomDto AddRoom(Room room) {
            var newRoom = _context.Rooms.Add(room);
            var presentHotel = _context.Hotels
                .Where(h => h.HotelId == room.HotelId)
                .Select(h => new HotelDto
                {
                    HotelId = h.HotelId,
                    Name = h.Name,
                    Address = h.Address,
                    CityId = h.CityId,
                    CityName = h.City != null ? h.City.Name : "N/A",
                    State = h.City!.State
                }).FirstOrDefault();
            _context.SaveChanges();
            return new ()
            {
                RoomId = newRoom.Entity.RoomId,
                Name = newRoom.Entity.Name,
                Capacity = newRoom.Entity.Capacity,
                Image = newRoom.Entity.Image,
                Hotel = presentHotel,
                State = presentHotel!.State
            };
        }

        public void DeleteRoom(int RoomId) {
            var room = _context.Rooms.Where(r => r.RoomId == RoomId).First();
            _context.Rooms.Remove(room);
            _context.SaveChanges();
        }
    }
}