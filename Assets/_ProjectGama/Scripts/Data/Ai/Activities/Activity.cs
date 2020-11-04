using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Data.Ai.Activities
{
    /// <summary>
    /// Represents an 'order' or 'activity' that can contain multiple steps Entity needs to do. 
    /// Activity can start and end. Activities are mostly used by Workers.
    /// Activity example: go and pickup an item; go and chop down a tree; go and reload trap; etc.
    /// Entity can have multiple activities ordered by priority (tho this is was not needed yet and thus is not implemented)
    ///
    /// NOTE: all methods accept Character who is the owner of this activity. Activity itself does not reference to its owner Character
    /// </summary>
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

        /// <summary>
        /// Method called once when the activity starts
        /// </summary>
        public abstract bool OnStart(Character character);

        /// <summary>
        /// Method called once when the activity is released (ends).
        /// </summary>
        /// <param name="character"></param>
        public abstract void OnRelease(Character character);

        /// <summary>
        /// Determines if the Update method can be called
        /// </summary>
        public abstract bool CanUpdate(Character character);

        /// <summary>
        /// If this returns true, the activity will be returned. Runs as often as Update()
        /// </summary>
        public abstract bool CanTerminate(Character character);

        /// <summary>
        /// Runs update logic of this activity.
        /// </summary>
        /// <returns>Number > 0 -> how many ms to wait till next update call. -10 = terminate this activity. -2 = this activity was not run, run the next activity in queue.</returns>
        public abstract int Update(Character character);

        /// <summary>
        /// Saves Activity references (used for JSON serialization in Save/Load)
        /// </summary>
        public abstract void SaveReferences(Character owner);

        /// <summary>
        /// Restores references from loaded JSON file for this activity
        /// </summary>
        public abstract void RestoreReferences(Character owner);

        /// <summary>
        /// returns if this activity runs even if the activity owner is dead
        /// </summary>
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

    public enum Status
    {
        New,
        InProgress,
        Terminated
    }

    public enum ActivityPriority // TODO implement ?
    {
        Low, // only if no other activity runs
        Standard,
        High // priority above others: eg. player explicit orders
    }
}
