using DNDWebApp.Models.CombatModels;

namespace DNDWebApp.Services
{
    public class CombatService
    {
        private readonly Random _rng = new();
        public void TakeDamage (Combatant target, double damage) // RECEIVE DMG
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

            if (defender.EvasionRate > 0 && _rng.NextDouble() < defender.EvasionRate)
            {
                RecordEvent(result, ref eventOrder, currentTime, CombatEventType.Evade, attacker, defender);
                return;
            }

            bool isCrit = attacker.CritRate > 0 && _rng.NextDouble() < attacker.CritRate;
            double rawDamage = isCrit ? attacker.AttackPower * 1.50 : attacker.AttackPower;
            double damage = Math.Round(attacker.AttackPower, 2);

            TakeDamage(defender, damage);
            RecordEvent(result, ref eventOrder, currentTime, CombatEventType.Damage, attacker, defender, damage);
            
            if (!defender.IsAlive)
            {
                RecordEvent(result, ref eventOrder, currentTime, CombatEventType.Defeat, attacker, defender);
            }


        }

        public CombatResult SimulateCombat (Combatant player, Combatant enemy)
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
