using UnityEngine;
using UnityEngine.SceneManagement;

public class controladorNivel2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
            if (Input.GetKeyDown(KeyCode.P))
            {
                SceneManager.LoadScene(0);
            }


            else if (Input.GetKeyDown(KeyCode.L))
            {
                SceneManager.LoadScene(1);
            }
        

    }
}
