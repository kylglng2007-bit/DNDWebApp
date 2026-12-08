using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels;
using DNDWebApp.Models.CombatModels;

namespace DNDWebApp.Services
{
    public class StatScalingService // JOB IS TO SCALE COMBAT STATS DEPENDING ON STAT POINTS
    {
        private readonly DnDContext _context;

        public StatScalingService(DnDContext context)
        {
            _context = context;
        }


        // ARMOR FORMULAS

        public void CalculateArmorHp(Armors? armor, Combatant player)
        {
            if (armor == null)
            {
                return;
            }

            double rate = armor.IsDualScaled ? 0.02 : 0.05;
            double finalHp = armor.BaseHpAdd;

            if (armor.IsStrMult)
            {
                finalHp += armor.BaseHpAdd * (rate * player.Str);
                player.Defense += 2 * player.Str; // MORE DEF
            }
            if (armor.IsDexMult)
            {
                finalHp += armor.BaseHpAdd * (rate * player.Dex);
                player.EvasionRate += 0.02 * player.Dex; // MORE EVASION
            }
            if (armor.IsIntMult)
            {
                finalHp += armor.BaseHpAdd * (rate * player.Int);
                player.AttackPower += (armor.BaseHpAdd / 100.0) * player.Int; // MORE DMG
            }
            if (armor.IsConMult) finalHp += armor.BaseHpAdd * ((0.2 + rate) * player.Con); // MORE HP

            player.MaxCombatHp += finalHp;

        }

        // WEAPON FORMULAS

        public void CalculateWeaponDmg(Weapons? weapon, Combatant player)
        {
            if (weapon == null)
            {
                return;
            }

            double rate = weapon.IsDualScaled ? 0.02 : 0.05;
            double finalDmg = weapon.BaseAtkDmg;
            player.AttackSpeed = weapon.BaseAtkSpd;

            if (weapon.IsStrMult) finalDmg += weapon.BaseAtkDmg * ((rate + 0.02) * player.Str); // MORE BASE DMG
            if (weapon.IsDexMult)
            {
                finalDmg += weapon.BaseAtkDmg * (rate * player.Dex); 
                player.AttackSpeed += 0.02 * player.Dex; // MORE ATK SPEED
            }

            if (weapon.IsIntMult)
            {
                finalDmg += weapon.BaseAtkDmg * (rate * player.Int);
                player.CritRate += 0.02 * player.Int; // MORE CRIT RATE
            }
            
            if (weapon.IsConMult)
            {
                finalDmg += weapon.BaseAtkDmg * (rate * player.Con);
                player.Defense += 2 * player.Con; // MORE DEF
            }
                

            player.AttackPower += finalDmg;

        }

    }
}