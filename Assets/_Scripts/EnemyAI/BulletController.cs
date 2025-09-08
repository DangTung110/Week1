using UnityEngine;

public class BulletController : MonoBehaviour
{
    public GameObject impactEffect;
    public float radius = 3f;
    public int damage = 15;
    private void OnCollisionEnter(Collision collision)
    {
        GameObject impact = Instantiate(impactEffect, transform.position, Quaternion.identity);
        Destroy(impact, 1f);
        Collider[] cols = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider col in cols)
        {
            if (col.tag == "Player")
            {
                StartCoroutine(FindObjectOfType<PlayerManager>().TakeDamage(damage));
            }
        }
        this.enabled = false;
    }
}
