using AppointmentManagement.Business.Common.Localization.Auth;
using AppointmentManagement.Business.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AppointmentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly TestService _testService;
        public TestController(TestService service)
        {
            _testService = service;
        }

        [HttpGet("test-message")]
        public IActionResult GetTestMessage()
        {
            var message = _testService.GetTestMessage();
            return Ok(message);
        }
    }
}
