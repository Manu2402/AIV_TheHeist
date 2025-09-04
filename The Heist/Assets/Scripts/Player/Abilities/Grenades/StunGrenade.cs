using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class StunGrenade : GrenadeBase
{
    [SerializeField]
    private PoolData stunZones;
    private Vector3 zoneSize;

    private float visualTimer = 0.5f;
    private float stunnedTimer = 1f;

    private GameObject zone;
    GrenadeType type;

    private bool HasExplode = false;

    public override void OnCollisionEnter(Collision collision)
    {
        base.OnCollisionEnter(collision);
        Explode(radius, GrenadeType.Stun);
    }
    public override void Explode(float radius, GrenadeType grenadeType)
    {
        if (HasExplode) return;

        zone = Pooler.Istance.GetPooledObject(stunZones);
        zone.transform.position = transform.position;
        zone.transform.localScale = zoneSize = new Vector3(radius, 0.05f, radius);
        StartCoroutine(visualDestroy());
        type = grenadeType;

        Collider[] hitted = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider c in hitted)
        {
            if (c.tag == "Soldier")
            {
                var enemy = c.GetComponent<BehaviorTreePoliceOfficer>();
                enemy.StartStunCoroutine(stunnedTimer);
            }
            if (c.tag == "Sniper")
            {
                var enemy = c.GetComponent<BehaviorTreeSniper>();
                enemy.StartStunCoroutine(stunnedTimer);

            }

        }
        HasExplode = true;
        StartCoroutine(visualDestroy());
    }

    IEnumerator visualDestroy()
    {
            zone.SetActive(true);
            yield return new WaitForSeconds(visualTimer);
            zone.SetActive(false);
            HasExplode = false;
            base.Explode(radius, type);
    }

}
