using UnityEngine;

public class DebugTimeScale : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
        {
            Debug.Log("Time.timeScale = " + Time.timeScale);
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            Time.timeScale = 1f;
            Debug.Log("Time.timeScale = 1");
        }
    }
}