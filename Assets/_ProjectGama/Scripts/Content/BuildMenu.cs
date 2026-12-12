using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// A reference from one build menu item to another (a trap's placeWallBelowItem, a room's encloseWith) is written
    /// as the referenced item's prefab id. Reading gives a stub that holds only the id; ContentDatabase replaces it
    /// with the first item of that id in the menu.
    /// </summary>
    public class BuildMenuItemIdConverter : JsonConverter<BuildMenuItem>
    {
        public override void WriteJson(JsonWriter writer, BuildMenuItem value, JsonSerializer serializer) =>
            writer.WriteValue(value.id);

        public override BuildMenuItem ReadJson(JsonReader reader, Type objectType, BuildMenuItem existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            if (!(reader.Value is string id) || id.Length == 0)
                throw new JsonSerializationException($"\"{reader.Value}\" is not the id of a build menu item.");
            return new BuildMenuItem { id = id };
        }
    }
}
