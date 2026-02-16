using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SampleAdo.Models;
using System.Data;
using Microsoft.Extensions.Configuration;
using SampleAdo.Services;

namespace SampleAdo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("test")]
        public IActionResult TestConnection()
        {
            try
            {
                var result = _userService.TestConnection();
                return Ok(result);
            }
            catch (System.Exception)
            {
                
                throw;
            }
        }
        [HttpGet("users")]
        public IActionResult GetUser()
        {
            var result = _userService.GetUser();
            return Ok(result);

        }
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var result = _userService.GetUserById(id);

            return Ok(result);
        }
        [HttpPost]
        public IActionResult AddUser(UserDto user)
        {
            var added = _userService.AddUser(user);
            return Ok(added);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateUser(UserDto user)
        {
            var updated = _userService.UpdateUser(user);
            return Ok(updated);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _userService.DeleteUser(id);
            return Ok(deleted);
        }

    }
}




