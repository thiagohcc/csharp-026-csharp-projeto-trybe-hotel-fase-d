using Microsoft.AspNetCore.Mvc;
using TrybeHotel.Models;
using TrybeHotel.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TrybeHotel.Dto;

namespace TrybeHotel.Controllers
{
    [ApiController]
    [Route("booking")]
  
    public class BookingController : Controller
    {
        private readonly IBookingRepository _repository;
        public BookingController(IBookingRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [Authorize(Policy = "Client")]
        public IActionResult Add([FromBody] BookingDtoInsert bookingInsert){
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            var userEmail = identity?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var booking = _repository.Add(bookingInsert, userEmail!);
            return Created("", booking);
            // try
            // {
            //     var booking = _repository.Add(bookingInsert, userEmail!);
            //     return Created("", booking);
            // }
            // catch (Exception ex)
            // {
            //     return BadRequest(new { message = ex.Message, stackTrace = ex.StackTrace });
            // }
        }


        [HttpGet("{Bookingid}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [Authorize(Policy = "Client")]
        public IActionResult GetBooking(int Bookingid){
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            var userEmail = identity?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var booking = _repository.GetBooking(Bookingid, userEmail!);
            if (booking != null)
            {
                return Ok(booking);
            }
            return Unauthorized(new { message = "Não autorizado" });
        }
    }
}