using TrybeHotel.Models;
using TrybeHotel.Dto;

namespace TrybeHotel.Repository
{
    public class HotelRepository : IHotelRepository
    {
        protected readonly ITrybeHotelContext _context;
        public HotelRepository(ITrybeHotelContext context)
        {
            _context = context;
        }

        //  5. Refatore o endpoint GET /hotel
        public IEnumerable<HotelDto> GetHotels()
        {
            return _context.Hotels
                .Select(h => new HotelDto
                    {
                        HotelId = h.HotelId,
                        Name = h.Name,
                        Address = h.Address,
                        CityId = h.CityId,
                        CityName = h.City != null ? h.City.Name : "N/A",
                        State = h.City!.State
                    }).ToList();
        }

        // 6. Refatore o endpoint POST /hotel
        public HotelDto AddHotel(Hotel hotel)
        {
            var newHotel = _context.Hotels.Add(hotel);
            _context.SaveChanges();
            var city = _context.Cities.FirstOrDefault(c => c.CityId == newHotel.Entity.CityId);
            var hotelDto = new HotelDto
                {
                    HotelId = newHotel.Entity.HotelId,
                    Name = newHotel.Entity.Name,
                    Address = newHotel.Entity.Address,
                    CityId = newHotel.Entity.CityId,
                    CityName = city != null ? city.Name : "N/A",
                    State = newHotel.Entity.City!.State
                };
                return hotelDto;
        }
    }
}