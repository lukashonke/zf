using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class InitialWorkerOrder
    {
        public GameObject worker;

        public WorkerFocus focus;

        public List<GameObject> trapsToReload = new List<GameObject>();
    }
}