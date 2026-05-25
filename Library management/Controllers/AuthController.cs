using Library_management.DTOs;
using Library_management.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library_management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // ১. ইউজার রেজিস্ট্রেশন এপিআই
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(model);

            if (result == "User Created Successfully")
                return Ok(new { Message = result });

            return BadRequest(new { Message = result });
        }

        // ২. ইউজার লগইন এপিআই (সফল হলে JWT টোকেন রিটার্ন করবে)
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = await _authService.LoginAsync(model);

            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { Message = "ইমেইল অথবা পাসওয়ার্ড ভুল!" });

            // টোকেনটি অবজেক্ট হিসেবে পাঠানো ভালো যাতে ফ্রন্টএন্ড সহজে ধরতে পারে
            return Ok(new
            {
                Token = token,
                Message = "লগইন সফল হয়েছে"
            });
        }
    }
}