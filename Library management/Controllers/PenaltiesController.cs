using Library_management.Interfaces;
using Library_management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library_management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PenaltiesController : ControllerBase
    {
        private readonly IPenaltyRepository _penaltyRepository;

        public PenaltiesController(IPenaltyRepository penaltyRepository)
        {
            _penaltyRepository = penaltyRepository;
        }

   
        [HttpGet]
        public async Task<IActionResult> GetAllPenalties()
        {
            var penalties = await _penaltyRepository.GetAllAsync();
            return Ok(penalties);
        }

     
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPenalty(int id)
        {
            var penalty = await _penaltyRepository.GetByIdAsync(id);
            if (penalty == null) return NotFound("জরিমানার রেকর্ড পাওয়া যায়নি।");
            return Ok(penalty);
        }

       
        [HttpPut("pay/{id}")]
        public async Task<IActionResult> PayPenalty(int id)
        {
            var penalty = await _penaltyRepository.GetByIdAsync(id);
            if (penalty == null) return NotFound();

            penalty.IsPaid = true; 

            if (await _penaltyRepository.SaveAllAsync())
                return Ok(new { Message = "জরিমানা সফলভাবে পরিশোধ করা হয়েছে।" });

            return BadRequest("পেমেন্ট আপডেট করতে সমস্যা হয়েছে।");
        }

        [HttpPost]
        public async Task<IActionResult> CreatePenalty(Penalty penalty)
        {
            await _penaltyRepository.AddAsync(penalty);
            if (await _penaltyRepository.SaveAllAsync())
            {
                return Ok(penalty);
            }
            return BadRequest("জরিমানা রেকর্ড করতে সমস্যা হয়েছে।");
        }
    }
}