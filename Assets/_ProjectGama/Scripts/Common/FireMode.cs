namespace Assets._ProjectGama.Scripts.Common
{
    public enum FireMode
    {
        /// <summary>
        /// soldier aims and then fires one round.
        /// </summary>
        Single,

        /// <summary>
        /// soldier aims and then fires at least 2 rounds. First round has biggest accuracy, other rounds have lower accuracy.
        /// </summary>
        Burst,

        /// <summary>
        /// full automatic fire when soldier is not aiming
        /// </summary>
        FullAuto,

        /// <summary>
        /// AI manages fire mode
        /// </summary>
        AI
    }
}
