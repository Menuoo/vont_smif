using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class playbutton : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayGameButtonPressed()
    {
        SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
    }
    public void QuitGameButtonPressedThisFrameAtCurrentTime_WontSmithProject()
    {
        Application.Quit();
    }
}
