using System;
using System.Collections;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Util;
using ParadoxNotion.Design;
using Shapes;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _ProjectGama.Scripts.Common.Aiming
{
    [Serializable]
    public class PolygonAiming : PlayerAiming
    {
        public PolygonAiming() : base()
        {
            abortOnRightClick = true;
        }
        
        public Color aimColor = Color.gray;

        public PolylineJoins polylineJoins;

        public float lineThickness = 0.1f;

        public bool fillPolygonWithColor;

        [Sirenix.OdinInspector.ShowIf("fillPolygonWithColor")]
        public Color polygonColorStart = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        
        [Sirenix.OdinInspector.ShowIf("fillPolygonWithColor")]
        public Color polygonColorEnd = new Color(0.5f, 0.5f, 0.5f, 0.5f);

        [Sirenix.OdinInspector.ShowIf("fillPolygonWithColor")]
        public float polygonTransientRange = 2f;
        
        public override IEnumerator AimingTick(Entity entity)
        {
            var mousePos = Utils.GetMousePosition();
            var entityPos = entity.GetPosition();
            var dir = (mousePos - entityPos).normalized;
            /*
                + opravit rozsah 2x3 police
                + dokonaly clovek buff
            */
            PolylinePath polylinePath = new PolylinePath();
            PolygonPath polygonPath = new PolygonPath();
            
            var points = Utils.TransformLocalToWorldPoint(entity.GetPosition(), Utils.LookRotationAlternative(mousePos, entityPos), Vector3.one, entity.aimingState.polygonPositions);
            polygonPath.AddPoints(points);
            polylinePath.AddPoints(points);
            ShapesDrawer.Draw(() => Shapes.Draw.Polyline(polylinePath, true, lineThickness, polylineJoins, aimColor), 0.1f, entity.gameObject, false, "polygon" + entity.aimingState.id);

            if (fillPolygonWithColor)
            {
                ShapesDrawer.Draw(() => Shapes.Draw.PolygonFillLinear(polygonPath, entityPos, entityPos + (dir * polygonTransientRange), polygonColorStart, polygonColorEnd, FillSpace.World), 0.1f, entity.gameObject, false, "fill" + entity.aimingState.id);
            }
                
            yield return null;
        }

        public override ClickAimResult OnLeftClick(Entity entity)
        {
            entity.aimingState.confirmed = true;
            entity.aimingState.position = Utils.GetMousePosition();
            entity.aimingState.callback?.Invoke(AimingCallbackType.Confirm);

            return ClickAimResult.StopAiming;
        }

        public override void OnCancel(Entity entity)
        {
            ShapesDrawer.Remove("polygon" + entity.aimingState.id);
            ShapesDrawer.Remove("fill" + entity.aimingState.id);
        }
    }

    public enum PolygonAimingStyle
    {
        Solid,
        Dashed
    }
}