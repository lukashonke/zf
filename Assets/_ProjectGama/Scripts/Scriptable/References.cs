using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "References Settings", menuName = "Gama/Configuration/References Settings")]
    public class References : SerializedScriptableObject
    {
        //TODO move references from GameSystem to here - so its not scene dependant
    }
}
