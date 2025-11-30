using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class cshUIManager : MonoBehaviour
{
    [SerializeField]
    GameObject gameOverUI;

    [SerializeField]
    GameObject VictoryUI;

    [SerializeField]
    Button restartButton;
    [SerializeField]
    float playTime;
    public GameObject Player;

    public TextMeshProUGUI hptext;
    public TextMeshProUGUI PlayTimetxt;
    public TextMeshProUGUI ScoreText;
    public Image hpImage;
    float score;
    [SerializeField]
    float bulletDestroyScore = 80f;
    [SerializeField]
    float healScore = 20f;
    [SerializeField]
    float bulletFireScore = 30f;
    float gameTime;
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        gameTime = 0.0f;
        gameOverUI.SetActive(false);
        VictoryUI.SetActive(false);

        restartButton.onClick.RemoveAllListeners();
        restartButton.onClick.AddListener(RestartGame);
    }

    // Update is called once per frame
    void Update()
    {
        gameTime += Time.deltaTime;
        PlayTimetxt.text = $"Time : {gameTime.ToString("F2")}";
        //hptext.text = "HP : " + Player.GetComponent<cshPlayerController>().HP;
        hpImage.fillAmount = Player.GetComponent<cshPlayerController>().HP / Player.GetComponent<cshPlayerController>().maxHP;
        if(gameTime >= playTime)
        {
            ShowVictoryUI();
        }
        if (hpImage.fillAmount <= 0.0f && !gameOverUI.activeSelf)
        {
            ShowGameOverUI();
        }
    }
    public void ShowGameOverUI()
    {
        Time.timeScale = 0f;
        gameOverUI.SetActive(true);
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Homework");
    }
    void ShowVictoryUI()
    {
        Time.timeScale = 0f;
        VictoryUI.SetActive(true);
    }
    private void OnDestroy()
    {
        restartButton.onClick.RemoveListener(RestartGame);
    }
    public void AddScore(string s)
    {
        switch(s)
        {
            case "heal":
                score += healScore;
                break;
            case "bulletDestroy":
                score += bulletDestroyScore;
                break;
            case "bulletFire":
                score += bulletFireScore;
                break;
        }
        ScoreText.text = "Score : " + score;
    }
}
