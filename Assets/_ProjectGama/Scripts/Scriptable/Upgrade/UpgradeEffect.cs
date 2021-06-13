using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using ParadoxNotion;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    [Serializable]
    public abstract class UpgradeEffect
    {
        public abstract void Apply(Entity e);
    }

    [Serializable]
    public class AmmoEffectUpgradeEffect : UpgradeEffect
    {
        public BaseAmmoEffect ammoEffect;

        public override void Apply(Entity e)
        {
            if (e is Character ch)
            {
                ch.selectedAmmoEffect = ammoEffect;
            }
        }
    }

    [Serializable]
    public class PrefabReferenceUpgradeEffect : UpgradeEffect
    {
        [ValueDropdown("GetUpgradableFields")]
        public CustomSerializedFieldInfo field;

        [TableColumnWidth(240, false)][AssetsOnly]
        public GameObject value;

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
                foreach (var field in type.GetFields(flags).Where(field => field.GetCustomAttribute<UpgradableReferenceAttribute>() != null))
                {
                    values.Add(new ValueDropdownItem($"{type.Name}/{field.FriendlyName()}", new CustomSerializedFieldInfo(field)));
                }
            }

            return values;
        }

        public override void Apply(Entity e)
        {
            targetField.SetValue(e, value);
        }
    }
}
