using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialButton : MonoBehaviour
{
    [SerializeField]
    private RunDataSO runDataValues;

    public void TutorialScene()
    {
        SceneManager.LoadScene("tutorial", LoadSceneMode.Single);
        runDataValues.ResetValues();
    }
}
