using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Timers;
public class PlayerController : MonoBehaviour
{
    // Start is called before the first frame update
    public float speed;
    private Rigidbody rb;
    private GameObject focalPoint;
    private float movementX;
    private float movementY;
    private int count;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    bool isOnGround = false;
    private float tempsEcoule = 0f; // Temps écoulé depuis le début (en secondes)
    private bool enCours = false; // Indique si le chronomètre est en cours

    private Timer timer;
    void Start()
    {
        winTextObject.SetActive(false);
        SetCountText();
        rb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
        count = 0;
        ReinitialiserChronometre();
        DemarrerChronometre();
    }

    private void FixedUpdate()
    {
        SetCountText();
        if (enCours)
        {
            // Incrémenter le temps écoulé en utilisant Time.deltaTime
            tempsEcoule += Time.deltaTime;
        }
        Vector3 movement = (Vector3.ProjectOnPlane(focalPoint.transform.forward, Vector3.up).normalized * movementY + Vector3.ProjectOnPlane(focalPoint.transform.right, Vector3.up).normalized * movementX).normalized * speed;
        if(isOnGround)rb.AddForce(movement);
    }

    /*    // Update is called once per frame
        void Update()
        {
            float forwadInput = Input.GetAxis("Vertical");
            float horizontalInput = Input.GetAxis("Horizontal");
            rb.AddForce(focalPoint.transform.forward * speed * forwadInput);
            rb.AddForce(focalPoint.transform.right * speed * horizontalInput);
        }
    */
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            count++;
            other.gameObject.SetActive(false);
        }
    }

    void SetCountText()
    {
        if (count >= 12)
        {
            winTextObject.SetActive(true);
            TextMeshProUGUI time = winTextObject.GetComponent<TextMeshProUGUI>();
            time.text = "Your Score : " + ObtenirTempsFormatte();
            Cursor.lockState = CursorLockMode.None;
            ArreterChronometre();
        }
        countText.text = "Count: " + count.ToString() + "\n" + ObtenirTempsFormatte();
    }


    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isOnGround = true;
    }


    private void OnCollisionExit(Collision collision) 
    {
        if (collision.gameObject.CompareTag("Ground")) isOnGround = false;
    }


    // Méthode pour démarrer le chronomètre
    public void DemarrerChronometre()
    {
        enCours = true;
    }

    // Méthode pour arrêter le chronomètre
    public void ArreterChronometre()
    {
        enCours = false;
    }

    // Méthode pour réinitialiser le chronomètre
    public void ReinitialiserChronometre()
    {
        tempsEcoule = 0f;
    }

    // Méthode pour obtenir le temps écoulé en secondes
    public float ObtenirTempsEcouleEnSecondes()
    {
        return tempsEcoule;
    }

    // Méthode pour obtenir le temps écoulé au format minutes:secondes:millisecondes
    public string ObtenirTempsFormatte()
    {
        int minutes = Mathf.FloorToInt(tempsEcoule / 60);
        int secondes = Mathf.FloorToInt(tempsEcoule % 60);
        int millisecondes = Mathf.FloorToInt((tempsEcoule * 1000) % 1000);

        return string.Format("{0:00}:{1:00}:{2:000}", minutes, secondes, millisecondes);
    }
}
