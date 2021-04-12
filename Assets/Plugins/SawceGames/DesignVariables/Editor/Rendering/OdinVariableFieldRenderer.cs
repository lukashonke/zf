using System.Linq;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;

using static SawceGames.DesignVariables.Util.GuiUtil;

namespace SawceGames.DesignVariables.Rendering
{
    public class OdinVariableFieldRenderer : IDesignVariableFieldRenderer
    {
        //Colors
        private static Color Dark =>  EditorGUIUtility.isProSkin ? 
            new Color(0.2f, 0.2f, 0.2f) :
            new Color(0.64f, 0.64f, 0.64f);
        
        private static Color Light =>  EditorGUIUtility.isProSkin ? 
            new Color(0.3f, 0.3f, 0.3f) :
            new Color(0.7f, 0.7f, 0.7f);
        
        private static Color TextColor =>  EditorGUIUtility.isProSkin ?
            new Color(0.9f, 0.9f, 0.9f) :
            new Color(0f, 0f, 0f) ;
        
        private readonly Color buttonClickedBackground = new Color(0.7f, 0.7f, 0.7f);
        
        //Styles
        private GUIStyle propertyTitleStyle;
        private GUIStyle propertyClassTitleStyle;
        private GUIStyle propertyTagsStyle;
        private GUIStyle buttonStyle;
        
        private GUIStyle darkBoxStyle;
        private GUIStyle lightBoxStyle;
        
        private static bool alternating;
        
        /// <summary>
        /// Used to draw class names for each property listing.
        /// </summary>
        private string lastClass;
        
        private void InitStyles()
        {
            if (propertyTitleStyle != null) return;

            //Setup title draw style
            propertyTitleStyle = new GUIStyle
            {
                fontSize = 16, 
                fontStyle = FontStyle.Bold, 
                normal = {textColor = TextColor}
            };

            propertyClassTitleStyle = new GUIStyle
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold, 
                normal = {textColor = TextColor}
            };
            
            propertyTagsStyle = new GUIStyle
            {
                fontSize = 10,
                fontStyle = FontStyle.Italic, 
                normal = {textColor = TextColor}
            };

            //Setup box drawing style
            darkBoxStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(10, 10, 10, 10),
                margin = new RectOffset(0, 0, 0, 0),
                stretchHeight = false,
                normal = {background = MakeTex(1, 1, Dark)}
            };
            lightBoxStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(10, 10, 10, 10),
                margin = new RectOffset(0, 0, 0, 0),
                stretchHeight = false,
                normal = {background = MakeTex(1, 1, Light)}
            };

            //Setup select button style
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                normal = {background = MakeTex(1, 1, Color.clear)},
                active = {background = MakeTex(1, 1, buttonClickedBackground)},
                fixedWidth = 170f,
                fixedHeight = 100f
            };
        }

        public void Draw(DesignVariableField field)
        {
            InitStyles();

            if (field. parentInstance == null) return;

            if (field.properties.Count <= 0) return;

            EditorGUILayout.BeginHorizontal(alternating ? darkBoxStyle : lightBoxStyle);
            alternating = !alternating;
            
            GUIContent buttonContent = EditorGUIUtility.IconContent(field.buttonIcon);

            //Get prefab icon preview
            if (field.isPrefab)
            {
                var previewTexture = GUIHelper.GetAssetThumbnail(field.prefab, field.prefab.GetType(), true);
                if (previewTexture)
                {
                    buttonContent = new GUIContent("", previewTexture);
                }
            }
            
            //Draw the select object button
            if (GUILayout.Button(buttonContent, buttonStyle,
                GUILayout.ExpandHeight(true), GUILayout.ExpandWidth(false)))
            {
                Selection.activeObject = field.parentInstance;
            }

            //Set the cursor so the user knows it is a button
            Rect buttonRect = GUILayoutUtility.GetLastRect();
            EditorGUIUtility.AddCursorRect(buttonRect, MouseCursor.Link);

            EditorGUILayout.BeginVertical(GUILayout.ExpandHeight(false));

            EditorGUILayout.LabelField(field.parentInstance.name + field.mainAssetText, propertyTitleStyle);
            
            //Tags text
            RenderTags(field);
            EditorGUILayout.Space();
            
            foreach (PropertyBag propertyBag in field.properties.Keys)
            {
                //Draw current bag class
                string currentClass = propertyBag.PropertyClass;
                if (lastClass != currentClass)
                {
                    EditorGUILayout.LabelField(currentClass, propertyClassTitleStyle);
                    lastClass = currentClass;
                }
                
                //Fields and editors for each field
                InspectorUtilities.BeginDrawPropertyTree(propertyBag.PropertyTree, true);

                // ReSharper disable once ForCanBeConvertedToForeach
                foreach (InspectorProperty property in field.properties[propertyBag])
                {    
                    //If we are filtering, only draw matching fields.
                    if (field.filter == null || property.Name.ToLower().Contains(field.filter.ToLower()))
                        property.Draw();
                }

                InspectorUtilities.EndDrawPropertyTree(propertyBag.PropertyTree);
            }

            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
        }

        private void RenderTags(DesignVariableField field)
        {
            if (!field.tags.Any()) return;
            
            var tagsText = "Design Tags: " + string.Join(", ", field.tags);
            EditorGUILayout.LabelField(tagsText, propertyTagsStyle);
        }
    }
}