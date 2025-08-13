using TrybeHotel.Models;
using TrybeHotel.Dto;

namespace TrybeHotel.Repository
{
    public class UserRepository : IUserRepository
    {
        protected readonly ITrybeHotelContext _context;
        public UserRepository(ITrybeHotelContext context)
        {
            _context = context;
        }
        public UserDto GetUserById(int userId)
        {
            var user = _context.Users.Where(u => u.UserId == userId).First();
            return new UserDto()
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                UserType = user.UserType
            };
        }

        public UserDto Login(LoginDto login)
        {
            User user = _context.Users.Where(u => u.Email == login.Email).First();
            if (user == null || user.Password != login.Password)
            {
                throw new Exception("Incorrect e-mail or password");
            }
            return new () {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                UserType = user.UserType,
            };
        }
        public UserDto Add(UserDtoInsert user)
        {
            var emailExists = _context.Users.Any(u => u.Email == user.Email);
            if (emailExists)
            {
                throw new Exception("User email already exists");
            }
            User newUser = new () {
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                UserType = "client"
            };
            var resultNewUser = _context.Users.Add(newUser);
            _context.SaveChanges();
            return new UserDto()
            {
                UserId = resultNewUser.Entity.UserId,
                Name = resultNewUser.Entity.Name,
                Email = resultNewUser.Entity.Email,
                UserType = resultNewUser.Entity.UserType
            };
        }

        public UserDto GetUserByEmail(string userEmail)
        {
            var user = _context.Users.Where(u => u.Email == userEmail).First();
            return new UserDto() {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                UserType = user.UserType

            };
        }

        public IEnumerable<UserDto> GetUsers()
        {
            var users = _context.Users.Select(u => new UserDto{
                UserId = u.UserId,
                Name = u.Name,
                Email = u.Email,
                UserType = u.UserType
            });
            return users.ToList();
        }

    }
}