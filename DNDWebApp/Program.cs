using DNDWebApp.Data;
using DNDWebApp.Data.DataBase;
using DNDWebApp.Data.Seeders;
using DNDWebApp.Models;
using DNDWebApp.Models.CombatModels;
using DNDWebApp.Services;
using Microsoft.EntityFrameworkCore;



namespace DNDWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<StoryService>();
            builder.Services.AddScoped<CombatService>();
            builder.Services.AddScoped<StatScalingService>();
            builder.Services.AddScoped<InventoryService>();
            builder.Services.AddDbContext<DnDContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<DnDContext>();
                EnemySeeder.Seed(context);
                WeaponSeeder.Seed(context);
                ArmorSeeder.Seed(context);
                PlayerSeeder.Seed(context);
                ConsumableSeeder.Seed(context);
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            // TEST

            int totalFights = 100;
            int playerWins = 0;
            int enemyWins = 0;
            CombatResult? sampleFight = null;

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<DnDContext>();
                EnemySeeder.Seed(context);
                WeaponSeeder.Seed(context);
                ArmorSeeder.Seed(context);
                PlayerSeeder.Seed(context);

                var combatService = scope.ServiceProvider.GetRequiredService<CombatService>();

                var dbPlayer = combatService.GetPlayerByUserId(10001);
                var dbEnemy = combatService.GetEnemyById("shadow-stalker-1");
                System.Diagnostics.Debug.WriteLine($"dbPlayer: {dbPlayer?.Name ?? "NULL"} | dbEnemy: {dbEnemy?.Name ?? "NULL"}");

                if (dbPlayer != null && dbEnemy != null)
                {
                    for (int i = 0; i < totalFights; i++)
                    {
                        // Fresh Combatant instances per fight so HP/timers don't carry over between fights
                        var player = combatService.ToCombatant(dbPlayer);
                        var enemy = combatService.ToCombatant(dbEnemy);

                        var result = combatService.SimulateCombat(player, enemy);

                        if (i == 0)
                        {
                            sampleFight = result;
                        }

                        if (result.PlayerWon)
                        {
                            playerWins++;
                        }
                        else if (!result.PlayerWon)
                        {
                            enemyWins++;
                        }
                    }
                }
            }

            double playerWinPct = (double)playerWins / totalFights * 100.0;
            double enemyWinPct = (double)enemyWins / totalFights * 100.0;

            System.Diagnostics.Debug.WriteLine(
                $"100-Fight Simulation -> Player Wins: {playerWins} ({playerWinPct:F1}%) | " +
                $"Enemy Wins: {enemyWins} ({enemyWinPct:F1}%)"
            );

            if (sampleFight != null)
            {
                System.Diagnostics.Debug.WriteLine("--- SAMPLE FIGHT #1 ---");
                foreach (var ev in sampleFight.Events)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"#{ev.Order} | t={ev.Timestamp:F2}s | {ev.EventType} | " +
                        $"ActorIsPlayer={ev.ActorIsPlayer} -> TargetIsPlayer={ev.TargetIsPlayer} | " +
                        $"Dmg={ev.DamageAmount} | TargetHP={ev.TargerCurrentHp}/{ev.TargetMaxHp}"
                    );
                }
            }

            // END TEST

            app.Run();
        }
    }
}
