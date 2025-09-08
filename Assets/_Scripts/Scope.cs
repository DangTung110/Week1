using System.Collections;
using UnityEngine;

public class Scope : MonoBehaviour
{
    private bool isScoped = true;
    [SerializeField] private GameObject scopeUI;
    [SerializeField] private GameObject aimUI;
    [SerializeField] private Animator animator;

    private float fieldCamZoom = 20f;
    private float fieldCamNoZoom = 90f;
    public Camera fpsCam, weaponCam;
    
    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            StartCoroutine(StatusScope());
        }
    }
    private IEnumerator StatusScope()
    {
        animator.SetBool(AnimationWeapon.IS_SCOPED, isScoped);
        yield return new WaitForSeconds(0.25f);
        scopeUI.SetActive(isScoped);
        aimUI.SetActive(!isScoped);
        if (isScoped)
        {
            weaponCam.cullingMask = weaponCam.cullingMask & ~(1 << 11);
            fpsCam.fieldOfView = fieldCamZoom;
        }
        else
        {
            weaponCam.cullingMask = weaponCam.cullingMask | (1 << 11);
            fpsCam.fieldOfView = fieldCamNoZoom;
        }
        isScoped = !isScoped;
    }
}
