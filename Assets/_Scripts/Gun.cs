using System.Collections;
using TMPro;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] GunInfo gunInfo;
    [SerializeField] private Transform fpsCam;
    private float range;
    private float impactForce;

    private float fireRate;
    private float timeDelay;

    [SerializeField] private ParticleSystem muzzpleFlush;
    [SerializeField] private GameObject impactEffect;

    private string weaponTypeCurrent;
    [SerializeField] private Animator anim;

    private int maxAmmo;
    private int currentAmmo;
    [SerializeField] private TMP_Text ammoText;

    private int damage;
    private void Start()
    {
        range = gunInfo.range;
        impactForce = gunInfo.impactForce;
        fireRate = gunInfo.fireRate;
        maxAmmo = gunInfo.maxAmmo;
        weaponTypeCurrent = gunInfo.name;
        damage = gunInfo.damage;
        timeDelay = fireRate;
        currentAmmo = maxAmmo;
    }
    void Update()
    {
        ammoText.text = currentAmmo.ToString() +"/"+ maxAmmo.ToString();
        timeDelay -= Time.deltaTime;
        if ((Input.GetMouseButtonDown(0) || Input.GetMouseButton(0)) && timeDelay < 0 && currentAmmo > 0)
        {
            Shooting();
            anim.SetBool(AnimationWeapon.IS_SHOOTING, true);
            timeDelay = fireRate;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            anim.SetBool(AnimationWeapon.IS_SHOOTING, false);
        }
        if (currentAmmo <= 0 || Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(ReloadAmmo());
            anim.SetBool(AnimationWeapon.IS_SHOOTING, false);
        }
    }
    private void Shooting()
    {
        RaycastHit hit;
        muzzpleFlush.Play();
        SetAnimationWeapon(weaponTypeCurrent);
        if (Physics.Raycast(fpsCam.position + fpsCam.forward, fpsCam.forward, out hit, range))
        {
            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * impactForce);
            }
            Enemy enemy = hit.transform.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                return;
            }
            Quaternion impactRotation = Quaternion.LookRotation(hit.normal);
            GameObject impact = Instantiate(impactEffect, hit.point, impactRotation);
            impact.transform.parent = hit.transform;
            Destroy(impact, 3f);
        }
        currentAmmo --;
    }
    private IEnumerator ReloadAmmo()
    {
        anim.SetTrigger(AnimationWeapon.RELOAD);
        yield return new WaitForSeconds(0.75f);
        currentAmmo = maxAmmo;
    }
    private void SetAnimationWeapon(string weaponType)
    {
        if (weaponType == WeaponType.PISTOL)
            anim.SetTrigger(AnimationWeapon.SHOOT_PISTOL);
        else if (weaponType == WeaponType.HEAVY)
            anim.SetTrigger(AnimationWeapon.SHOOT_HEAVY);
        else if (weaponType == WeaponType.SNIPER)
            anim.SetTrigger(AnimationWeapon.SHOOT_SNIPER);
    }
}
