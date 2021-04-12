using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using UnityEditor;
using UnityEngine;

namespace SawceGames.DesignVariables
{
    public class DesignVariableField
    {
        public PrefabAssetType assetType;
        
        /// <summary>
        /// In case of a scriptable object nested inside another, this is filled with the parent
        /// scriptable object name.
        /// </summary>
        public string mainAsset;
        
        /// <summary>
        /// This is set to true if this field refers to a scriptable object.
        /// </summary>
        public bool isScriptableObject;

        /// <summary>
        /// Usually this is the prefab object.
        /// But this is used to refer to the asset location and not to the game object itself.
        /// </summary>
        public Object parentInstance;
        
        /// <summary>
        /// The prefab object reference.
        /// </summary>
        public GameObject prefab;

        /// <summary>
        /// Tags associated with this field to facilitate search.
        /// </summary>
        public readonly HashSet<string> tags = new HashSet<string>();
        
        /// <summary>
        /// The members that we display and update values of.
        /// </summary>
        public readonly List<MemberInfo> members = new List<MemberInfo>();

        internal readonly Dictionary<PropertyBag, List<InspectorProperty>> properties = 
            new Dictionary<PropertyBag, List<InspectorProperty>>();

        public bool isPrefab;
        
        private static bool alternating;

        /// <summary>
        /// To filter member drawing
        /// </summary>
        public string filter;

        internal string buttonIcon;

        internal string mainAssetText;
        
        internal float nextTimeToSavePrefab;
        internal DelayedAction? updateAction;

        /// <summary>
        /// Used to draw class names for each property listing.
        /// </summary>
        private string lastClass;

        public void Setup(IEnumerable<MemberInfo> newMembers, Dictionary<MemberInfo, DesignVariable> attributeMapping)
        {
            if (attributeMapping == null)
            {
                Debug.LogError("Null attribute mapping on field setup!");
                return;
            }
            
            IEnumerable<MemberInfo> membersList = ProcessTags(newMembers, attributeMapping).ToList();

            PropertyTree tree = PropertyTree.Create(parentInstance);

            PropertyBag currentPropertyBag = new PropertyBag();

            //Add all properties to draw
            if (tree == null) return;
            IEnumerable<MemberInfo> memberInfos = membersList;
            foreach (MemberInfo member in memberInfos)
            {
                string memberName = member.Name;
                string memberClass = member.DeclaringType?.Name;

                if (currentPropertyBag.PropertyClass != memberClass)
                {
                    currentPropertyBag = new PropertyBag()
                    {
                        PropertyClass = memberClass,
                        PropertyTree = tree
                    };
                }
                
                InspectorProperty property = tree.GetPropertyAtPrefabModificationPath(memberName) ?? 
                                             tree.GetPropertyAtUnityPath(memberName) ??
                                             tree.GetPropertyAtPath(memberName);
                if (property != null)
                {
                    if (!properties.ContainsKey(currentPropertyBag))
                    {
                        properties[currentPropertyBag] = new List<InspectorProperty>();
                    }
                    
                    properties[currentPropertyBag].Add(property);
                }
                else
                {
                    Debug.LogWarning(
                        $"Failed to find property for member: {memberName} in prefab: {parentInstance.name}");
                }
            }

            members.AddRange(memberInfos);
            
            tree.OnPropertyValueChanged += PropertyUpdated;
            
            //"PrefabNormal Icon"
            //Asset selection button
            bool isPrefabVariant = !isScriptableObject && assetType.Equals(PrefabAssetType.Variant);
            buttonIcon = isScriptableObject ? "ScriptableObject Icon" :
                (isPrefabVariant ? "PrefabVariant Icon" : "Prefab Icon");

            isPrefab = !isScriptableObject;
            
            //Main label
            mainAssetText = (string.IsNullOrEmpty(mainAsset) ? "" : " in " + mainAsset);
        }

        private IEnumerable<MemberInfo> ProcessTags(IEnumerable<MemberInfo> newMembers, IReadOnlyDictionary<MemberInfo, DesignVariable> attributeMapping)
        {
            tags.Clear();
            var membersList = newMembers.ToList();
            foreach (MemberInfo member in membersList.Where(attributeMapping.ContainsKey))
            {
                if (attributeMapping[member] == null)
                {
                    Debug.LogError($"Member {member.Name} from {member.DeclaringType?.Name} with design " +
                                   $"variable attribute was mapped to null design variable instance!");
                    continue;
                }

                if (attributeMapping[member].Tags == null) continue;

                tags.AddRange(attributeMapping[member].Tags);
            }

            return membersList;
        }

        private void PropertyUpdated(InspectorProperty property, int selectionIndex)
        {
            if (!prefab) return;

            //Fixes prefab handling but is retarded and slow
            if (updateAction == null)
            {
                nextTimeToSavePrefab = Time.realtimeSinceStartup;
                
                updateAction = new DelayedAction {Field = this, Action = SavePrefab};
                DesignVariablesWindow.ScheduleAction(updateAction.Value);
            }

            //Increase time to save
            nextTimeToSavePrefab = Time.realtimeSinceStartup + 0.25f;
        }

        private void SavePrefab()
        {
            if (!prefab) return;
            PrefabUtility.SavePrefabAsset(prefab);
        }
    }
}