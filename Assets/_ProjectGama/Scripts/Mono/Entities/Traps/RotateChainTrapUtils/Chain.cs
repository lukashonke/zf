using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using UnityEngine;

public class Chain : MonoBehaviour
{
    public RotateChainTrap parent;
    public Rigidbody2D rb;

    void Awake()
    {
        parent = GetComponentInParent<RotateChainTrap>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        parent?.OnHandlePhysicsCollision(collision, rb);
    }

    public void OnCollisionExit2D(Collision2D collision)
    {
    }

    public void OnCollisionStay2D(Collision2D collision)
    {
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        parent?.OnHandleTriggerCollision(collision, rb);
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
    }

    public void OnTriggerStay2D(Collider2D collision)
    {
    }

}
