using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LightSettings;

namespace EventHandling {

    public class Object {
        public List<LightCollider2D> lightignEventCache = new List<LightCollider2D>();
		public List<LightCollision2D> collisions = new List<LightCollision2D>();

		public void Update(Light2D lightingSource, bool useColliders, bool useTilemapColliders) {
			if (lightingSource == null) {
				return;
			}
			
			collisions.Clear();

			EventHandling.Collider.GetCollisions(collisions, lightingSource);
			
			if (useColliders) {
				EventHandling.Collider.RemoveHiddenCollisions(collisions, lightingSource);
			}

			if (useTilemapColliders) {
				EventHandling.Tilemap2D.RemoveHiddenCollisions(collisions, lightingSource);
			}
			
			

			if (collisions.Count < 1) {
				for(int i = 0; i < lightignEventCache.Count; i++) {
					LightCollider2D collider = lightignEventCache[i];
					
					LightCollision2D collision = new LightCollision2D();
					collision.light = lightingSource;
					collision.collider = collider;
					collision.points = null;
					collision.state = LightEventState.OnCollisionExit;

					collider.CollisionEvent(collision);
				}

				lightignEventCache.Clear();

				return;
			}
				
			List<LightCollider2D> eventColliders = new List<LightCollider2D>();

			foreach(LightCollision2D collision in collisions) {
				eventColliders.Add(collision.collider);
			}

			for(int i = 0; i < lightignEventCache.Count; i++) {
				LightCollider2D collider = lightignEventCache[i];
				if (eventColliders.Contains(collider) == false) {
					
					LightCollision2D collision = new LightCollision2D();
					collision.light = lightingSource;
					collision.collider = collider;
					collision.points = null;
					collision.state = LightEventState.OnCollisionExit;

					collider.CollisionEvent(collision);
					
					lightignEventCache.Remove(collider);
				}
			}
			
			for(int i = 0; i < collisions.Count; i++) {
				LightCollision2D collision = collisions[i];
				
				if (lightignEventCache.Contains(collision.collider)) {
					collision.state = LightEventState.OnCollision;
				} else {
					collision.state = LightEventState.OnCollisionEnter;
					lightignEventCache.Add(collision.collider);
				}
			
				collision.collider.CollisionEvent(collision);
			}
		}
	}
}