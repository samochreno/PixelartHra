using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSwitch : MonoBehaviour
{
    [SerializeField] private GameObject debugCanvas;
    [SerializeField] private DisableTilemaps disableTilemaps;
    public static EventHandler OnDrawHitboxesToggle;
    private string input;
    public static DebugCommand HELP, FIGHT_START, FIGHT_END, DRAWHITBOX, FPSLOCK, SAVE, LOAD, RESET;
    public static DebugCommand<int> GIVE;
    public List<object> commandList;
    private bool showHelp;
    private Vector2 scroll;
    public static bool doDrawHitboxes;

    private void Start()
    {
        if(OnDrawHitboxesToggle != null) OnDrawHitboxesToggle(this, EventArgs.Empty);

        HELP = new DebugCommand("help", "Toggles a list of all commands.", "help", () => 
        {
            showHelp = !showHelp;
        });

        FIGHT_START = new DebugCommand("fs", "Starts a fight if there isn't any fight in progress.", "fs", () => 
        {
            Global.gameManager.FightStart();
        });

        FIGHT_END = new DebugCommand("fe", "Ends a fight if there is any fight in progress.", "fe", () => 
        {
            Global.gameManager.FightEnd();
        });

        GIVE = new DebugCommand<int>("give", "Gives an item with the input <itemID>.", "give <itemID>", (x) => 
        {
            Global.inventory.AddItem(x, 1);
        });

        DRAWHITBOX = new DebugCommand("hitbox", "Toggles drawing debug hitboxes.", "hitbox", () => 
        {
            doDrawHitboxes = !doDrawHitboxes;

            if(doDrawHitboxes == true)
            {
                disableTilemaps.TilemapsON();
            }
            else
            {
                disableTilemaps.TilemapsOFF();
            }

            if(OnDrawHitboxesToggle != null) OnDrawHitboxesToggle(this, EventArgs.Empty);
        });

        FPSLOCK = new DebugCommand("fpslock", "Toggles [30fps / Unlimited fps] lock.", "fpslock", () => 
        {
            Global.qualityManager.FPSLockToggle();
        });

        SAVE = new DebugCommand("save", "Saves progress in PlayerPrefs.", "save", () => 
        {
            Global.saveSystem.Save();
        });

        LOAD = new DebugCommand("load", "Loads progress from PlayerPrefs.", "load", () => 
        {
            Global.saveSystem.Load();
        });

        RESET = new DebugCommand("reset", "Resets all PlayerPrefs to default.", "reset", () => 
        {
            Global.saveSystem.Reset();
        });


        commandList = new List<object>
        {
            HELP,
            FIGHT_START,
            FIGHT_END,
            GIVE,
            DRAWHITBOX,
            FPSLOCK,
            SAVE,
            LOAD,
            RESET,
        };
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftShift))
        {
            Global.debugMode = !Global.debugMode;
        }

        if(Input.GetKeyDown(KeyCode.Alpha1)) Global.gameManager.FightStart();
        if(Input.GetKeyDown(KeyCode.Alpha2)) Global.gameManager.InstantFightEnd();

        if(Input.GetKeyDown(KeyCode.CapsLock))
        {
            Global.fastGame = !Global.fastGame;

            if(Global.fastGame == true)
            {
                Time.timeScale = 3;
            }
            else
            {
                Time.timeScale = 1;
            }
        }
    }

    private void OnGUI()
    {
        if(Global.debugMode == false)
        {
            return;
        }

        float y = 0f;

        if(showHelp == true)
        {
            GUI.Box(new Rect(0, y, Screen.width, 100), "");
            Rect viewport = new Rect(0, 0, Screen.width - 30, 20 * commandList.Count);
            scroll = GUI.BeginScrollView(new Rect(0, y + 5f, Screen.width, 90), scroll, viewport);

            for(int i = 0; i < commandList.Count; i++)
            {
                DebugCommandBase command = commandList[i] as DebugCommandBase;
                string label = $"{command.commandFormat} - {command.commandDescription}";
                Rect labelRect = new Rect(5, 20 * i, viewport.width - 100, 20);
                GUI.Label(labelRect, label);
            }

            GUI.EndScrollView();

            y += 100;
        }
        GUI.backgroundColor = new Color(0, 0, 0, 255);
        input = GUI.TextField(new Rect(0, y, Screen.width, 25f), input);

        if(Event.current.type == EventType.KeyDown && Event.current.character == '\n')
        {
            HandleInput();
            input = "";
        }
    }

    public void OnReturn()
    {
        if(Global.debugMode == true)
        {
            HandleInput();
            input = "";
        }
    }

    private void HandleInput()
    {
        string[] properties = input.Split(' ');

        for(int i = 0; i < commandList.Count; i++)
        {
            DebugCommandBase commandBase = commandList[i] as DebugCommandBase;

            if(input.Contains(commandBase.commandId))
            {
                if(commandList[i] as DebugCommand != null)
                {
                    (commandList[i] as DebugCommand).Invoke();
                }
                else if(commandList[i] as DebugCommand<int> != null)
                {
                    (commandList[i] as DebugCommand<int>).Invoke(int.Parse(properties[1]));
                }
            }
        }
    }
}
