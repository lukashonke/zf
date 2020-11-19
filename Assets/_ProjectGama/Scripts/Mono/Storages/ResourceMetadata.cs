using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Mono.Storages
{
    /// <summary>
    /// info about resoures.
    /// How much money required to buy it, how many slots it takes in storage boxes, etc.
    /// </summary>
    public class ResourceMetadata
    {
        public GameResource resource;

        public bool resourceAutobuy;
        public int priceFor1;

        public int slotTaken = 100;

        public int buyFirstButtonAmount = 10;
        public int buySecondButtonAmount = 100;
        public bool canBeBoughtForMoney = true;
    }
}