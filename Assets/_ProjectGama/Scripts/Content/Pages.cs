using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Scriptable;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>A page of the encyclopedia or a popup page (mission intro, win, lose). Stored in Content/pages/&lt;id&gt;.json.</summary>
    [Serializable]
    public class PageDef
    {
        /// <summary>The file name without .json; not written into the file.</summary>
        [NonSerialized] public string id;

        public string header;

        /// <summary>Rendered top to bottom, each into a copy of the content panel's child named "Template_" + its TemplateName.</summary>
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
                Object.DestroyImmediate(child.gameObject);
            }

            foreach (var section in sections)
            {
                var template = templates[section.TemplateName];
                var instantiated = Object.Instantiate(template, Vector3.zero, Quaternion.identity, content.transform);
                instantiated.name = "item";

                instantiated.SetActive(true);

                section.Render(instantiated);
            }
        }

        public override string ToString() => id;
    }
}
