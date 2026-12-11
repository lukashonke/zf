namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>Damage: Content/damage.json.</summary>
    public static partial class ContentDatabase
    {
        public const string DamageFile = "damage.json";

        private static DamageDef damage;

        public static DamageDef Damage
        {
            get
            {
                if (damage == null) Load();
                return damage;
            }
        }
    }
}
