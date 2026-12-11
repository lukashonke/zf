using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.PrefabVariants;
using Assets._ProjectGama.Scripts.Scriptable.PrefabSpawners;
using Assets._ProjectGama.Scripts.Util;
using UnityEditor;
using UnityEngine;

namespace _ProjectGama.Scripts.Editor
{
    /// <summary>Places and deletes prefabs from the PrefabSpawner groups in Assets/_ProjectGama/PrefabSpawners by clicking in the Scene view.</summary>
    public class PrefabSpawnerWindow : EditorWindow
    {
        public static PrefabSpawnerWindow Current;

        private class Spawner
        {
            public Vector3 position;
            public Quaternion rotation = Quaternion.identity;
        }

        public GameObject worldObject;
        public float deleteRadius = 1f;

        private PrefabSpawner[] groups;
        private int groupIndex;
        private Vector2 scroll;

        private Spawner spawner = new Spawner();
        private EditorAction action = EditorAction.None;
        private Vector3 normal2d = new Vector3(0, 0, 1);
        [NonSerialized] public PrefabSpawnerItem item;
        [NonSerialized] public PrefabVariantItem variant;
        
        private int editorHash;
        private readonly string undoAction = "Instantiate Prefab";
        
        [MenuItem("Gama/Prefab Spawner...")]
        public static void ShowWindow()
        {
            if (Current != null)
            {
                Current.Close();
                Current = null;
            }
            
            var window = GetWindow<PrefabSpawnerWindow>();
            window.titleContent = new GUIContent("Prefab Spawner");
            window.Show();
            
            Current = window;
            Current.Initialize();
        }

        public void Initialize()
        {
            worldObject = GameObject.Find("World");
        }

        public void SelectPrefabVariant(PrefabVariantItem item)
        {
            if (item == this.variant)
            {
                this.variant = null;
            }
            else
            {
                if (item != null)
                {
                    this.variant = item;
                }
            }
        }

        public void SelectPrefab(PrefabSpawnerItem item)
        {
            if (item == this.item)
            {
                this.item = null;
                OnItemChange();
                HidePlaceholder();
                action = EditorAction.None;
            }
            else
            {
                if (item != null && item.prefab != null)
                {
                    this.item = item;
                    OnItemChange();
                    action = EditorAction.Spawn;
                }
            }
        }

        public void OnFocus()
        {
            SceneView.duringSceneGui -= SceneViewOnduringSceneGui;
            
            SceneView.duringSceneGui += SceneViewOnduringSceneGui;
            
            editorHash = GetHashCode();
        }

        public void OnDisable()
        {
            SceneView.duringSceneGui -= SceneViewOnduringSceneGui;
        }
        
        private void OnItemChange()
        {
            if (spawner != null)
            {
                if (item != null)
                {
                    spawner.rotation = Quaternion.Euler(0, 0, item.settings.defaultRotation);
                }
                else
                {
                    spawner.rotation = Quaternion.identity;
                }
            }
        }

        private void SceneViewOnduringSceneGui(SceneView view)
        {
            
            // Convert to world space
            Vector2 mousePosition = MouseHelper.Position;
            if (OutsideSceneView(view, mousePosition))
            {
                HidePlaceholder();
                return;
            }
            
            if (Event.current.keyCode == KeyCode.Escape)
            {
                item = null;
                variant = null;
                HidePlaceholder();
                action = EditorAction.None;
                Repaint();
            }
            
            if (Event.current.keyCode == KeyCode.D)
            {
                HidePlaceholder();
                action = EditorAction.Delete;
                Repaint();
                Event.current.Use();
            }
            
            if (Event.current.keyCode == KeyCode.S)
            {
                HidePlaceholder();
                action = EditorAction.Spawn;
                Repaint();
                Event.current.Use();
            }

            Vector3 offset = new Vector3((mousePosition.x - view.position.x) / view.position.width, ((view.position.height + view.position.y) - mousePosition.y) / view.position.height, 0);
            spawner.position = view.camera.ViewportToWorldPoint(offset);
            spawner.position.z = 0;

            if (action == EditorAction.Spawn)
            {
                DisplaySpawner();

                // Handle the spawner input
                HandleSpawnerInput();
            }
            else if (action == EditorAction.Delete)
            {
                HidePlaceholder();
                
                DisplayDeleter();
                
                HandleDeleterInput();
            }
        }

        private GameObject placeholder;
        private SpriteRenderer renderer;
        
        void DisplaySpawner()
        {
            if (item != null && item.prefab != null)
            {
                if (placeholder == null)
                {
                    var prefab = item.prefab;
                    placeholder = PrefabUtility.InstantiatePrefab(prefab.gameObject) as GameObject;
                    renderer = placeholder.GetComponent<SpriteRenderer>();
                    if (renderer != null)
                    {
                        renderer.color = new Color(renderer.color.r, renderer.color.g, renderer.color.b, 0.75f);
                    }
                }
                
                PlaceOrUpdatePrefab(placeholder, false);

                if (item.settings.snapToGrid == PrefabSpawnerItemPlacement.Grid || item.settings.snapToGrid == PrefabSpawnerItemPlacement.GridCenter)
                {
                    var intPosition = Gamesystem.Instance.StructuresTilemap.WorldToCell(spawner.position);
                    
                    var origColor = Handles.color;
                    Handles.color = new Color(0.5f, 1f, 0.5f, 0.5f);
            
                    Handles.DrawWireCube(TilemapUtils.TileCenter(intPosition, Gamesystem.Instance.StructuresTilemap), Vector3.one);

                    Handles.color = origColor;
                }
            }
            else
            {
                HidePlaceholder();
            }
        }
        
        private void HidePlaceholder()
        {
            if (placeholder != null)
            {
                DestroyImmediate(placeholder);
                placeholder = null;
            }
        }
        
        void DisplayDeleter()
        {
            var origColor = Handles.color;
            Handles.color = new Color(1f, 0.5f, 0.5f, 0.9f);
            
            Handles.DrawWireDisc(spawner.position, normal2d, deleteRadius, 0.1f);

            Handles.color = origColor;
        }

        private Vector3Int? lastMouseTile;

        private bool IsMouseDownOrMoved()
        {
            bool mouseDown = Event.current.type == EventType.MouseDown && Event.current.button == 0;
            bool mouseMoved = Event.current.type == EventType.MouseMove;
            bool mouseUp = Event.current.type == EventType.MouseUp && Event.current.button == 0;
            bool mouseDrag = Event.current.type == EventType.MouseDrag;
            
            if (mouseDown)
            {
                lastMouseTile = Gamesystem.Instance.StructuresTilemap.WorldToCell(spawner.position);
                return true;
            }

            if (mouseUp)
            {
                lastMouseTile = null;
                return false;
            }

            if (mouseDrag || mouseMoved)
            {
                //Debug.Log("moved, tile " + lastMouseTile);
                
                if (lastMouseTile == null) return false;

                var newTile = Gamesystem.Instance.StructuresTilemap.WorldToCell(spawner.position);
                if (newTile != lastMouseTile.Value)
                {
                    lastMouseTile = newTile;
                    return true;
                }
            }

            return false;
        }
        
        private void HandleDeleterInput()
        {
            if (Event.current.button == 0)
            {
                Selection.activeGameObject = null;
                
                if (Event.current.button == 0)
                {
                    if (IsMouseDownOrMoved())
                    {
                        var buffer = new Collider2D[1024];
                        var count = Utils.GetObjectsAtPosition(spawner.position, buffer, deleteRadius);
                        
                        for (int i = 0; i < count; i++)
                        {
                            var collider = buffer[i];
                            if (collider != null)
                            {
                                if (collider.gameObject.transform.root != null && collider.gameObject.transform.root.gameObject.name == "World")
                                {
                                    bool deleted = false;
                                    
                                    if (collider.gameObject.transform.parent != null)
                                    {
                                        var prefabVariant = collider.gameObject.transform.parent.gameObject.GetComponent<PrefabVariant>();
                                        if (prefabVariant != null)
                                        {
                                            Undo.DestroyObjectImmediate(prefabVariant.gameObject);
                                            deleted = true;
                                        }

                                        if (collider.gameObject.transform.parent.parent != null)
                                        {
                                            prefabVariant = collider.gameObject.transform.parent.parent.gameObject.GetComponent<PrefabVariant>();
                                            if (prefabVariant != null)
                                            {
                                                Undo.DestroyObjectImmediate(prefabVariant.gameObject);
                                                deleted = true;
                                            }
                                        }
                                    }

                                    if (!deleted)
                                    {
                                        var entity = collider.gameObject.GetEntityIncludeParent();

                                        if (entity != null)
                                        {
                                            if (entity.gameObject.transform.parent != worldObject.transform)
                                            {
                                                Undo.DestroyObjectImmediate(entity.gameObject.transform.parent.gameObject);
                                            }
                                            else
                                            {
                                                Undo.DestroyObjectImmediate(entity.gameObject);
                                            }
                                            //Undo.DestroyObjectImmediate(entity.gameObject);
                                        }
                                        else
                                        {
                                            if (collider.gameObject.transform.parent != worldObject.transform)
                                            {
                                                Undo.DestroyObjectImmediate(collider.gameObject.transform.parent.gameObject);
                                            }
                                            else
                                            {
                                                Undo.DestroyObjectImmediate(collider.gameObject);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        
            PreventDefaultUi();
        }

        private void PreventDefaultUi()
        {
            // Get tool control ID
            int controlID = GUIUtility.GetControlID(editorHash, FocusType.Passive);

            // This intercepts all input events
            if (Event.current.type == EventType.Layout)
            {
                HandleUtility.AddDefaultControl(controlID);
            }
        }
        
        private void HandleSpawnerInput()
        {
            if (Event.current.keyCode == KeyCode.E)
            {
                if (spawner != null && item != null && item.settings.enableRotation)
                {
                    spawner.rotation = Quaternion.Euler(spawner.rotation.eulerAngles.x, spawner.rotation.eulerAngles.y, spawner.rotation.eulerAngles.z + item.settings.rotationStep/2f);
                }
            }
            
            if (Event.current.keyCode == KeyCode.Q)
            {
                if (spawner != null && item != null && item.settings.enableRotation)
                {
                    spawner.rotation = Quaternion.Euler(spawner.rotation.eulerAngles.x, spawner.rotation.eulerAngles.y, spawner.rotation.eulerAngles.z - item.settings.rotationStep/2f);
                }
            }
            
            if (item != null)
            {
                if (IsMouseDownOrMoved())
                {
                    Selection.activeGameObject = null;
                    PlaceOrUpdatePrefab(null, true);
                }
            
                PreventDefaultUi();
            }
        }
        
        void PlaceOrUpdatePrefab(GameObject obj, bool createNewPrefab)
        {
            var position = new Vector3(spawner.position.x, spawner.position.y, 0);

            if (item.settings.snapToGrid == PrefabSpawnerItemPlacement.Grid || item.settings.snapToGrid == PrefabSpawnerItemPlacement.GridCenter)
            {
                var intPosition = Gamesystem.Instance.StructuresTilemap.WorldToCell(position);
                
                if (item.settings.snapToGrid.HasFlag(PrefabSpawnerItemPlacement.GridCenter))
                {
                    position = TilemapUtils.TileCenter(intPosition, Gamesystem.Instance.StructuresTilemap);
                }
                else
                {
                    position = intPosition;
                }
            }
            
            // Check if there are active prefabs to place

            if (createNewPrefab)
            {
                if (this.variant != null && this.variant.variant != null)
                {
                    var parent = variant.GetGoInScene();
                    //obj = PrefabUtility.InstantiatePrefab(variant.variant.gameObject) as GameObject; // spawn variant GO
                    //obj.name = obj.name + item.GetPrefabToSpawn().gameObject.name;
                    obj = PrefabUtility.InstantiatePrefab(item.GetPrefabToSpawn().gameObject, parent.transform) as GameObject; // spawn object GO under the variant
                }
                else
                {
                    obj = PrefabUtility.InstantiatePrefab(item.GetPrefabToSpawn().gameObject) as GameObject;    
                    obj.transform.parent = worldObject.transform;
                }
            }
            
            obj.transform.position = position;

            if (createNewPrefab)
            {
                var entity = obj.GetEntity();
                if (entity != null)
                {
                    if (!entity.EditorCheckCanExistHere(obj, placeholder))
                    {
                        DestroyImmediate(obj);
                        return;
                    }
                }
            }

            if (item.settings.enableRotation)
            {
                obj.transform.rotation = spawner.rotation;
            }
            else
            {
                obj.transform.rotation = Quaternion.Euler(0, 0, item.settings.defaultRotation);
            }

            if (createNewPrefab)
            {
                Undo.RegisterCreatedObjectUndo(obj, undoAction);
            }
        }
        
        bool OutsideSceneView(SceneView view, Vector2 position)
        {
            if (position.x < view.position.x || position.x > view.position.x + view.position.width)
            {
                return true;
            }

            if (position.y < view.position.y || position.y > view.position.y + view.position.height)
            {
                return true;
            }

            return false;
        }

        public void OnLostFocus()
        {
            
        }
        
        private void OnGUI()
        {
            action = (EditorAction) GUILayout.Toolbar((int) action, new[] { "None", "[S] Spawn", "[D] Delete" });
            worldObject = (GameObject) EditorGUILayout.ObjectField("World", worldObject, typeof(GameObject), true);
            deleteRadius = EditorGUILayout.Slider("Delete radius", deleteRadius, 0.1f, 4f);

            if (groups == null || groups.Any(g => g == null))
            {
                groups = AssetDatabase.FindAssets("t:" + nameof(PrefabSpawner), new[] { "Assets/_ProjectGama/PrefabSpawners" })
                    .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p)
                    .Select(AssetDatabase.LoadAssetAtPath<PrefabSpawner>).ToArray();
            }
            if (groups.Length == 0) return;
            groupIndex = Mathf.Clamp(EditorGUILayout.Popup("Group", groupIndex, groups.Select(g => g.name).ToArray()), 0, groups.Length - 1);
            var group = groups[groupIndex];

            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (var prefabItem in group.prefabs)
            {
                if (ItemButton(prefabItem.prefab, prefabItem.PrefabName, prefabItem == item)) SelectPrefab(prefabItem);
            }
            if (group.variants.Count > 0) EditorGUILayout.LabelField("Special variants", EditorStyles.boldLabel);
            foreach (var variantItem in group.variants)
            {
                if (variantItem.variant == null) continue;
                if (ItemButton(variantItem.variant.gameObject, variantItem.variant.name + "  " + variantItem.description, variantItem == variant)) SelectPrefabVariant(variantItem);
            }
            EditorGUILayout.EndScrollView();
        }

        private static bool ItemButton(GameObject prefab, string label, bool selected)
        {
            var color = GUI.backgroundColor;
            if (selected) GUI.backgroundColor = Color.green;
            var content = new GUIContent(label, prefab != null ? AssetPreview.GetAssetPreview(prefab) ?? AssetPreview.GetMiniThumbnail(prefab) : null);
            var clicked = GUILayout.Button(content, GUILayout.Height(48));
            GUI.backgroundColor = color;
            return clicked;
        }
    }

    public enum EditorAction
    {
        None,
        Spawn,
        Delete
    }
}