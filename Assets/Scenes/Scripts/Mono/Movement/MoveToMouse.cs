using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Pathfinding;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scenes.Scripts.Mono.Movement
{
    public class MoveToMouse : MonoBehaviour
    {
        Rigidbody2D rb;

        // Use this for initialization
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            bool noUIcontrolsInUse = EventSystem.current.currentSelectedGameObject == null;

            if (Input.GetMouseButton(0) && !MapEditor.IsEnabled() && noUIcontrolsInUse)
            {
                //var collider = this.GetComponent<Collider2D>();

                var worldPoint = Utils.Utils.GetMousePosition();

                var character = this.gameObject.GetEntity() as Character;
                if (character != null)
                {
                    character.ResetMoveTarget(worldPoint);
                }

                //this.GetComponent<Seeker>().StartPath(transform.position, worldPoint, Callback);
            }
        }

        private void Callback(Path p)
        {
            
        }
    }
}
