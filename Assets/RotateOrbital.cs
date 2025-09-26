using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateOrbital : MonoBehaviour
{
    public float rotationSpeed = 5f; // sensibilidad del mouse
    private Vector3 lastMousePosition;

    void Update()
    {
        // Solo rota si mantienes el botón izquierdo del mouse
        if (Input.GetMouseButton(0))
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;

            float rotX = 0;//delta.y * rotationSpeed * Time.deltaTime; // mover arriba/abajo
            float rotY = -delta.x * rotationSpeed * Time.deltaTime; // mover izquierda/derecha

            // Aplica la rotación al objeto
            transform.Rotate(Vector3.up, rotY, Space.World);
            transform.Rotate(Vector3.right, rotX, Space.World);
        }

        // Guarda la posición del mouse para el siguiente frame
        lastMousePosition = Input.mousePosition;
    }
}
