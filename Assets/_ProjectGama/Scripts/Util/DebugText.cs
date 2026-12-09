using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Util
{
    /// <summary>
    /// helper class for showing debug messages in world coordinates
    /// </summary>
    public class DebugText
    {
        protected HashSet<DebugMessage> debugMessages = new HashSet<DebugMessage>();

        protected GameObject debugTextInfoGo;
        protected TextMeshPro debugTextInfo;
        protected Color debugTextColor = Color.white;

        private StringBuilder sb = new StringBuilder();

        public void Initialize(GameObject parent)
        {
            debugTextInfoGo = Object.Instantiate(Gamesystem.References.debugTextInfo, parent.transform.position, Quaternion.identity);
            debugTextInfo = debugTextInfoGo.GetComponent<TextMeshPro>();
        }


        public void Update(GameObject parent)
        {
            sb.Clear();

            bool deleteAny = false;
            foreach (var message in debugMessages.OrderBy(m => m.time))
            {
                if (message.since < Time.time)
                {
                    if (message.until > Time.time)
                    {
                        sb.AppendLine($"{message.source}: {message.text} [{message.time:n2}]");
                    }
                    else
                    {
                        deleteAny = true;
                    }
                }
            }

            if(deleteAny) debugMessages = System.Linq.Enumerable.ToHashSet(debugMessages.Where(m => m.until > Time.time));

            debugTextInfoGo.transform.position = parent.transform.position;
            debugTextInfo.text = sb.ToString();
            debugTextInfo.color = debugTextColor;
        }

        public void DebugState(string source, string state, float minDuration=1f, Color? color=null, float since=0)
        {
            if (source == null || state == null)
            {
                return;
            }

            var msg = new DebugMessage()
            {
                source = source,
                text = state,
                since = since,
                until = Time.time + minDuration,
                time = Time.time
            };

            if (debugMessages.Contains(msg))
            {
                debugMessages.Remove(msg);
            }

            debugMessages.Add(msg);

            this.debugTextColor = color ?? DebugConstants.info;
        }

        public void Delete()
        {
            Object.Destroy(this.debugTextInfoGo);
        }

        public class DebugMessage : IEquatable<DebugMessage>
        {
            public string source;
            public string text;
            public float until;
            public float since;
            public float time;

            public bool Equals(DebugMessage other)
            {
                if (ReferenceEquals(null, other)) return false;
                if (ReferenceEquals(this, other)) return true;
                return source == other.source && text == other.text;
            }

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj)) return false;
                if (ReferenceEquals(this, obj)) return true;
                if (obj.GetType() != this.GetType()) return false;
                return Equals((DebugMessage) obj);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return (source.GetHashCode() * 397) ^ text.GetHashCode();
                }
            }
        }
    }
}
