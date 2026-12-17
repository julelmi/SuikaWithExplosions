using UnityEngine;

/*
 * Name: Juliana Mills 
 * Date: 12/16/26
 * Function: Handles sound effects and BGM
 */

public class AudioPlayer : MonoBehaviour
{
    public static AudioPlayer instance { get; private set; } //singleton instance

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource popSource;
    [SerializeField] private AudioSource gameOverSource;
    [SerializeField] private AudioSource hissSource;
    [SerializeField] private AudioSource explosionSource;
    [SerializeField] private AudioSource defuseSource;


    /// <summary>
    /// Prevents audio from playing before called
    /// </summary>
    private void OnValidate()
    {
        if (bgmSource == null) return;
        if (popSource == null) return;
        if (gameOverSource == null) return;
        if (explosionSource == null) return;
        if (hissSource == null) return;
        if (defuseSource == null) return;

        bgmSource.playOnAwake = false;
        popSource.playOnAwake = false;
        gameOverSource.playOnAwake = false;
        explosionSource.playOnAwake = false;
        hissSource.playOnAwake = false;
        defuseSource.playOnAwake = false;
    }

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

    /// <summary>
    /// Plays the BGM when called
    /// </summary>
    public void BGMStart()
    {
        bgmSource.Play();
    }

    /// <summary>
    /// Stops the BGM when called
    /// </summary>
    public void BGMStop()
    {
        bgmSource.Stop();
    }

    /// <summary>
    /// Pauses the BGM when called
    /// </summary>
    public void BGMPause()
    {
        bgmSource.Pause();
    }

    /// <summary>
    /// Unpauses the BGM when called
    /// </summary>
    public void BGMResume()
    {
        bgmSource.UnPause();
    }

    /// <summary>
    /// Plays the pop sound when called
    /// </summary>
    public void PopSound()
    {
        popSource.Play();
    }


    /// <summary>
    /// Plays the game over sound when called
    /// </summary>
    public void GameOverSound()
    {
        gameOverSource.Play();
    }

    /// <summary>
    /// Plays the hiss sound when called
    /// </summary>
    public void HissSoundStart()
    {
        hissSource.Play();
    }

    /// <summary>
    /// Stops the hiss sound when called
    /// </summary>
    public void HissSoundStop()
    {
        hissSource.Stop();
    }

    /// <summary>
    /// Plays the explosion sound when called
    /// </summary>
    public void ExplosionSound()
    {
        explosionSource.Play();
    }

    /// <summary>
    /// Plays the explosion sound when called
    /// </summary>
    public void DefuseSound()
    {
        defuseSource.Play();
    }

}
