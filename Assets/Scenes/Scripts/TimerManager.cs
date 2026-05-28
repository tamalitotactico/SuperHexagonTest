using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public TMP_Text percentageText; // Texto para mostrar el porcentaje
    public TMP_Text stateText; // Texto para mostrar el estado
    public float levelDuration = 60f; // Duración total del nivel en segundos
    private float elapsedTime = 0f; // Tiempo transcurrido
    public AudioSource line;
    public AudioSource triangle;
    public AudioSource square;
    public AudioSource pentagon;
    public AudioSource hexagon;
    public AudioSource begin;
    public AudioSource start;
    public AudioSource die;
    public AudioSource gameOver;
    public AudioSource wonderful;

    // Flags para controlar la reproducción de los audios
    private bool lineFlag = false;
    private bool triangleFlag = false;
    private bool squareFlag = false;
    private bool pentagonFlag = false;
    private bool hexagonFlag = false;
    private bool gameStopped = false; // Estado del juego

    // Completion steps
    public Animator completionAnimation;
    public ParticleSystem particleSystem;

    public PlayerController pc;
    public bool completeFlag = false; // Bandera para indicar si el nivel está completo

    void Start()
    {
        start.Play();
        begin.Play();
    }

    void Update()
    {
        // Si el juego no está detenido, actualiza el tiempo transcurrido y el porcentaje
        if (!gameStopped)
        {
            elapsedTime += Time.deltaTime;
            UpdatePercentageText();
            UpdateState();
        }
    }

    void UpdatePercentageText()
    {
        // Calcular el porcentaje de completitud
        float percentage = Mathf.Clamp((elapsedTime / levelDuration) * 100f, 0f, 100f);

        // Decidir el formato basado en si el porcentaje es 100%

        if (percentage >= 100f)
        {
            percentageText.text = "100%";
        }
        else if (percentageText != null)
        {
            percentageText.text = $"{percentage:0.0}%";
        }
    }

    void UpdateState()
    {
        // Determinar el estado según el porcentaje de completitud
        float percentage = (elapsedTime / levelDuration) * 100f;

        if (percentage >= 100f && completeFlag == false)
        {
            CompleteLevel();
        }

        if (percentage <= 16.67f)
        {
            stateText.text = "POINT";
        }
        else if (percentage > 16.67f && percentage <= 33.33f && !lineFlag)
        {
            stateText.text = "LINE";
            line.Play();
            lineFlag = true; // Marcar como reproducido
        }
        else if (percentage > 33.33f && percentage <= 50f && !triangleFlag)
        {
            stateText.text = "TRIANGLE";
            triangle.Play();
            triangleFlag = true; // Marcar como reproducido
        }
        else if (percentage > 50f && percentage <= 66.67f && !squareFlag)
        {
            stateText.text = "SQUARE";
            square.Play();
            squareFlag = true; // Marcar como reproducido
        }
        else if (percentage > 66.67f && percentage <= 83.33f && !pentagonFlag)
        {
            stateText.text = "PENTAGON";
            pentagon.Play();
            pentagonFlag = true; // Marcar como reproducido
        }
        else if (percentage > 83.33f && percentage <= 100f && !hexagonFlag)
        {
            stateText.text = "HEXAGON";
            hexagon.Play();
            hexagonFlag = true; // Marcar como reproducido
        }
    }

    public void CompleteLevel()
    {
        pc.levelCompleted = true; // Marcar el nivel como completado en el playercontroller
        completionAnimation.SetTrigger("Display");
        particleSystem.Play();
        start.Play();
        wonderful.Play();
        completeFlag = true; // Marcar como completado
    }

    public void StopGame()
    {
        gameStopped = true; // Detener el juego
        die.Play();
        gameOver.Play();
    }

    public float GetTime()
    {
        return elapsedTime;
    }

    public string GetPercentageText()
    {
        float percentage = (elapsedTime / levelDuration) * 100f;
        return $"{percentage:0.0}%";
    }
}
