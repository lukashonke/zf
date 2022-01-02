using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using System;
using UnityEngine;

public interface ILaser
{
    void DisablePrepare();
        
    GameObject Target { get; set; }
    Vector3 TargetPos { get; set; }
}

public class Hovl_Laser : MonoBehaviour, ILaser
{
    public GameObject Target { get; set; }
    public Vector3 TargetPos { get; set; }
    
    public GameObject HitEffect;
    public float HitOffset = 0;
    public bool useLaserRotation = false;

    public float MaxLength;
    private LineRenderer Laser;

    public float MainTextureLength = 1f;
    public float NoiseTextureLength = 1f;
    
    private Vector4 Length = new Vector4(1,1,1,1);
    private bool LaserSaver = false;
    private bool UpdateSaver = false;

    private ParticleSystem[] Effects;
    private ParticleSystem[] Hit;

    void Start ()
    {
        //Get LineRender and ParticleSystem components from current prefab;  
        Laser = GetComponent<LineRenderer>();
        Effects = GetComponentsInChildren<ParticleSystem>();
        Hit = HitEffect.GetComponentsInChildren<ParticleSystem>();
    }

    private RaycastHit2D[] buffer = new RaycastHit2D[1024];
    
    public const int ENEMIES_LAYER = 10;
    public const int SOLDIERS_LAYER = 11;
    public const int DEADBODY_LAYER = 20;
    
    public static int livingLayerMask = 1 << SOLDIERS_LAYER | 1 << ENEMIES_LAYER | 1 << DEADBODY_LAYER;

    void Update()
    {
        Laser.material.SetTextureScale("_MainTex", new Vector2(Length[0], Length[1]));                    
        Laser.material.SetTextureScale("_Noise", new Vector2(Length[2], Length[3]));
        
        //To set LineRender position
        if (Laser != null && UpdateSaver == false)
        {
            Laser.SetPosition(0, transform.position);

            bool hasHit = false;
            
            if (Target != null)
            {
                int count = Physics2D.RaycastNonAlloc(transform.position, (Target.transform.position - transform.position), buffer, MaxLength, livingLayerMask);
                if(count > 0)
                {
                    RaycastHit2D hit = default;
                    for (int i = 0; i < count; i++)
                    {
                        var tempHit = buffer[i];
                        if (tempHit.collider != null && tempHit.collider.gameObject == Target)
                        {
                            hit = tempHit;
                            break;
                        }
                    }

                    if (hit.collider != null)
                    {
                        hasHit = true;
                        
                        //End laser position if collides with object
                        Laser.SetPosition(1, hit.point);

                        HitEffect.transform.position = hit.point + hit.normal * HitOffset;
                    
                        if (useLaserRotation)
                            HitEffect.transform.rotation = transform.rotation;
                        else
                            HitEffect.transform.LookAt(hit.point + hit.normal);

                        foreach (var AllPs in Effects)
                        {
                            if (!AllPs.isPlaying) AllPs.Play();
                        }
                
                        //Texture tiling
                        Length[0] = MainTextureLength * (Vector3.Distance(transform.position, hit.point));
                        Length[2] = NoiseTextureLength * (Vector3.Distance(transform.position, hit.point));
                    }
                }
            }

            if(!hasHit)
            {
                var endPos = TargetPos;
                if (Target != null)
                {
                    endPos = Target.transform.position; 
                }
                
                //End laser position if doesn't collide with object
                Laser.SetPosition(1, endPos);
                
                HitEffect.transform.position = endPos;
                HitEffect.transform.LookAt(endPos);
                
                foreach (var AllPs in Hit)
                {
                    if (AllPs.isPlaying) AllPs.Stop();
                }
                
                //Texture tiling
                Length[0] = MainTextureLength * (Vector3.Distance(transform.position, endPos));
                Length[2] = NoiseTextureLength * (Vector3.Distance(transform.position, endPos));
            }
            
            //Insurance against the appearance of a laser in the center of coordinates!
            if (Laser.enabled == false && LaserSaver == false)
            {
                LaserSaver = true;
                Laser.enabled = true;
            }
        }  
    }

    public void DisablePrepare()
    {
        if (Laser != null)
        {
            Laser.enabled = false;
        }
        UpdateSaver = true;
        
        //Effects can = null in multiply shooting
        if (Effects != null)
        {
            foreach (var AllPs in Effects)
            {
                if (AllPs.isPlaying) AllPs.Stop();
            }
        }
    }
}
