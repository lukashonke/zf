using System;
using System.Reflection;
using Assets._ProjectGama.Scripts.Common.Attributes;
using NodeCanvas.Tasks.Actions;
using ParadoxNotion.Design;

namespace Assets._ProjectGama.Scripts.Tasks
{
    [Category("Variable")]
    [Name("Set a variable")]
    [Description("Set a variable")]
    public class SetVariableTask : SetField
    {
        protected override Func<FieldInfo, bool> canShow()
        {
            return fieldInfo => fieldInfo.GetCustomAttribute<UpgradableAttribute>() != null;
        }
    }
}