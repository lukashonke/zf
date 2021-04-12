using System;
using System.Collections.Generic;
using System.IO;
using SawceGames.DesignVariables.Filters;
using SawceGames.DesignVariables.Interface;
using SawceGames.DesignVariables.SavedSearches;
using SawceGames.DesignVariables.Util;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Serialization;
using UnityEditor;
using UnityEngine;

//To-do save preferences.
//To-do save (serialize) cache of fields (to prevent slow scanning in large projects).

namespace SawceGames.DesignVariables
{
    internal struct DelayedAction
    {
        public DesignVariableField Field { get; set; }
        public Action Action { get; set; }
    }

    internal struct PropertyBag
    {
        public string PropertyClass { get; set; }
        public PropertyTree PropertyTree { get; set; }
    }

    public class DesignVariablesWindow : OdinEditorWindow, IHasCustomMenu
    {
        private readonly VariablesListing variablesListing = new VariablesListing();

        private readonly DesignVariablesScanner designVariablesScanner = new DesignVariablesScanner();
        
        private readonly List<FilterSettings> savedSearches = new List<FilterSettings>();
        
        private GuiTextField filterField;

        private GuiToggleField caseSensitiveField;

        private GuiToggleField filterWithDesignTagsField;

        private GuiToggleField filterPropertyNamesField;

        private bool hidePrefabs;
        private bool hideScriptableObjects;

        private GUIStyle topBarStyle;

        private GUIStyle savedSearchStyle;
        private GUIStyle savedButtonStyle;
        private GUIStyle savedTrashButtonStyle;
        private GUIContent clearButtonContent;

        private ButtonTab savedSearchBar;
        
        private FilterSettings currentFilterSettings;

        private static readonly List<DelayedAction> Actions = new List<DelayedAction>();
        
        private static Color Light =>  EditorGUIUtility.isProSkin ? 
            new Color(0.3f, 0.3f, 0.3f) :
            new Color(0.7f, 0.7f, 0.7f);
        
        
        private static Color Selected =>  EditorGUIUtility.isProSkin ? 
            new Color(0.36f, 0.36f, 0.36f) :
            new Color(0.76f, 0.76f, 0.76f);
        
        private static Color Pressed =>  EditorGUIUtility.isProSkin ? 
            new Color(0.45f, 0.45f, 0.45f) :
            new Color(0.85f, 0.85f, 0.85f);
        
        #region WINDOW MENU

        private readonly GUIContent hidePrefabsItem = new GUIContent("Hide Prefabs");
        private readonly GUIContent hideScriptableObjectsItem = new GUIContent("Hide ScriptableObjects");
        private readonly GUIContent listAllItem = new GUIContent("List Variables");
        private readonly GUIContent clearAllItem = new GUIContent("Clear all");

        public void AddItemsToMenu(GenericMenu menu)
        {
            menu.AddItem(listAllItem, false, BuildDesignVariableReferencesList);
            menu.AddItem(clearAllItem, false, Clear);

            menu.AddItem(hidePrefabsItem, hidePrefabs, TogglePrefabVisibility);
            menu.AddItem(hideScriptableObjectsItem, hideScriptableObjects, ToggleScriptableObjectsVisibility);
        }

        #endregion

        private void ToggleScriptableObjectsVisibility()
        {
            hideScriptableObjects = !hideScriptableObjects;
            BuildDesignVariableReferencesList();
        }

        private void TogglePrefabVisibility()
        {
            hidePrefabs = !hidePrefabs;
            BuildDesignVariableReferencesList();
        }

        [MenuItem("Window/Design Variables")]
        private static void OpenWindow()
        {
            GetWindow<DesignVariablesWindow>().Show();
        }

        /// <summary>
        /// Builds the window style configuration.
        /// Can be called multiple times, will run only once.
        /// </summary>
        private void MakeStyles()
        {
            if (topBarStyle != null &&
                savedSearchStyle != null &&
                savedTrashButtonStyle != null &&
                savedButtonStyle != null) return;
            
            topBarStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(5, 5, 6, 5),
                stretchWidth = true
            };

            savedSearchStyle = new GUIStyle(GUI.skin.box)
            {
                normal = {background = GuiUtil.MakeTex(1, 1, Light)},
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 4, 2, 2),
                stretchWidth = false
            };
            
            savedTrashButtonStyle = new GUIStyle(EditorStyles.toolbarButton)
            {
                padding = new RectOffset(1, 1, 1, 1),
                stretchWidth = false
            };

            savedButtonStyle = new GUIStyle(EditorStyles.toolbarButton)
            {
                normal =
                {
                    background = GuiUtil.MakeTex(1, 1, Light)
                },
                hover =
                {
                    background = GuiUtil.MakeTex(1, 1, Selected)
                },
                active =
                {
                    background = GuiUtil.MakeTex(1, 1, Pressed)
                }
            };

            clearButtonContent = EditorGUIUtility.IconContent("TreeEditor.Trash");
            clearButtonContent.tooltip = "Clear current search and filters";
        }

        private void PrepareWindowTitle()
        {
            // Loads an icon from an image stored at the specified path
            Texture icon = AssetDatabase
                .LoadAssetAtPath<Texture>("Assets/Plugins/SawceGames/DesignVariables/Editor/unity_dv_logo.png");

            // Create the instance of GUIContent to assign to the window. Gives the title "RBSettings" and the icon
            GUIContent windowTitle = new GUIContent("DVariables", icon);
            titleContent = windowTitle;
        }

        #region  Assembly Reload

        private void OnBeforeAssemblyReload()
        {
            filterField.Clear();
        }

        private void OnAfterAssemblyReload()
        {
            filterField.Clear();
            EditorApplication.delayCall += BuildDesignVariableReferencesList;
        }

        #endregion

        #region Setup

        protected override void Initialize()
        {
            caseSensitiveField = new GuiToggleField("Case Sensitive")
            {
                onValueChanged = _ => RefreshListing()
            };
            
            filterWithDesignTagsField = new GuiToggleField("Search Design Tags")
            {
                value = true,
                onValueChanged = val =>
                {
                    if (val)
                    {
                        variablesListing.AddFilter(new TagsFilter());
                    }
                    else
                    {
                        variablesListing.RemoveFilter<TagsFilter>();
                    }
                    
                    RefreshListing();
                }
            };
            
            filterPropertyNamesField = new GuiToggleField("Filter members")
            {
                onValueChanged = _ => RefreshListing()
            };
            
            filterField = new GuiTextField("Search:")
            {
                onValueChanged = _ => RefreshListing()
            };
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            if (variablesListing != null)
            {
                variablesListing.Clear();
                FilterSetup.Prepare(variablesListing);
            }
            
            LoadSavedSearches();
            
            AssemblyReloadEvents.afterAssemblyReload += OnAfterAssemblyReload;
            AssemblyReloadEvents.beforeAssemblyReload += OnBeforeAssemblyReload;
            EditorApplication.projectChanged += OnAfterAssemblyReload;
            BuildDesignVariableReferencesList();

            PrepareWindowTitle();
            
            EditorApplication.update += Update;
        }
        
        private void OnDisable()
        {
            AssemblyReloadEvents.afterAssemblyReload -= OnAfterAssemblyReload;
            EditorApplication.projectChanged -= OnAfterAssemblyReload;
            AssemblyReloadEvents.beforeAssemblyReload -= OnBeforeAssemblyReload;

            SaveSavedSearches();
            
            variablesListing.RemoveFilters();
        }

        #endregion

        #region Delayed Scheduler

        /// <summary>
        /// Schedules an action to be executed after a time in the editor.
        /// Used to prevent saving prefabs too often.
        /// </summary>
        /// <param name="action"></param>
        internal static void ScheduleAction(DelayedAction action)
        {
            if(!Actions.Contains(action)) Actions.Add(action);
        }
        
        private void Update()
        {
            for (int i = Actions.Count; i > 0; i--)
            {
                DelayedAction action = Actions[i-1];

                //If it is time to run the action, run it
                if (!(Time.realtimeSinceStartup > action.Field.nextTimeToSavePrefab)) continue;
                action.Action();
                //remove the action after executing it
                Actions.Remove(action);
                action.Field.updateAction = null;
            }
        }
        
        #endregion

        /// <summary>
        /// Calls the variables scanner to find every project asset that has a design variable field.
        /// After building the variable listing is refreshed with the new data.
        /// </summary>
        private void BuildDesignVariableReferencesList()
        {
            designVariablesScanner.BuildDesignVariableReferencesList(hidePrefabs, hideScriptableObjects);
            RefreshListing();
        }
        
        /// <summary>
        /// Refreshes the variable listing filters.
        /// </summary>
        private void RefreshListing()
        {
            var fields = designVariablesScanner.Fields.Values;
            variablesListing.SetFieldsFiltered(fields, filterField.value, filterPropertyNamesField.value, caseSensitiveField.value);
            
            currentFilterSettings = new FilterSettings
            {
                filterString = filterField.value,
                caseSensitive = caseSensitiveField.value,
                filterPropertyNames = filterPropertyNamesField.value,
                filterWithDesignTags = filterWithDesignTagsField.value
            };
        }

        [OnInspectorGUI]
        private void Draw()
        {
            MakeStyles();

            if (savedSearchBar == null)
            {
                savedSearchBar = new ButtonTab(Repaint,null, savedButtonStyle, savedTrashButtonStyle, savedSearchStyle);
                RebuildSavedSearchBar();
            }
            
            //TOP BAR: Draw filter/search UI
            DrawTopBar();

            //Draw fields
            variablesListing.Draw(position);
        }

        private void DrawTopBar()
        {
            using (new GUILayout.HorizontalScope(topBarStyle))
            {
                //Main filter
                filterField.Draw();

                if (GUILayout.Button(clearButtonContent, GUILayout.ExpandWidth(false)))
                {
                    filterField.Clear();
                    caseSensitiveField.value = false;
                    filterWithDesignTagsField.value = true;
                    filterPropertyNamesField.value = false;
                    RefreshListing();
                    GUI.FocusControl(null);
                }
            
                //Case sensitive
                caseSensitiveField.Draw(GUILayout.ExpandWidth(false));

                //Filter with design tags
                filterWithDesignTagsField.Draw(GUILayout.ExpandWidth(false));

                //Filter members
                filterPropertyNamesField.Draw(GUILayout.ExpandWidth(false));

                //Save search button
                GUI.enabled = !savedSearches.Contains(currentFilterSettings) &&
                              !string.IsNullOrEmpty(filterField.value) &&
                              variablesListing.VisibleFields > 0;
            
                if (GUILayout.Button("Save", GUILayout.ExpandWidth(false)))
                {
                    savedSearches.Add(currentFilterSettings);
                    SaveSavedSearches();
                    RebuildSavedSearchBar();
                }

                GUI.enabled = true;
            }

            //Draw saved searches
            savedSearchBar.Draw();
        }

        private void RebuildSavedSearchBar()
        {
            savedSearchBar.ClearButtons();
            for (var index = savedSearches.Count - 1; index >= 0; index--)
            {
                var savedSearch = savedSearches[index];

                var tooltip = $"{savedSearch.filterString} - " +
                              $"{(savedSearch.caseSensitive ? "case sensitive" : "case insensitive")}, " +
                              $"{(savedSearch.filterWithDesignTags ? "filter tags" : "ignore tags")}" +
                              $"{(savedSearch.filterPropertyNames ? ", filter property names" : "")}";
                
                savedSearchBar.AddButton(new RemovableActionButton(savedSearch.AsCaption(), tooltip, () =>
                {
                    //Load Settings
                    filterField.value = savedSearch.filterString;
                    caseSensitiveField.value = savedSearch.caseSensitive;
                    filterWithDesignTagsField.value = savedSearch.filterWithDesignTags;
                    filterPropertyNamesField.value = savedSearch.filterPropertyNames;
                    RefreshListing();
                }, () =>
                {
                    if (!EditorUtility.DisplayDialog("Remove Search", "Remove Saved Search?", "yes", "cancel")) return;
                    savedSearches.Remove(savedSearch);
                    SaveSavedSearches();
                    RebuildSavedSearchBar();
                }));
            }
        }
        
        private void Clear()
        {
            variablesListing.Clear();
            designVariablesScanner.Fields.Clear();
        }

        private void SaveSavedSearches()
        {
            if (!Directory.Exists("DesignVariables"))
            {
                Directory.CreateDirectory("DesignVariables");
            }
            
            byte[] bytes = SerializationUtility.SerializeValue(savedSearches, DataFormat.Binary);
            File.WriteAllBytes("DesignVariables/SavedSearches.bin", bytes);
        }

        private void LoadSavedSearches()
        {
            if (!Directory.Exists("DesignVariables"))
            {
                return;
            }

            if (!File.Exists("DesignVariables/SavedSearches.bin"))
            {
                return;
            }
            
            byte[] bytes = File.ReadAllBytes("DesignVariables/SavedSearches.bin");
            savedSearches.Clear();
            savedSearches.AddRange(
                SerializationUtility.DeserializeValue<List<FilterSettings>>(bytes, DataFormat.Binary));
        }
    }
}