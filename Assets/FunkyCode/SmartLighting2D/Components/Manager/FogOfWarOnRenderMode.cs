using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LightingSettings;

[ExecuteInEditMode] 
public class FogOfWarOnRenderMode : LightingMonoBehaviour {
    public Camera regularCamera;
    public MeshRenderer meshRenderer;
    public MeshFilter meshFilter;

    public static List<FogOfWarOnRenderMode> list = new List<FogOfWarOnRenderMode>();

	public void OnEnable() {
		list.Add(this);

        Lighting2D.FogOfWar.sortingLayer.ApplyToMeshRenderer(GetMeshRenderer());
	}

	public void OnDisable() {
		list.Remove(this);
	}

    public MeshRenderer GetMeshRenderer() {
        if (meshRenderer == null) {
            meshRenderer = gameObject.AddComponent<MeshRenderer>();
        }
        return(meshRenderer);
    }

    public static FogOfWarOnRenderMode Get(Camera camera, FogOfWarBuffer2D mainBuffer) {
		foreach(FogOfWarOnRenderMode meshModeObject in list) {
			if (meshModeObject.regularCamera == camera) {
                return(meshModeObject);
            }
		}

        GameObject meshRendererMode = new GameObject("On Render");
        FogOfWarOnRenderMode onRenderMode = meshRendererMode.AddComponent<FogOfWarOnRenderMode>();

        if (Lighting2D.ProjectSettings.managerInternal == LightingSettings.ManagerInternal.HideInHierarchy) {
            meshRendererMode.hideFlags = meshRendererMode.hideFlags | HideFlags.HideInHierarchy;
        }

        onRenderMode.regularCamera = camera;
        onRenderMode.Initialize(camera, mainBuffer);

        return(onRenderMode);
    }

    public void Initialize(Camera camera, FogOfWarBuffer2D mainBuffer) {         
        transform.parent = mainBuffer.transform;
        
        GetMeshRenderer();
        meshRenderer.sharedMaterial = new Material(Shader.Find("Light2D/Internal/AlphaMask"));
           
        // Disable Mesh Renderer Settings
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        meshRenderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        meshRenderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        meshRenderer.allowOcclusionWhenDynamic = false;

        UpdatePosition();

        meshFilter = gameObject.AddComponent<MeshFilter>();
        meshFilter.mesh = LightingRender2D.GetMesh();
    }

    public void UpdatePosition() {
        Camera camera = regularCamera;
        if (camera == null) {
            return;
        }
        
        Vector3 position = camera.transform.position;
        position.z += camera.nearClipPlane + 0.2f;

        transform.position = position;
        transform.rotation = camera.transform.rotation;
        transform.localScale = LightingRender2D.GetSize(regularCamera);
    }

    
    public void Update() {
        if (regularCamera == null) {
            DestroySelf();
        }

        if (Lighting2D.RenderingMode != RenderingMode.OnRender) {
            DestroySelf();

            return;
		}

           #if UNITY_EDITOR
            LightingManager2D manager = LightingManager2D.Get();

            if (manager != null) { //  && mainBuffer.cameraSettings.cameraType != CameraSettings.CameraType.SceneView
                gameObject.layer = Lighting2D.ProjectSettings.sceneView.layer;
            } else {
                gameObject.layer = 0;
            }
            
		#endif

         if (Lighting2D.disable) {
            if (meshRenderer != null) {
				meshRenderer.enabled = false;
			}
        }
        
        if (Lighting2D.FogOfWar.enabled == false) {
			meshRenderer.enabled = false;
		}
			
		if (Lighting2D.RenderingMode != RenderingMode.OnRender) {
			meshRenderer.enabled = false;
		}
    }

    void LateUpdate() {
		if (Lighting2D.RenderingMode == RenderingMode.OnRender) {
            UpdatePosition();
        }
    }
}
