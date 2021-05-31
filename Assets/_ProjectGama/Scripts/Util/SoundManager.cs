using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util
{
    public interface IHaveTransform
    {
        Transform Transform { get; set; }
    }

    public class SoundManager
    {
        private struct SoundDefaults
        {
            public const float VolumePercentage = 1f;
            public const float DelaySoundTime = 0f;
            public const string VariationName = null;
        }

        /// <summary>
        /// This method allows you play a sound from audio group in location of MasterAudio Prefab
        /// </summary>
        public static bool PlaySound(string sound)
        {
            if (string.IsNullOrEmpty(sound)) return false;
            return MasterAudio.PlaySoundAndForget(sound);
        }

        /// <summary>
        /// This method allows you play a sound in Audio Group from a specific position of Transform. 
        /// </summary>
        public static bool PlaySoundAtTransform(string sound, Transform transform)
        {
            if (string.IsNullOrEmpty(sound)) return false;
            return playSoundAtTransform(sound, transform);
        }

        /// <summary>
        /// This method allows you play a sound in Audio Group from a specific position of entity. 
        /// </summary>
        public static bool PlaySoundAtEntityTransform(string sound, IHaveTransform entity)
        {
            if (string.IsNullOrEmpty(sound)) return false;
            return playSoundAtTransform(sound, entity.Transform);
        }

        /// <summary>
        /// This method allows you play a sound in Audio Group from a specific Vector 3 position. 
        /// </summary>
        public static bool PlaySoundAtVector(string sound, Vector3 sourcePositionVector)
        {
            if (string.IsNullOrEmpty(sound)) return false;
            return playSoundAtVector(sound, sourcePositionVector);
        }

        /// <summary>
        /// This method allows you play a sound in Audio Group from a specific position of Transform with custom settings
        /// </summary>
        public static bool PlaySoundAtTransformWithSettings(string sound, Transform transform, float volume,
            float? pitch, float delay, string soundVariationName)
        {
            if (string.IsNullOrEmpty(sound)) return false;
            return playSoundAtTransform(sound, transform, volume, pitch, delay, soundVariationName);
        }

        /// <summary>
        /// This method allows you play a sound in Audio Group from a specific position of entity with custom settings
        /// </summary>
        public static bool PlaySoundAtEntityWithSettings(string sound, IHaveTransform entity, float volume,
            float? pitch, float delay, string soundVariationName)
        {
            if (string.IsNullOrEmpty(sound)) return false;
            return playSoundAtTransform(sound, entity.Transform, volume, pitch, delay, soundVariationName);
        }

        /// <summary>
        /// This method allows you play a sound in Audio Group from a specific Vector 3 position with custom settings
        /// </summary>
        public static bool PlaySoundAtVectorWithSettings(string sound, Vector3 vector, float volume,
            float? pitch, float delay, string soundVariationName)
        {
            if (string.IsNullOrEmpty(sound)) return false;
            return playSoundAtVector(sound, vector, volume, pitch, delay, soundVariationName);
        }

        #region Privates
        private static bool playSoundAtTransform(string sound, Transform sourcePositionTransform, float volumePercentage = SoundDefaults.VolumePercentage, float? pitch = null, float delay = SoundDefaults.DelaySoundTime, string variantion = SoundDefaults.VariationName)
        {
            return MasterAudio.PlaySound3DAtTransformAndForget(sound, sourcePositionTransform, volumePercentage, pitch, delay, variantion);
        }

        private static bool playSoundAtVector(string sound, Vector3 sourcePositionVector, float volumePercentage = SoundDefaults.VolumePercentage, float? pitch = null, float delay = SoundDefaults.DelaySoundTime, string variantion = SoundDefaults.VariationName)
        {
            return MasterAudio.PlaySound3DAtVector3AndForget(sound, sourcePositionVector, volumePercentage, pitch, delay, variantion);
        }
        #endregion
    }
}
 