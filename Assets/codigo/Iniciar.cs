using UnityEngine;
using UnityEngine.SceneManagement;
public class Iniciar : MonoBehaviour
{
    public Canvas targetCanvas; // Assign in Inspector
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Start()
    {
       
    }


    // Update is called once per frame
    void Update()
    {
       
    }

    public void S()
    {
        targetCanvas.enabled = false; // Hide at start
        SceneManager.LoadScene("Level1");
    }


    public void Sair()
    {
        Application.Quit();
    }
}
