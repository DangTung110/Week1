using UnityEngine;

public class Menu : MonoBehaviour
{
    public string name;
    public void Open()
    {
        gameObject.SetActive(true);
    }
    public void Close()
    {
        gameObject.SetActive(false);
    }
}
