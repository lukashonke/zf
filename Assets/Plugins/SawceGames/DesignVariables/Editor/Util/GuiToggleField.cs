using System;
using UnityEditor;
using UnityEngine;

namespace SawceGames.DesignVariables.Util
{
    [Serializable]
    public class GuiToggleField : GuiFieldBase<bool>
    {
        public GuiToggleField() { }

        public GuiToggleField(string caption) : base(caption) { }

        protected override void InternalDraw(params GUILayoutOption[] options)
        {
            value =
                EditorGUILayout.Toggle(caption, value, options);
        }
    }
}