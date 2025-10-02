using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearDirector : MonoBehaviour
{
    float timer = 4.0f;

    private void Start()
    {
        // clearƒWƒ“ƒOƒ‹    
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if(timer < 0 )
        {
            SceneManager.LoadScene("TitleScene");
        }
    }
}
