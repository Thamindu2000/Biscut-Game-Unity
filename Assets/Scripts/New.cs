using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class New : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody rb;

    private float movementX;
    private float movementY;
    private float lookX;

    // Coin Counter
    public TextMeshProUGUI countText;
    private int coinCount = 0;

    // Audio Clips
    public AudioClip coinSound;
    public AudioClip winSound;
    public AudioClip backgroundMusic; 
    
    // Internal reference to the player's audio player
    private AudioSource myAudioSource;

    // Win Text
    public TextMeshProUGUI winText;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Fetch the Audio Source attached to this Capsule player
        myAudioSource = GetComponent<AudioSource>();

        // Set up and play background music immediately
        if (myAudioSource != null && backgroundMusic != null)
        {
            myAudioSource.clip = backgroundMusic;
            myAudioSource.loop = true; // Make it loop indefinitely
            myAudioSource.Play();
        }

        UpdateCountUI();

        // Hide the win text at the start
        if (winText != null)
        {
            winText.gameObject.SetActive(false);
        }
    }

    void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();

        movementX = input.x;
        movementY = input.y;
    }

    void OnLook(InputValue value)
    {
        Vector2 mouse = value.Get<Vector2>();
        lookX = mouse.x * 20f * Time.deltaTime;
    }

    void Update()
    {
        // Player movement logic
        Vector3 move = transform.forward * movementY + transform.right * movementX;
        transform.Rotate(Vector3.up * lookX);
        rb.velocity = new Vector3(move.x * speed, rb.velocity.y, move.z * speed);

        // Restart and Quit logic (active only after collecting 8 biscuits)
        if (coinCount >= 8)
        {
            // Press 'R' to restart the game
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            
            // Press 'Esc' to quit the application
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Application.Quit();
                Debug.Log("Game Quit!"); // Helps to check if the quit works in the Editor
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("biscut"))
        {
            coinCount++;
            UpdateCountUI();

            Debug.Log("Coin Collected! Total: " + coinCount);

            Destroy(other.gameObject);

            // Show text and play winning sound after collecting 8 coins
            if (coinCount >= 8)
            {
                if (winText != null)
                {
                    winText.gameObject.SetActive(true);
                }

                if (countText != null)
                {
                    countText.gameObject.SetActive(false); 
                }

                if (winSound != null && myAudioSource != null)
                {
                    myAudioSource.Stop(); // Stop the background music when you win
                    myAudioSource.PlayOneShot(winSound);
                }
            }
            else
            {
                // Play standard coin sound on top of the background music
                if (coinSound != null && myAudioSource != null)
                {
                    myAudioSource.PlayOneShot(coinSound);
                }
            }
        }
    }

    void UpdateCountUI()
    {
        if (countText != null)
        {
            countText.text = "Count : " + coinCount;
        }
    }
}