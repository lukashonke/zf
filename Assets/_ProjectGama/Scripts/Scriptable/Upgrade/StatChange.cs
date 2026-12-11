using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Plugins.Gama.Tools;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Common
{
    [Serializable]
    public class StatChange
    {
        [ValueDropdown("GetUpgradableFields")]
        public CustomSerializedFieldInfo field;

        [TableColumnWidth(70, false)][HideLabel]
        public SetType setType;

        [TableColumnWidth(150, false)]
        public string value;

        private FieldInfo targetField => field;

        private IEnumerable GetUpgradableFields()
        {
            var values = new List<ValueDropdownItem>();

            var flags = BindingFlags.Public | BindingFlags.Instance;

            var types = typeof(Entity).Assembly.GetTypes()
                //.Where(x => !x.IsAbstract)
                .Where(x => !x.IsGenericTypeDefinition)
                .Where(x => typeof(Entity).IsAssignableFrom(x) || x == typeof(UpgradableConstants));

            foreach (var type in types)
            {
                foreach (var field in type.GetFields(flags).Where(field => field.GetCustomAttribute<UpgradableAttribute>() != null))
                {
                    values.Add(new ValueDropdownItem($"{type.Name}/{field.FriendlyName()}", new CustomSerializedFieldInfo(field)));
                }
            }

            return values;
        }

        public void Apply(Entity entity)
        {
            object target = entity;
            
            if (targetField.DeclaringType == typeof(UpgradableConstants))
            {
                target = Gamesystem.Instance.upgradableConstants;
            }
            
            var currentValue = targetField.GetValue(target);
            if (currentValue is int intValue)
            {
                switch (setType)
                {
                    case SetType.Set:
                        targetField.SetValue(target, int.Parse(value));    
                        break;
                    case SetType.Add:
                        targetField.SetValue(target, intValue + int.Parse(value));    
                        break;
                    case SetType.Multiply:
                        targetField.SetValue(target, intValue * int.Parse(value));    
                        break;
                }
            }
            else if (currentValue is float floatValue)
            {
                switch (setType)
                {
                    case SetType.Set:
                        targetField.SetValue(target, float.Parse(value, CultureInfo.InvariantCulture));    
                        break;
                    case SetType.Add:
                        targetField.SetValue(target, floatValue + float.Parse(value, CultureInfo.InvariantCulture));    
                        break;
                    case SetType.Multiply:
                        targetField.SetValue(target, floatValue * float.Parse(value, CultureInfo.InvariantCulture));    
                        break;
                }
            }
            else if (currentValue is bool boolValue)
            {
                switch (setType)
                {
                    case SetType.Set:
                        targetField.SetValue(target, bool.Parse(value));    
                        break;
                    case SetType.Add:
                        throw new Exception("Bool cannot be added");    
                        break;
                    case SetType.Multiply:
                        throw new Exception("Bool cannot be multiplied");    
                        break;
                }
            }
            else if (currentValue is long longValue)
            {
                switch (setType)
                {
                    case SetType.Set:
                        targetField.SetValue(target, long.Parse(value));    
                        break;
                    case SetType.Add:
                        targetField.SetValue(target, longValue + long.Parse(value));    
                        break;
                    case SetType.Multiply:
                        targetField.SetValue(target, longValue * long.Parse(value));    
                        break;
                }
            }
            else if (currentValue is double doubleValue)
            {
                switch (setType)
                {
                    case SetType.Set:
                        targetField.SetValue(target, double.Parse(value, CultureInfo.InvariantCulture));    
                        break;
                    case SetType.Add:
                        targetField.SetValue(target, doubleValue + double.Parse(value, CultureInfo.InvariantCulture));    
                        break;
                    case SetType.Multiply:
                        targetField.SetValue(target, doubleValue * double.Parse(value, CultureInfo.InvariantCulture));    
                        break;
                }
            }
        }
    }

    /// <summary>How a stat change combines its value with the current one.</summary>
    public enum SetType
    {
        Set,
        Add,
        Multiply
    }
}
