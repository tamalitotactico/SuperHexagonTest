using UnityEngine;

public class ObstacleColorChanges : MonoBehaviour
{
    public PlayerManager pm;
    void Start()
    {
        CambiarColorBlancoHijos();
    }

    void Update()

    {
        ActualizarColor(pm.GetObstacleColor());
    }

    public void CambiarColorBlancoHijos()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform hijo = transform.GetChild(i);

            SpriteRenderer spriteRendererHijo = hijo.GetComponent<SpriteRenderer>();

            if (spriteRendererHijo != null)
            {
                spriteRendererHijo.color = Color.white;
            }
        }
    }

    public void ActualizarColor(Color color)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform hijo = transform.GetChild(i);

            SpriteRenderer spriteRendererHijo = hijo.GetComponent<SpriteRenderer>();

            if (spriteRendererHijo != null)
            {
                spriteRendererHijo.color = color;
            }
        }
    }

}