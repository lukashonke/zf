using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GizmosHelper {

	static public void DrawRect(Vector3 position, Rect rect) {
		Vector3 p0 = new Vector3(rect.x, rect.y, position.z);
		Vector3 p1 = new Vector3(rect.x + rect.width, rect.y, position.z);
		Vector3 p2 = new Vector3(rect.x + rect.width, rect.y + rect.height, position.z);
		Vector3 p3 = new Vector3(rect.x, rect.y + rect.height, position.z);

        Gizmos.DrawLine(p0, p1);
		Gizmos.DrawLine(p1, p2);
		Gizmos.DrawLine(p2, p3);
		Gizmos.DrawLine(p3, p0);
    }

    static public void DrawCircle(Vector3 position, float rotation, float angle, float size) {
        Vector3 center = position;
		int step = 10;

		int start = -(int)(angle / 2);
		int end = (int)(angle / 2);

		for(int i = start; i < end; i += step) {
			float rot = i + 90 + rotation;

			Vector3 pointA = center;
			float rotA = rot * Mathf.Deg2Rad;
			pointA.x += Mathf.Cos(rotA) * size;
			pointA.y += Mathf.Sin(rotA) * size;


			Vector3 pointB = center;
			float rotB = (rot + step) * Mathf.Deg2Rad;
			pointB.x += Mathf.Cos(rotB) * size;
			pointB.y += Mathf.Sin(rotB) * size;

			Gizmos.DrawLine(pointA, pointB);

			if (angle < 360 && angle > 0) {
				if (i == start) {
					Gizmos.DrawLine(pointA, center);
				}

				if (i + step > end) {
					Gizmos.DrawLine(pointB, center);
				}
			}
		}
    }

    static public void DrawPolygons(List<Polygon2D> polygons, Vector3 position) {
        foreach(Polygon2D polygon in polygons) {
            DrawPolygon(polygon, position);
        }
    }

	static public void DrawPolygon(Polygon2D polygon, Vector3 position) {
		for(int i = 0; i < polygon.pointsList.Count; i++) {
			Vector2D p0 = polygon.pointsList[i];
			Vector2D p1 = polygon.pointsList[(i + 1) % polygon.pointsList.Count];

			Vector3 a = new Vector3((float)p0.x, (float)p0.y, position.z);
			Vector3 b = new Vector3((float)p1.x, (float)p1.y, position.z);

			Gizmos.DrawLine(a, b);
		}
    }
}