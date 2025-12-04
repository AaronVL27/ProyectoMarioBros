using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Rendering;


public class GameManager : MonoBehaviour
{
    public GameObject victoryCanvas;
    public GameObject pauseCanvas;
    public int coins;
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
        
        SceneManager.LoadScene("InicialMenu");
        
    }


    public void ShowVictory()
    {
        {
            
            victoryCanvas.SetActive(true);

            TMPro.TextMeshProUGUI coinsText =
            victoryCanvas.transform.Find("Panel/CoinsText").GetComponent<TMPro.TextMeshProUGUI>();

            coinsText.text = "collected coins: " + coins.ToString();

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





}
