using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class playbutton : MonoBehaviour
{
    public TMP_Text text;
    public Material mat;
    float rot = 0;

    // Start is called before the first frame update
    void Start()
    {
        text.SetText(GlobalVariables.sw.Elapsed.ToString(@"mm\:ss\:ff"));
    }

    // Update is called once per frame
    void Update()
    {
        //rot += Time.deltaTime * 20f;
        //mat.SetFloat("_Rotation", rot);   
    }

    public void PlayGameButtonPressed()
    {
        SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
    }
    public void QuitGameButtonPressedThisFrameAtCurrentTime_WontSmithProject()
    {
        Application.Quit();
    }

    public void MenuButton()
    {
        SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
    }
}
