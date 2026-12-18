using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models.BaseModels
{
    public class Consumables : IItem
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Id { get; set; }

        public int StrBuff { get; set; }
        public int DexBuff { get; set; }
        public int ConBuff { get; set; }
        public int IntBuff { get; set; }
        public int HealAmount { get; set; }
    }
}
