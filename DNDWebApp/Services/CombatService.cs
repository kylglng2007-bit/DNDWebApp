using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels;
using DNDWebApp.Models.CombatModels;
using System.Numerics;

namespace DNDWebApp.Services
{
    public class CombatService // JOB IS TO SIMULATE COMBAT
    {
        private readonly DnDContext _context;
        private readonly StatScalingService _statScalingService;
        private readonly Random _rng = new();

        public CombatService(DnDContext context, StatScalingService statScalingService)
        {
            _context = context;
            _statScalingService = statScalingService;
        }

        public Players? GetPlayerByUserId(string userId)
        {
            if (_context == null)
                throw new InvalidOperationException("DnDContext was not provided to CombatService.");

            return _context.Player.FirstOrDefault(p => p.UserId == userId);
        }

        public Enemies? GetEnemyById(string enemyId)
        {
            if (_context == null)
                throw new InvalidOperationException("DnDContext was not provided to CombatService.");

            return _context.Enemy.FirstOrDefault(e => e.Id == enemyId);
        }

        public Combatant ToCombatant(Players player)
        {
            Armors? armor = player.EquippedArmorId != null
                ? _context.Armor.FirstOrDefault(armor => armor.Id == player.EquippedArmorId) : null;

            Weapons? weapon = player.EquippedWeaponId != null
                ? _context.Weapon.FirstOrDefault(weapon => weapon.Id == player.EquippedWeaponId) : null;

            var combatant = new Combatant(
                name: player.Name,
                isPlayer: true,
                maxCombatHp: player.CombatHp > 0 ? player.CombatHp : player.MaxHp,
                attackPower: player.AttackPower,
                evasionRate: player.EvasionRate,
                attackSpeed: player.AttackSpeed,
                critRate: player.CritRate,
                defense: player.Defense,
                str: player.Str,
                dex: player.Dex,
                intel: player.Int,
                con: player.Con
            );

            _statScalingService.CalculateArmorHp(armor, combatant);
            _statScalingService.CalculateWeaponDmg(weapon, combatant);
            combatant.CurrentCombatHp = combatant.MaxCombatHp;

            return combatant;
        }

        public Combatant ToCombatant(Enemies enemy)
        {
            return new Combatant(
                name: enemy.Name,
                isPlayer: false,
                maxCombatHp: enemy.CombatHp,
                attackPower: enemy.AttackPower,
                evasionRate: enemy.EvasionRate,
                attackSpeed: enemy.AttackSpeed,
                critRate: enemy.CritRate,
                defense: enemy.Defense,
                str: 0,
                dex: 0,
                intel: 0,
                con: 0
            );
        }

        public int EstimateWinChance(Players player, string enemyId, int simulations = 250)
        {
            if (string.IsNullOrWhiteSpace(enemyId) || simulations <= 0)
                return 0;

            var enemyTemplate = GetEnemyById(enemyId);
            if (enemyTemplate == null)
                return 0;

            int wins = 0;

            for (int i = 0; i < simulations; i++)
            {
                var playerCombatant = ToCombatant(player);
                var enemyCombatant = ToCombatant(enemyTemplate);
                var simResult = SimulateCombat(playerCombatant, enemyCombatant);

                if (simResult.PlayerWon)
                {
                    wins++;
                }
            }

            double winRate = (double)wins / simulations * 100.0;
            return Math.Clamp((int)Math.Round(winRate), 1, 99);
        }

        public void TakeDamage(Combatant target, double damage) // RECEIVE DMG
        {
            if (damage <= 0) return;

            target.CurrentCombatHp = Math.Max(0, target.CurrentCombatHp - damage);
        }

        public void ScheduleNextAttack(Combatant fighter, double currentTime)
        {
            fighter.NextAttackTime = Math.Round(currentTime + fighter.CooldownSeconds, 3);
        }

        private void RecordEvent(
            CombatResult result,
            ref int eventOrder,
            double timestamp,
            CombatEventType eventType,
            Combatant actor,
            Combatant target,
            double DamageAmount = 0)
        {
            result.Events.Add(new CombatEvent
            {
                Order = ++eventOrder,
                Timestamp = timestamp,
                EventType = eventType,
                ActorIsPlayer = actor.IsPlayer,
                TargetIsPlayer = target.IsPlayer,
                DamageAmount = DamageAmount,
                TargerCurrentHp = target.CurrentCombatHp,
                TargetMaxHp = target.MaxCombatHp
            });
        }

        public void ResolveSwing(
            CombatResult result,
            ref int eventOrder,
            double currentTime,
            Combatant attacker,
            Combatant defender)
        {
            if (!attacker.IsAlive || !defender.IsAlive) return;

            ScheduleNextAttack(attacker, currentTime);

            RecordEvent(result, ref eventOrder, currentTime, CombatEventType.Attack, attacker, defender);

            double evasionChance = defender.EvasionRate > 1 ? defender.EvasionRate / 100.0 : defender.EvasionRate;
            if (evasionChance > 0 && _rng.NextDouble() < evasionChance)
            {
                RecordEvent(result, ref eventOrder, currentTime, CombatEventType.Evade, attacker, defender);
                return;
            }

            bool isCrit = attacker.CritRate > 0 && _rng.NextDouble() < attacker.CritRate;
            double rawDamage = isCrit ? attacker.AttackPower * 1.50 : attacker.AttackPower;
            double mitigatedDamage = rawDamage * (100.0 / (100.0 + defender.Defense));
            double damage = Math.Round(mitigatedDamage, 2);

            TakeDamage(defender, damage);
            RecordEvent(result, ref eventOrder, currentTime, CombatEventType.Damage, attacker, defender, damage);

            if (!defender.IsAlive)
            {
                RecordEvent(result, ref eventOrder, currentTime, CombatEventType.Defeat, attacker, defender);
            }
        }

        public CombatResult SimulateCombat(Combatant player, Combatant enemy)
        {
            var result = new CombatResult
            {
                PlayerName = player.Name,
                EnemyName = enemy.Name,
                PlayerMaxHp = player.MaxCombatHp,
                EnemyMaxHp = enemy.MaxCombatHp
            };

            int eventOrder = 0;
            double currentTime = 0;

            while (player.IsAlive && enemy.IsAlive)
            {
                if (player.NextAttackTime <= enemy.NextAttackTime)
                {
                    currentTime = player.NextAttackTime;
                    ResolveSwing(result, ref eventOrder, currentTime, player, enemy);
                }
                else
                {
                    currentTime = enemy.NextAttackTime;
                    ResolveSwing(result, ref eventOrder, currentTime, enemy, player);
                }
            }

            result.PlayerFinalHp = player.CurrentCombatHp;
            result.EnemyFinalhp = enemy.CurrentCombatHp;
            result.PlayerWon = player.IsAlive && !enemy.IsAlive;
            result.DurationSeconds = Math.Round(currentTime, 3);

            return result;
        }
    }
}