using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Keybindings", menuName = "ScriptableObjects/Keybindings")]
public class Keybindings : ScriptableObject
{
    public KeyCode Quit,
    Up,
    Down,
    Left,
    Right,
    Interact,
    Cancel,
    Inventory,
    Attack1,
    Attack2,
    Fullscreen;

    public KeyCode CheckKey(string key)
    {
        switch(key)
        {
            case "Quit":
                return Quit;
            case "Up":
                return Up;
            case "Down":
                return Down;
            case "Left":
                return Left;
            case "Right":
                return Right;
            case "Interact":
                return Interact;
            case "Cancel":
                return Cancel;
            case "Inventory":
                return Inventory;
            case "Attack1":
                return Attack1;
            case "Attack2":
                return Attack2;
            case "Fullscreen":
                return Fullscreen;
            default:
                return KeyCode.None;
        }
    }
}
