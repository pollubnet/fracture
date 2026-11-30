using Fracture.Server.Modules.Chomies.Models;
using Fracture.Server.Modules.Items.Models;
using Fracture.Server.Modules.Shared;

namespace Fracture.Server.Modules.Chomies.Services
{
    public class EggGenerator
    {
        private readonly RandomProvider _rndProvider;

        public EggGenerator(RandomProvider rndProvider)
        {
            _rndProvider = rndProvider;
        }

        public Egg Generate()
        {
            var rarity = (ItemRarity)_rndProvider.Random.Next(0, 6);

            int steps = 60;
            switch (rarity)
            {
                case ItemRarity.Common:
                    steps = 60;
                    break;
                case ItemRarity.Uncommon:
                    steps = 80;
                    break;
                case ItemRarity.Rare:
                    steps = 100;
                    break;
                case ItemRarity.Insane:
                    steps = 150;
                    break;
                case ItemRarity.Epic:
                    steps = 200;
                    break;
                case ItemRarity.Legendary:
                    steps = 300;
                    break;
            }

            var egg = new Egg
            {
                Id = 0,
                Rarity = rarity,
                StepsRemainingToHatch = steps,
            };

            return egg;
        }
    }
}
