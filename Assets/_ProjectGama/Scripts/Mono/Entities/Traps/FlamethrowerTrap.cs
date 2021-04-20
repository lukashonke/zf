using System.Collections;
using System.Collections.Generic;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using UnityEngine;

public class FlamethrowerTrap : ShootingTrap
{
    public float throwerWeight = 45f;
    private Vector3 horizontalMovement;
    
    // Start is called before the first frame update
    public override void Awake()
    {
        base.Awake();
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
    }

    public override void Fire(Vector3 target)
    {
        base.Fire(target);

        RaycastHit2D hit1 = Physics2D.Raycast(transform.position, transform.TransformDirection(new Vector3(0, 1)), 10f);
        RaycastHit2D hit2 = Physics2D.Raycast(transform.position, transform.TransformDirection(new Vector3(-1f, 1)), 10f);
        RaycastHit2D hit3 = Physics2D.Raycast(transform.position, transform.TransformDirection(new Vector3(1f, 1)), 10f);
        if (hit1 || hit2 || hit3)
        {
            Debug.Log("hit");
        }
    }

    public override string GetEntityUiTitle() => $"Flamethrower Trap";
    public override string GetUiBriefDescription() => $"Trap that makes grilled zombies and bats.";

    public override string GetUiStatsDescription()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"HP: {hp} / {maxHp}");
        sb.AppendLine($"Ammo: {ammo} / {maxAmmo}");
        return sb.ToString();
    }

    public override GameResource GetDefaultAmmoType() => GameResource.Explosium;
}
