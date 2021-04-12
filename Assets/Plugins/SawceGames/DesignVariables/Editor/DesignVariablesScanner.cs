using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SawceGames.DesignVariables
{
    public class DesignVariablesScanner
    {
        public Dictionary<string, DesignVariableField> Fields { get; } = new Dictionary<string, DesignVariableField>();

        private void Clear()
        {
            Fields.Clear();
        }

        /// <summary>
        /// Builds the list of all prefabs and scriptable objects with design variables.
        /// </summary>
        public void BuildDesignVariableReferencesList(bool hidePrefabs, bool hideScriptableObjects)
        {
            Fields.Clear();

            Dictionary<Type, List<MemberInfo>> classesWithDesignVariables = new Dictionary<Type, List<MemberInfo>>();

            Dictionary<MemberInfo, DesignVariable> memberInfoDesignVariableMap = new Dictionary<MemberInfo, DesignVariable>();
            
            //Debug.Log("Design Variables:");
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (Type type in assembly.GetTypes())
                {
                    //Skip invalid types
                    if (!type.IsSubclassOf(typeof(MonoBehaviour)) &&
                        !type.IsSubclassOf(typeof(ScriptableObject))) continue;

                    //Check all fields for annotated values
                    foreach (FieldInfo field in type.GetFields(
                        BindingFlags.Public |
                        BindingFlags.NonPublic |
                        BindingFlags.Instance))
                    {
                        //Save all fields if class is annotated
                        if (!type.IsDefined(typeof(DesignVariable), true))
                        {
                            //Check if the field is annotated
                            if (!Attribute.IsDefined(field, typeof(DesignVariable), true)) continue;
                        }

                        //Debug.Log(type.FullName+" "+field.Name);
                        //Create the list if it doesn't have it
                        if (!classesWithDesignVariables.ContainsKey(type))
                        {
                            classesWithDesignVariables[type] = new List<MemberInfo>();
                        }

                        //Only add the field once to that list
                        if (classesWithDesignVariables[type].Contains(field)) continue;
                        
                        //Add the field
                        classesWithDesignVariables[type].Add(field);
                            
                        //Map the field design variable attribute to process later
                        
                        //Get from field or from class
                        var designVariable = (DesignVariable)Attribute.GetCustomAttribute(field, typeof(DesignVariable)) 
                                             ??
                                             (DesignVariable)Attribute.GetCustomAttribute(type, typeof(DesignVariable));
                        
                        //If the field doesn't define this, the class does
                        memberInfoDesignVariableMap[field] = designVariable;
                    }
                }
            }

            //Find all prefabs and ScriptableObjects with the type
            foreach (KeyValuePair<Type, List<MemberInfo>> entry in classesWithDesignVariables)
            {
                Type type = entry.Key;
                List<MemberInfo> members = entry.Value;

                // >>> Scan Prefabs
                if (!hidePrefabs)
                {
                    FindAllPrefabsWithType(type, members, memberInfoDesignVariableMap);
                }

                // >>> Scan Scriptable Objects
                if (hideScriptableObjects) continue;

                //Only scriptable objects
                if(!type.IsSubclassOf(typeof(ScriptableObject))) continue;
                
                IEnumerable<ScriptableObject> scriptableObjects = FindAllScriptableInstancesFromType(type);
                foreach (ScriptableObject obj in scriptableObjects)
                {
                    string path = AssetDatabase.GetAssetPath(obj);

                    string objectName = obj.name;
                    string pathObjectName = Path.GetFileNameWithoutExtension(path);
                    
                    //Debug.Log(path);
                    //Debug.Log(Path.GetFileNameWithoutExtension(path));
                    //Debug.Log($"Scriptable: {obj.name} {Path.GetFileNameWithoutExtension(path)}");
                    
                    //Is nested
                    bool isNested = objectName != pathObjectName;
                    
                    //If the object is a nested scriptable, change the path to a special path
                    string nestedSpecialPath = isNested ? $">{objectName}" : string.Empty;
                    
                    RegisterDesignVariableField(
                        path+nestedSpecialPath,
                        null, 
                        obj, 
                        members,
                        memberInfoDesignVariableMap,
                        isNested ? pathObjectName : "");
                }
            }
        }

        private static IEnumerable<ScriptableObject> FindAllScriptableInstancesFromType(Type type) 
        {
            //Old method. Unity doesnt provide the correct GUID for nested assets. damn.
            //string[] guids = AssetDatabase.FindAssets("t:" + type.Name);

            Object[] objects = Resources.FindObjectsOfTypeAll(type);
            
            //Debug.Log($"{"t:" + type.Name} {string.Join(", ", objects.Select(o => o.name))}");
            
            /*return guids
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(path => (ScriptableObject) AssetDatabase.LoadAssetAtPath(path, type))
                .ToList();*/

            return objects.Select(obj => obj as ScriptableObject);
        }
        
        private void RegisterDesignVariableField(
            string path,
            GameObject prefab,
            Object parentInstance,
            IEnumerable<MemberInfo> members,
            Dictionary<MemberInfo, DesignVariable> memberInfoDesignVariableMap,
            string mainAsset = "")
        {
            DesignVariableField dvf;
            
            if (Fields.ContainsKey(path))
            {
                //Debug.Log($"Got DVF for: {parentInstance.name} {path}");
                //Get the already setup DVF
                dvf = Fields[path];

                //Check if we are updating the same asset
                if((dvf.prefab == null && prefab == null) || dvf.prefab.name != prefab.name) return;
                
                dvf.mainAsset = mainAsset;
                dvf.parentInstance = parentInstance;
                dvf.prefab = prefab;
            }
            else
            {
                //Debug.Log($"Created DVF for: {parentInstance.name} {path}");
                //Create a new DVF
                dvf = new DesignVariableField
                {
                    isScriptableObject = parentInstance.GetType().IsSubclassOf(typeof(ScriptableObject)),
                    mainAsset = mainAsset,
                    parentInstance = parentInstance,
                    assetType = parentInstance == null
                        ? PrefabAssetType.MissingAsset
                        : PrefabUtility.GetPrefabAssetType(parentInstance),
                    prefab = prefab
                };
            }

            dvf.Setup(members, memberInfoDesignVariableMap);
            Fields[path] = dvf;
        }
        
        private void FindAllPrefabsWithType(Type type, 
            IReadOnlyCollection<MemberInfo> membersToRegister,
            Dictionary<MemberInfo, DesignVariable> memberInfoDesignVariableMap)
        {
            //Only MonoBehaviours are components
            if (!type.IsSubclassOf(typeof(MonoBehaviour))) return;

            string[] guids = AssetDatabase.FindAssets("t:Prefab");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Object[] toCheck = AssetDatabase.LoadAllAssetsAtPath(path);

                //Check single object
                foreach (Object obj in toCheck)
                {
                    GameObject go = obj as GameObject;
                    if (go == null)
                    {
                        continue;
                    }
                    
                    Component comp = go.GetComponent(type);
                    if (comp != null)
                    {
                        //Debug.Log($"Found prefab: {go.name} with parent instance {go.GetComponent(type).name}");
                        RegisterDesignVariableField(
                            path,
                            go, 
                            go.GetComponent(type), 
                            membersToRegister, 
                            memberInfoDesignVariableMap);
                    }
                    else
                    {
                        Component[] comps = go.GetComponentsInChildren(type);
                        
                        if (comps.Length <= 0) continue;
                        
                        //Debug.Log("null component Found prefab: " + go.name);
                        RegisterDesignVariableField(
                            path,
                            go, 
                            go.GetComponent(type),
                            membersToRegister,
                            memberInfoDesignVariableMap);
                    }
                }
            }
        }
    }
}