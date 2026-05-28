using UnityEngine;
using System.Collections;

public class CameraController : MonoBehaviour
{
    private bool isRotating = false;
    private bool isZooming = false;
    public Transform centroRotacion;
    private float anguloDeRotacion;
    private Vector3 posicionInicial;
    private bool isRotated = false;
    private bool isDead = false;

    private float originalSize; // Almacena el tamaño original de la cámara antes del zoom

    void Start()
    {
        posicionInicial = transform.position;
        originalSize = Camera.main.orthographicSize; // Guarda el tamaño original al inicio
    }

    void Update()
    {
    }

    public IEnumerator GirarCamaraAlrededorCentro(float duracion)
    {
        if (!isRotating && isRotated == false && isDead == false && transform != null)
        {
            if ((Random.Range(-1, 1)) >= 0)
            {
                anguloDeRotacion = 0.1f;
            }
            else
            {
                anguloDeRotacion = -0.1f;
            }

            yield return StartCoroutine(RotateAlg(duracion));
        }
        else if (!isRotating && isRotated)
        {

            yield return StartCoroutine(ReturnAlg(duracion));
        }
    }

    public IEnumerator RotateAlg(float duracion)
    {
        if (isRotating && isDead == false)
            yield break;

        isRotating = true;

        float tiempoPasado = 0f;

        while (tiempoPasado < duracion)
        {
            float anguloY = Mathf.Lerp(0f, anguloDeRotacion, tiempoPasado / duracion);
            float anguloX = Mathf.Lerp(0f, anguloDeRotacion, tiempoPasado / duracion);

            Vector3 nuevaPosicion = centroRotacion.position + Quaternion.Euler(anguloX, anguloY, 0f) * (transform.position - centroRotacion.position);
            Quaternion nuevaRotacion = Quaternion.LookRotation(centroRotacion.position - nuevaPosicion, Vector3.up);

            transform.position = nuevaPosicion;
            transform.rotation = nuevaRotacion;

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        isRotating = false;
        isRotated = true;
    }

    public IEnumerator ReturnAlg(float duracion)
    {

        if (isRotating && isDead == false)
            yield break;

        isRotating = true;

        float tiempoPasado = 0f;

        while (tiempoPasado < duracion)
        {
            float anguloY = Mathf.Lerp(0f, -anguloDeRotacion, tiempoPasado / duracion);
            float anguloX = Mathf.Lerp(0f, -anguloDeRotacion, tiempoPasado / duracion);

            Vector3 nuevaPosicion = centroRotacion.position + Quaternion.Euler(anguloX, anguloY, 0f) * (transform.position - centroRotacion.position);
            Quaternion nuevaRotacion = Quaternion.LookRotation(centroRotacion.position - nuevaPosicion, Vector3.up);

            transform.position = nuevaPosicion;
            transform.rotation = nuevaRotacion;

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        isRotating = false;
        isRotated = false;
    }

    public IEnumerator ZoomIn(float duracion, float zoomAmount)
    {
        if (isZooming && isDead == false)
            yield break;

        isZooming = true;

        float tiempoPasado = 0f;
        float tamañoOriginal = Camera.main.orthographicSize;

        while (tiempoPasado < duracion)
        {
            float nuevoTamaño = Mathf.Lerp(tamañoOriginal, tamañoOriginal - zoomAmount, tiempoPasado / duracion);
            Camera.main.orthographicSize = nuevoTamaño;

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        // Establece el tamaño a uno específico al final del zoom (opcional)
        Camera.main.orthographicSize = tamañoOriginal - zoomAmount;

        // Espera un poco antes de revertir el zoom (opcional)
        yield return new WaitForSeconds(1.0f);

        // Transición suave de vuelta al tamaño original con la misma duración
        tiempoPasado = 0f;

        while (tiempoPasado < duracion)
        {
            float nuevoTamaño = Mathf.Lerp(Camera.main.orthographicSize, originalSize, tiempoPasado / duracion);
            Camera.main.orthographicSize = nuevoTamaño;

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        Camera.main.orthographicSize = originalSize; // Restaura el tamaño original al final del proceso

        isZooming = false;
    }

    public IEnumerator ZoomOut(float duracion, float zoomAmount)
    {
        if (isZooming && isDead == false)
            yield break;

        isZooming = true;

        float tiempoPasado = 0f;
        float tamañoOriginal = Camera.main.orthographicSize;

        while (tiempoPasado < duracion)
        {
            float nuevoTamaño = Mathf.Lerp(tamañoOriginal, tamañoOriginal + zoomAmount, tiempoPasado / duracion);
            Camera.main.orthographicSize = nuevoTamaño;

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        // Establece el tamaño a uno específico al final del zoom (opcional)
        Camera.main.orthographicSize = tamañoOriginal + zoomAmount;

        // Espera un poco antes de revertir el zoom (opcional)
        yield return new WaitForSeconds(1.0f);

        // Transición suave de vuelta al tamaño original con la misma duración
        tiempoPasado = 0f;

        while (tiempoPasado < duracion)
        {
            float nuevoTamaño = Mathf.Lerp(Camera.main.orthographicSize, originalSize, tiempoPasado / duracion);
            Camera.main.orthographicSize = nuevoTamaño;

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        Camera.main.orthographicSize = originalSize; // Restaura el tamaño original al final del proceso

        isZooming = false;
    }

    public IEnumerator RotateZoomIn()
    {
        if (isDead == false)
        {
            Debug.Log("RotateZoomIn");
            // Llamando a ZoomIn después de una rotación
            StartCoroutine(GirarCamaraAlrededorCentro(2.0f));
            yield return new WaitForSeconds(1.0f); // Espera a que la rotación termine
            StartCoroutine(ZoomIn(2f, 1.5f)); // Zoom in durante 1 segundo con un aumento de tamaño de 2 unidades

        }

    }

    public IEnumerator RotateZoomOut()
    {
        if (isDead == false)
        {
            Debug.Log("RotateZoomOut");
            // Llamando a ZoomOut después de una rotación
            StartCoroutine(GirarCamaraAlrededorCentro(2.0f));
            yield return new WaitForSeconds(1.0f); // Espera a que el ZoomIn termine
            StartCoroutine(ZoomOut(2f, 2.5f)); // Zoom out durante 1 segundo con una disminución de tamaño de 2 unidades
        }
    }


    public void StopGame()
    {
        isDead = true;
        StopAllCoroutines(); // Detiene todas las corrutinas en ejecución
        isRotating = false;
        isZooming = false;
        isRotated = false;

        Camera.main.orthographicSize = originalSize; // Restablece el tamaño original
        transform.position = posicionInicial;
        transform.rotation = Quaternion.identity;

        // Inicia un zoom fijo y se queda en ese valor
        StartCoroutine(ZoomInAndStop(.4f, 3.5f));

    }

    private IEnumerator ZoomInAndStop(float duracion, float zoomAmount)
    {
        float tiempoPasado = 0f;
        float tamañoOriginal = Camera.main.orthographicSize;

        while (tiempoPasado < duracion)
        {
            float nuevoTamaño = Mathf.Lerp(tamañoOriginal, tamañoOriginal - zoomAmount, tiempoPasado / duracion);
            Camera.main.orthographicSize = nuevoTamaño;

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        // Establece el valor final del zoom
        Camera.main.orthographicSize = originalSize - zoomAmount;

        // Marca que el zoom ha terminado
        isZooming = false;
        yield return new WaitForSeconds(10f);
    }

}
