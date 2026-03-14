using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateCamera : MonoBehaviour
{
    public float rotationspeed;
    GameObject Player;
    public float minVerticalAngle = -80f; // Angle minimum de rotation verticale (en degrés)
    public float maxVerticalAngle = 80f;  // Angle maximum de rotation verticale (en degrés)

    private float verticalRotation = 0f;

    // Start is called before the first frame update
    void Start()
    {
        // Verrouiller le curseur au centre de l'écran
        Cursor.lockState = CursorLockMode.Locked;

        Player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxis("Mouse X");
        float verticalInput = Input.GetAxis("Mouse Y");

        // Accumuler la rotation verticale
        verticalRotation += verticalInput * Time.deltaTime * rotationspeed;

        // Limiter la rotation verticale
        verticalRotation = Mathf.Clamp(verticalRotation, minVerticalAngle, maxVerticalAngle);

        // Appliquer les rotations
        transform.Rotate(Vector3.up, horizontalInput * Time.deltaTime * rotationspeed);
        transform.localRotation = Quaternion.Euler(verticalRotation, transform.localRotation.eulerAngles.y, 0f);
    
    }

    private void LateUpdate()
    {
        // Vous pouvez également mettre à jour la position de la caméra dans LateUpdate() pour garantir
        // qu'elle est synchronisée avec le mouvement du joueur.
        transform.position = Player.transform.position;
    }


}
