using UnityEngine;

public class Alarm : MonoBehaviour
{
    [SerializeField] GameObject postProcessing;
    public bool isAlarmTriggered;

    public void TriggerAlarm()
    {
        isAlarmTriggered = !isAlarmTriggered;
        postProcessing.SetActive(isAlarmTriggered);
    }
}
