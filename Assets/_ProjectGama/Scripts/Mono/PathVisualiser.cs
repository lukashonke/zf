using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using Shapes;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class PathVisualiser : Entity
    {
        public void Start()
        {
            StartCoroutine(ShowPathCoroutine());
        }

        public override void RegisterObject(GameObject prefab)
        {
        }

        public override void UnregisterObject()
        {
        }

        public IEnumerator ShowPathCoroutine()
        {
            var waiter = new WaitForSecondsRealtime(3f);
            while (true)
            {
                UpdatePath();

                yield return waiter;
            }
        }

        private Entity GetTarget()
        {
            return Utils.GetAttackPlayerEntity(transform.position);
        }

        private bool lookingForPath = false;

        private void UpdatePath()
        {
            var target = GetTarget();

            if (target == null) return;
            /*var prefab = Gamesystem.Instance.zombiePrefab;

            var entity = prefab.GetComponentInChildren<Entity>();

            if (entity != null) entity.isBuildingPlaceholder = true;
            var newPlaceholder = Gamesystem.CreateObject(prefab, false);
            if (entity != null) entity.isBuildingPlaceholder = false;

            var seeker = newPlaceholder.GetComponent<Seeker>();*/

            var seeker = this.GetComponent<Seeker>();

            var targetPosition = Utils.GenerateRandomPositionAround(target.transform.position, 0.1f, 0f);

            lookingForPath = true;

            StartCoroutine(Utils.FindEnemyInfoPath(this, seeker, transform.position, targetPosition, path =>
            {
                if (this.GetComponent<RaycastModifier>().enabled)
                {
                    this.GetComponent<RaycastModifier>().Apply(path);
                }

                lookingForPath = false;
                PolylinePath polylinePath = new PolylinePath();
                polylinePath.AddPoints(path.vectorPath);
                ShapesDrawer.Draw(() => Shapes.Draw.Polyline(polylinePath, new Color(.5f, .5f, .5f, .5f)), 3.5f, this.gameObject, false, NotificationConstants.VisualiseGlobalZombieBaitPath.ToString());
            }));

            //Destroy(newPlaceholder);
        }
        
        public override bool CanReceiveGlobalUpgrade()
        {
            return false;
        }
    }
}
