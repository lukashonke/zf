using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// What attacks a level when, where and with what: Content/levels/&lt;scene&gt;/waves.json (see docs/content.md).
    /// Spawn points stay in the scene (ScenarioSettings.monsterSpawnPoints) and are named here.
    /// </summary>
    [Serializable]
    public class LevelWavesDef
    {
        /// <summary>Scripted waves on the scenario clock, which stops while a wave is alive.</summary>
        public List<ScenarioAttackWave> waves = new List<ScenarioAttackWave>();

        /// <summary>Spawn-per-minute windows on the scenario clock.</summary>
        public List<ScenarioContinuousAttacks> continuousAttacks = new List<ScenarioContinuousAttacks>();

        /// <summary>Spawn-per-minute settings for the whole level, from its start; their curves run on Time.time.</summary>
        public ContinousAttackSettings backgroundAttacks = new ContinousAttackSettings();

        /// <summary>Waves on the game clock (TimeManager): once or repeated, by time or activity points, or templates for the attacks panel.</summary>
        public List<AttackWave> timedWaves = new List<AttackWave>();
    }

    /// <summary>
    /// The enemies continuous attacks of one monster class spawn, one picked at random per spawn:
    /// an entry of Content/continuous-attacks.json.
    /// </summary>
    [Serializable]
    public class ContinuousAttackEnemiesDef
    {
        public ContinousAttacksEnemyClass monsterClass;

        [PrefabId] public List<string> enemies = new List<string>();
    }

    /// <summary>
    /// An AnimationCurve as its keys and wrap modes:
    /// { "keys": [{ "time": 0, "value": 8, "inTangent": 0.01, "outTangent": 0.01 }], "preWrapMode": "Loop" }.
    /// Weights are written only for weighted keys; wrap modes only when they differ from a new curve's.
    /// </summary>
    public class AnimationCurveConverter : JsonConverter<AnimationCurve>
    {
        public override void WriteJson(JsonWriter writer, AnimationCurve value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }
            var fresh = new AnimationCurve();
            writer.WriteStartObject();
            writer.WritePropertyName("keys");
            writer.WriteStartArray();
            foreach (var k in value.keys)
            {
                writer.WriteStartObject();
                Write(writer, "time", k.time);
                Write(writer, "value", k.value);
                Write(writer, "inTangent", k.inTangent);
                Write(writer, "outTangent", k.outTangent);
                if (k.weightedMode != WeightedMode.None)
                {
                    Write(writer, "inWeight", k.inWeight);
                    Write(writer, "outWeight", k.outWeight);
                    writer.WritePropertyName("weightedMode");
                    writer.WriteValue(k.weightedMode.ToString());
                }
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
            if (value.preWrapMode != fresh.preWrapMode)
            {
                writer.WritePropertyName("preWrapMode");
                writer.WriteValue(value.preWrapMode.ToString());
            }
            if (value.postWrapMode != fresh.postWrapMode)
            {
                writer.WritePropertyName("postWrapMode");
                writer.WriteValue(value.postWrapMode.ToString());
            }
            writer.WriteEndObject();
        }

        private static void Write(JsonWriter writer, string name, float value)
        {
            writer.WritePropertyName(name);
            writer.WriteRawValue(value.ToString("R", CultureInfo.InvariantCulture));
        }

        private static readonly HashSet<string> KeyFields = new HashSet<string> { "time", "value", "inTangent", "outTangent", "inWeight", "outWeight", "weightedMode" };

        public override AnimationCurve ReadJson(JsonReader reader, Type objectType, AnimationCurve existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var o = JObject.Load(reader);
            var curve = new AnimationCurve();
            foreach (var p in o.Properties())
            {
                switch (p.Name)
                {
                    case "keys":
                        var keys = new List<Keyframe>();
                        foreach (var k in (JArray) p.Value)
                        {
                            var unknown = ((JObject) k).Properties().FirstOrDefault(f => !KeyFields.Contains(f.Name));
                            if (unknown != null) throw new JsonSerializationException($"{unknown.Path}: unknown curve key field \"{unknown.Name}\".");
                            var key = new Keyframe(F(k, "time"), F(k, "value"), F(k, "inTangent"), F(k, "outTangent"));
                            if (k["weightedMode"] != null)
                            {
                                key.weightedMode = Enum<WeightedMode>(k["weightedMode"]);
                                key.inWeight = F(k, "inWeight");
                                key.outWeight = F(k, "outWeight");
                            }
                            keys.Add(key);
                        }
                        curve.keys = keys.ToArray();
                        break;
                    case "preWrapMode":
                        curve.preWrapMode = Enum<WrapMode>(p.Value);
                        break;
                    case "postWrapMode":
                        curve.postWrapMode = Enum<WrapMode>(p.Value);
                        break;
                    default:
                        throw new JsonSerializationException($"{p.Path}: unknown curve field \"{p.Name}\"; a curve has keys, preWrapMode and postWrapMode.");
                }
            }
            return curve;
        }

        private static float F(JToken key, string name) => key[name] == null ? 0 : key[name].Value<float>();

        private static T Enum<T>(JToken token) where T : struct
        {
            var name = token.Value<string>();
            if (!System.Enum.TryParse<T>(name, false, out var value) || value.ToString() != name)
                throw new JsonSerializationException($"{token.Path}: \"{name}\" is not a {typeof(T).Name}. Valid: {string.Join(", ", System.Enum.GetNames(typeof(T)))}.");
            return value;
        }
    }
}
