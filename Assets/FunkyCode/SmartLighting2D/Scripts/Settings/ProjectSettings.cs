using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LightingSettings;

// Project Settings
namespace LightingSettings {
    [CreateAssetMenu(fileName = "Data", menuName = "Light 2D/Project", order = 2)]

    public class ProjectSettings : ScriptableObject {
		public RenderingMode renderingMode = RenderingMode.OnRender;

		public EditorView sceneView;

		public Chunks chunks;

		public ColorSpace colorSpace = ColorSpace.Gamma;

		public CoreAxis coreAxis = CoreAxis.XY;

		public ManagerInstance managerInstance = ManagerInstance.Static;
		public ManagerInternal managerInternal = ManagerInternal.HideInHierarchy;

		public bool disable;

		public Profile profile;
        public Profile Profile {
			get {
				if (profile != null) {
					return(profile);
				}
		
				profile = Resources.Load("Profiles/Default Profile") as Profile;

				if (profile == null) {
					Debug.LogError("Light 2D Project Settings: Default Profile not found");
				}
			
				return(profile);
			}

			set {
				profile = value;
			}
		}

		public ProjectSettings() {
			chunks = new Chunks();

			coreAxis = CoreAxis.XY;

			colorSpace = ColorSpace.Gamma;

			disable = false;
		}
    }
}
