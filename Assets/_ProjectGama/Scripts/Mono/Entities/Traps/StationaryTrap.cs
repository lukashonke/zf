using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    /// <summary>
    /// a passive trap that does not require reloading.
    /// Eg Wall spikes, Mud trap, etc.
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class StationaryTrap : Structure
    {
        public override IEnumerable<ContextAction> GetContextMenuActions()
        {
            return base.GetContextMenuActions().Union(
                new List<ContextAction>()
                {
                    new ContextAction
                    {
                        Label = "Kill",
                        Action = (e) =>
                        {
                            this.ReceiveDamage(this.hp * 100, null, true, GetPosition(), AttackType.Magic);
                        },
                        Icon = Gamesystem.References.killIcon,
                        closeInfoWindowAfterClick = true,
                    },
                    new ContextAction
                    {
                        Label = "Delete",
                        Action = (e) =>
                        {
                            DeleteMe();
                        },
                        Icon = Gamesystem.References.deleteIcon,
                        closeInfoWindowAfterClick = true,
                    },
                });
        }
    }
}
