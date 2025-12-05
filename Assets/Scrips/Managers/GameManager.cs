using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Rendering;


public class GameManager : MonoBehaviour
{
    public GameObject victoryCanvas;
    public GameObject pauseCanvas;
    public int coins;
    public int deaths;
    public int enemiesKilled;
    public bool canPause = true;

    public static GameManager Instance {get; private set; }




    [SerializeField] bool isPaused;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }


    public void ChangeScene(string nameNewScene)
    {
        SceneManager.LoadScene(nameNewScene);
        Time.timeScale = 1;
        AudioManager.instance?.UnMute();

    }

    public void PauseGame()
    {


        if (!canPause) return;
        {
            isPaused = !isPaused;
            if (isPaused)
            {

                pauseCanvas.SetActive(true);
                Time.timeScale = 0;
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.Mute();
                }
            }
            else
            {

                pauseCanvas.SetActive(false);
                Time.timeScale = 1;
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.UnMute();
                }

            }

        }


    }

    public void MenuReturn()
    {
        GameManager.Instance.deaths = 0;
        GameManager.Instance.enemiesKilled = 0;
        GameManager.Instance.coins = 0;
        SceneManager.LoadScene("InicialMenu");
        
    }


    public void ShowVictory()
    {
        {
            
            victoryCanvas.SetActive(true);

            TMPro.TextMeshProUGUI deathsText =
            victoryCanvas.transform.Find("Panel/DeathsText").GetComponent<TMPro.TextMeshProUGUI>();

            deathsText.text = "/Deaths: " + deaths.ToString();


            TMPro.TextMeshProUGUI coinsText =
            victoryCanvas.transform.Find("Panel/CoinsText").GetComponent<TMPro.TextMeshProUGUI>();

            coinsText.text = "/collected coins: " + coins.ToString();

            TMPro.TextMeshProUGUI enemiesText =
            victoryCanvas.transform.Find("Panel/EnemiesText").GetComponent<TMPro.TextMeshProUGUI>();

            enemiesText.text = "/Enemies Defeated: " + enemiesKilled.ToString();

            HideHUD();

            canPause = false;

            Time.timeScale = 0;

            if (AudioManager.instance != null)
                AudioManager.instance.Mute();
        }
    }

    public void AddCoin()
    {
        coins++;
    }
    public void AddDeath()
    {
        deaths++;
    }
    public void AddEnemyKill()
    {
        enemiesKilled++;
    }

    public void HideHUD()
    {
        GameObject hud = GameObject.Find("HUDCanvas");
        if (hud != null)
            hud.SetActive(false);
    }




}
