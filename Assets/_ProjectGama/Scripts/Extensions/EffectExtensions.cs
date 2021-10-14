using Assets._ProjectGama.Scripts.Data;

namespace Assets._ProjectGama.Scripts.Extensions
{
    public static class EffectExtensions
    {
        public static string CreateStackId(this Effect effect, float sourceId)
        {
            return $"{effect.GetType()}{sourceId}";
        }
    }
}