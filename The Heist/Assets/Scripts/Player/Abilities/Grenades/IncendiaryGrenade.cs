using System.Collections;
using UnityEngine;

public class IncendiaryGrenade : GrenadeBase
{
    [SerializeField]
    private PoolData fireZones;
    private Vector3 zoneSize;
    
    private float visualTimer = 5f;
    
    private GameObject zone;
    GrenadeType type;
    
    private bool HasExplode = false;
    public override void OnCollisionEnter(Collision collision)
    {
        base.OnCollisionEnter(collision);
        Explode(radius, GrenadeType.Incendiary);
    }

    public override void Explode(float radius, GrenadeType grenadeType)
    {
        if (HasExplode) return;
        
        zone = Pooler.Istance.GetPooledObject(fireZones);
        zone.transform.position = transform.position; 
        zone.transform.localScale = zoneSize = new Vector3(radius, 0.05f, radius);
        type = grenadeType;
        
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
