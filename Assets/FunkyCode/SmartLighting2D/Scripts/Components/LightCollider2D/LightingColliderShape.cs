using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LightingShape;

[System.Serializable]
public class LightingColliderShape {
	public LightCollider2D.ShadowType shadowType = LightCollider2D.ShadowType.SpriteCustomPhysicsShape;
	public LightCollider2D.MaskType maskType = LightCollider2D.MaskType.Sprite;

	public float shadowDistance = 0;

	[Range(0, 1)]
	public float shadowTranslucency = 0;

	public ColliderShape colliderShape = new ColliderShape();
	public CompositeShape compositeShape = new CompositeShape();

	public SpriteShape spriteShape = new SpriteShape();
	public SpriteCustomPhysicsShape spriteCustomPhysicsShape = new SpriteCustomPhysicsShape();
	
	public MeshShape meshShape = new MeshShape();
	public SkinnedMeshShape skinnedMeshShape = new SkinnedMeshShape();
	
	public LightingColliderTransform transform2D = new LightingColliderTransform();
	public Transform transform;
	
	public void SetTransform(Transform setTransform) {
		transform = setTransform;

		transform2D.SetShape(this);

		spriteShape.SetTransform(transform);
		spriteCustomPhysicsShape.SetTransform(transform);

		colliderShape.SetTransform(transform);
		compositeShape.SetTransform(transform);

		meshShape.SetTransform(transform);
		skinnedMeshShape.SetTransform(transform);
	}

	public void ResetLocal() {
		spriteShape.ResetLocal();
		spriteCustomPhysicsShape.ResetLocal();

		colliderShape.ResetLocal();
		compositeShape.ResetLocal();

		meshShape.ResetLocal(); 
		skinnedMeshShape.ResetLocal(); 

		ResetWorld();
	}

	public void ResetWorld() {
		spriteShape.ResetWorld();
		spriteCustomPhysicsShape.ResetWorld();

		colliderShape.ResetWorld();
		compositeShape.ResetWorld();

		meshShape.ResetWorld();
		skinnedMeshShape.ResetWorld();
	}

	public bool IsEdgeCollider() {
		switch(shadowType) {
			case LightCollider2D.ShadowType.Collider2D:
				return(colliderShape.edgeCollider2D);
		}
		
		return(false);
	}

	public Rect GetWorldRect() {
		switch(shadowType) {
			case LightCollider2D.ShadowType.SpriteCustomPhysicsShape:
				return(spriteCustomPhysicsShape.GetWorldRect());
				
			case LightCollider2D.ShadowType.Collider2D:
				return(colliderShape.GetWorldRect());

			case LightCollider2D.ShadowType.CompositeCollider2D:
				return(compositeShape.GetWorldRect());

			// case LightCollider2D.shadowType.Mesh:
            // case LightCollider2D.shadowType.SkinnedMesh:
		}

		switch(maskType) {
			case LightCollider2D.MaskType.Sprite:
			case LightCollider2D.MaskType.BumpedSprite:
				return(spriteShape.GetWorldRect());
		}

		return(new Rect());
	}

	public float GetRadiusWorld() {
		float sx = Mathf.Abs(transform.lossyScale.x);
		float sy = Mathf.Abs(transform.lossyScale.y);

		float multiplier = Mathf.Max(sx, sy);

		switch(shadowType) {
			case LightCollider2D.ShadowType.SpriteCustomPhysicsShape:
				return(spriteCustomPhysicsShape.GetRadius() * multiplier);
				
			case LightCollider2D.ShadowType.Collider2D:
				return(colliderShape.GetRadius() * multiplier);

			case LightCollider2D.ShadowType.CompositeCollider2D:
				return(compositeShape.GetRadius() * multiplier);

			// case LightCollider2D.shadowType.Mesh:
            // case LightCollider2D.shadowType.SkinnedMesh:
		}

		switch (maskType) {
			case LightCollider2D.MaskType.BumpedSprite:
            case LightCollider2D.MaskType.Sprite:
				return(spriteShape.GetRadius() * multiplier);

			case LightCollider2D.MaskType.SpriteCustomPhysicsShape:
                return (spriteCustomPhysicsShape.GetRadius() * multiplier);

			case LightCollider2D.MaskType.Collider2D:
				return(colliderShape.GetRadius() * multiplier);

			//case LightCollider2D.MaskType.CompositeCollider:
			//	return(compositeShape.GetRadius() * multiplier);
        }

		return(1000f);
	}
	
	public List<MeshObject> GetMeshes() {
		switch(maskType) {
			case LightCollider2D.MaskType.SpriteCustomPhysicsShape:
				return(spriteCustomPhysicsShape.GetMeshes());

			case LightCollider2D.MaskType.Collider2D:
				return(colliderShape.GetMeshes());
		
			case LightCollider2D.MaskType.CompositeCollider2D:
				return(compositeShape.GetMeshes());
				
			case LightCollider2D.MaskType.MeshRenderer:
				return(meshShape.GetMeshes());

			case LightCollider2D.MaskType.SkinnedMeshRenderer:
				return(skinnedMeshShape.GetMeshes());

		}
	
		return(null);
	}

	public List<Polygon2D> GetPolygonsLocal() {
		switch(shadowType) {
			case LightCollider2D.ShadowType.SpriteCustomPhysicsShape:
				return(spriteCustomPhysicsShape.GetPolygonsLocal());

			case LightCollider2D.ShadowType.Collider2D:
				return(colliderShape.GetPolygonsLocal());

			case LightCollider2D.ShadowType.CompositeCollider2D:
				return(compositeShape.GetPolygonsLocal());

			case LightCollider2D.ShadowType.MeshRenderer:
				return(null);

			case LightCollider2D.ShadowType.SkinnedMeshRenderer:
				return(null);
		}

		return(null);
	}

	public List<Polygon2D> GetPolygonsWorld() {
		switch(shadowType) {
			case LightCollider2D.ShadowType.SpriteCustomPhysicsShape:
				return(spriteCustomPhysicsShape.GetPolygonsWorld());

			case LightCollider2D.ShadowType.Collider2D:
				return(colliderShape.GetPolygonsWorld());

			case LightCollider2D.ShadowType.CompositeCollider2D:
				return(compositeShape.GetPolygonsWorld());

			case LightCollider2D.ShadowType.MeshRenderer:
				return(meshShape.GetPolygonsWorld());
				
			case LightCollider2D.ShadowType.SkinnedMeshRenderer:
				return(skinnedMeshShape.GetPolygonsWorld());
		}

		return(null);
	}
}