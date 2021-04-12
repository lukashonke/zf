using UnityEditor;
using UnityEngine;

namespace SawceGames.DesignVariables.Util
{
    public static class GuiUtil
    {
        public static Texture2D MakeTex(int width, int height, Color col)
        {
            Color[] pix = new Color[width * height];

            for (int i = 0; i < pix.Length; i++)
                pix[i] = col;

            Texture2D result = new Texture2D(width, height);
            result.SetPixels(pix);
            result.Apply();

            return result;
        }
        
        /// <summary>
        /// Sets the current label width based on text size.
        /// Remember to save the previous label width to restore after all
        /// operations:
        /// 
        /// float prevWidth = EditorGUIUtility.labelWidth;
        /// 
        /// SetLabelWidth(); calls
        /// 
        /// EditorGUIUtility.labelWidth = prevWidth;
        /// 
        /// </summary>
        /// <param name="content">Used to calculate the width based on text.</param>
        /// <param name="text"></param>
        public static void SetLabelWidthNonAlloc(GUIContent content, string text)
        {
            content.text = text;
            Vector2 textDimensions = GUI.skin.label.CalcSize(content);
            EditorGUIUtility.labelWidth = textDimensions.x;
        }
        
        /// <summary>
        /// Sets the current label width based on text size.
        /// Remember to save the previous label width to restore after all
        /// operations:
        /// 
        /// float prevWidth = EditorGUIUtility.labelWidth;
        /// 
        /// SetLabelWidth(); calls
        /// 
        /// EditorGUIUtility.labelWidth = prevWidth;
        /// 
        /// </summary>
        /// <param name="text"></param>
        public static void SetLabelWidth(string text)
        {
            GUIContent content = new GUIContent
            {
                text = text
            };
            Vector2 textDimensions = GUI.skin.label.CalcSize(content);
            EditorGUIUtility.labelWidth = textDimensions.x;
        }
        
    }
}