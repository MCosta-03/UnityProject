using UnityEngine;
using UnityEngine.InputSystem;

using TMPro;
using UnityEngine.UI;

using UnityEngine.SceneManagement;

public class Bola : MonoBehaviour
{
    int vida = 5;
    int Dinheiro = 0, limite = 300;
    public Rigidbody rigidbody;
    public TMP_Text contar;
    int Level_state = 0;

    void Load_Level(Scene s)
    {
        switch (s.name)
        {
            case "Level1":
                Level_state = 1;
                limite = 300;
                break;
            case "Level2":
                Level_state = 2;
                limite = 400;
                break;
        }
    }

    private GUIStyle guiStyle = new GUIStyle();

    float TextOpacity = 1.0f;
    int frames = 0;
    public Font customFont;

    void OnGUI()
    {
        guiStyle.fontSize = 75;
        guiStyle.normal.textColor = new Color(255, 255, 255, TextOpacity);
        guiStyle.alignment = TextAnchor.MiddleCenter;
        guiStyle.font = customFont;

        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "Nível " + Level_state, guiStyle);
    }

    public AudioClip soundClip;
    public AudioClip StartLevel;
    public AudioClip Teleport;

    private AudioSource audioSource;
   
    void Awake()
    {
        // Ensure we have an AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Optional: Configure AudioSource settings
        audioSource.playOnAwake = false;
    }

    public void Play(int n)
    {
        switch (n)
        {
            case 0:
                audioSource.PlayOneShot(soundClip);
                break;
            case 1:
                audioSource.PlayOneShot(StartLevel);
                break;
            case 2:
                audioSource.PlayOneShot(Teleport);
                break;
        }
        
    }

    public void Start_Level_Play()
    {
        audioSource.PlayOneShot(StartLevel);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Load_Level(SceneManager.GetActiveScene());

        OnGUI();
    }
    void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.tag == "Obstaculo")
        {
            //transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);
            Dinheiro += 10;
            Play(0);
        }

        if (collision.collider.tag == "Portal_Malicioso")
        {
            if (Dinheiro >= limite)
            {
                SceneManager.LoadScene("Level2");
            }
            else SceneManager.LoadScene("Level1");
        }
    }


    int speed = 2;
    int take_sound = 1;
    // Update is called once per frame
    void Update()
    {
        if(take_sound == 1)
        {
            take_sound = 0;
            Play(1);
        }
        if(TextOpacity > 0.01f && frames == 100)
        {
            TextOpacity -= 0.01f;
        }
        else
        {
            frames++;
        }
            contar.text = "Nível " + Level_state + "\nVida: " + vida + "\nDinheiro: " + Dinheiro + "/" + limite;
        //rigidbody.AddForce(0, 0, 7);
        if (Keyboard.current.aKey.isPressed)
        {
            rigidbody.AddForce(-5, 0, 0);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            rigidbody.AddForce(5, 0, 0);
        }

       // if (Keyboard.current.wKey.isPressed)
       //{
            rigidbody.AddForce(0, 0, speed);
       // }
        /*
        if (Keyboard.current.sKey.isPressed)
        {
            rigidbody.AddForce(0, 0, -speed);
        }*/

        if (transform.position.y < -10)
        {
            vida--;
            transform.position = new Vector3(0, 0, -8);
            transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            Play(2);
        }

        if(vida == 0)
        {
            SceneManager.LoadScene("Level1");
        }
    }
}
