using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// The JSON dialect of the files in Content/ (see docs/content.md). It reads and writes the same fields Unity's
    /// serializer would, so a plain [Serializable] class means the same thing in an asset and in a content file.
    /// </summary>
    public static class ContentJson
    {
        public static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new UnityFieldsContractResolver(),
            TypeNameHandling = TypeNameHandling.Auto,
            SerializationBinder = new ShortTypeNameBinder(),
            MetadataPropertyHandling = MetadataPropertyHandling.ReadAhead,
            MissingMemberHandling = MissingMemberHandling.Error,
            NullValueHandling = NullValueHandling.Ignore,
            ReferenceLoopHandling = ReferenceLoopHandling.Error,
            Formatting = Formatting.Indented,
            Converters =
            {
                new StringEnumConverter { AllowIntegerValues = false },
                new FloatConverter(),
                new UnityAssetConverter(),
                new StatFieldConverter(),
                new GameTypeConverter(),
                new ItemCostsConverter(),
                new AnimationCurveConverter(),
                new Util.HashSetJsonConverter(), // IL2CPP cannot fill a HashSet through Newtonsoft's own path
            },
        };

        public static string Serialize<T>(T value) => JsonConvert.SerializeObject(value, typeof(T), Settings);

        private static readonly JsonLoadSettings NoDuplicateKeys = new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error };

        public static T Deserialize<T>(string json)
        {
            // Reading ahead for "$type" keeps only the last of two equal keys; parse once first to reject them.
            JToken.Parse(json, NoDuplicateKeys);
            return JsonConvert.DeserializeObject<T>(json, Settings);
        }
    }

    /// <summary>
    /// Unity's rules: public fields and [SerializeField] fields, never properties or [NonSerialized] fields.
    /// A field whose value equals what the class initializes it to is left out when writing, and a missing field keeps
    /// that initial value when reading. Empty strings and collections come back empty (not null).
    /// </summary>
    public class UnityFieldsContractResolver : DefaultContractResolver
    {
        protected override List<MemberInfo> GetSerializableMembers(Type objectType)
        {
            // Walk up to object, but stop at engine base classes of assets (ScriptableObject,
            // MonoBehaviour): their fields are bookkeeping, not content.
            var levels = new List<List<MemberInfo>>();
            for (var t = objectType; t != null && t != typeof(object); t = t.BaseType)
            {
                if (typeof(UnityEngine.Object).IsAssignableFrom(t) && t.Assembly != GameAssembly) break;
                levels.Add(t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                    .Where(f => !f.IsNotSerialized && !f.IsInitOnly && (f.IsPublic || f.GetCustomAttribute<SerializeField>() != null))
                    .Cast<MemberInfo>().ToList());
            }
            // Base class fields first, the order Unity's inspector uses.
            levels.Reverse();
            return levels.SelectMany(l => l).ToList();
        }

        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            var property = base.CreateProperty(member, memberSerialization);
            property.Readable = true;
            property.Writable = true;
            var field = (FieldInfo) member;
            if (field.GetCustomAttribute<PrefabIdAttribute>() != null) property.Converter = PrefabIdConverter.Instance;
            property.ShouldSerialize = o =>
            {
                var initial = InitialInstance(o.GetType());
                // A class that cannot be constructed without arguments: only empty values are left out.
                if (initial == null) return !IsEmpty(field.GetValue(o)) || !(field.FieldType == typeof(string) || IsCollection(field.FieldType));
                return !SameValue(field.GetValue(o), field.GetValue(initial));
            };
            return property;
        }

        private static readonly ConcurrentDictionary<Type, object> InitialInstances = new ConcurrentDictionary<Type, object>();

        /// <summary>A freshly constructed instance holding the class's field initializers, or null when there is no parameterless constructor.</summary>
        private static object InitialInstance(Type type) => InitialInstances.GetOrAdd(type, t =>
        {
            if (t.IsValueType) return Activator.CreateInstance(t);
            if (typeof(UnityEngine.Object).IsAssignableFrom(t) || t.IsAbstract) return null;
            var constructor = t.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
            try
            {
                return constructor?.Invoke(null);
            }
            catch (Exception)
            {
                return null;
            }
        });

        /// <summary>Equal as written: null, "" and empty collections are alike; anything else is compared by its JSON.</summary>
        private static bool SameValue(object value, object initial)
        {
            if (IsEmpty(value) || IsEmpty(initial)) return IsEmpty(value) && IsEmpty(initial);
            if (value.GetType() != initial.GetType()) return false;
            if (value is UnityEngine.Object) return (UnityEngine.Object) value == (UnityEngine.Object) initial;
            if (value is string || value.GetType().IsPrimitive || value.GetType().IsEnum) return value.Equals(initial);
            return JToken.DeepEquals(JToken.FromObject(value, Writer.Value), JToken.FromObject(initial, Writer.Value));
        }

        private static bool IsEmpty(object value) =>
            value == null || value is string s && s.Length == 0 || !(value is string) && value is IEnumerable e && !e.Cast<object>().Any();

        private static bool IsCollection(Type t) => typeof(ICollection).IsAssignableFrom(t) || IsGenericCollection(t);

        private static readonly Lazy<JsonSerializer> Writer = new Lazy<JsonSerializer>(() => JsonSerializer.Create(ContentJson.Settings));

        protected override JsonObjectContract CreateObjectContract(Type objectType)
        {
            var contract = base.CreateObjectContract(objectType);
            var fields = GetSerializableMembers(objectType).Cast<FieldInfo>().ToList();
            contract.OnDeserializedCallbacks.Add((o, _) => FillNulls(o, fields));
            return contract;
        }

        private static bool IsGenericCollection(Type t) =>
            t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICollection<>));

        /// <summary>Unity never leaves a string, list or [Serializable] class field null; code written against assets relies on that.</summary>
        private static void FillNulls(object o, List<FieldInfo> fields)
        {
            foreach (var f in fields)
            {
                if (f.GetValue(o) != null) continue;
                var t = f.FieldType;
                if (t == typeof(string)) f.SetValue(o, "");
                else if (t.IsArray) f.SetValue(o, Array.CreateInstance(t.GetElementType(), 0));
                else if (t.IsGenericType && (t.GetGenericTypeDefinition() == typeof(List<>) || t.GetGenericTypeDefinition() == typeof(HashSet<>) || t.GetGenericTypeDefinition() == typeof(Dictionary<,>)))
                    f.SetValue(o, Activator.CreateInstance(t));
            }
        }

        private static readonly Assembly GameAssembly = typeof(ContentJson).Assembly;
    }

    /// <summary>
    /// "$type" holds the bare class name. Only non-Unity classes of the game assembly can be named, and Newtonsoft
    /// also checks the class fits the declared field type.
    /// </summary>
    public class ShortTypeNameBinder : ISerializationBinder
    {
        private static readonly Lazy<Dictionary<string, Type>> TypesByName = new Lazy<Dictionary<string, Type>>(() =>
            typeof(ContentJson).Assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition && !typeof(UnityEngine.Object).IsAssignableFrom(t))
                .GroupBy(t => t.Name)
                .ToDictionary(g => g.Key, g => g.Count() == 1 ? g.First() : null));

        public Type BindToType(string assemblyName, string typeName)
        {
            if (!TypesByName.Value.TryGetValue(typeName, out var type))
                throw new JsonSerializationException($"Unknown \"$type\": \"{typeName}\".");
            if (type == null)
                throw new JsonSerializationException($"\"$type\": \"{typeName}\" is ambiguous: several classes have that name.");
            return type;
        }

        public void BindToName(Type serializedType, out string assemblyName, out string typeName)
        {
            if (TypesByName.Value.TryGetValue(serializedType.Name, out var type) && type == serializedType)
            {
                assemblyName = null;
                typeName = serializedType.Name;
                return;
            }
            throw new JsonSerializationException($"Class {serializedType.FullName} cannot be written as \"$type\": its name is not unique in the game assembly.");
        }
    }

    /// <summary>Writes floats as their shortest round-trip form (0.1, not 0.100000001490116).</summary>
    public class FloatConverter : JsonConverter<float>
    {
        public override void WriteJson(JsonWriter writer, float value, JsonSerializer serializer) =>
            writer.WriteRawValue(value.ToString("R", CultureInfo.InvariantCulture));

        public override float ReadJson(JsonReader reader, Type objectType, float existingValue, bool hasExistingValue, JsonSerializer serializer) =>
            Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
    }

    /// <summary>A Unity asset is written as its path under Assets/, with "#name" for a sub-asset such as a sprite in a sheet.</summary>
    public class UnityAssetConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => typeof(UnityEngine.Object).IsAssignableFrom(objectType);

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            // A reference to a deleted asset reads as a destroyed object; the game treated it as no asset.
            if ((UnityEngine.Object) value == null)
            {
                writer.WriteNull();
                return;
            }
            var path = ContentAssets.GetPath((UnityEngine.Object) value);
            if (path == null)
                throw new JsonSerializationException($"{value} is not an asset; only assets can be referenced from content.");
            writer.WriteValue(path);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            if (reader.TokenType != JsonToken.String)
                throw new JsonSerializationException($"Expected an asset path string for a {objectType.Name}.");
            return ContentAssets.Load((string) reader.Value, objectType);
        }
    }

    /// <summary>A stat change target is written as "Class.field", for example "Soldier.attackRange"; the field must be [Upgradable].</summary>
    public class StatFieldConverter : JsonConverter<CustomSerializedFieldInfo>
    {
        public override void WriteJson(JsonWriter writer, CustomSerializedFieldInfo value, JsonSerializer serializer)
        {
            var field = (FieldInfo) value;
            if (field == null) throw new JsonSerializationException("A stat change has no field.");
            writer.WriteValue($"{field.ReflectedType.Name}.{field.Name}");
        }

        public override CustomSerializedFieldInfo ReadJson(JsonReader reader, Type objectType, CustomSerializedFieldInfo existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var text = (string) reader.Value;
            var dot = text?.LastIndexOf('.') ?? -1;
            if (dot <= 0) throw new JsonSerializationException($"Stat field \"{text}\" must be written as \"Class.field\".");
            var typeName = text.Substring(0, dot);
            var fieldName = text.Substring(dot + 1);
            var type = typeof(ContentJson).Assembly.GetTypes().SingleOrDefault(t => t.Name == typeName);
            if (type == null) throw new JsonSerializationException($"Stat field \"{text}\": no class {typeName}.");
            var field = type.GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);
            if (field == null || field.GetCustomAttribute<UpgradableAttribute>() == null)
                throw new JsonSerializationException($"Stat field \"{text}\": {typeName} has no public [Upgradable] field {fieldName}.");
            return new CustomSerializedFieldInfo(field);
        }
    }
}

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// A [PrefabId] field: a string, or a list or set of strings, each the id of an entity prefab or a build menu item
    /// (EntityPrefabs.IsKnownId). An unknown id fails like an unknown enum name did, with its JSON path.
    /// </summary>
    public class PrefabIdConverter : JsonConverter
    {
        public static readonly PrefabIdConverter Instance = new PrefabIdConverter();

        public override bool CanConvert(Type objectType) =>
            objectType == typeof(string) || objectType == typeof(List<string>) || objectType == typeof(HashSet<string>);

        public override bool CanWrite => false;

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) => throw new NotSupportedException();

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            if (objectType == typeof(string)) return ReadId(reader);
            if (reader.TokenType != JsonToken.StartArray)
                throw Error(reader, "Expected a list of prefab ids.");
            var ids = new List<string>();
            while (reader.Read() && reader.TokenType != JsonToken.EndArray)
                if (reader.TokenType != JsonToken.Comment) ids.Add(ReadId(reader));
            return objectType == typeof(HashSet<string>) ? (object) new HashSet<string>(ids) : ids;
        }

        private static string ReadId(JsonReader reader)
        {
            if (reader.TokenType != JsonToken.String) throw Error(reader, $"Expected a prefab id string, not {reader.TokenType}.");
            var id = (string) reader.Value;
            if (id.Length > 0 && !EntityPrefabs.IsKnownId(id))
                throw Error(reader, $"\"{id}\" is not a prefab id: no entity prefab under {EntityPrefabs.Folder} and no build menu item has it.");
            return id;
        }

        // The same "Path '...', line n, position m." Newtonsoft adds to its own errors.
        private static JsonSerializationException Error(JsonReader reader, string message) =>
            new JsonSerializationException(reader is IJsonLineInfo line && line.HasLineInfo()
                ? $"{message} Path '{reader.Path}', line {line.LineNumber}, position {line.LinePosition}."
                : $"{message} Path '{reader.Path}'.");
    }

    /// <summary>A class of the game written as its bare name, for example "Wall"; the name must be unique in the game assembly.</summary>
    public class GameTypeConverter : JsonConverter<Type>
    {
        private static readonly Lazy<Dictionary<string, Type>> TypesByName = new Lazy<Dictionary<string, Type>>(() =>
            typeof(ContentJson).Assembly.GetTypes()
                .GroupBy(t => t.Name)
                .ToDictionary(g => g.Key, g => g.Count() == 1 ? g.First() : null));

        public override void WriteJson(JsonWriter writer, Type value, JsonSerializer serializer)
        {
            if (value.Assembly != typeof(ContentJson).Assembly || TypesByName.Value[value.Name] != value)
                throw new JsonSerializationException($"Class {value.FullName} cannot be written by name: it is not a uniquely named class of the game.");
            writer.WriteValue(value.Name);
        }

        public override Type ReadJson(JsonReader reader, Type objectType, Type existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var name = reader.Value as string;
            if (name == null || !TypesByName.Value.TryGetValue(name, out var type))
                throw new JsonSerializationException($"Unknown class \"{reader.Value}\".");
            if (type == null)
                throw new JsonSerializationException($"Class name \"{name}\" is ambiguous: several classes have that name.");
            return type;
        }
    }
}

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// A cost list (List&lt;ItemCost&gt; or ItemCost[]) written on one line as an object keyed by resource name, in list
    /// order: { "Money": 300, "Wood": 50 }. An unknown resource fails with its JSON path; ContentJson.Deserialize rejects
    /// a repeated one, like any repeated key.
    /// </summary>
    public class ItemCostsConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) =>
            objectType == typeof(List<Mono.Building.ItemCost>) || objectType == typeof(Mono.Building.ItemCost[]);

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            // One line per list: resource names are identifiers, so they need no escaping.
            var costs = ((IEnumerable<Mono.Building.ItemCost>) value).Select(c => $"\"{c.resource}\": {c.ammount.ToString(CultureInfo.InvariantCulture)}").ToList();
            writer.WriteRawValue(costs.Count == 0 ? "{}" : "{ " + string.Join(", ", costs) + " }");
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            if (reader.TokenType != JsonToken.StartObject)
                throw new JsonSerializationException($"{reader.Path}: a cost list must be an object of resource names and amounts, such as {{ \"Money\": 300 }}.");
            var costs = new List<Mono.Building.ItemCost>();
            while (ReadSkippingComments(reader) && reader.TokenType == JsonToken.PropertyName)
            {
                var name = (string) reader.Value;
                if (!Enum.TryParse<GameResource>(name, false, out var resource) || name != resource.ToString())
                    throw new JsonSerializationException($"{reader.Path}: \"{name}\" is not a resource. Valid: {string.Join(", ", Enum.GetNames(typeof(GameResource)))}.");
                if (!ReadSkippingComments(reader) || reader.TokenType != JsonToken.Integer)
                    throw new JsonSerializationException($"{reader.Path}: the amount of {name} must be a whole number.");
                costs.Add(new Mono.Building.ItemCost(resource, Convert.ToInt32(reader.Value, CultureInfo.InvariantCulture)));
            }
            return objectType.IsArray ? (object) costs.ToArray() : costs;
        }

        private static bool ReadSkippingComments(JsonReader reader)
        {
            while (reader.Read())
                if (reader.TokenType != JsonToken.Comment) return true;
            return false;
        }
    }
}
