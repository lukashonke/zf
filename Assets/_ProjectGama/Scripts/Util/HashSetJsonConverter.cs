using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Util
{
    /// <summary>
    /// Reads a HashSet from a JSON array, or from the {"$type": ..., "$values": [...]} object that TypeNameHandling writes.
    /// Newtonsoft would fill the set through its internal CollectionWrapper&lt;T&gt;, which it only creates by reflection,
    /// so IL2CPP never compiles it and players failed to read any HashSet. Writing is left to Newtonsoft, so the JSON
    /// format, and with it existing save files, stays the same.
    /// </summary>
    public class HashSetJsonConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType.IsGenericType && objectType.GetGenericTypeDefinition() == typeof(HashSet<>);

        public override bool CanWrite => false;

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => throw new NotSupportedException();

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var listType = typeof(List<>).MakeGenericType(objectType.GetGenericArguments()[0]);
            object items = null;
            if (reader.TokenType == JsonToken.StartObject)
            {
                while (reader.Read() && reader.TokenType == JsonToken.PropertyName)
                {
                    var name = (string) reader.Value;
                    reader.Read();
                    if (name == "$values") items = serializer.Deserialize(reader, listType);
                    else reader.Skip();
                }
                if (items == null) throw new JsonSerializationException($"Expected \"$values\" in the object for a {objectType.Name}.");
            }
            else
            {
                items = serializer.Deserialize(reader, listType);
            }
            return Activator.CreateInstance(objectType, items);
        }
    }
}
