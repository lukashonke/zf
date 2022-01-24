using System;
using UnityEngine;

namespace ES3Types
{
	/*[UnityEngine.Scripting.Preserve]
	[ES3PropertiesAttribute()]
	public class ES3UserType_AmmoUpgrade : ES3ObjectType
	{
		public static ES3Type Instance = null;

		public ES3UserType_AmmoUpgrade() : base(typeof(Assets.Scenes.Scripts.Mono.Entities.Traps.AmmoUpgrade)){ Instance = this; priority = 1; }


		protected override void WriteObject(object obj, ES3Writer writer)
		{
			var instance = (Assets.Scenes.Scripts.Mono.Entities.Traps.AmmoUpgrade)obj;
			
		}

		protected override void ReadObject<T>(ES3Reader reader, object obj)
		{
			var instance = (Assets.Scenes.Scripts.Mono.Entities.Traps.AmmoUpgrade)obj;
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
			var instance = new Assets.Scenes.Scripts.Mono.Entities.Traps.AmmoUpgrade();
			ReadObject<T>(reader, instance);
			return instance;
		}
	}


	public class ES3UserType_AmmoUpgradeArray : ES3ArrayType
	{
		public static ES3Type Instance;

		public ES3UserType_AmmoUpgradeArray() : base(typeof(Assets.Scenes.Scripts.Mono.Entities.Traps.AmmoUpgrade[]), ES3UserType_AmmoUpgrade.Instance)
		{
			Instance = this;
		}
	}*/
}