using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Gamemanager : MonoBehaviour
{
    public TextMeshProUGUI playInfoText;
    public Button restartbutton;
    public int score = 0;
    public static int bestscore = 0;
    public void AddScore(int value = 1)
    {
        score += value;
        if (score > bestscore)
        {
            bestscore = score;
        }
    }
    public void Gameover()
    {
        Time.timeScale = 0;
    }
    public void Restart()
    {
        SceneManager.LoadScene("MainScene");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        restartbutton.onClick.AddListener(Restart);
        restartbutton.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        playInfoText.text = $"Score : {score}\n" + $"Best : {bestscore}";
    }
}
