using TrybeHotel.Models;
using TrybeHotel.Dto;

namespace TrybeHotel.Repository
{
    public class BookingRepository : IBookingRepository
    {
        protected readonly ITrybeHotelContext _context;
        public BookingRepository(ITrybeHotelContext context)
        {
            _context = context;
        }

        // 9. Refatore o endpoint POST /booking
        public BookingResponse Add(BookingDtoInsert booking, string email)
        {
            
            var room = _context.Rooms.Where(r => r.RoomId == booking.RoomId).FirstOrDefault();
            var hotel = _context.Hotels.Where(h => h.HotelId == room.HotelId).FirstOrDefault();
            var city = _context.Cities.Find(room.Hotel.CityId);

            if (room.RoomId == null || booking.GuestQuant > room.Capacity)
            {
                throw new Exception("Guest quantity over room capacity");
            }

            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            var newBooking = new Booking()
            {
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                GuestQuant = booking.GuestQuant,
                UserId = user!.UserId,
                RoomId = room.RoomId
            };
            _context.Bookings.Add(newBooking);
            _context.SaveChanges();


            var result = new BookingResponse
            {
                BookingId = newBooking.BookingId,
                CheckIn = newBooking.CheckIn,
                CheckOut = newBooking.CheckOut,
                GuestQuant = newBooking.GuestQuant,
                Room = new RoomDto
                {
                    RoomId = newBooking.RoomId,
                    Capacity = newBooking.Room.Capacity,
                    Name = newBooking.Room.Name,
                    Image = newBooking.Room.Image,
                    Hotel = new HotelDto
                    {
                        HotelId = newBooking.Room.HotelId,
                        Name = newBooking.Room.Hotel!.Name,
                        Address = newBooking.Room.Hotel.Address,
                        CityId = room.Hotel.CityId,
                        CityName = city.Name,
                        State = city.State
                    }
                }
            };
            return result;
        }

        // 10. Refatore o endpoint GET /booking
        public BookingResponse GetBooking(int bookingId, string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            var booking = _context.Bookings
                .Where(b => b.UserId == user!.UserId && b.BookingId == bookingId)
                .Select(b => new BookingResponse
                {
                    BookingId = b.BookingId,
                    CheckIn = b.CheckIn,
                    CheckOut = b.CheckOut,
                    GuestQuant = b.GuestQuant,
                    Room = new RoomDto
                    {
                        RoomId = b.Room!.RoomId,
                        Name = b.Room.Name,
                        Capacity = b.Room.Capacity,
                        Image = b.Room.Image,
                        Hotel = new HotelDto
                        {
                            HotelId = b.Room.HotelId,
                            Name = b.Room.Hotel!.Name,
                            Address = b.Room.Hotel.Address,
                            CityId = b.Room.Hotel.CityId,
                            CityName = b.Room.Hotel.City!.Name,
                            State = b.Room.Hotel.City.State
                        }
                    }
                }).FirstOrDefault();
                return booking!;
        }

        public Room GetRoomById(int RoomId)
        {
             throw new NotImplementedException();
        }

    }

}