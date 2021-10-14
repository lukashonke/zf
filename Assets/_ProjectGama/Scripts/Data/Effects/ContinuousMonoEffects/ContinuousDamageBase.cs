namespace _ProjectGama.Scripts.Data.Effects.ContinuousMonoEffects
{
  public abstract class ContinuousDamageEffect : ContinuousMonoEffect
    {
        public int DamagePerTime { get; set; } = 4;
        
        public float DamageDuration { get; set; } = 15f;
    }
}