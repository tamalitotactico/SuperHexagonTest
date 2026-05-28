using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleBehaviour : MonoBehaviour
{
    public Transform centro;         // Variable para el centro
    public Transform LeftTriangle;   // Variable para el primer objeto ajeno
    public Transform RightTriangle;  // Variable para el segundo objeto ajeno
    public Transform Rectangle;      // Variable para el tercer objeto ajeno
    public float perfectionFactor;
    void Start()
    {
        // Puedes realizar acciones de inicialización aquí, si es necesario
    }

    void Update()
    {
        // Calcula la distancia entre el centro y el objeto Rectangle
        float distanceToCenter = Vector3.Distance(Rectangle.position, centro.position);

        // Ajusta el escala del Rectangle basándose en la distancia
        float scaleFactor = Mathf.Lerp(-2f, perfectionFactor, distanceToCenter / 10f);  // Ajusta los valores según sea necesario
        Rectangle.localScale = new Vector3(scaleFactor, Rectangle.localScale.y, Rectangle.localScale.z);

        // Ajusta la posición de los triángulos basándose en la distancia al centro
        float triangleOffset = Mathf.Lerp(-1f, perfectionFactor/2, distanceToCenter / 10f);  // Ajusta los valores según sea necesario
        LeftTriangle.localPosition = new Vector3(-triangleOffset, .5f, 0f);
        RightTriangle.localPosition = new Vector3(triangleOffset, .5f, 0f);
    }
}
