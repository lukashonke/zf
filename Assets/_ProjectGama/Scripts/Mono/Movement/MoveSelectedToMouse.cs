using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using QFSW.QC;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Movement
{
    /// <summary>
    /// Script to move selected entites using right click to specified position.
    /// Allows holding mouse and dragging to create simple formations.
    /// </summary>
    public class MoveSelectedToMouse : MonoBehaviour
    {
        // Use this for initialization
        void Start()
        {
        }

        private bool isDragging = false;
        private Vector3 dragStart;
        private List<GameObject> placeholders;

        private Structure s;

        private Dictionary<KeyCode, QuickSelection> quickSelections = new Dictionary<KeyCode, QuickSelection>();

        public class QuickSelection
        {
            public KeyCode hotkey;
            public List<Character> selected;
        }

        // Update is called once per frame
        void Update()
        {
            /*var tilemap = Gamesystem.Instance.StructuresTilemap;
            var mousePos = tilemap.WorldToCell(Utils.GetMousePosition());

            if (s != null)
            {
                s.GetComponent<SpriteRenderer>().enabled = true;
            }

            s = TilemapUtils.GetStructureAtTile(Gamesystem.Instance.GridInformation, mousePos);

            if (s != null)
            {
                s.GetComponent<SpriteRenderer>().enabled = false;
            }*/

            bool consoleOpened = QuantumConsole.Instance.IsActive; 

            if (!consoleOpened)
            {
                if (Input.GetKeyDown(KeyCode.S))
                {
                    var selected = Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters();
                    if (selected.Count > 0)
                    {
                        foreach (Character character in selected)
                        {
                            character.StopMovement();
                        }
                    }
                }
            
                if (Input.GetKeyDown(KeyCode.H))
                {
                    var selected = Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters();
                    if (selected.Count > 0)
                    {
                        var soldiers = selected.OfType<Soldier>().ToList();
                        Soldier.OnHoldPosition(soldiers, soldiers.Any(s => s.soldierGuardingFocus != SoldierFocus.GuardCurrentPosition) ? 0 : 1);
                    }
                }
                
                if (Input.GetKey(KeyCode.LeftControl))
                {
                    KeyCode code = 0;

                    if (Input.GetKeyDown(KeyCode.Alpha1)) code = KeyCode.Alpha1;
                    else if (Input.GetKeyDown(KeyCode.Alpha2)) code = KeyCode.Alpha2;
                    else if (Input.GetKeyDown(KeyCode.Alpha3)) code = KeyCode.Alpha3;
                    else if (Input.GetKeyDown(KeyCode.Alpha4)) code = KeyCode.Alpha4;
                    else if (Input.GetKeyDown(KeyCode.Alpha5)) code = KeyCode.Alpha5;
                    else if (Input.GetKeyDown(KeyCode.Alpha6)) code = KeyCode.Alpha6;
                    else if (Input.GetKeyDown(KeyCode.Alpha7)) code = KeyCode.Alpha7;
                    else if (Input.GetKeyDown(KeyCode.Alpha8)) code = KeyCode.Alpha8;
                    else if (Input.GetKeyDown(KeyCode.Alpha9)) code = KeyCode.Alpha9;

                    if (code > 0)
                    {
                        var selected = Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters();
                        if (selected.Count == 0)
                        {
                            quickSelections.Remove(code);
                        }
                        else
                        {
                            quickSelections[code] = new QuickSelection() {hotkey = code, selected = selected};
                        }
                    }
                }
                else
                {
                    if (Input.GetKeyDown(KeyCode.Alpha1)) QuickSelect(KeyCode.Alpha1);
                    else if (Input.GetKeyDown(KeyCode.Alpha2)) QuickSelect(KeyCode.Alpha2);
                    else if (Input.GetKeyDown(KeyCode.Alpha3)) QuickSelect(KeyCode.Alpha3);
                    else if (Input.GetKeyDown(KeyCode.Alpha4)) QuickSelect(KeyCode.Alpha4);
                    else if (Input.GetKeyDown(KeyCode.Alpha5)) QuickSelect(KeyCode.Alpha5);
                    else if (Input.GetKeyDown(KeyCode.Alpha6)) QuickSelect(KeyCode.Alpha6);
                    else if (Input.GetKeyDown(KeyCode.Alpha7)) QuickSelect(KeyCode.Alpha7);
                    else if (Input.GetKeyDown(KeyCode.Alpha8)) QuickSelect(KeyCode.Alpha8);
                    else if (Input.GetKeyDown(KeyCode.Alpha9)) QuickSelect(KeyCode.Alpha9);
                }
            }

            bool handleSelection = true;

            if (Input.GetMouseButtonDown(1))
            {
                var selected = Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters();
                if (selected.Count > 0)
                {
                    foreach (Character character in selected)
                    {
                        if (character.OnRightClickWhileSelected())
                        {
                            handleSelection = false;
                        }
                    }
                }
                else
                {
                    var singleSelectedEntity = Gamesystem.Instance.GameobjectSelector.GetSingleSelectedEntity();
                    if (singleSelectedEntity != null)
                    {
                        if (singleSelectedEntity is Trap trap)
                        {
                            if (trap.OnRightClickWhileSelected())
                            {
                                handleSelection = false;
                            }                        
                        }
                    }
                }
                
            }
            else if (Input.GetMouseButtonDown(0))
            {
                var selected = Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters();
                if (selected.Count > 0)
                {
                    foreach (Character character in selected)
                    {
                        if (character.OnLeftClickWhileSelected())
                        {
                            handleSelection = false;
                        }
                    }
                }
            }

            if (!consoleOpened && Utils.IsAnyHotkeyButtonDown())
            {
                var selected = Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters();

                foreach (int hotKey in Utils.hotKeys)
                {
                    if (Input.GetKeyDown((KeyCode) hotKey))
                    {
                        foreach (Character character in selected)
                        {
                            if (character is Player player)
                            {
                                player.OnHotkeyDown((Hotkeys) hotKey);
                            }
                        }
                    }
                }
            }
            
            if (handleSelection)
            {
                Gamesystem.Instance.GameobjectSelector.Tick();
                
                if (Input.GetMouseButtonDown(0) ||Input.GetKeyDown(KeyCode.Escape))
                {
                    if (isDragging)
                    {
                        isDragging = false;
                        dragStart = Utils.GetMousePosition();

                        if (placeholders != null)
                        {
                            foreach (GameObject o in this.placeholders.ToArray())
                            {
                                Destroy(o);
                            }

                            this.placeholders = null;
                        }
                    }
                }
                else
                {
                    if (Input.GetMouseButtonDown(1) && Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters().Count > 0)
                    {
                        if (!Gamesystem.Instance.MapEditor.IsEnabled() && !Gamesystem.Instance.MouseOverUi())
                        {
                            dragStart = Utils.GetMousePosition();
                        }
                    }
                    else if (Input.GetMouseButtonUp(1))
                    {
                        if (isDragging) // create formation
                        {
                            SetDragDropPositions(Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters(), true);
                            isDragging = false;
                        }
                        else // single click order
                        {
                            var selected = Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters();

                            bool controllingZombies = Gamesystem.Instance.GameobjectSelector.isSelectingZombies;

                            // attack - zombies
                            if (controllingZombies)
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
                    else if (Input.GetMouseButton(1))
                    {
                        if (isDragging)
                        {
                            SetDragDropPositions(Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters(), false);
                        }
                        else
                        {
                            if (Utils.Dist2(dragStart, Utils.GetMousePosition()) > .5f)
                            {
                                isDragging = true;
                            }
                        }
                    }
                }    
            }
        }

        private void SetDragDropPositions(List<Character> selected, bool setMoveTarget)
        {
            if (selected.Count <= 1) return;

            var dragEnd = Utils.GetMousePosition();

            var direction = Utils.GetDirectionVector(dragEnd, dragStart);
            var dist = direction.magnitude;
            var directionNormalized = direction.normalized;

            var rotateTarget = Vector2.Perpendicular(dragEnd - dragStart).normalized;
            var rotateTargetVector3 = new Vector3(rotateTarget.x, rotateTarget.y, 0);

            if (setMoveTarget)
            {
                foreach (GameObject o in this.placeholders.ToArray())
                {
                    Destroy(o);
                }

                this.placeholders = null;
            }
            else
            {
                //Quaternion.LookRotation(GetPosition() - idleRotationTarget.Value.target.Value, Vector3.forward)

                if(this.placeholders == null)
                    this.placeholders = selected.Select(s => Utils.CreatePlaceholder(s.gameObject, Quaternion.LookRotation(this.transform.position - (this.transform.position + rotateTargetVector3), Vector3.forward))).ToList();
            }

            const float minStep = 0.65f;
            var step = Mathf.Max(minStep, dist / (selected.Count-1));

            List<Vector3> targets = null;

            if (setMoveTarget)
            {
                targets = new List<Vector3>();
            }

            for (int i = 0; i < selected.Count; i++)
            {
                var pos = dragStart + directionNormalized * step * i;

                if (setMoveTarget)
                {
                    targets.Add(pos);
                }
                else
                {
                    placeholders[i].transform.position = pos;
                }
            }

            if (setMoveTarget)
            {
                selected = selected.OrderBy(c => c.GetEntityId()).ToList();
                
                var firstSelectedPos = selected[0].GetPosition();

                if (Utils.Dist2(firstSelectedPos, targets[0]) >
                    Utils.Dist2(firstSelectedPos, targets[targets.Count - 1]))
                {
                    selected.Reverse();
                }

                for (int i = 0; i < selected.Count; i++)
                {
                    var entity = selected[i];

                    //var entityPos = entity.GetPosition();
                    //var closestTarget = targets.OrderBy(t => Utils.Dist2(entityPos, t)).First();
                    //targets.Remove(closestTarget);
                    var closestTarget = targets[i];                    

                    entity.SetMoveTarget(() => closestTarget, true, null, null, false, false, true, () => new IdleRotationTarget()
                    {
                        target = closestTarget + rotateTargetVector3,
                        resetOnceRotated = true
                    }, MovementPathType.PlayerOrder);
                }
            }
            
        }
        
        private void QuickSelect(KeyCode code)
        {
            if (quickSelections.TryGetValue(code, out var quickSelection))
            {
                Gamesystem.Instance.GameobjectSelector.QuickSelect(quickSelection.selected);
            }
        }

        private void SetMoveTargets(List<Character> selected, Vector3 destination)
        {
            bool canPlayMoveSound = true;

            Player playSoundFrom = null;
            
            selected = selected.Where(ch =>
            {
                if (ch is Player p)
                {
                    return p.CanBeControlledByPlayer();
                }

                return true;
            }).OrderBy(c => c.GetEntityId()).ToList();

            foreach (Character character in selected.ToArray())
            {
                if (character is Player player)
                {
                    if (player.OnGoToOrder(destination)) // kontextovy prikaz - napr klik na skladku = vyloz zombika, pokud mas
                    {
                        selected.Remove(character);

                        playSoundFrom = player;
                        continue;
                    }
                }
            }

            if (playSoundFrom != null)
            {
                playSoundFrom.PlayOrderSound();
                canPlayMoveSound = false;
            }

            Vector2 separation = new Vector2(.6f, .6f);

            int rows = Mathf.CeilToInt(Mathf.Sqrt(selected.Count));

            //TODO seradit podle vzdalenosti
            //TODO prikaz zabit nefunguje moc spolehlive + prikaz na pohyb ho musi zrusit

            List<Vector3> targets = new List<Vector3>();

            for (int i = 0; i < selected.Count; i++)
            {
                var row = i % rows;
                var column = i / rows;

                var target = destination + new Vector3(separation.x * column, -separation.y * row, 0);

                var point = AstarPath.active.GetNearest(target);
                target = point.position;

                targets.Add(target);

                /*if (!PathUtilities.IsPathPossible(AstarPath.active.GetNearest(entity.GetPosition()).node, AstarPath.active.GetNearest(target).node))
                {
                }*/
            }

            for (int i = 0; i < selected.Count; i++)
            {
                var entity = selected[i];

                var entityPos = entity.GetPosition();

                //var closestTarget = targets.OrderBy(t => Utils.Dist2(entityPos, t)).First();
                var closestTarget = targets[i];
                //targets.Remove(closestTarget);

                entity.SetMoveTarget(() => closestTarget, true, forceThisPathUntilComplete: true, pathType: MovementPathType.PlayerOrder);
            }

            if (canPlayMoveSound)
            {
                MasterAudio.PlaySoundAndForget(Gamesystem.References.moveToSoundEffect);
            }
        }
    }
}
