using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Fracture.Server.Modules.Items.Models;

namespace Fracture.Server.Modules.Chomies.Models
{
    public class Egg
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public ItemRarity Rarity { get; set; } = ItemRarity.Common;

        public int StepsRemainingToHatch { get; set; } = 60;
    }
}
