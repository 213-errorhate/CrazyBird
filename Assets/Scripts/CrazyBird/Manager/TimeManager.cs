using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float timeScale = 1;

    void Update()
    {
        timeScale = Mathf.Max(0, timeScale);
        Time.timeScale = timeScale;
    }
}
