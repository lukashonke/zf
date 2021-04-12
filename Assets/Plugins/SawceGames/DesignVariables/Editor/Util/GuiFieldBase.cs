using System;
using UnityEditor;
using UnityEngine;

namespace SawceGames.DesignVariables.Util
{
    public abstract class GuiFieldBase<T>
    {
        public T value;
        protected T lastValue;

        /// <summary>
        /// Used to calculate text dimensions
        /// </summary>
        private readonly GUIContent guiContentNonAlloc = new GUIContent();

        public Action<T> onValueChanged;
        protected string caption;

        protected GuiFieldBase() { }

        protected GuiFieldBase(string caption)
        {
            this.caption = caption;
        }

        public GuiFieldBase<T> SetCaption(string capt)
        {
            if (string.IsNullOrEmpty(capt)) capt = "";
            
            caption = capt;
            return this;
        }

        private void CheckValueChange()
        {
            if(value == null && lastValue == null) return;
            if (value != null && value.Equals(lastValue)) return;

            lastValue = value;
            onValueChanged?.Invoke(value);
        }

        public void Draw(params GUILayoutOption[] options)
        {
            float prevWidth = EditorGUIUtility.labelWidth;
            
            GuiUtil.SetLabelWidthNonAlloc(guiContentNonAlloc, caption);
            InternalDraw(options);
            CheckValueChange();
            
            EditorGUIUtility.labelWidth = prevWidth;
        }
        
        protected abstract void InternalDraw(params GUILayoutOption[] options);
    }
}