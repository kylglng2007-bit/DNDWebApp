using DNDWebApp.Data;
using DNDWebApp.Data.DataBase;
using DNDWebApp.Data.Seeders;
using DNDWebApp.Models.CombatModels;
using DNDWebApp.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;



namespace DNDWebApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection using user secrets or an environment variable.");

            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<StoryService>();
            builder.Services.AddScoped<CombatService>();
            builder.Services.AddScoped<StatScalingService>();
            builder.Services.AddScoped<InventoryService>();
            builder.Services.AddScoped<PlayerService>();
            builder.Services.AddScoped<RngService>();


            builder.Services.AddDbContext<DnDContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();
            var appStartedAtUtc = DateTimeOffset.UtcNow;
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/Login";

                var existingPrincipalValidation = options.Events.OnValidatePrincipal;
                options.Events.OnValidatePrincipal = async context =>
                {
                    if (existingPrincipalValidation is not null)
                        await existingPrincipalValidation(context);

                    if (context.Principal is null || context.Properties.IsPersistent)
                        return;

                    if (context.Properties.IssuedUtc is null || context.Properties.IssuedUtc < appStartedAtUtc)
                    {
                        context.RejectPrincipal();
                        await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
                    }
                };
            });
            builder.Services.AddAuthorization(options =>
            {
                options.FallbackPolicy = options.DefaultPolicy;
            });

            var app = builder.Build();

            // Suitable for this local trial; use EF Core migrations for managed deployments/schema evolution.
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await db.Database.EnsureCreatedAsync();
            }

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
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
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

                var dbPlayer = combatService.GetPlayerByUserId("10001");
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
