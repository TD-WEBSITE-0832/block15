/*
C# ASP.NET Core Server - 3D Car Racing Game Backend
Oyunning skorlarini va rekordlarini saqlaydi
*/

// ===== Program.cs =====
// dotnet new webapi -n GameAPI
// cd GameAPI
// Bu fayl Program.cs da qol'shaytiring

using Microsoft.EntityFrameworkCore;
using GameAPI.Models;
using GameAPI.Controllers;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Cors qo'shish
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Controllers qo'shish
builder.Services.AddControllers();

// SQLite Database
builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseSqlite("Data Source=game_data.db"));

var app = builder.Build();

// Middleware
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.MapControllers();

Console.WriteLine("🚀 C# ASP.NET Core Server ISHGA TUSHDI");
Console.WriteLine("📍 URL: https://localhost:5001");

app.Run();


// ===== Models/GameScore.cs =====
namespace GameAPI.Models
{
    public class GameScore
    {
        public int Id { get; set; }
        public string PlayerName { get; set; } = "Anonymous";
        public int Position { get; set; } // 1, 2, 3
        public double TotalTime { get; set; } // sekund
        public double AvgSpeed { get; set; } // km/h
        public string? LapTimes { get; set; } // lap1,lap2,lap3
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}


// ===== Data/GameDbContext.cs =====
namespace GameAPI.Data
{
    using Microsoft.EntityFrameworkCore;
    using GameAPI.Models;

    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) { }

        public DbSet<GameScore> GameScores { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<GameScore>().HasKey(e => e.Id);
            modelBuilder.Entity<GameScore>().Property(e => e.PlayerName).IsRequired();
        }
    }
}


// ===== Controllers/GameController.cs =====
namespace GameAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using GameAPI.Models;
    using GameAPI.Data;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [ApiController]
    [Route("api")]
    public class GameController : ControllerBase
    {
        private readonly GameDbContext _context;
        private readonly ILogger<GameController> _logger;

        public GameController(GameDbContext context, ILogger<GameController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // 1. SKOR SAQLASH
        [HttpPost("save-score")]
        public async Task<IActionResult> SaveScore([FromBody] GameScore score)
        {
            try
            {
                if (score == null)
                    return BadRequest("Skor bo'sh");

                _context.GameScores.Add(score);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(SaveScore), new 
                { 
                    success = true, 
                    message = "Skor saqlandi! ✅",
                    scoreId = score.Id 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message}");
                return BadRequest(new { success = false, message = $"Xato: {ex.Message}" });
            }
        }

        // 2. BARCHA SKORLARNI OLISH (TOP 10)
        [HttpGet("scores")]
        public async Task<IActionResult> GetScores()
        {
            try
            {
                var scores = await _context.GameScores
                    .OrderBy(s => s.TotalTime)
                    .Take(10)
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    count = scores.Count,
                    scores = scores
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Xato: {ex.Message}" });
            }
        }

        // 3. OYUNCHI SKORLARI
        [HttpGet("player-scores/{playerName}")]
        public async Task<IActionResult> GetPlayerScores(string playerName)
        {
            try
            {
                var scores = await _context.GameScores
                    .Where(s => s.PlayerName == playerName)
                    .OrderByDescending(s => s.CreatedAt)
                    .ToListAsync();

                int totalRaces = scores.Count;
                double avgTime = totalRaces > 0 ? scores.Average(s => s.TotalTime) : 0;
                double bestTime = totalRaces > 0 ? scores.Min(s => s.TotalTime) : 0;

                return Ok(new
                {
                    success = true,
                    playerName = playerName,
                    totalRaces = totalRaces,
                    bestTime = Math.Round(bestTime, 2),
                    avgTime = Math.Round(avgTime, 2),
                    scores = scores
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Xato: {ex.Message}" });
            }
        }

        // 4. REKORD
        [HttpGet("record")]
        public async Task<IActionResult> GetRecord()
        {
            try
            {
                var record = await _context.GameScores
                    .OrderBy(s => s.TotalTime)
                    .FirstOrDefaultAsync();

                if (record == null)
                    return NotFound(new { success = false, message = "Hali rekord yo'q" });

                return Ok(new
                {
                    success = true,
                    record = record
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Xato: {ex.Message}" });
            }
        }

        // 5. STATISTIKA
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                int totalRaces = await _context.GameScores.CountAsync();
                int uniquePlayers = await _context.GameScores
                    .Select(s => s.PlayerName)
                    .Distinct()
                    .CountAsync();

                double avgTime = totalRaces > 0 ? 
                    await _context.GameScores.AverageAsync(s => s.TotalTime) : 0;
                double avgSpeed = totalRaces > 0 ? 
                    await _context.GameScores.AverageAsync(s => s.AvgSpeed) : 0;

                return Ok(new
                {
                    success = true,
                    totalRaces = totalRaces,
                    uniquePlayers = uniquePlayers,
                    avgTime = Math.Round(avgTime, 2),
                    avgSpeed = Math.Round(avgSpeed, 2)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Xato: {ex.Message}" });
            }
        }

        // 6. SKORNI O'CHIRISH
        [HttpDelete("score/{id}")]
        public async Task<IActionResult> DeleteScore(int id)
        {
            try
            {
                var score = await _context.GameScores.FindAsync(id);

                if (score == null)
                    return NotFound(new { success = false, message = "Skor topilmadi" });

                _context.GameScores.Remove(score);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Skor o'chirildi ✅" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Xato: {ex.Message}" });
            }
        }

        // 7. HEALTH CHECK
        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new
            {
                status = "OK ✅",
                server = "C# ASP.NET Core",
                time = DateTime.UtcNow
            });
        }
    }
}


// ===== package.json (Requirements) =====
/*
C# ASP.NET Core Setup:

1. .NET SDK o'rnatish: https://dotnet.microsoft.com

2. Loyihani yaratish:
   dotnet new webapi -n GameAPI
   cd GameAPI

3. Paketlarni o'rnatish:
   dotnet add package Microsoft.EntityFrameworkCore
   dotnet add package Microsoft.EntityFrameworkCore.Sqlite
   dotnet add package Microsoft.AspNetCore.Cors

4. Database migratsiya:
   dotnet ef migrations add InitialCreate
   dotnet ef database update

5. Serverni ishga tushirish:
   dotnet run

📍 Server: https://localhost:5001
*/
