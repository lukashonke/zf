using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Pathfinding;

namespace Assets.Scenes.Scripts.Mono.Movement
{
    public class CustomAiPath : AIPath
    {
        public override void OnTargetReached()
        {
            base.OnTargetReached();

            this.GetComponent<Character>().OnTargetReached();
        }
    }
}
