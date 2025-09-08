using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject bullet;
    public Transform bulletPoint;
    private int hp;
    [SerializeField] private EnemyInfo enemyInfo;

    public Animator animator;
    private void Start()
    {
        hp = enemyInfo.hp;
    }
    public void Shoot()
    {
        Rigidbody rb = Instantiate(bullet, bulletPoint.position, Quaternion.identity).GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * 40f, ForceMode.Impulse);
        rb.AddForce(transform.up * 7f, ForceMode.Impulse);
    }
    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp < 0)
        {
            animator.SetTrigger(AnimationEnemy.DEATH);
            GetComponent<CapsuleCollider>().enabled = false;
        }
        else
        {
            animator.SetTrigger(AnimationEnemy.DAMAGE);
        }
    }
}
