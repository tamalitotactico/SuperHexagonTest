using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para manejar escenas
using System.Collections;
using System.Collections.Generic;
public class MenuController : MonoBehaviour
{
    public GameObject startScreen;        // Pantalla de inicio
    public GameObject levelSelectScreen;  // Pantalla de selección de niveles
    public GameObject camera1;
    public GameObject camera2;
    public GameObject reinforcedText;

    public GameObject[] levelButtons;    // Botones de niveles (1, 2, 3)
    public string[] levelSceneNames;     // Nombres de las escenas para cada nivel

    private int currentLevelIndex = 0;    // Índice del nivel actual
    private bool inLevelSelectScreen = false; // Si estamos en el selector de niveles
    public AudioSource showLevelsSFX;
    public AudioSource changeLevelSFX;
    public Animator volumeAnimator;
    public HexagonCenter hc;

    // Canciones niveles
    public AudioSource[] levelAudioSources;


    void Start()
    {
        hc.audioSource = levelAudioSources[3];
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!inLevelSelectScreen)
            {
                ShowLevelSelectScreen(); // Ir al selector de niveles
            }
            else
            {
                PlaySelectedLevel(); // Jugar el nivel seleccionado
            }
        }

        if (inLevelSelectScreen)
        {
            // Navegar por niveles con las flechas
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                ChangeLevel(1);
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                ChangeLevel(-1);
            }

            // Regresar a la pantalla de inicio con Escape
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ShowStartScreen();
            }
        }
    }

    public void PlaySelectedAudio(int index)
    {
        if (index < 0 || index >= levelAudioSources.Length)
        {
            Debug.LogWarning("Índice fuera de rango.");
            return;
        }

        // Iterar sobre todos los AudioSources
        for (int i = 0; i < levelAudioSources.Length; i++)
        {
            if (i == index)
            {
                // Asegurarse de que el seleccionado esté activo y reproducirlo si no lo está
                if (!levelAudioSources[i].isPlaying)
                {
                    levelAudioSources[i].volume = 1f; // Asegurar que el volumen esté al máximo
                    levelAudioSources[i].Play();
                }
            }
            else if (levelAudioSources[i].isPlaying)
            {
                // Gradualmente detener otros audios activos
                StartCoroutine(FadeOut(levelAudioSources[i]));
            }
        }
    }

    private IEnumerator FadeOut(AudioSource audioSource, float fadeDuration = .2f)
    {
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.deltaTime / fadeDuration;
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVolume; // Restaurar el volumen original para el futuro
    }



    void ShowStartScreen()
    {
        // Muestra la pantalla de inicio y oculta la de selección de niveles
        startScreen.SetActive(true);
        levelSelectScreen.SetActive(false);
        inLevelSelectScreen = false;

        camera1.SetActive(true);
        camera2.SetActive(false);
        reinforcedText.SetActive(true);
    }

    void ShowLevelSelectScreen()
    {
        showLevelsSFX.Play();
        reinforcedText.SetActive(false);

        // Muestra la pantalla de selección de niveles y oculta la de inicio
        startScreen.SetActive(false);
        levelSelectScreen.SetActive(true);
        inLevelSelectScreen = true;

        // Asegúrate de que el primer nivel esté activo al comenzar
        SetActiveLevel(0);

        camera1.SetActive(false);
        camera2.SetActive(true);
    }

    void ChangeLevel(int direction)
    {
        changeLevelSFX.Play();

        // Cambia el nivel según la dirección (1: derecha, -1: izquierda)
        currentLevelIndex += direction;

        // Si el índice excede el número de niveles, regresa al principio o al final
        if (currentLevelIndex >= levelButtons.Length)
        {
            currentLevelIndex = 0; // Volver al primer nivel
        }
        else if (currentLevelIndex < 0)
        {
            currentLevelIndex = levelButtons.Length - 1; // Volver al último nivel
        }

        SetActiveLevel(currentLevelIndex);
    }

    void SetActiveLevel(int index)
    {
        // Desactiva todos los niveles
        foreach (var button in levelButtons)
        {
            button.SetActive(false);
        }

        // Activa solo el nivel en el índice actual
        if (index >= 0 && index < levelButtons.Length)
        {
            hc.audioSource = levelAudioSources[index];
            switch (index)
            {
                case 0:
                    volumeAnimator.SetTrigger("ShowLevel1");
                    break;
                case 1:
                    volumeAnimator.SetTrigger("ShowLevel2");
                    break;
                case 2:
                    volumeAnimator.SetTrigger("ShowLevel3");
                    break;
                case 3:
                    volumeAnimator.SetTrigger("ShowLevel4");
                    break;
            }
            levelButtons[index].SetActive(true);
        }
    }

    void PlaySelectedLevel()
    {
        // Carga la escena correspondiente al nivel seleccionado
        if (currentLevelIndex >= 0 && currentLevelIndex < levelSceneNames.Length)
        {
            SceneManager.LoadScene(levelSceneNames[currentLevelIndex]);
        }
        else
        {
            Debug.LogWarning("Índice de nivel no válido o falta nombre de escena.");
        }
    }

}
