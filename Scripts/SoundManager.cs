using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
	public static SoundManager smInstance;

	public AudioSource audioSource;

	public AudioSource musicSource;

	public AudioClip overWorldMusic;

	public AudioClip titleMusic;

	public AudioClip Level1;

	public AudioClip Level2;

	public AudioClip Level3;

	public AudioClip Level4;

	public AudioClip Level5;

	public AudioClip Secret;

	public AudioClip GameOver;

	public AudioClip TreasureGet;

	public AudioClip LoseLife;

	public AudioClip SpearHit;

	public AudioClip SpearThrow;

	public AudioClip SelectBeep;

	public AudioClip EnemyDeath;

	public AudioClip TakeDamage;

	public AudioClip CoinGet;

	public AudioClip EndLevel;

	public AudioClip Prohibit;

	public AudioClip Clang;

	public AudioClip Victory;

	public AudioClip Heal;

	// Volume for each song (0 = silent, 1 = full). 0.2 matches the old single music volume.
	// Changing these during Play mode updates the current song right away, so you can tune by ear.
	[Header("Music Volume")]
	[Range(0f, 1f)] public float titleVolume = 0.2f;

	[Range(0f, 1f)] public float overWorldVolume = 0.2f;

	[Range(0f, 1f)] public float level1Volume = 0.2f;

	[Range(0f, 1f)] public float level2Volume = 0.2f;

	[Range(0f, 1f)] public float level3Volume = 0.2f;

	[Range(0f, 1f)] public float level4Volume = 0.2f;

	[Range(0f, 1f)] public float level5Volume = 0.2f;

	[Range(0f, 1f)] public float secretVolume = 0.2f;

	[Range(0f, 1f)] public float gameOverVolume = 0.2f;

	private AudioClip currentSong;

	private string currentSceneName;

	private void Awake()
	{
		if (smInstance == null)
		{
			smInstance = this;
			Object.DontDestroyOnLoad(gameObject);
		}
		else if (smInstance != this)
		{
			Object.Destroy(gameObject);
			return;
		}
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		AudioClip audioClip = null;
		switch (scene.name)
		{
		case "CircleSelect":
			audioClip = overWorldMusic;
			break;
		case "TitleScreen":
			audioClip = titleMusic;
			break;
		case "Level1":
			audioClip = Level1;
			break;
		case "Level2":
			audioClip = Level2;
			break;
		case "level3":
			audioClip = Level3;
			break;
		case "Level4":
			audioClip = Level4;
			break;
		case "Level5":
			audioClip = Level5;
			break;
		case "Secret":
			audioClip = Secret;
			break;
		case "GameOver":
			audioClip = GameOver;
			break;
		}
		currentSceneName = scene.name;
		musicSource.volume = GetMusicVolume(scene.name);
		if (audioClip != currentSong)
		{
			currentSong = audioClip;
			musicSource.clip = currentSong;
			musicSource.Play();
		}
	}

	private float GetMusicVolume(string sceneName)
	{
		switch (sceneName)
		{
		case "CircleSelect":
			return overWorldVolume;
		case "TitleScreen":
			return titleVolume;
		case "Level1":
			return level1Volume;
		case "Level2":
			return level2Volume;
		case "level3":
			return level3Volume;
		case "Level4":
			return level4Volume;
		case "Level5":
			return level5Volume;
		case "Secret":
			return secretVolume;
		case "GameOver":
			return gameOverVolume;
		default:
			return musicSource.volume;
		}
	}

	// Runs when a value changes in the Inspector: apply the slider live while playing.
	private void OnValidate()
	{
		if (Application.isPlaying && musicSource != null && currentSceneName != null)
		{
			musicSource.volume = GetMusicVolume(currentSceneName);
		}
	}

	public void PlayTreasureGet()
	{
		audioSource.PlayOneShot(TreasureGet);
	}

	public void PlaySpearHit()
	{
		audioSource.PlayOneShot(SpearHit);
	}

	public void PlaySpearThrow()
	{
		audioSource.PlayOneShot(SpearThrow);
	}

	public void PlayLoseLife()
	{
		audioSource.PlayOneShot(LoseLife);
	}

	public void PlaySelectBeep()
	{
		audioSource.PlayOneShot(SelectBeep);
	}

	public void PlayEnemyDeath()
	{
		audioSource.PlayOneShot(EnemyDeath);
	}

	public void PlayTakeDamage()
	{
		audioSource.PlayOneShot(TakeDamage);
	}

	public void PlayCoinGet()
	{
		audioSource.PlayOneShot(CoinGet);
	}

	public void PlayEndLevel()
	{
		audioSource.PlayOneShot(EndLevel);
	}

	public void PlayProhibit()
	{
		audioSource.PlayOneShot(Prohibit);
	}

	public void PlayClang()
	{
		audioSource.PlayOneShot(Clang);
	}

	public void PlayVictory()
	{
		audioSource.PlayOneShot(Victory);
	}

	public void PlayHeal()
	{
		audioSource.PlayOneShot(Heal);
	}
}
