using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public Menu[] menus;

    void Start()
    {
        OpenMenu(MenuName.START);
    }

    public void OpenMenu(string name)
    {
        foreach (Menu menu in menus)
        {
            if (menu.name == name) 
            {
                menu.Open();
            }
            else
            {
                menu.Close();
            }
        }
    }
    public void GamePlay()
    {
        SceneManager.LoadScene("GameScene");
    }
}
