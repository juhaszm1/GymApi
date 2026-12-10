using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson(MemberLessonDto dto)
        {
            try
            {
                var member = await _context.Members.Include(x => x.Lessons).FirstOrDefaultAsync(x => x.Id == dto.MemberId);
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == dto.LessonId);

                if (member == null || lesson == null)
                {
                    return StatusCode(404, new { message = "nincsilyen ora.", result = "" });
                }

                if (member.Lessons.Any(x => x.Id == dto.LessonId))
                {
                    return StatusCode(409, new { message = "ez az ember jelentkezett mar", result = "" });
                }

                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "sikeres jelentkezes", result = dto });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "hiba tortent", result = ex.Message });
            }
        }
    }
}