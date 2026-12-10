using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson(NewLessonDto dto)
        {
            try
            {
                Lesson lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level,
                    RegTime = DateTime.Now
                };

                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "az ora sikeres rogzitve", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba", result = ex.Message });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> AllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();

                if (lessons.Count == 0)
                {
                    return StatusCode(404, new { message = "nincsenek orak", result = "" });
                }

                return StatusCode(200, new { message = "sikeres lekerdezes", result = lessons });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "hiba tortnt", result = ex.Message });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "nincsilyenora", result = "" });
                }

                return StatusCode(200, new { message = "sikeresen lekerdezve az ora", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "hiba tortnet", result = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(Guid id, UpdateLessonDto dto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen óra.", result = "" });
                }

                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;

                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "modositva", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "nemsikerult modositani", result = ex.Message });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen óra.", result = "" });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Az óra sikeresen törölve.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba történt az óra törlésekor.", result = ex.Message });
            }
        }
    }
}