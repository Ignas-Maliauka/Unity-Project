using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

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
        if (instance != null)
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
        InvokeRepeating("DisplayFPS", 0, 1);
        horizontalVelocityText = transform.GetChild(1).GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>();
        verticalVelocityText = transform.GetChild(1).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>();
        fpsCounter = transform.GetChild(1).GetChild(2).GetChild(0).GetComponent<TextMeshProUGUI>();
    }
    //fps
    private int frames = 0;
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
        frames++;
        //fpsCounter.text = (1.0f / Time.deltaTime).ToString();
    }
    private void DisplayFPS()
    {
        fpsCounter.text = frames.ToString();
        frames = 0;
    }
    public void CommandGot()
    {
        
        string command = commandLine.text.ToLower();
        string[] refinedText = command.Split(' ');
        //for(int i= 0; i < refinedText.Length; i++)
        //{
        //    Debug.Log(refinedText[i]);
        //}
        

        switch (refinedText[0])
        {
            case "help":
                commandLogs.text = "Possible commands:\n" +
                    "kill - Sets player health to 0\n" +
                    "give [id] - gives player item with that id\n" +
                     commandLogs.text;
                break;
            case "kill":
                GameObject.Find("Player").GetComponent<PlayerStats>().health = 0;
                break;
            case "lock":
                UIManager.lockConsole = false;
                commandLogs.text = "Reopen the console to see changed state" + "\n" + commandLogs.text;
                break;
            case "give":
                InventoryManager inv = GameObject.Find("Game Manager").GetComponent<InventoryManager>();
                if(Int32.TryParse(refinedText[1], out int result)){
                    if (inv.ifIdExistsCreate(result)) {
                        commandLogs.text = "Gave item with id " + refinedText[1] + "\n" + commandLogs.text;
                    }
                    else
                    {
                        commandLogs.text = "Item with an id of " + command + " doesnt exist "+ "\n" + commandLogs.text;
                    }
                }
                else
                {
                    commandLogs.text = "Item with an id of " + command + " doesnt exist " + "\n" + commandLogs.text;
                }
                
                
                break;
            default:
                commandLogs.text = "Incorrect command: " + command + "\n" + commandLogs.text;
                break;
        }
    }
    private void OnEnable()
    {
        if(UIManager.lockConsole == true)
        {
            commandLine.Select();
        }
    }
    private void OnDisable()
    {
        commandLine.text = "";
        EventSystem.current.SetSelectedGameObject(null);
    }
}

