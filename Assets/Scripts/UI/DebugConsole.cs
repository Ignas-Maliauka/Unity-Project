using TMPro;
using UnityEngine;

public class DebugConsole : MonoBehaviour
{
    public static DebugConsole instance;

    public float horizontalVelocity;
    private TextMeshProUGUI horizontalVelocityText;

    public float verticalVelocity;
    private TextMeshProUGUI verticalVelocityText;
    
    private TextMeshProUGUI fpsCounter;

    public TMP_InputField commandLine;
    public TextMeshProUGUI commandLogs;
    private void Awake()
    {
        if(instance != null)
        {
            Destroy(instance);
            Debug.Log("debug console instance destroyed");
        }
        else
        {
            instance = this;
            Debug.Log("debug console instance created");
        }
    }
    private void Start()
    {
        horizontalVelocityText = transform.GetChild(1).GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>();
        verticalVelocityText = transform.GetChild(1).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>();
        fpsCounter = transform.GetChild(1).GetChild(2).GetChild(0).GetComponent<TextMeshProUGUI>();
    }
    private void Update()
    {
        if (verticalVelocity == 10f)
        {
            verticalVelocityText.text = "0";
        }
        else
        {
            verticalVelocityText.text = verticalVelocity.ToString();
        }

        horizontalVelocityText.text = horizontalVelocity.ToString();
        fpsCounter.text = (1.0f / Time.deltaTime).ToString();
    }
    public void CommandGot()
    {
        string command = commandLine.text;
        switch (command)
        {
            case "kill":
                Debug.Log("Death");
                break;
            default:
                break;
        }
        commandLogs.text = command + "\n" + commandLogs.text;
    }
}
