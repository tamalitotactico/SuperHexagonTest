using System.Collections;
using UnityEngine;

public class IAGame : MonoBehaviour
{
    private bool ejecucionActiva = true;
    private bool creacionAutomaticaActiva = false;
    public float velocidadAcercamiento = 2f;
    public GameObject[] prefabs;
    public GameObject[] specialPrefabs2;
    public PlayerManager pm;
    public float tiempoEntreCreaciones = 2f;
    public bool creacionAutomaticaEspecial = false;
    public bool includeEspecialPrefabs = false;

    void Start()
    {
        StartCoroutine(CrearCopiasAutomaticamente());
    }

    IEnumerator CrearCopiasAutomaticamente()
    {
        while (ejecucionActiva)
        {
            if (creacionAutomaticaActiva)
            {
                if (includeEspecialPrefabs)
                {
                    float probabilidad = Random.Range(0f, 1f); // Genera un número entre 0 y 1

                    if (probabilidad <= 0.7f) // 80% de probabilidad
                    {
                        CrearCopia();
                        yield return new WaitForSeconds(tiempoEntreCreaciones); // Tiempo normal
                    }
                    else // 20% de probabilidad
                    {
                        CrearCopiaEspecial2();
                        yield return new WaitForSeconds(tiempoEntreCreaciones * 3); // Tiempo triple
                    }
                }
                else
                {
                    CrearCopia();
                    yield return new WaitForSeconds(tiempoEntreCreaciones); // Tiempo normal
                }
            }
            else
            {
                yield return null; // Espera hasta que `creacionAutomaticaActiva` sea verdadero
            }
        }
    }

    public void CrearCopiaIndex(int copyIndex)
    {
        if (copyIndex < 0 || copyIndex >= prefabs.Length)
            return;

        GameObject prefabSeleccionado = prefabs[copyIndex];
        CrearCopiaInterna(prefabSeleccionado);
    }

    public void CrearCopia()
    {
        GameObject prefabSeleccionado = prefabs[Random.Range(0, prefabs.Length)];
        CrearCopiaInterna(prefabSeleccionado);
    }

    public void CrearCopiaEspecial2()
    {
        GameObject prefabSeleccionado = specialPrefabs2[Random.Range(0, specialPrefabs2.Length)];
        CrearCopiaInterna(prefabSeleccionado);
    }

    private void CrearCopiaInterna(GameObject prefabSeleccionado)
    {
        Quaternion rotacionPrefab = prefabSeleccionado.transform.rotation;
        GameObject copia = Instantiate(prefabSeleccionado, transform.position, rotacionPrefab);
        RectTransform[] nietos = copia.GetComponentsInChildren<RectTransform>(true);

        copia.transform.localPosition = Vector3.zero;
        pm.InsertarObjetoARotar(copia);

        StartCoroutine(AcercarTodosAlCentro(nietos, velocidadAcercamiento));
    }

    IEnumerator AcercarTodosAlCentro(RectTransform[] rectTransforms, float velocidad)
    {
        Vector3 posicionFinal = Vector3.zero;

        while (ejecucionActiva && HayDistanciaSignificativa(rectTransforms))
        {
            foreach (RectTransform rectTransform in rectTransforms)
            {
                if (rectTransform != null)
                {
                    rectTransform.localPosition = Vector3.MoveTowards(
                        rectTransform.localPosition,
                        posicionFinal,
                        velocidad * Time.deltaTime
                    );
                }
            }
            yield return null;
        }

        foreach (RectTransform rectTransform in rectTransforms)
        {
            if (rectTransform != null)
            {
                rectTransform.localPosition = Vector3.zero;
            }
        }

        DestruirObjetos(rectTransforms);
    }

    bool HayDistanciaSignificativa(RectTransform[] rectTransforms)
    {
        foreach (RectTransform rectTransform in rectTransforms)
        {
            if (
                rectTransform != null
                && Vector3.Distance(rectTransform.localPosition, Vector3.zero) > 0.01f
            )
            {
                return true;
            }
        }
        return false;
    }

    void DestruirObjetos(RectTransform[] rectTransforms)
    {
        foreach (RectTransform rectTransform in rectTransforms)
        {
            if (rectTransform != null)
            {
                Destroy(rectTransform.gameObject);
            }
        }
    }

    public void DetenerTodasLasFunciones()
    {
        ejecucionActiva = false;
        StopAllCoroutines();
    }

    public void ActivarCreacionAutomatica()
    {
        creacionAutomaticaActiva = true;
    }

    public void DesactivarCreacionAutomatica()
    {
        creacionAutomaticaActiva = false;
    }

    public void StopGame()
    {
        DetenerTodasLasFunciones();
    }
}
