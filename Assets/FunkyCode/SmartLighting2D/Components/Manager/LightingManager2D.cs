using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LightingSettings;

#if UNITY_EDITOR
	using UnityEditor;
#endif

[ExecuteInEditMode] 
public class LightingManager2D : LightingMonoBehaviour {
	private static LightingManager2D instance;

	public CameraSettings[] cameraSettings = new CameraSettings[1];

	public bool debug = false;
	public int version = 0;

	public LightingSettings.Profile setProfile;
    public LightingSettings.Profile profile;

	// Sets Lighting Main Profile Settings for Lighting2D at the start of the scene
	private static bool initialized = false; 

	public Camera GetCamera(int id) {
		if (cameraSettings.Length <= id) {
			return(null);
		}

		return(cameraSettings[id].GetCamera());
	}

	public int GetCameraBufferID(int id) {
		if (cameraSettings.Length <= id) {
			return(0);
		}

		return(cameraSettings[id].bufferID);
	}

	public static void ForceUpdate() {
		// LightingManager2D manager = Get();

		// if (manager != null) {
			// manager.gameObject.SetActive(false);
			// manager.gameObject.SetActive(true);
		// }
	}
	
	static public LightingManager2D Get() {
		if (instance != null) {
			return(instance);
		}

		foreach(LightingManager2D manager in Object.FindObjectsOfType(typeof(LightingManager2D))) {
			instance = manager;
			return(instance);
		}

		// Create New Light Manager
		GameObject gameObject = new GameObject();
		gameObject.name = "Lighting Manager 2D";

		instance = gameObject.AddComponent<LightingManager2D>();
		instance.Initialize();

		return(instance);
	}

	public void Initialize () {
		instance = this;

		transform.position = Vector3.zero;

		version = Lighting2D.VERSION;

		if (cameraSettings == null) {
			cameraSettings = new CameraSettings[1];
			cameraSettings[0] = new CameraSettings();
		}
	}

	public void Awake() {
		if (instance != null && instance != this) {

			switch(Lighting2D.ProjectSettings.managerInstance) {
				case LightingSettings.ManagerInstance.Static:
				case LightingSettings.ManagerInstance.DontDestroyOnLoad:
					
					Debug.LogWarning("Smart Lighting2D: Lighting Manager duplicate was found, new instance destroyed.", gameObject);

					foreach(LightingManager2D manager in Object.FindObjectsOfType(typeof(LightingManager2D))) {
						if (manager != instance) {
							manager.DestroySelf();
						}
					}

					return; // Cancel Initialization

				case LightingSettings.ManagerInstance.Dynamic:
					instance = this;
					
					Debug.LogWarning("Smart Lighting2D: Lighting Manager duplicate was found, old instance destroyed.", gameObject);

					foreach(LightingManager2D manager in Object.FindObjectsOfType(typeof(LightingManager2D))) {
						if (manager != instance) {
							manager.DestroySelf();
						}
					}
				break;
			}
			

		}

		LightingManager2D.initialized = false;
		SetupProfile();

		if (Application.isPlaying) {
			if (Lighting2D.ProjectSettings.managerInstance == LightingSettings.ManagerInstance.DontDestroyOnLoad) {
				DontDestroyOnLoad(instance.gameObject);
			}
		}
		
		Buffers.Get();
	}

	private void Update() {
		if (Lighting2D.disable) {
			return;
		}

		ForceUpdate(); // For Late Update Method?

		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.L)) {
			debug = !debug;
		}

		if (profile != null) {
			if (Lighting2D.Profile != profile) {
				Lighting2D.UpdateByProfile(profile);
			}
        }
	}

	void LateUpdate() {
		if (Lighting2D.disable) {
			return;
		}

		Camera camera = Buffers.Get().GetCamera();

		UpdateLoop();
		
		if (Lighting2D.Profile.qualitySettings.updateMethod == LightingSettings.UpdateMethod.LateUpdate) {
			RenderLoop();
			
			camera.enabled = false;
		} else {
			camera.enabled = true;
		}
	}

	public void SetupProfile() {
		if (LightingManager2D.initialized) {
			return;
		}

		LightingManager2D.initialized = true;

		LightingSettings.Profile profile = Lighting2D.Profile;
		Lighting2D.UpdateByProfile(profile);

		AtlasSystem.Manager.Initialize();
		Lighting2D.materials.Reset();
	}

	public void UpdateLoop() {
		if (Lighting2D.disable) {
			return;
		}

		foreach(CameraTransform cameraTransform in CameraTransform.list) {
			cameraTransform.Update();
		}

		SetupProfile();

		UpdateMaterials();

		UpdateBuffers();

		UpdateMainBuffers();

		AtlasSystem.Manager.Update();
		// Colliders should be updated before the light sources
	}

	public void RenderLoop() {
		if (Lighting2D.disable) {
			return;
		}

		// Colliders

		if (DayLightCollider2D.List.Count > 0) {
			foreach(DayLightCollider2D collider in DayLightCollider2D.List) {
				collider.UpdateLoop();
			}
		}
		
		if (LightCollider2D.List.Count > 0) {
			foreach(LightCollider2D collider in LightCollider2D.List) {
				collider.UpdateLoop();
			}
		}

		// Lights

		if (LightSprite2D.List.Count > 0) {
			foreach(LightSprite2D source in LightSprite2D.List) {
				source.UpdateLoop();
			}
		}
		
		if (Light2D.List.Count > 0) {
			foreach(Light2D light2D in Light2D.List) {
				light2D.UpdateLoop();
			}
		}
	
		if (LightMesh2D.List.Count > 0) {
			foreach(LightMesh2D lightMesh2D in LightMesh2D.List) {
				lightMesh2D.UpdateLoop();
			}
		}

		// Buffers
		
		if (FogOfWarBuffer2D.List.Count > 0) {
			for(int i = 0; i < FogOfWarBuffer2D.List.Count; i++) {
				FogOfWarBuffer2D buffer = FogOfWarBuffer2D.List[i];

				buffer.UpdateLoop();
			}
		}
		
		if (LightingBuffer2D.List.Count > 0) {
			foreach(LightingBuffer2D buffer in LightingBuffer2D.List) {
				buffer.Render();
			}
		}

		if (FogOfWarBuffer2D.List.Count > 0) {
			foreach(FogOfWarBuffer2D buffer in FogOfWarBuffer2D.List) {
				buffer.Render();
			}
		}
		
		if (LightingMainBuffer2D.List.Count > 0) {
			foreach(LightingMainBuffer2D buffer in LightingMainBuffer2D.List) {
				buffer.Render();
			}
		}
	}

	void UpdateMainBuffers() {
		if (LightingMainBuffer2D.List.Count > 0) {
			foreach(LightingMainBuffer2D buffer in LightingMainBuffer2D.List) {
				if (Lighting2D.disable) {
					buffer.updateNeeded = false;	
					return;
				}

				CameraSettings cameraSettings = buffer.cameraSettings;
				bool render = cameraSettings.renderMode != CameraSettings.RenderMode.Disabled;

				if (render && cameraSettings.GetCamera() != null) {
					buffer.updateNeeded = true;
				
				} else {
					buffer.updateNeeded = false;
				}
			}
		}
	}

	public void UpdateBuffers() {
		for(int i = 0; i < cameraSettings.Length; i++) {
			CameraSettings cameraSetting = cameraSettings[i];

			if (cameraSetting.renderMode == CameraSettings.RenderMode.Disabled) {
				continue;
			}
			
			LightingMainBuffer2D buffer = LightingMainBuffer2D.Get(cameraSetting);

			if (buffer != null) {
				buffer.cameraSettings.renderMode = cameraSetting.renderMode;

				if (buffer.cameraSettings.customMaterial != cameraSetting.customMaterial) {
					buffer.cameraSettings.customMaterial = cameraSetting.customMaterial;

					buffer.ClearMaterial();
				}

				if (buffer.cameraSettings.renderShader != cameraSetting.renderShader) {
					buffer.cameraSettings.renderShader = cameraSetting.renderShader;

					buffer.ClearMaterial();
				}
			}

			if (Lighting2D.FogOfWar.enabled && cameraSetting.bufferID == Lighting2D.FogOfWar.bufferID) {
				if (cameraSetting.cameraType != CameraSettings.CameraType.SceneView) {
					FogOfWarBuffer2D.Get(cameraSetting);
				}
			}
		}


		for(int i = 0; i < LightingMainBuffer2D.List.Count; i++) {
			LightingMainBuffer2D buffer = LightingMainBuffer2D.List[i];

			if (buffer != null) {
				buffer.Update();
			}
			
		}
	}
	
	public void UpdateMaterials() {
		if (Lighting2D.materials.Initialize(Lighting2D.QualitySettings.HDR)) {
			LightingMainBuffer2D.Clear();
			LightingBuffer2D.Clear();

			Light2D.ForceUpdateAll();
		}
	}

	void OnGUI() {
		if (debug) {
			LightingDebug.OnGUI();
		}
	}

	public bool IsSceneView() {
		for(int i = 0; i < cameraSettings.Length; i++) {
			CameraSettings cameraSetting = cameraSettings[i];
			
			if (cameraSetting.cameraType == CameraSettings.CameraType.SceneView) {
				if (cameraSetting.renderMode == CameraSettings.RenderMode.Draw) {
					return(true);
				}
			}
		}
		
		return(false);
	}

	private void OnDisable() {
		if (profile != null) {
			if (Application.isPlaying) {
				if (setProfile != profile) {
					if (Lighting2D.Profile == profile) {
						Lighting2D.RemoveProfile();
					}
				}
			}
		}

		#if UNITY_EDITOR
			#if UNITY_2019_1_OR_NEWER
				SceneView.beforeSceneGui -= OnSceneView;
				//SceneView.duringSceneGui -= OnSceneView;
			#else
				SceneView.onSceneGUIDelegate -= OnSceneView;
			#endif
		#endif
	}

	public void UpdateProfile() {
		if (setProfile == null) {
            setProfile = Lighting2D.ProjectSettings.Profile;
        } 

		if (Application.isPlaying == true) {
			profile = Object.Instantiate(setProfile);
		} else {
			profile = setProfile;
		}
	}

	private void OnEnable() {
		foreach(OnRenderMode onRenderMode in Object.FindObjectsOfType(typeof(OnRenderMode))) {
			onRenderMode.DestroySelf();
		}

		FogOfWarBuffer2D.Clear();

		UpdateProfile();
		UpdateMaterials();
	
		Update();
		LateUpdate();
	
		#if UNITY_EDITOR
			#if UNITY_2019_1_OR_NEWER
				SceneView.beforeSceneGui += OnSceneView;
				//SceneView.duringSceneGui += OnSceneView;
			#else
				SceneView.onSceneGUIDelegate += OnSceneView;
			#endif	
		#endif	
	}

	public void OnRenderObject() {
		if (Lighting2D.RenderingMode != RenderingMode.OnPostRender) {
			return;
		}
		
		foreach(LightingMainBuffer2D buffer in LightingMainBuffer2D.List) {
			Rendering.LightingMainBuffer.DrawPost(buffer);
		}
	}

	private void OnDrawGizmos() {

		if (Lighting2D.ProjectSettings.sceneView.drawGizmos != EditorDrawGizmos.Always) {
			return;
		}

		DrawGizmos();
	}
	
	private void DrawGizmos() {
	
		if (isActiveAndEnabled == false) {
			return;
		}

		Gizmos.color = new Color(0, 1f, 1f);

		if (Lighting2D.ProjectSettings.sceneView.drawGizmosBounds == EditorGizmosBounds.Rectangle) {
			for(int i = 0; i < cameraSettings.Length; i++) {
				CameraSettings cameraSetting = cameraSettings[i];

				Camera camera = cameraSetting.GetCamera();

				if (camera != null) {
					Rect cameraRect = CameraTransform.GetWorldRect(camera);

					GizmosHelper.DrawRect(transform.position, cameraRect);
				}
			}
		}
	}

	#if UNITY_EDITOR
		static public void OnSceneView(SceneView sceneView) {
			LightingManager2D manager = LightingManager2D.Get();
	
			if (manager.IsSceneView() == false) {
				return;
			}

			ForceUpdate();

			manager.UpdateLoop();
			manager.RenderLoop();

			Buffers lightingCamera = Buffers.Get();;

			if (lightingCamera != null) {
				lightingCamera.enabled = false;
				lightingCamera.enabled = true;
			}
		}
	#endif
}