using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource musicSource;   // loops the background music
    public AudioSource sfxSource;     // plays one-off sound effects

    [Header("Audio Clips")]
    public AudioClip backgroundMusic;
    public AudioClip collisionSound;
    public AudioClip gameOverSound;
    public AudioClip winSound;
    public AudioClip coinSound;       // PHASE 2
    public AudioClip powerUpSound;    // PHASE 2: shield / magnet

    void Start()
    {
        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    // PHASE 2: a crash that only costs power (music keeps playing)
    public void PlayHit()
    {
        if (collisionSound != null) sfxSource.PlayOneShot(collisionSound);
    }

    public void PlayCoin()
    {
        if (coinSound != null) sfxSource.PlayOneShot(coinSound);
    }

    public void PlayPowerUp()
    {
        if (powerUpSound != null) sfxSource.PlayOneShot(powerUpSound);
    }

    // Collision sound right away, then the game over sound once it finishes
    public void PlayCollisionThenGameOver()
    {
        musicSource.Stop();
        StartCoroutine(CollisionThenGameOver());
    }

    IEnumerator CollisionThenGameOver()
    {
        if (collisionSound != null)
        {
            sfxSource.PlayOneShot(collisionSound);
            yield return new WaitForSecondsRealtime(collisionSound.length);
        }

        if (gameOverSound != null)
        {
            sfxSource.PlayOneShot(gameOverSound);
        }
    }

    public void PlayWin()
    {
        musicSource.Stop();
        if (winSound != null)
        {
            sfxSource.PlayOneShot(winSound);
        }
    }
}