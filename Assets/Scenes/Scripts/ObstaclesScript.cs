using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstaclesScript : MonoBehaviour
{
    void Start()
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[4];
        Vector2[] uv = new Vector2[4];
        int[] triangles = new int[6];

        // Formula de la rotacion: x*cos(30°)-y*sin(30°) para el x'
        //                         x*sin(30°)-y*cos(30°) para el y'

        int x1 = 7;
        int x2 = 10;
        int y1 = 0;
        int y2 = 0;

        vertices[0] = new Vector3(x1, y1);
        vertices[1] = new Vector3(x1 * Mathf.Cos(60.0f * Mathf.Deg2Rad) - y1 * Mathf.Sin(60.0f * Mathf.Deg2Rad), x1 * Mathf.Sin(60.0f * Mathf.Deg2Rad) + y1 * Mathf.Cos(60.0f * Mathf.Deg2Rad));
        vertices[2] = new Vector3(x2 * Mathf.Cos(60.0f * Mathf.Deg2Rad) - y2 * Mathf.Sin(60.0f * Mathf.Deg2Rad), x2 * Mathf.Sin(60.0f * Mathf.Deg2Rad) + y2 * Mathf.Cos(60.0f * Mathf.Deg2Rad));
        vertices[3] = new Vector3(x2,y2);

        uv[0] = new Vector2(0, 0);
        uv[1] = new Vector2(0, 1);
        uv[2] = new Vector2(1, 1);
        uv[3] = new Vector2(1, 0);

        triangles[0] = 0;
        triangles[1] = 1;
        triangles[2] = 2;

        triangles[3] = 0;
        triangles[4] = 2;
        triangles[5] = 3;


        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;

        GetComponent<MeshFilter>().mesh = mesh;
    }
}