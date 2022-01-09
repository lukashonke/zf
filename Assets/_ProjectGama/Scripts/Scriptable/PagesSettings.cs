using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Util;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Pages Settings", menuName = "Gama/Configuration/Pages Settings")]
    public class PagesSettings : SerializedScriptableObject
    {
        public List<CodexSection> sections = new List<CodexSection>();

        public void Initialize()
        {
            var codexGo = Gamesystem.Instance.MapEditor.codexWindow;

            var codexPanel = codexGo.GetChildByNameRecursively("CodexPageContent");
            
            var pagePanel = codexPanel.GetChildByNameRecursively("PageContentPanel");
            
            var leftMenu = codexPanel.GetChildByNameRecursively("LeftMenu");

            var topMenu = codexPanel.GetChildByNameRecursively("TopMenu");
            GameObject topMenuItemGo = null;
            var trs = new List<Transform>();
            foreach (Transform transform in topMenu.transform) trs.Add(transform);
            foreach (Transform transform in trs)
            {
                if (transform.gameObject.name.StartsWith("Template_"))
                {
                    topMenuItemGo = transform.gameObject;
                    topMenuItemGo.SetActive(false);
                    continue;
                }
                DestroyImmediate(transform.gameObject);
            }
            
            foreach (var section in sections)
            {
                var item = Instantiate(topMenuItemGo, Vector3.zero, Quaternion.identity, topMenu.transform);
                item.SetActive(true);
                item.name = item.name.Substring("Template_".Length);

                if (section.icon != null)
                {
                    item.transform.Find("Icon").GetComponent<Image>().enabled = true;
                    item.transform.Find("Icon").GetComponent<Image>().sprite = section.icon;
                }
                else
                {
                    item.transform.Find("Icon").GetComponent<Image>().enabled = false;
                }

                item.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = section.title;
                item.GetComponent<Button>().onClick.RemoveAllListeners();
                item.GetComponent<Button>().onClick.AddListener(() =>
                {
                    section.Render(leftMenu, pagePanel);
                    section.subSections.First().page.Render(null, pagePanel);
                });
            }
            
            sections.First().Render(leftMenu, pagePanel);

            sections.First().subSections.First().page.Render(null, pagePanel);
        }
    }

    [Serializable]
    public class CodexSection
    {
        public Sprite icon;
        public string title;
        
        public List<CodexSubSection> subSections = new List<CodexSubSection>();

        public void Render(GameObject panel, GameObject pagePanel)
        {
            GameObject leftMenuItemGo = null;
            var trs = new List<Transform>();
            foreach (Transform transform in panel.transform) trs.Add(transform);
            foreach (Transform transform in trs)
            {
                if (transform.gameObject.name.StartsWith("Template_"))
                {
                    leftMenuItemGo = transform.gameObject;
                    leftMenuItemGo.SetActive(false);
                    continue;
                }
                Object.DestroyImmediate(transform.gameObject);
            }
            
            foreach (var section in subSections)
            {
                var item = Object.Instantiate(leftMenuItemGo, Vector3.zero, Quaternion.identity, panel.transform);
                item.SetActive(true);
                item.name = item.name.Substring("Template_".Length);

                if (section.icon != null)
                {
                    item.transform.Find("Icon").GetComponent<Image>().enabled = true;
                    item.transform.Find("Icon").GetComponent<Image>().sprite = section.icon;
                }
                else
                {
                    item.transform.Find("Icon").GetComponent<Image>().enabled = false;
                }

                item.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = section.title;
                item.GetComponent<Button>().onClick.RemoveAllListeners();
                item.GetComponent<Button>().onClick.AddListener(() =>
                {
                    section.page.Render(null, pagePanel);
                });
            }
        }
    }
    
    [Serializable]
    public class CodexSubSection
    {
        public Sprite icon;
        public string title;

        public Page page;
    }

    [Serializable]
    public class PageTextSection : IPageSection
    {
        public int baseSize = 20;

        public Color color = Color.white;
        
        [TextArea(minLines: 10, maxLines: 30)]
        public string text;
        
        public string TemplateName => "PageText";
        
        public void Render(GameObject go)
        {
            go.GetComponent<TextMeshProUGUI>().text = text;
        }
    }
    
    public interface IPageSection
    {
        public string TemplateName { get; }

        public void Render(GameObject go);
    }
}
