using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] players;
    private void Start()
    {
        foreach (GameObject player in players)
        {
            player.SetActive(false);
        }
    }
    public void GetPlayer(int playerNumber)
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (i == playerNumber)
            {
                Debug.Log(players[i].name);
                players[playerNumber].SetActive(true);
            }
            else
                players[i].SetActive(false);
        }
    }
}
