using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.UI.Image;

public class DebugConsole : MonoBehaviour
{
    public static DebugConsole instance;

    public float horizontalVelocity;
    private TextMeshProUGUI horizontalVelocityText;

    public float verticalVelocity;
    private TextMeshProUGUI verticalVelocityText;
    
    private TextMeshProUGUI fpsCounter;
    private TextMeshProUGUI currentBiomeText;


    public TMP_InputField commandLine;
    public TextMeshProUGUI commandLogs;
    private GameObject player;
    private PlayerStats playerStats;
    private TerrainGenerator terrainInfo;

    private void Awake()
    {
        player = GameObject.Find("Player");
        terrainInfo = GameObject.Find("MapGenerator").GetComponent<TerrainGenerator>();
        playerStats = player.GetComponent<PlayerStats>();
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
        currentBiomeText = transform.GetChild(1).GetChild(3).GetChild(0).GetComponent<TextMeshProUGUI>();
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
        currentBiomeText.text = nearestBiome(player.transform.position, terrainInfo.biomePoints);
    }
    private string nearestBiome(Vector3 player, BiomePoints[] points)
    {
        float minDist = float.MaxValue;
        string biomeName = "";
        foreach (var point in points)
        {
            float distance = Vector2.Distance(new Vector2(player.x, player.z),new Vector2(point.x, point.y));
            if (distance < minDist)
            {
                minDist = distance;
                biomeName = point.biome.name + " " + point.x + " " + point.y;
            }
        }
        return biomeName;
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
                playerStats.health = 0;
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
            case "bleed":
                if (Int32.TryParse(refinedText[2], out int resultTwo)) {
                    if (refinedText[1] == "head")
                    {
                        playerStats.playerState.headBleed = resultTwo;
                        commandLogs.text = "Added " + resultTwo + " amount of bleed to head" + "\n" + commandLogs.text;
                    }
                    else if (refinedText[1] == "rh")
                    {
                        playerStats.playerState.rightHandBleed = resultTwo;
                        commandLogs.text = "Added " + resultTwo + " amount of bleed to right hand" + "\n" + commandLogs.text;
                    }
                    else if (refinedText[1] == "lh")
                    {
                        playerStats.playerState.leftHandBleed = resultTwo;
                        commandLogs.text = "Added " + resultTwo + " amount of bleed to left hand" + "\n" + commandLogs.text;
                    }
                    else if (refinedText[1] == "rl")
                    {
                        playerStats.playerState.rightLegBleed = resultTwo;
                        commandLogs.text = "Added " + resultTwo + " amount of bleed to right leg" + "\n" + commandLogs.text;
                    }
                    else if (refinedText[1] == "ll")
                    {
                        playerStats.playerState.leftLegBleed = resultTwo;
                        commandLogs.text = "Added " + resultTwo + " amount of bleed to left leg" + "\n" + commandLogs.text;
                    }
                    else if (refinedText[1] == "torso")
                    {
                        playerStats.playerState.torsoBleed = resultTwo;
                        commandLogs.text = "Added " + resultTwo + " amount of bleed to torso" + "\n" + commandLogs.text;
                    }

                }
                else
                {
                    commandLogs.text = "Incorrect command" + "\n" + commandLogs.text;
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
        if(EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);

        }
    }
}

