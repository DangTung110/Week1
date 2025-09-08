using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerInfo playerInfo;
    public static int hp;
    public static bool isGameOver;

    [SerializeField] private GameObject bloodUI;
    [SerializeField] private TMP_Text hpText;
    // Start is called before the first frame update
    void Start()
    {
        hp = playerInfo.hp;
        isGameOver = false;
        bloodUI.SetActive(false);
    }
    private void Update()
    {
        hpText.text = "+" + hp;
        if (isGameOver)
        {
            SceneManager.LoadScene(Scene.GAME_SCENE);
        }
    }

    public IEnumerator TakeDamage(int damage)
    {
        bloodUI.SetActive(true);
        hp -= damage;
        if (hp <= 0)
        {
            isGameOver = true;
        }
        yield return new WaitForSeconds(0.5f);
        bloodUI.SetActive(false);
    }
}
