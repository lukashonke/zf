using UnityEngine;

namespace Assets._ProjectGama.Scripts.Interfaces
{
    public interface ITriggerable
    {
        bool IsTriggered { get; set; }

        Vector3 GetPosition();

        bool IsPlaceholder();

        Transform GetTransform();

        void RefreshTrigger();

        void OnCollisionEnter2D(Collision2D collision);
        void OnCollisionExit2D(Collision2D collision);
        void OnCollisionStay2D(Collision2D collision);

        void OnTriggerEnter2D(Collider2D collision);
        void OnTriggerExit2D(Collider2D collision);
        void OnTriggerStay2D(Collider2D collision);
    }
}
