using System;
using System.Collections;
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
    public class LineAiming : PlayerAiming
    {
        public LineAiming() : base()
        {
            abortOnRightClick = true;
        }
        
        public float maxLength = 1f;

        public bool fixedLength;

        public bool displayMaxDistanceRing = true;

        public LineAimingStyle lineStyle;

        public Color aimColor = Color.gray;

        public DashStyle dashLineStyle;
        public DashStyle dashRingStyle;

        public bool showTargetRing = true;
        
        [Sirenix.OdinInspector.ShowIf("showTargetRing")]
        public float targetRingRadius = 0.3f;

        public float lineThickness = 0.1f;
        
        public override IEnumerator AimingTick(Entity entity)
        {
            Vector3 from = entity.GetPosition();
            Vector3 to = GetTo(entity);

            if (displayMaxDistanceRing)
            {
                ShapesDrawer.Draw(() => Shapes.Draw.RingDashed(from, Quaternion.Euler(0, 0, Time.unscaledTime % 360), dashRingStyle, maxLength, lineThickness, aimColor), 0.1f, entity.gameObject, false, "radius" + entity.aimingState.id);
            }
            
            switch (lineStyle)
            {
                case LineAimingStyle.Solid:
                    ShapesDrawer.Draw(() => Shapes.Draw.Line(from, to, lineThickness, aimColor), 0.1f, entity.gameObject, false, "line" + entity.aimingState.id);

                    if (showTargetRing)
                    {
                        ShapesDrawer.Draw(() => Shapes.Draw.Ring(to, Quaternion.identity, targetRingRadius, lineThickness, aimColor), 0.1f, entity.gameObject, false, "target" + entity.aimingState.id);
                    }
                    break;
                case LineAimingStyle.Dashed:
                    ShapesDrawer.Draw(() => Shapes.Draw.LineDashed(from, to, dashLineStyle, lineThickness, aimColor), 0.1f, entity.gameObject, false, "line" + entity.aimingState.id);

                    if (showTargetRing)
                    {
                        ShapesDrawer.Draw(() => Shapes.Draw.Ring(to, Quaternion.identity, targetRingRadius, lineThickness, aimColor), 0.1f, entity.gameObject, false, "target" + entity.aimingState.id);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
                
            yield return null;
        }

        private Vector3 GetTo(Entity entity)
        {
            var mousePos = Utils.GetMousePosition();
            var entityPos = entity.GetPosition();
            var direction = (mousePos - entityPos).normalized;

            Vector3 to;
            
            if (fixedLength)
            {
                to = entityPos + (direction * maxLength);
            }
            else
            {
                var dist = Utils.Dist1(entityPos, mousePos);
                
                to = entityPos + (direction * Math.Min(maxLength, dist));
            }

            return to;
        }

        public override ClickAimResult OnLeftClick(Entity entity)
        {
            entity.aimingState.confirmed = true;
            entity.aimingState.position = GetTo(entity);
            entity.aimingState.callback?.Invoke(AimingCallbackType.Confirm);

            return ClickAimResult.StopAiming;
        }

        public override void OnCancel(Entity entity)
        {
            ShapesDrawer.Remove("radius" + entity.aimingState.id);
            ShapesDrawer.Remove("line" + entity.aimingState.id);
            ShapesDrawer.Remove("target" + entity.aimingState.id);
        }
    }

    public enum LineAimingStyle
    {
        Solid,
        Dashed
    }
}