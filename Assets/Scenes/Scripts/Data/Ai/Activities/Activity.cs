using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Newtonsoft.Json;

namespace Assets.Scenes.Scripts.Data.Ai.Activities
{
    //TODO nahradi Work?
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Activity
    {
        public Status status = Status.New;

        public abstract bool OnStart(Character character); // TODO call

        public abstract void OnRelease(Character character); // TODO call

        public abstract bool CanUpdate(Character character); // TODO automatically check when alive unless 'CanUpdateWhenDead'

        public abstract bool CanTerminate(Character player);

        public abstract ActivityUpdateResult Update(Character character);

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

    public enum ActivityUpdateResult
    {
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
