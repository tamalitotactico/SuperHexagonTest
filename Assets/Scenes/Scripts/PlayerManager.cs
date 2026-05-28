using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Transform objetoCentral;  // Objeto alrededor del cual se rotarán los otros objetos
    public float velocidadRotacion = 30f;  // Velocidad de rotación en grados por segundo
    public GameObject[] objetosARotar;  // Lista de objetos que rotarán alrededor del objetoCentral
    private float rotation = 1;
    public float tiempoEntreRotaciones = 2f;  // Tiempo entre las rotaciones
    public float intervaloMinimo = 1f;  // Intervalo mínimo para cambiar la rotación
    public float intervaloMaximo = 3f;  // Intervalo máximo para cambiar la rotación
    private bool gameStoped = false;
    public Color color;
    public AudioSource levelSong;
    public Animator rotationCamera;

    void Start()
    {
        StartCoroutine(RotarPrimerObjeto());
        StartCoroutine(CambiarRotacionCadaIntervalo());
    }

    void Update()
    {
        if (gameStoped = true)
        {
            foreach (GameObject objetoARotar in objetosARotar)
            {
                RotarAlrededor(objetoARotar.transform, objetoCentral.position, velocidadRotacion);
            }
        }
    }

    void RotarAlrededor(Transform objetoARotar, Vector3 puntoCentral, float velocidad)
    {
        Vector3 direccion = puntoCentral - objetoARotar.position;
        float anguloRotacion = velocidad * Time.deltaTime;
        objetoARotar.RotateAround(puntoCentral, Vector3.forward, anguloRotacion * rotation);
    }

    public void CambiarVelocidadRotacion(float nuevaVelocidad)
    {
        velocidadRotacion = nuevaVelocidad;
    }

    public void CambiarRotacion()
    {
        rotation = rotation * -1f;
    }

    public void InsertarObjetoARotar(GameObject nuevoObjeto)
    {
        GameObject[] nuevoArreglo = new GameObject[objetosARotar.Length + 1];

        for (int i = 0; i < objetosARotar.Length; i++)
        {
            nuevoArreglo[i] = objetosARotar[i];
        }
        nuevoArreglo[nuevoArreglo.Length - 1] = nuevoObjeto;
        objetosARotar = nuevoArreglo;
    }

    IEnumerator RotarPrimerObjeto()
    {
        while (true)
        {
            if (objetosARotar.Length > 0)
            {
                objetosARotar[0].transform.Rotate(Vector3.forward, 60f);
            }

            yield return new WaitForSeconds(tiempoEntreRotaciones);
        }
    }

    IEnumerator CambiarRotacionCadaIntervalo()
    {
        while (true)
        {
            CambiarRotacion();

            float intervalo = Random.Range(intervaloMinimo, intervaloMaximo);
            yield return new WaitForSeconds(intervalo);
        }
    }

    public void StopGame()
    {
        gameStoped = true;
        levelSong.Stop();
        CambiarVelocidadRotacion(50f);
    }

    public Color GetObstacleColor()
    {
        return color;
    }

    public void PlaySong(){
        levelSong.Play();
    }

    public void RotateCamera(){
        rotationCamera.SetTrigger("Rotate");
    }

    public void DeRotateCamera(){
        rotationCamera.SetTrigger("Derotate");
    }

}
