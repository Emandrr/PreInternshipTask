using Microsoft.AspNetCore.Mvc;
using PSQLListener.BusinessLogic.Services.Interfaces;
using PSQLListener.BusinessLogic.Utils.Interfaces;
using PSQLListener.DataAccess.Models;
using System.Text.Json;
namespace PSQLListener.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IKafkaProducer _kafkaProducer;

        public UserController(IUserService userService, IKafkaProducer kafkaProducer)
        {
            _userService = userService;
            _kafkaProducer = kafkaProducer;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(string name, string email, CancellationToken cancellationToken)
        {
            await _userService.CreateAsync(name, email, cancellationToken);
            return Ok();
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] User user, CancellationToken cancellationToken)
        {
            await _userService.UpdateAsync(user, cancellationToken);
            var payload = JsonSerializer.Serialize(new { user.Id, user.Name, user.Email });
            await _kafkaProducer.SendMessageAsync("users_topic", user.Id.ToString(), payload);
            return Ok();
        }
    }
}
