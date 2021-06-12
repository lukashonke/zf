using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using ParadoxNotion;
using ParadoxNotion.Serialization;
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
                .Where(x => !x.IsAbstract)
                .Where(x => !x.IsGenericTypeDefinition)
                .Where(x => typeof(Entity).IsAssignableFrom(x));

            foreach (var type in types)
            {
                foreach (var field in type.GetFields(flags).Where(field => field.GetCustomAttribute<UpgradableAttribute>() != null))
                {
                    values.Add(new ValueDropdownItem($"{type.Name}/{field.FriendlyName()}", new CustomSerializedFieldInfo(field)));
                }
            }

            /*foreach (var field in type.GetFields(flags).Where(field => field.GetCustomAttribute<UpgradableAttribute>() != null))
            {
                values.Add(new ValueDropdownItem(field.FriendlyName(), new SerializedFieldInfo(field)));
            }*/

            return values;
        }

        public void Apply(Entity entity)
        {
            var currentValue = targetField.GetValue(entity);
            if (currentValue is int intValue)
            {
                switch (setType)
                {
                    case SetType.Set:
                        targetField.SetValue(entity, int.Parse(value));    
                        break;
                    case SetType.Add:
                        targetField.SetValue(entity, intValue + int.Parse(value));    
                        break;
                    case SetType.Multiply:
                        targetField.SetValue(entity, intValue * int.Parse(value));    
                        break;
                }
            }
            else if (currentValue is float floatValue)
            {
                switch (setType)
                {
                    case SetType.Set:
                        targetField.SetValue(entity, float.Parse(value));    
                        break;
                    case SetType.Add:
                        targetField.SetValue(entity, floatValue + float.Parse(value));    
                        break;
                    case SetType.Multiply:
                        targetField.SetValue(entity, floatValue * float.Parse(value));    
                        break;
                }
            }
            else if (currentValue is long longValue)
            {
                switch (setType)
                {
                    case SetType.Set:
                        targetField.SetValue(entity, long.Parse(value));    
                        break;
                    case SetType.Add:
                        targetField.SetValue(entity, longValue + long.Parse(value));    
                        break;
                    case SetType.Multiply:
                        targetField.SetValue(entity, longValue * long.Parse(value));    
                        break;
                }
            }
            else if (currentValue is double doubleValue)
            {
                switch (setType)
                {
                    case SetType.Set:
                        targetField.SetValue(entity, double.Parse(value));    
                        break;
                    case SetType.Add:
                        targetField.SetValue(entity, doubleValue + double.Parse(value));    
                        break;
                    case SetType.Multiply:
                        targetField.SetValue(entity, doubleValue * double.Parse(value));    
                        break;
                }
            }
        }
    }
}
