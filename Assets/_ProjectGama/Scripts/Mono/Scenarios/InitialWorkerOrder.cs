using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class InitialWorkerOrder
    {
        public GameObject worker;

        public WorkerFocus focus;

        [ShowIf("focus", WorkerFocus.ReloadTraps)]
        public List<GameObject> trapsToReload = new List<GameObject>();
    }
}