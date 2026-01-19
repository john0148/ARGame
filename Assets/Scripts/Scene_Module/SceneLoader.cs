using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadLABAR()
    {
        SceneManager.LoadScene("LABARScene");
    }

        public void LoadAR()
    {
        SceneManager.LoadScene("ARScene");
    }
}
