using System.Collections.Generic;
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
                        SetMoveTargets(selected, Utils.GetMousePosition());
                    }
                }
            }
        }

        private void SetMoveTargets(List<Character> selected, Vector3 destination)
        {
            Vector2 separation = new Vector2(.6f, .6f);

            int rows = Mathf.CeilToInt(Mathf.Sqrt(selected.Count));

            for (int i = 0; i < selected.Count; i++)
            {
                var entity = selected[i];

                var row = i % rows;
                var column = i / rows;

                var target = destination + new Vector3(separation.x * column, -separation.y * row, 0);
                var point = AstarPath.active.GetNearest(target);
                target = point.position;

                /*if (!PathUtilities.IsPathPossible(AstarPath.active.GetNearest(entity.GetPosition()).node, AstarPath.active.GetNearest(target).node))
                {
                }*/

                entity.SetMoveTarget(() => target, true);
            }
        }
    }
}
