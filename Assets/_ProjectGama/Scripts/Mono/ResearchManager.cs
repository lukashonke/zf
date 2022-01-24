using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Mono.UI;
using Sirenix.Utilities;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class ResearchManager
    {
        public List<ResearchItem> items = new List<ResearchItem>();

        public List<ResearchItem> activeItems = new List<ResearchItem>();

        public int concurrentResearches = 1;

        private List<ResearchItem> activeItemsBuffer = new List<ResearchItem>();

        public void Update()
        {
            if (activeItems.Any())
            {
                activeItemsBuffer.AddRange(activeItems);
                foreach (ResearchItem item in activeItemsBuffer)
                {
                    item.UpdateProgress();
                }
                activeItemsBuffer.Clear();
            }
        }

        public void UpdateAllVisuals()
        {
            foreach (var researchItem in items)
            {
                researchItem.UpdateVisuals();
            }
        }

        public void Initialize()
        {
            
        }

        public bool CanStillResearch()
        {
            return activeItems.Count < concurrentResearches;
        }

        public void StartResearch(ResearchItem item)
        {
            activeItems.Add(item);
        }

        public void StopResearch(ResearchItem item)
        {
            activeItems.Remove(item);
        }
        
        public void FinishResearch(ResearchItem item)
        {
            activeItems.Remove(item);
        }
    }
}