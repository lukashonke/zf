using System.Collections.Generic;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Page", menuName = "Gama/Pages/Page")]
    public class Page : SerializedScriptableObject
    {
        public string header;

        public List<IPageSection> sections = new List<IPageSection>();

        public void Render(TextMeshProUGUI header, GameObject content)
        {
            if (header != null)
            {
                header.text = this.header;
            }

            var children = new List<Transform>();
            var templates = new Dictionary<string, GameObject>();
            foreach (Transform ch in content.transform)
            {
                if (ch.name.StartsWith("Template_"))
                {
                    templates.Add(ch.name.Substring("Template_".Length), ch.gameObject);
                    ch.gameObject.SetActive(false);
                }
                else
                {
                    children.Add(ch);
                }
            }

            foreach (Transform child in children)
            {
                DestroyImmediate(child.gameObject);
            }

            foreach (var section in sections)
            {
                var template = templates[section.TemplateName];
                var instantiated = Instantiate(template, Vector3.zero, Quaternion.identity, content.transform);
                instantiated.name = "item";

                instantiated.SetActive(true);
                
                section.Render(instantiated);
            }
            
            
        }
    }
}