using UnityEngine;
using UnityEngine.Events;
using LightSettings;

namespace LightingSettings {

	[System.Serializable]
	public class QualitySettings {
		public static string[] LightingSourceTextureSizeArray = new string[]{"Custom", "2048", "1024", "512", "256", "128"};

		public bool HDR = true;
	
		public LightingSourceTextureSize lightTextureSize = LightingSourceTextureSize.px2048;
		public FilterMode lightFilterMode = FilterMode.Bilinear;
		public UpdateMethod updateMethod = UpdateMethod.LateUpdate;
	}

	[System.Serializable]
	public class Layers {
		public LayersList lightLayers = new LayersList();
		public LayersList nightLayers = new LayersList();
		public LayersList dayLayers = new LayersList();

		public Layers() {
			lightLayers.names[0] = "Default";

			nightLayers.names[0] = "Default";

			dayLayers.names[0] = "Default";
		}
	}

	[System.Serializable]
	public class LayersList {
		public string[] names = new string[1];

		public string[] GetNames() {
			string[] layers = new string[names.Length];

			for(int i = 0; i < names.Length; i++) {
				layers[i] = names[i];
			}

			return(layers);
		}
	}

	[System.Serializable]
	public class FogOfWar {
		public FilterMode filterMode = FilterMode.Bilinear;
		
		public bool enabled = false;

		public bool useOnlyInPlay = false;

		public int bufferID = 0;

		public FogOfWarSorting sorting = FogOfWarSorting.None;

		[Range(0, 1)]
		public float resolution = 1;

		public SortingLayer sortingLayer = new SortingLayer();
	}

	[System.Serializable]
	public class DayLightingSettings {
		public bool enable = false;

		[Range(0, 1)]
		public float alpha = 1;

		[Range(0, 360)]
		public float direction = 270;

		[Range(0, 10)]
		public float height = 1;

		public Softness softness = new Softness();

		public BumpMap bumpMap = new BumpMap();

		[System.Serializable]
		public class Softness {
			public bool enable = true;
			public float intensity = 0.5f;
		}

		// Is this only bumpmap settings?
		[System.Serializable]
		public class BumpMap {
			[Range(0, 5)]
			public float height = 1;

			[Range(0, 5)]
			public float strength = 1;
		}
	}

	[System.Serializable]
	public class SortingLayer {
		[SerializeField]
		private string name = "Default";
		public string Name {
			get {

				if (name.Length < 1) {
					name = "Default";
				}

				return(name);
			} 

			set => name = value;
		}

		public int Order = 0;

		public void ApplyToMeshRenderer(MeshRenderer meshRenderer) {
			if (meshRenderer == null) {
				return;
			}
			
			if (meshRenderer.sortingLayerName != Name) {
				meshRenderer.sortingLayerName = Name;
			}

			if (meshRenderer.sortingOrder != Order) {
				meshRenderer.sortingOrder = Order;
			}
		}
	}

	[System.Serializable]
	public class EditorView {
		public EditorDrawGizmos drawGizmos = EditorDrawGizmos.Selected;
		public EditorGizmosBounds drawGizmosBounds = EditorGizmosBounds.None; 
		
		public int layer = 0;
	}

	[System.Serializable]
	public class Chunks {
		public bool enabled = false;

		public int chunkSize = 10;
	}

	[System.Serializable]
	public class MeshMode {
		public bool enable = false;

		[Range(0, 1)]
		public float alpha = 0.5f;

		public MeshModeShader shader = MeshModeShader.Additive;
		public Material[] materials = new Material[1];

		public LightingSettings.SortingLayer sortingLayer = new LightingSettings.SortingLayer();
	}

	
	[System.Serializable]
	public class BumpMapMode {
		public NormalMapType type = NormalMapType.PixelToLight;
		
		public NormalMapTextureType textureType = NormalMapTextureType.Texture;
		
		public Texture texture;
		public Sprite sprite;

		public Texture GetBumpTexture() {
			switch(textureType) {
				case NormalMapTextureType.Sprite:
					if (sprite == null) {
						return(null);
					}

					return(sprite.texture);

				case NormalMapTextureType.Texture:
					return(texture);
			}
			
			return(null);
		}

		public Material SelectMaterial(Material pixel, Material direction) {
			Material material = pixel;

			if (type == NormalMapType.ObjectToLight) {
				material = direction;
			}

			return(material);
		}
	}

	[System.Serializable]
	public class DayNormalMapMode {
		public NormalMapTextureType textureType = NormalMapTextureType.Texture;
		
		public Texture texture;
		public Sprite sprite;

		public Texture GetBumpTexture() {
			switch(textureType) {
				case NormalMapTextureType.Sprite:
					if (sprite == null) {
						return(null);
					}

					return(sprite.texture);

				case NormalMapTextureType.Texture:
					return(texture);
			}
			
			return(null);
		}
	}

	[System.Serializable]
	public class GlowMode {
		public bool enable = false;

		[Range(1, 10)]
		public int glowSize = 1;

		[Range(1, 10)]
		public int glowIterations = 1;
	}

		public enum MeshModeShader {
		Additive, 
		Alpha, 
		FogOfWar, 
		Custom
	}

	public enum FogOfWarSorting {
		None, 
		ZAxisLower, 
		YAxisLower, 
		SortingOrder, 
		SortingOrderAndLayer
	}

	public enum EditorDrawGizmos {
		Disabled, 
		Selected, 
		Always
	}

	public enum EditorGizmosBounds {
		None, 
		Rectangle, 
		Radius
	}

	public enum ManagerInternal {
		HideInHierarchy,
		ShowInHierarchy
	}
	public enum ManagerInstance {
		Static,
		DontDestroyOnLoad,
		Dynamic
	}

	public enum UpdateMethod {
		LateUpdate,
		OnPreCull,
		OnRenderObject,
	}
	
}

namespace LightSettings {
		
	// Light 2D
	public class LightEvent : UnityEvent <Light2D> {}

	public enum MaskEffect {Lit, Unlit}

	public enum LightLayerType {ShadowAndMask, ShadowOnly, MaskOnly}

	public enum LightLayerSorting {None, DistanceToLight, YAxisLower, YAxisHigher, ZAxisLower, ZAxisHigher};
	public enum LightLayerSortingIgnore {None, IgnoreAbove};

	public enum LightLayerShadowEffect {Default, Projected, SoftObjects, SoftVertex};
	public enum LightLayerMaskEffect {AlwaysLit, AboveLit, NeverLit};

	public enum LayerSorting {None, ZAxisLower, ZAxisHigher, YAxisLower, YAxisHigher};
	public enum LayerType {ShadowsAndMask, ShadowsOnly, MaskOnly}

	public enum NormalMapTextureType {
		Texture,
		Sprite
	}

	public enum NormalMapType {
		PixelToLight,
		ObjectToLight
	}

	public enum LightEventState {
		OnCollision, 
		OnCollisionEnter, 
		OnCollisionExit, 
		None
	}

}
