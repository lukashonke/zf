using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Building;

namespace Assets._ProjectGama.Scripts.Mono.Actions
{
    public class PlayerBuyOrder : PlayerOrder
    {
        public ItemCost[] priceItems;
    }

    public class PlayerBuyUpgradeOrder : PlayerBuyOrder
    {
        public Upgrade upgrade;
    }
}