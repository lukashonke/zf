using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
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
                
                item.GetComponent<Image>().color = section.buttonColor;
                
                var btn = item.GetComponent<Button>();
                /*btn.colors = new ColorBlock()
                {
                    normalColor = section.buttonColor,
                    highlightedColor = Color.Lerp(section.buttonColor, section.selectedColor, 0.5f),
                    selectedColor = section.selectedColor,
                    pressedColor = section.selectedColor,
                    disabledColor = btn.colors.disabledColor,
                    colorMultiplier = btn.colors.colorMultiplier,
                    fadeDuration = btn.colors.fadeDuration,
                };*/
                
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() =>
                {
                    section.Render(leftMenu, pagePanel);
                    section.subSections.First().Page.Render(null, pagePanel);
                });
            }
            
            sections.First().Render(leftMenu, pagePanel);

            sections.First().subSections.First().Page.Render(null, pagePanel);
        }
    }

    [Serializable]
    public class CodexSection
    {
        public Sprite icon;
        public string title;

        public Color buttonColor;
        
        public List<CodexSubSection> subSections = new List<CodexSubSection>();

        public void Render(GameObject panel, GameObject pagePanel, bool setSelected = false)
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
                var btn = item.GetComponent<Button>();
                item.GetComponent<Image>().color = section.buttonColor;
                /*btn.colors = new ColorBlock()
                {
                    normalColor = section.buttonColor,
                    highlightedColor = Color.Lerp(section.buttonColor, section.selectedColor, 0.5f),
                    selectedColor = section.selectedColor,
                    pressedColor = section.selectedColor,
                    disabledColor = btn.colors.disabledColor,
                    colorMultiplier = btn.colors.colorMultiplier,
                    fadeDuration = btn.colors.fadeDuration,
                };*/
                
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() =>
                {
                    //TODO set subsection as selected
                    section.Page.Render(null, pagePanel);
                });
            }
        }
    }
    
    [Serializable]
    public class CodexSubSection
    {
        public Sprite icon;
        public string title;
        
        public Color buttonColor;

        /// <summary>Id of the page in Content/pages.</summary>
        public string pageId;

        public PageDef Page => ContentDatabase.GetPage(pageId);
    }
    
    [Serializable]
    public class Title : IPageSection
    {
        public int baseSize = 24;

        public Color color = Color.white;
        
        [TextArea(minLines: 5, maxLines: 5)]
        public string text;
        
        public string TemplateName => "Title";
        
        public void Render(GameObject go)
        {
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.color = color;
            tmp.fontSize = baseSize;
        }
    }
    
    [Serializable]
    public class TitleWithLeftImage : IPageSection
    {
        public int baseSize = 24;

        public Color color = Color.white;
        
        [TextArea(minLines: 5, maxLines: 5)]
        public string text;

        public Vector2 imageDimensions = new Vector2(100, 100);

        public Sprite image;

        public float layoutHeight = 100;
        
        public string TemplateName => "TitleWithLeftImage";
        
        public void Render(GameObject go)
        {
            var text = go.transform.Find("Title").GetComponent<TextMeshProUGUI>();
            var img = go.transform.Find("Icon").GetComponent<Image>();

            text.text = this.text;
            text.fontSize = baseSize;
            text.color = color;

            (img.gameObject.transform as RectTransform).sizeDelta = imageDimensions;
            img.sprite = image;

            go.GetComponent<LayoutElement>().minHeight = layoutHeight;

            //go.GetComponent<TextMeshProUGUI>().text = text;
        }
    }

    [Serializable]
    public class PageTextSection : IPageSection
    {
        public int baseSize = 16;

        public Color color = Color.white;
        
        [TextArea(minLines: 10, maxLines: 30)]
        public string text;
        
        public string TemplateName => "PageText";
        
        public void Render(GameObject go)
        {
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.color = color;
            tmp.fontSize = baseSize;
        }
    }
    
    [Serializable]
    public class StatsSection : IPageSection
    {
        public int columns = 2;

        public Vector2 cellSize = new Vector2(300, 50);

        public List<StatsSectionItem> stats = new List<StatsSectionItem>();

        public string TemplateName => "Stats";
        
        public void Render(GameObject go)
        {
            go.GetComponent<GridLayoutGroup>().cellSize = cellSize;
            go.GetComponent<GridLayoutGroup>().constraintCount = columns;
            
            GameObject statsTemplateGo = null;
            var trs = new List<Transform>();
            foreach (Transform transform in go.transform) trs.Add(transform);
            foreach (Transform transform in trs)
            {
                if (transform.gameObject.name.StartsWith("Template_"))
                {
                    statsTemplateGo = transform.gameObject;
                    statsTemplateGo.SetActive(false);
                    continue;
                }
                Object.DestroyImmediate(transform.gameObject);
            }

            foreach (StatsSectionItem item in stats)
            {
                var instantiated = Object.Instantiate(statsTemplateGo, Vector3.zero, Quaternion.identity, go.transform);

                if (item.icon != null)
                {
                    instantiated.transform.Find("Icon").GetComponent<Image>().enabled = true;
                    instantiated.transform.Find("Icon").GetComponent<Image>().sprite = item.icon;
                }
                else
                {
                    instantiated.transform.Find("Icon").GetComponent<Image>().enabled = false;
                }
                instantiated.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = item.text;
                instantiated.transform.Find("Text").GetComponent<TextMeshProUGUI>().color = item.textColor;
                
                instantiated.SetActive(true);
            }
        }
    }

    [Serializable]
    public class StatsSectionItem
    {
        public Sprite icon;
        public string text;

        public Color textColor = new Color(0.76f, 0.76f, 0.76f);
    }
    
    public interface IPageSection
    {
        public string TemplateName { get; }

        public void Render(GameObject go);
    }
}
