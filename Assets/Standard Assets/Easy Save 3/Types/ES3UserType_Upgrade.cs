using System;
using UnityEngine;

namespace ES3Types
{
	/*[UnityEngine.Scripting.Preserve]
	[ES3PropertiesAttribute()]
	public class ES3UserType_Upgrade : ES3ObjectType
	{
		public static ES3Type Instance = null;

		public ES3UserType_Upgrade() : base(typeof(Assets.Scenes.Scripts.Data.Upgrade)){ Instance = this; priority = 1; }


		protected override void WriteObject(object obj, ES3Writer writer)
		{
			var instance = (Assets.Scenes.Scripts.Data.Upgrade)obj;
			
		}

		protected override void ReadObject<T>(ES3Reader reader, object obj)
		{
			var instance = (Assets.Scenes.Scripts.Data.Upgrade)obj;
			foreach(string propertyName in reader.Properties)
			{
				switch(propertyName)
				{
					
					default:
						reader.Skip();
						break;
				}
			}
		}

		protected override object ReadObject<T>(ES3Reader reader)
		{
			var instance = new Assets.Scenes.Scripts.Data.Upgrade();
			ReadObject<T>(reader, instance);
			return instance;
		}
	}


	public class ES3UserType_UpgradeArray : ES3ArrayType
	{
		public static ES3Type Instance;

		public ES3UserType_UpgradeArray() : base(typeof(Assets.Scenes.Scripts.Data.Upgrade[]), ES3UserType_Upgrade.Instance)
		{
			Instance = this;
		}
	}*/
}