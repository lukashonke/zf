using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Sirenix.OdinInspector;

namespace _ProjectGama.Scripts.Timeline.GameEvents
{
    [Serializable]
    public class GameEvent
    {
        public GameEventType type;
        
        [ShowIf("type", GameEventType.AddResources)]
        public List<ScenarioAddResourcesItem> resources = new List<ScenarioAddResourcesItem>();

        public void Trigger()
        {
            switch (type)
            {
                case GameEventType.AddResources:
                    foreach (var income in resources)
                    {
                        Gamestatus.Instance.AddResource(income.amount, income.resource, false, true);
                    }
                    Gamestatus.Instance.UpdateCurrentResources(false);
                    break;
                case GameEventType.PauseContinuousAttacks:
                    Gamesystem.Instance.scenarioSettings.SetContinuousAttacksPaused(true);
                    break;
                case GameEventType.WinMission:
                    //TODO not implemented
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void TriggerEnd()
        {
            switch (type)
            {
                case GameEventType.AddResources:
                    break;
                case GameEventType.PauseContinuousAttacks:
                    Gamesystem.Instance.scenarioSettings.SetContinuousAttacksPaused(false);
                    break;
                case GameEventType.WinMission:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    public enum GameEventType
    {
        AddResources,
        PauseContinuousAttacks,
        WinMission
    }
}