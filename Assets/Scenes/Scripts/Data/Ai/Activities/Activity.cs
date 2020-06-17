using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Newtonsoft.Json;

namespace Assets.Scenes.Scripts.Data.Ai.Activities
{
    //TODO nahradi Work?
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Activity
    {
        public const int TERMINATE = -10; // this activity should be terminated before next update
        public const int NOT_RUN = -2; // this activity did not run - can run a next activity
        public const int SUCCESS = -1; // next update will be called in default time

        public Status status = Status.New;
        [JsonProperty] public int state = 0;

        public void SetState(int state)
        {
            this.state = state;
        }

        public abstract bool OnStart(Character character); // TODO call

        public abstract void OnRelease(Character character); // TODO call

        public abstract bool CanUpdate(Character character); // TODO automatically check when alive unless 'CanUpdateWhenDead'

        public abstract bool CanTerminate(Character player);

        public abstract int Update(Character character);

        public abstract void SaveReferences(Character owner);

        public abstract void RestoreReferences(Character owner);

        public virtual bool CanUpdateWhenDead(Character owner)
        {
            return false;
        }

        public abstract ActivityType GetActivityType();

        /// <summary>
        /// Activity will be terminated before next update cycle
        /// </summary>
        public void Terminate()
        {
            status = Status.Terminated;
        }
    }

    public enum ActivityType
    {
        Work,
        Combat
    }

    public enum ActivityUpdateResult // TODO replace with int where its a ms or negative = status
    {
        //TODO control next update interval with this

        Ok,


        NotRun,
        TerminateActivity
    }

    public enum Status
    {
        New,
        InProgress,
        Terminated
    }

    public enum ActivityPriority
    {
        Low, // only if no other activity runs
        Standard,
        High // priority above others
    }
}
