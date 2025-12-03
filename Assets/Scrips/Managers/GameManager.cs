using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Rendering;


public class GameManager : MonoBehaviour
{
    public GameObject victoryCanvas;

    public int coins;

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
        Time.timeScale = 1; // Reactivar juego
        AudioManager.instance?.UnMute(); // Reactivar música

    }

    public void PauseGame()
    {
        isPaused = !isPaused;
        if(isPaused)
        {
            Time.timeScale = 0;
            if(AudioManager.instance != null)
            {
                AudioManager.instance.Mute();
            }
        }
        else
        {
            Time.timeScale = 1;
            if(AudioManager.instance != null)
            {
                AudioManager.instance.UnMute();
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
