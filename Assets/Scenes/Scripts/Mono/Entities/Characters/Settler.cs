using Assets.Scenes.Scripts.Common;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public class Settler : Character
    {
        public Settler()
        {
            this.Team = Team.Settlers;
            Initialize();
        }

        public override void Start()
        {
            base.Start();
        }

        private void Initialize()
        {
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();
        }
    }
}
