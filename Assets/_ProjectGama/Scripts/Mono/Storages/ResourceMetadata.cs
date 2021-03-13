using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Scriptable;
using TMPro;

namespace Assets._ProjectGama.Scripts.Mono.Storages
{
    /// <summary>
    /// info about resoures.
    /// How much money required to buy it, how many slots it takes in storage boxes, etc.
    /// </summary>
    public class ResourceMetadata
    {
        public GameResource resource;

        public TradeItem tradeSettings;

        public TextMeshProUGUI uiPanelAmountInfo;
        public TextMeshProUGUI uiPanelLimitInfo;
    }
}