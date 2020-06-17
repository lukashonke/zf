using System.Linq;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using Pathfinding;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scenes.Scripts.Mono.Movement
{
    public class MoveSelectedToMouse : MonoBehaviour
    {
        // Use this for initialization
        void Start()
        {
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetMouseButtonDown(1) && Gamesystem.Instance.GameobjectSelector.GetSelected().Count > 0)
            {
                if (!Gamesystem.Instance.MapEditor.IsEnabled() && !Gamesystem.Instance.MouseOverUi())
                {
                    var selected = Gamesystem.Instance.GameobjectSelector.GetSelected();

                    bool attack = Gamesystem.Instance.GameobjectSelector.isSelectingZombies;

                    // attack
                    if (attack)
                    {
                        var worldPoint = Utils.GetMousePosition();
                        var colliders = Physics2D.OverlapCircleAll(worldPoint, .5f);

                        foreach (var character in selected)
                        {
                            foreach (Collider2D collider1 in colliders)
                            {
                                var entity = collider1.gameObject.GetEntity();

                                if (entity != null && !entity.IsFriendly(character))
                                {
                                    character.AddAggression(entity, 10, 10);
                                    Gamesystem.Instance.GamespaceCanvas.AddMessage(character.GetPosition(), "Attaaaack!", 1f);
                                }
                            }
                        }
                    }
                    else // move
                    {
                        foreach (var character in selected)
                        {
                            character.SetMoveTarget(() => Utils.GenerateRandomPositionAround(Utils.GetMousePosition(), 0.2f, 0.1f), true);
                        }
                    }
                }
            }
        }

        private void Callback(Path p)
        {
            
        }
    }
}
