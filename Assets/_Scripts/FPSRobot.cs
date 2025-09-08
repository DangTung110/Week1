using TMPro;
using UnityEngine;

public class FPSRobot : MonoBehaviour
{
    [SerializeField] TMP_Text ridingMessage;

    [SerializeField] GameObject cube;
    [SerializeField] GameObject normalFPS;
    [SerializeField] GameObject robotFPS;
    // Start is called before the first frame update
    void Start()
    {
        ridingMessage.enabled = true;
        ridingMessage.text = "Press E to exit";
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ExitRobot();
        }
    }
    private void ExitRobot()
    {
        normalFPS.transform.position = transform.position;
        normalFPS.transform.rotation = transform.rotation;
        normalFPS.SetActive(true);
        gameObject.SetActive(false);
        cube.transform.position = normalFPS.transform.position;
        cube.SetActive(true);
    }
}
