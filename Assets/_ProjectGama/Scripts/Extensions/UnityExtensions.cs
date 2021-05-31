using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Extension methods for common functions
/// </summary>
public static class UnityExtensions
{
    #region ToV3String

    /// <summary>
    /// Returns the loaded resource
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="resourcePath">the full Resources path</param>
    /// <param name="errorOnNull">When true, throws an error if nothing was loaded</param>
    /// <returns></returns>
    public static T LoadFromResources<T>(this string resourcePath, bool errorOnNull) where T : Object
    {
        T retObj = Resources.Load<T>(resourcePath);
        if (retObj == null)
            Debug.LogError(string.Format("Unable to load resource: {0}", resourcePath));

        return retObj;
    }

    /// <summary>
    /// ConvertAll LINQ extension, which runs on WP8 (WP8 doesn't support .ConvertAll())
    /// </summary>
    /// <typeparam name="InputType"></typeparam>
    /// <typeparam name="OutputType"></typeparam>
    /// <param name="inputList"></param>
    /// <param name="converter"></param>
    /// <returns></returns>
    public static List<OutputType> UnityConvertAll<InputType, OutputType>(this List<InputType> inputList, Func<InputType, OutputType> converter)
    {
        int j = inputList.Count;
        List<OutputType> output = new List<OutputType>(j);
        for (int i = 0; i < j; i++)
            output.Add(converter(inputList[i]));

        return output;
    }

    // UnityConvertAll
    #endregion
}
