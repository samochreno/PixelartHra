using System.Collections.Generic;
using UnityEngine;

public class DebugSwitch : MonoBehaviour
{
    [SerializeField] private GameObject roomParent;
    private string input;
    public List<object> commandList;
    private bool showHelp;
    private Vector2 scroll;
    private bool doDrawHitboxes;
    private bool consoleOn;

    #region Commands
    public static DebugCommand HELP;
    public static DebugCommand FIGHT_START;
    public static DebugCommand FIGHT_END;
    public static DebugCommand DRAWHITBOX;
    public static DebugCommand FPSLOCK;
    public static DebugCommand SAVE;
    public static DebugCommand LOAD;
    public static DebugCommand RESET;
    public static DebugCommand<int> GIVE;
    #endregion

    private void Start()
    {
        DrawHitbox();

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
            DrawHitbox();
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
        if(Global.DEBUGMODE == false) return;

        if(Input.GetKeyDown(KeyCode.LeftShift))
        {
            consoleOn = !consoleOn;
        }

        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            if(Global.gameState == GameState.Overworld) Global.gameManager.FightStart();
            else if(Global.gameState == GameState.Fighting || Global.gameState == GameState.FightPaused) Global.gameManager.InstantFightEnd();
        }

        if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            Time.timeScale = 1f;
        }

        if(Input.GetKeyDown(KeyCode.Alpha3))
        {
            Time.timeScale = 3f;
        }

        if(Input.GetKeyDown(KeyCode.Alpha4))
        {
            Time.timeScale = 0.25f;
        }

        if(Input.GetKeyDown(KeyCode.Alpha5))
        {
            doDrawHitboxes = !doDrawHitboxes;
            DrawHitbox();
        }

        if(Input.GetKeyDown(KeyCode.Alpha6))
        {
            if(Global.playerHitbox.enabled == true) Global.playerHitbox.enabled = false;
            else Global.playerHitbox.enabled = true;
        }

        if(Input.GetKeyDown(KeyCode.Alpha7))
        {
            Global.qualityManager.FPSLockToggle();
        }

        if(Input.GetKeyDown(KeyCode.Alpha8))
        {
            Global.OpenSaveMenu();
        }        
    }

    private void OnGUI()
    {
        if(Global.DEBUGMODE == false) return;

        if(consoleOn == false) return;

        var y = 0f;

        if(showHelp == true)
        {
            GUI.Box(new Rect(0, y, Screen.width, 100), string.Empty);
            Rect viewport = new Rect(0, 0, Screen.width - 30, 20 * commandList.Count);
            scroll = GUI.BeginScrollView(new Rect(0, y + 5f, Screen.width, 90), scroll, viewport);

            for(int i = 0; i < commandList.Count; i += 1)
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
            input = string.Empty;
        }
    }

    public void OnReturn()
    {
        if(Global.DEBUGMODE == false) return;

        if(consoleOn == true)
        {
            HandleInput();
            input = string.Empty;
        }
    }

    private void HandleInput()
    {
        string[] properties = input.Split(' ');

        for(int i = 0; i < commandList.Count; i += 1)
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

    private void DrawHitbox()
    {
        if(doDrawHitboxes == true)
        {
            foreach(Transform room in roomParent.transform)
            {
                foreach(Transform roomHolder in room.transform)
                {
                    foreach(Transform child in roomHolder.transform)
                    {
                        if(child.gameObject.CompareTag("DebugSprite") || child.gameObject.CompareTag("ItemDescription")) 
                        {
                            child.GetComponent<SpriteRenderer>().enabled = true;
                        }
                    }
                }
            }
        }
        else if(doDrawHitboxes == false)
        {
            foreach(Transform room in roomParent.transform) 
            {
                foreach(Transform roomHolder in room.transform)
                {
                    foreach(Transform child in roomHolder.transform)
                    {
                        if(child.gameObject.CompareTag("DebugSprite") || child.gameObject.CompareTag("ItemDescription")) 
                        {
                            child.GetComponent<SpriteRenderer>().enabled = false;
                        }
                    }
                }
            }
        }
    }
}
