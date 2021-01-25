using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.TestTools;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Bed : Structure
    {
        public List<Player> assignedPlayers = new List<Player>();

        public List<long> assignedPlayerIds = new List<long>(); // TODO save

        public int maxPlayers = 5;

        public Player assignedPlayer;
        public long assignedPlayerId;

        public Bed()
        {
            width = 2;
        }

        public override void Start()
        {
            base.Start();

            Gamestatus.Instance.OnBedsChange();
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            foreach (var assignedPlayer in assignedPlayers)
            {
                assignedPlayer.UnassignBed();
            }

            Invoke("InvokeBedChange", .5f);
        }

        private void InvokeBedChange()
        {
            Gamestatus.Instance.OnBedsChange();
        }

        public override Vector3 GetPosition()
        {
            if (this.transform.parent == null)
                return base.GetPosition();
            else
            {
                return this.transform.parent.position;
            }
        }

        public override void SaveReferences()
        {
            base.SaveReferences();
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();
        }
    }
}
