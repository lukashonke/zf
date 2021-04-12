using System;
using UnityEditor;
using UnityEngine;

namespace SawceGames.DesignVariables.Util
{
    public class GuiTextField : GuiFieldBase<string>
    {
        public GuiTextField() { }

        public GuiTextField(string caption) : base(caption) { }
        
        protected override void InternalDraw(params GUILayoutOption[] options)
        {
            value = EditorGUILayout.TextField(caption, value);
        }

        public void Clear()
        {
            value = "";
            lastValue = "";
        }
    }
}