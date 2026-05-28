using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquareColision : MonoBehaviour
{
    // Este método se llama cuando hay una colisión
    void OnCollisionEnter2D(Collision2D other)
    {
        // Imprimir un mensaje en la consola
        Debug.Log("¡Colisión con el objeto Player!");

        // Verificar si ha colisionado con un objeto con el tag "Player"
        if (other.collider.CompareTag("Player"))
        {
            // Imprimir un mensaje adicional en la consola
            Debug.Log("¡Colisión con el objeto Player!");
        }
    }


}
