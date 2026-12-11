using QFSW.QC;

namespace Assets._ProjectGama.Scripts.Content
{
    public static class ContentCommands
    {
        /// <summary>Quantum Console: reads Content/ again while the game runs (see docs/content.md).</summary>
        [Command("content.reload")]
        public static string Reload()
        {
            try
            {
                ContentDatabase.Reload();
                return $"Content reloaded from {ContentDatabase.Root}: {ContentDatabase.Purchasables.Count} purchasables, {ContentDatabase.Skills.Count} skills, {ContentDatabase.Pages.Count} pages.";
            }
            catch (ContentException e)
            {
                return e.Message;
            }
        }
    }
}
