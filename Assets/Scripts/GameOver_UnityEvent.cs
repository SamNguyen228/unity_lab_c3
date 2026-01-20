using UnityEngine;

public class GameOver_UnityEvent : MonoBehaviour
{
    public GameObject gameOverText;

    public void ShowGameOver()
    {
        gameOverText.SetActive(true);
        Time.timeScale = 0f;
    }
}
