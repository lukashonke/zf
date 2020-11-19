using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CustomPhysicsShapeManager {
	static public Dictionary<Sprite, CustomPhysicsShape> dictionary = new Dictionary<Sprite, CustomPhysicsShape>();

	static public void Clear() {
		dictionary = new Dictionary<Sprite, CustomPhysicsShape>();
	}

	static public CustomPhysicsShape RequesCustomShape(Sprite originalSprite) {
		if (originalSprite == null) {
			return(null);
		}
		
		CustomPhysicsShape shape = null;

		bool exist = dictionary.TryGetValue(originalSprite, out shape);

		if (exist) {
			if (shape == null || shape.GetSprite().texture == null) {
                shape = RequestCustomShapeAccess(originalSprite);
			} 
			return(shape);
		} else {
            shape = RequestCustomShapeAccess(originalSprite);
			return(shape);
		}
    }

    static public CustomPhysicsShape RequestCustomShapeAccess(Sprite originalSprite) {
		CustomPhysicsShape shape = null;

		bool exist = dictionary.TryGetValue(originalSprite, out shape);

		if (exist) {
			if (shape == null || shape.GetSprite().texture == null) {
				dictionary.Remove(originalSprite);

				shape = AddShape(originalSprite);

				dictionary.Add(originalSprite, shape);
			} 
			return(shape);
		} else {		
			shape = AddShape(originalSprite);

			dictionary.Add(originalSprite, shape);

			return(shape);
		}
    }

   static private CustomPhysicsShape AddShape(Sprite sprite) {
        if (sprite == null || sprite.texture == null) {
            return(null);
        }

        CustomPhysicsShape shape = new CustomPhysicsShape();
        shape.SetSprite(sprite);

        return(shape);
    }
}