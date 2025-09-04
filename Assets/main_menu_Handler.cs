using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class main_menu_Handler : MonoBehaviour
{



    void Update()
    {
        // اگر دکمه Back (Escape در Editor) فشار داده شد
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            
                SceneManager.LoadScene("Menu");
            
           
        }
    }

    public void Play_butten()
    {
        SceneManager.LoadScene("Game");
    }

    public void shop_butten()
    {
        SceneManager.LoadScene("Shop");
    }

    public void exit_butten()
    {
        Application.Quit();
    }
}
