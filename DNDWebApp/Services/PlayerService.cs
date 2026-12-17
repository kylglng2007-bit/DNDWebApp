using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels; // adjust namespace if Players lives elsewhere
using Microsoft.EntityFrameworkCore;

namespace DNDWebApp.Services
{
    public class PlayerService
    {
        private readonly DnDContext _context;

        public PlayerService(DnDContext context)
        {
            _context = context;
        }

        public async Task<Players?> GetByUserIdAsync(string userId)
        {
            return await _context.Player
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<Players> CreateDefaultPlayerAsync(string userId, string? name = null)
        {
            var existing = await GetByUserIdAsync(userId);
            if (existing != null)
            {
                return existing;
            }

            int[] stats = [4, 4, 4, 4];
            int pointsToDistribute = 9;

            for (int i = 0; i < pointsToDistribute; i++)
            {
                int index = Random.Shared.Next(stats.Length); // picks 0, 1, 2, or 3
                stats[index]++;
            }


            var player = new Players // CREATE DEFAULT PLAYER
            {
                UserId = userId,
                Name = string.IsNullOrWhiteSpace(name) ? "Adventurer" : name,
                MaxHp = 5,
                CurrentHp = 5,
                Gold = 20,
                Str = stats[0],
                Dex = stats[1],
                Int = stats[2],
                Con = stats[3],
                CombatPower = 120,
                AttackPower = 10,
                AttackSpeed = 1,
                CombatHp = 100,
                Defense = 10,
                EvasionRate = .10,
                CritRate = .20,

            };



            _context.Player.Add(player);
            await _context.SaveChangesAsync();

            return player;
        }
    }
}