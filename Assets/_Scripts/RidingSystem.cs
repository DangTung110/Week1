using TMPro;
using UnityEngine;

public class RidingSystem : MonoBehaviour
{
    [SerializeField] private GameObject normalFPS;
    [SerializeField] private GameObject robotFPS;
    [SerializeField] private TMP_Text ridingMessage;

    private void OnTriggerEnter(Collider other)
    {
        ridingMessage.enabled = true;
        ridingMessage.text = "Press F to ride The Robot";
    }
    private void OnTriggerExit(Collider other)
    {
        ridingMessage.enabled = false;
    }
    private void OnTriggerStay(Collider other)
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Ride();
        }
    }
    private void Ride()
    {
        robotFPS.transform.position = transform.position;
        robotFPS.transform.rotation = transform.rotation;
        normalFPS.SetActive(false);
        robotFPS.SetActive(true);
        transform.gameObject.SetActive(false);
    }
}
