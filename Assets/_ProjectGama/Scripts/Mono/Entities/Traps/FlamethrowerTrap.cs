using System.Collections;
using System.Collections.Generic;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using UnityEngine;

public class FlamethrowerTrap : ShootingTrap
{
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
