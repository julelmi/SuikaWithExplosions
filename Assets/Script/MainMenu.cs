using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

/*
 * Name: Juliana Mills
 * Date: 12/14/26
 * Function: Lets the player start the game, close the game, and set if they want fruits to explode or not
 */

public class MainMenu : MonoBehaviour
{
    public TMP_Dropdown bombDropdown; //for setting if there is explosions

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
    /// Switches grid size between rectangular grid and square grid
    /// </summary>
    public void SetExplosions()
    {
        switch (bombDropdown.value)
        {
            case 0:
                PlayerPrefs.SetInt("Explosions",1);
                break;
            case 1:
                PlayerPrefs.SetInt("Explosions", 0);
                break;
            default:
                break;
        }
    }

}
