using System;
using System.Reflection;
using Assets._ProjectGama.Scripts.Common.Attributes;
using NodeCanvas.Tasks.Actions;
using ParadoxNotion.Design;

namespace Assets._ProjectGama.Scripts.Tasks
{
    [Category("Variable")]
    [Name("Multiply a variable")]
    [Description("Multiply a variable")]
    public class MultiplyVariableTask : SetField
    {
        protected override string formatInfo() => "{0}.{1} = {0}.{1} x {2}";
        
        protected override void OnExecute()
        {
            var currentValue = targetField.GetValue(targetField.IsStatic ? null : agent);
            if (currentValue is int intValue)
            {
                targetField.SetValue(targetField.IsStatic ? null : agent, intValue * (int) setValue.value);    
            }
            else if (currentValue is float floatValue)
            {
                targetField.SetValue(targetField.IsStatic ? null : agent, floatValue * (float) setValue.value);    
            }
            else if (currentValue is long longValue)
            {
                targetField.SetValue(targetField.IsStatic ? null : agent, longValue * (long) setValue.value);    
            }
            else if (currentValue is double doubleValue)
            {
                targetField.SetValue(targetField.IsStatic ? null : agent, doubleValue * (double) setValue.value);    
            }
            
            EndAction();
        }
        
        protected override string setLabel() => "Multiply Value";
        
        protected override Func<FieldInfo, bool> canShow()
        {
            return fieldInfo => fieldInfo.GetCustomAttribute<UpgradableAttribute>() != null;
        }
    }
}