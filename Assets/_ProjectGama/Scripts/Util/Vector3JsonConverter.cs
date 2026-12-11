using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util
{
    /// <summary>
    /// Writes a Vector3 (or Vector3?) as {"x": .., "y": .., "z": ..}. Newtonsoft knows nothing of Unity types and would
    /// serialize a Vector3 like a class, properties included; its "normalized" property is again an equal Vector3, so
    /// saving any entity with a Vector3 field (Soldier.guardTarget, Door.openDirection) failed with a reference loop.
    /// </summary>
    public class Vector3JsonConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(Vector3) || objectType == typeof(Vector3?);

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }
            var v = (Vector3) value;
            writer.WriteStartObject();
            writer.WritePropertyName("x");
            writer.WriteValue(v.x);
            writer.WritePropertyName("y");
            writer.WriteValue(v.y);
            writer.WritePropertyName("z");
            writer.WriteValue(v.z);
            writer.WriteEndObject();
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                if (objectType == typeof(Vector3?)) return null;
                throw new JsonSerializationException("A Vector3 cannot be null.");
            }
            if (reader.TokenType != JsonToken.StartObject)
                throw new JsonSerializationException($"Expected an object with x, y, z for a Vector3, got {reader.TokenType}.");
            var v = Vector3.zero;
            while (reader.Read() && reader.TokenType == JsonToken.PropertyName)
            {
                var name = (string) reader.Value;
                reader.Read();
                switch (name)
                {
                    case "x": v.x = Convert.ToSingle(reader.Value, System.Globalization.CultureInfo.InvariantCulture); break;
                    case "y": v.y = Convert.ToSingle(reader.Value, System.Globalization.CultureInfo.InvariantCulture); break;
                    case "z": v.z = Convert.ToSingle(reader.Value, System.Globalization.CultureInfo.InvariantCulture); break;
                    default: reader.Skip(); break; // "$type" from TypeNameHandling
                }
            }
            return v;
        }
    }
}
