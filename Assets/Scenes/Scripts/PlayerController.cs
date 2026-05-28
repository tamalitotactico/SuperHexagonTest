using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public Transform objetoGiratorio;
    public float velocidadRotacion = 100f; // Ajusta este valor según tus necesidades
    public float distanciaConstante = 5f; // Ajusta la distancia deseada
    public IAGame iaGame;
    public PlayerManager pm;
    public TimerManager timer;
    public CameraController cc;

    public ParticleSystem partycleSystem1;
    public ParticleSystem partycleSystem2;
    public ParticleSystem partycleSystem3;

    public Animator gameOverAnimator;
    public bool canDie = true;

    private bool isDead = false; // Bandera para controlar el estado del jugador
    private SpriteRenderer renderer;
    private AsyncOperation precargaMenu;
    public TMP_Text gameOverTimerText;
    public bool levelCompleted = false;

    void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        ActualizarColor(pm.GetObstacleColor());

        if (levelCompleted)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                LoadMenuScene();
            }
        }
        else
        {
            if (isDead)
            {
                // Si el jugador está muerto y presiona espacio, reinicia la escena
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    RestartScene();
                }

                // Si el jugador está muerto y presiona escape, carga el menú
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    LoadMenuScene();
                }

                return; // Salir de Update si el jugador está muerto
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                KillPlayer();
            }
        }

        // Movimiento alrededor del objeto giratorio
        float inputHorizontal = -Input.GetAxisRaw("Horizontal");
        float anguloRotacion = inputHorizontal * velocidadRotacion;
        transform.RotateAround(
            objetoGiratorio.position,
            Vector3.forward,
            anguloRotacion * Time.deltaTime
        );

        Vector3 direccion = transform.position - objetoGiratorio.position;
        Vector3 nuevaPosicion =
            objetoGiratorio.position + direccion.normalized * distanciaConstante;
        transform.position = nuevaPosicion;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        // Verificar si ha colisionado con un objeto con el tag "Kill"
        if (other.gameObject.CompareTag("Kill") && canDie == true)
        {
            KillPlayer();
        }
    }

    private void KillPlayer()
    {
        if (isDead)
            return; // No ejecutar la lógica si ya está muerto

        // Activar los sistemas de partículas
        partycleSystem1.Play();
        partycleSystem2.Play();
        partycleSystem3.Play();

        Debug.Log("Moriste");
        iaGame.StopGame();
        pm.StopGame();
        timer.StopGame();
        cc.StopGame();

        // Setear timers
        gameOverTimerText.text = timer.GetPercentageText();

        // Mostrar la animación de Game Over
        gameOverAnimator.SetTrigger("DisplayGameOver");

        // Cambiar el estado a "muerto"
        isDead = true;
    }

    private void RestartScene()
    {
        // Reinicia la escena actual
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    private void LoadMenuScene()
    {
        // Carga la escena del menú
        StopAllEffects();
        SceneManager.LoadSceneAsync("Menu");
    }

    public void ActualizarColor(Color color)
    {
        renderer.color = color;
    }

    private void StopAllEffects()
    {
        if (partycleSystem1.isPlaying)
            partycleSystem1.Stop();
        if (partycleSystem2.isPlaying)
            partycleSystem2.Stop();
        if (partycleSystem3.isPlaying)
            partycleSystem3.Stop();
    }
}
