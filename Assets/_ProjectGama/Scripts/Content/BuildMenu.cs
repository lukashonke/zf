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
            writer.WriteValue(value.id.ToString());

        public override BuildMenuItem ReadJson(JsonReader reader, Type objectType, BuildMenuItem existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var name = reader.Value as string;
            if (name == null || !Enum.IsDefined(typeof(PrefabIds), name))
                throw new JsonSerializationException($"\"{reader.Value}\" is not a PrefabIds name of a build menu item.");
            return new BuildMenuItem { id = (PrefabIds) Enum.Parse(typeof(PrefabIds), name) };
        }
    }
}
