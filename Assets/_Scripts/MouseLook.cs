using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float mouseSentivity = 300f;
    [SerializeField] private Transform playerBody;
    private float xRotation;
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    // Update is called once per frame
    void Update()
    {
        CamMovement();
    }
    private void CamMovement()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSentivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSentivity;
        xRotation -= mouseY * Time.deltaTime;
        xRotation = Mathf.Clamp(xRotation, -90, 90);
        transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        playerBody.Rotate(Vector3.up * mouseX * Time.deltaTime);
    }
}
