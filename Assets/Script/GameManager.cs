using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

/*
 * Name: Juliana Mills 
 * Date: 12/16/26
 * Function: Handles the combination of fruits and adds score
 */

public class GameManager : MonoBehaviour
{
    //Array
    public GameObject[] fruitObj; //stores all the current fruits

    //New fruit spawning
    public int newFruit = 0; //Checks if new fruit has been combines
    public int whichFruit = 0; //Checks the enum of which fruit it is that has spawned
    public Vector3 combinePos; //Position of where a new fruit will spawn once they combine

    //Score and main menu
    private int score = 0;
    private int highScore = 0;

    //TMP
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    [Header("MenuScreens")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;



    public static GameManager instance {  get; private set; } //singleton instance

    private void Awake()
    {
        if (instance != null && instance != this) //If there is another instance already, deletes this instance
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }

    private void Start()
    {
        highScore = LoadHighScore();
        highScoreText.text = highScore.ToString();
        AudioPlayer.instance.BGMStart();
        Time.timeScale = 1;
        SpawnerCloud.instance.isPaused = false;
    }

    /// <summary>
    /// If 2 fruits with the same tag touch, making newFruit = 2, instantiates the next fruit in the array and adds score based on tag number
    /// </summary>
    public void CombineFruit()
    {
        if (newFruit == 2)
        {
            newFruit = newFruit - 2;
            Instantiate(fruitObj[whichFruit + 1], combinePos, fruitObj[0].transform.rotation);
            AddScore();
            AudioPlayer.instance.PopSound();
        }
    }

    /// <summary>
    /// Adds to score when called. If score is greater equal to high score, will update high score in player prefs
    /// </summary>
    public void AddScore ()
    {
        score += whichFruit + whichFruit + 2;

        if (score >= highScore) //Checks if score is high score
        {
            highScore = score;
            SaveHighScore(highScore); //Saves high score to player prefs
            highScoreText.text = highScore.ToString();
        }
        //Updates the UI for score, regardless of if score is high score
        scoreText.text = score.ToString();
        highScoreText.text = highScore.ToString();
    }
    
    /// <summary>
    /// Loads the high score upon start
    /// </summary>
    /// <returns></returns>
    private int LoadHighScore()
    {
        return PlayerPrefs.GetInt("highscore", 0);
    }

    /// <summary>
    /// Saves the high score
    /// </summary>
    /// <param name="newScore"></param>
    private void SaveHighScore(int newScore)
    {
        PlayerPrefs.SetInt("highscore", newScore);
    }

    /// <summary>
    /// Makes the game over panel visible
    /// </summary>
    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        SpawnerCloud.instance.isPaused = true;
        AudioPlayer.instance.BGMStop();
        AudioPlayer.instance.GameOverSound();
    }

    /// <summary>
    /// Makes the pause panel visible
    /// </summary>
    public void ShowPauseMenu()
    {
        pausePanel.SetActive(true);
        SpawnerCloud.instance.isPaused = true;
        AudioPlayer.instance.BGMPause();
        Time.timeScale = 0;
    }

    /// <summary>
    /// Hides the pause menu
    /// </summary>
    public void HidePauseMenu()
    {
        pausePanel.SetActive(false);
        StartCoroutine(UnpauseDelay());
        AudioPlayer.instance.BGMResume();
        Time.timeScale = 1;
    }

    /// <summary>
    /// Quits the game
    /// </summary>
    public void QuitButton()
    {
        Application.Quit(); //Only works in builds, does not work in play mode
    }

    /// <summary>
    /// Resets the level when called
    /// </summary>
    public void RetryButton()
    {
        int currBuildIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene("SuikaLevel");
    }

    /// <summary>
    /// Opens the main menu level
    /// </summary>
    public void MainMenuButton()
    {
        SceneManager.LoadScene("MainMenu");
    }

    /// <summary>
    /// Adds a delay so the player doesn't spawn a fruit upon unpausing
    /// </summary>
    /// <returns></returns>
    IEnumerator UnpauseDelay()
    {
        yield return new WaitForSeconds(.5f);
        SpawnerCloud.instance.isPaused = false;
    }
}
