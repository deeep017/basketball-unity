using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pauseUIScript : MonoBehaviour
{

    [SerializeField]public GameObject pauseMenuUI;

    public void pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0;
    }

    public void resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1;
    }

    public void restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("SampleScene");
    }

}
