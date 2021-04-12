using System;
using System.Collections.Generic;
using System.Linq;
using SawceGames.DesignVariables.Filters;
using SawceGames.DesignVariables.Rendering;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;

namespace SawceGames.DesignVariables
{
    [Serializable]
    public class VariablesListing
    {
        private readonly List<DesignVariableField> fields = new List<DesignVariableField>();

        private readonly HashSet<IVariableFilter> filters = new HashSet<IVariableFilter>();

        private readonly IDesignVariableFieldRenderer fieldRenderer;
        
        // The position on of the scrolling items fields
        private Vector2 scrollPosition = Vector2.zero;

        public int VisibleFields => fields.Count;
        
        public VariablesListing()
        {
            fieldRenderer = new OdinVariableFieldRenderer();
        }
        
        public void AddFilter(IVariableFilter filter)
        {
            filters.Add(filter);
        }

        public void RemoveFilter(IVariableFilter filter)
        {
            filters.Remove(filter);
        }

        public int RemoveFilter<T>()
        {
            return filters.RemoveWhere(f => f is T);
        }
        
        public void RemoveFilters()
        {
            filters.Clear();
        }

        public void Clear()
        {
            fields.Clear();
        }
        
        public void SetFieldsFiltered(
            IReadOnlyCollection<DesignVariableField> allFields,
            string filterString,
            bool filterPropertyNames,
            bool caseSensitive)
        {
            fields.Clear();
            
            if (string.IsNullOrEmpty(filterString))
            {
                fields.AddRange(allFields);
                return;
            }
            
            var filteringVariables = allFields.Where(v => 
                filters.Any(filter => filter.Apply(v, filterString, caseSensitive)));
            fields.AddRange(filteringVariables.ToList());

            if (filterPropertyNames)
            {
                foreach (DesignVariableField field in fields)
                {
                    field.filter = filterString;
                }
            }
            else
            {
                foreach (DesignVariableField field in fields)
                {
                    field.filter = null;
                }
            }
        }

        public void Draw(Rect windowRect)
        {
            //Draw fields
            if (fields.Count == 0) return;

            scrollPosition = EditorGUILayout.BeginScrollView(
                scrollPosition, false, true);

            //Calculate to show only visible items
            const float itemHeight = 100;
            int viewCount = (int)((windowRect.height+itemHeight) / itemHeight);
            int firstIndex = (int)(scrollPosition.y / itemHeight);
            firstIndex = Mathf.Clamp(firstIndex, 0, Mathf.Max(0, fields.Count-viewCount));

            GUILayout.Space(firstIndex * itemHeight);

            for (int i = firstIndex; i < Mathf.Min(fields.Count, firstIndex+viewCount); i++)
            {
                DesignVariableField field = fields[i];
                fieldRenderer.Draw(field);
            }

            GUILayout.Space(Mathf.Max(0,(fields.Count-firstIndex-viewCount) * itemHeight));

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndScrollView();
        }

    }
}