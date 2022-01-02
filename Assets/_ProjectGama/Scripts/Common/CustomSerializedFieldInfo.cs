using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Standard_Assets.Gama;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Common
{
    public interface ISerializedReflectedInfo : UnityEngine.ISerializationCallbackReceiver
    {
        MemberInfo AsMemberInfo();
        string AsString();
    }
    
    [Serializable]
    public class CustomSerializedFieldInfo : ISerializedReflectedInfo
    {
        [SerializeField]
        private string _baseInfo;

        [NonSerialized]
        private FieldInfo _field;

        [NonSerialized]
        private Type _type;

        void ISerializationCallbackReceiver.OnBeforeSerialize() {
            if ( _field != null ) {
                _baseInfo = string.Format("{0}|{1}", _field.RTReflectedOrDeclaredType().FullName, _field.Name);
            }
        }

        void ISerializationCallbackReceiver.OnAfterDeserialize() {
            if ( _baseInfo == null ) {
                return;
            }
            var split = _baseInfo.Split('|');
            var type = ReflectionTools.GetType(split[0], true);
            if ( type == null ) {
                _field = null;
                return;
            }

            this._type = type;
            var name = split[1];
            _field = type.RTGetField(name);
        }

        public CustomSerializedFieldInfo() { }
        public CustomSerializedFieldInfo(FieldInfo info) {
            _field = info;
        }

        public MemberInfo AsMemberInfo() { return _field; }
        public string AsString() { return _baseInfo != null ? _baseInfo.Replace("|", ".") : "None"; }

        public override string ToString()
        {
            return $"{_field.FriendlyName()}";
        }

        //operator
        public static implicit operator FieldInfo(CustomSerializedFieldInfo value) {
            return value != null ? value._field : null;
        }
    }
}
