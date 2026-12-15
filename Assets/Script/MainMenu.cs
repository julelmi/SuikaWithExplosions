using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

/*
 * Name: Juliana Mills
 * Date: 12/14/26
 * Function: Lets the player start the game, close the game, show the tutorial panel, and set if they want fruits to explode or not
 */

public class MainMenu : MonoBehaviour
{
    public TMP_Dropdown bombDropdown; //for setting if there is explosions
    [SerializeField] private GameObject tutorialPanel;

    private void Start()
    {
        SetExplosions();
    }

    /// <summary>
    /// Opens the game level
    /// </summary>
    public void PlayButton()
    {
        SceneManager.LoadScene("SuikaLevel");
    }

    /// <summary>
    /// Quits the game
    /// </summary>
    public void QuitButton()
    {
        Application.Quit(); //Only works in builds, does not work in play mode
    }

    /// <summary>
    /// Makes the tutorial panel visible
    /// </summary>
    public void ShowTutorialMenu()
    {
        tutorialPanel.SetActive(true);
    }

    /// <summary>
    /// Hides the tutorial panel
    /// </summary>
    public void HideTutorialMenu()
    {
        tutorialPanel.SetActive(false);
    }

    /// <summary>
    /// Switches grid size between rectangular grid and square grid
    /// </summary>
    public void SetExplosions()
    {
        switch (bombDropdown.value)
        {
            case 0:
                PlayerPrefs.SetInt("Explosions",1); //Explosions on
                break;
            case 1:
                PlayerPrefs.SetInt("Explosions", 0); //Explosions off
                break;
            default:
                break;
        }
    }

}
