using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HexagonCenter : MonoBehaviour
{
    public float escalaInicial = 1.0f;
    public float escalaPulsada = 1.2f;
    public float velocidadPulsacion = 2.0f;
    public float tiempoMinimoEntreCambios = 2.0f; // Ajusta este valor según tus necesidades
    public float sensibilidadPulsacion;
    public AudioSource audioSource;
    public Renderer hexagonRenderer;
    public Renderer bgRenderer;

    private float tiempoUltimoCambio = 0.0f;
    public float tiempoRetorno;
    private Color colorOriginal;

    // Referencias a otros scripts
    public PlayerManager pm;

    public CameraController camera;
    private bool altActivated = false;
    public Renderer triangleRenedrer;
    private bool fadeEnded = false;

    // TrianglesChangeAlpha
    public GameObject triangles;
    private SpriteRenderer renderer;
    public bool AutoCameraEffect = true;
    public bool isMenu = false;

    void Start()
    {
        tiempoUltimoCambio = Time.time; // Inicializar el tiempo del último cambio al inicio

        // Llamar a la funcion cada 1 sergundo

        if (AutoCameraEffect == true)
        {
            InvokeRepeating("ActivarCameraEffect", 0f, 3f);
        }
        renderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isMenu == false)
        {
            ActualizarColor(pm.GetObstacleColor());
        }

        // Obtener el espectro de frecuencia del audio
        float[] spectrumData = new float[256];
        audioSource.GetSpectrumData(spectrumData, 0, FFTWindow.BlackmanHarris);

        // Calcular la amplitud total del espectro de frecuencia
        float amplitudTotal = 0f;
        for (int i = 0; i < spectrumData.Length; i++)
        {
            amplitudTotal += spectrumData[i];
        }

        // Calcular la escala objetivo en función de la amplitud
        float escalaObjetivo = Mathf.Lerp(escalaInicial, escalaPulsada, amplitudTotal * velocidadPulsacion);

        // Suavizar pero con respuesta más rápida
        float escalaSuavizada = Mathf.Lerp(transform.localScale.x, escalaObjetivo, Time.deltaTime * (velocidadPulsacion * 5f));

        // Aplicar la nueva escala suavizada al objeto
        transform.localScale = new Vector3(escalaSuavizada, escalaSuavizada, 1.0f);

        // Verificar si ha pasado suficiente tiempo desde el último cambio
        if (escalaSuavizada > escalaInicial + ((escalaPulsada - escalaInicial) / 2))
        {
            if (Time.time - tiempoUltimoCambio >= tiempoMinimoEntreCambios && altActivated == false)
            {
                tiempoUltimoCambio = Time.time;
            }
            else if (Time.time - tiempoUltimoCambio >= tiempoMinimoEntreCambios && altActivated == true && fadeEnded == true)
            {
                tiempoUltimoCambio = Time.time;
            }
        }
    }



    void ActivarCameraEffect()
    {
        int rand = UnityEngine.Random.Range(0, 3);
        switch (rand)
        {
            case 0:
                StartCoroutine(camera.RotateZoomIn());
                break;
            case 1:
                StartCoroutine(camera.RotateZoomOut());
                break;
            case 2:
                StartCoroutine(camera.GirarCamaraAlrededorCentro(2f));
                break;
            default:
                break;
        }
    }

    public void ActualizarColor(Color color)
    {
        renderer.color = color;
    }
}
