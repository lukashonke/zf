using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Extensions;
using Pathfinding;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities
{
    public abstract class Entity : MonoBehaviour
    {
        public GameObject parentEntity;

        public Team Team;
        public int Hp;
        public bool isAlive;

        public Entity()
        {
            
        }

        // Start is called before the first frame update
        public virtual void Start()
        {
            isAlive = true;
        }

        public virtual void FixedUpdate()
        {
        }

        // Update is called once per frame
        public virtual void Update()
        {
            //Debug.DrawLine(this.transform.position, this.transform.position + GetForwardVector(), Color.red, 1f);
        }

        public Vector3 GetPosition()
        {
            return this.transform.position;
        }

        public virtual void OnCollisionEnter2D(Collision2D collision)
        {

        }

        public virtual void OnCollisionExit2D(Collision2D collision)
        {

        }

        public virtual void OnCollisionStay2D(Collision2D collision)
        {

        }

        public virtual void DealDamage(int damage, Entity dealer)
        {
            Hp -= damage;

            if (Hp <= 0)
            {
                //TODO die
                //GameObject.Destroy(this.gameObject);
                isAlive = false;
            }
        }

        public virtual void OnAnimationEvent(int eventId)
        {
            
        }

        public Vector3 GetForwardVector()
        {
            return Utils.Utils.GetHeading(this.transform);
        }

        public Vector3 GetForwardVector(int angle)
        {
            if (angle == 0)
                return GetForwardVector();

            return Quaternion.Euler(new Vector3(0, 0, angle)) * GetForwardVector();
        }

        public bool IsFriendly(Entity target)
        {
            return this.Team == target.Team;
        }

        public void UpdatePathfindingGraph()
        {
            var xpos = this.transform.position;
            var bounds = new Bounds(xpos, new Vector3(this.transform.localScale.x, this.transform.localScale.y));

            //var newTile = currentTilemap.GetTile(posInt) as Tile;
            AstarPath.active.UpdateGraphs(bounds);
        }
    }
}
