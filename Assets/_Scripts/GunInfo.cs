using UnityEngine;

[CreateAssetMenu(fileName = "New Gun", menuName = "Gun")]
public class GunInfo : ScriptableObject
{
    public string name;
    public int range;
    public float impactForce;
    public float fireRate;
    public int maxAmmo;
    public int damage;
}
