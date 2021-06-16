using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;
    public Keybindings keybindings;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else if(instance != this)
        {
            Destroy(this.gameObject);
        }

        if(PlayerPrefs.GetInt("NewGame") == 0) InputManager.Reset();
        else if(PlayerPrefs.GetInt("NewGame") == 1) InputManager.Load();
    }

    public bool GetKeyDown(string key)
    {
        if(Input.GetKeyDown(keybindings.CheckKey(key)))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool GetKey(string key)
    {
        if(Input.GetKey(keybindings.CheckKey(key)))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static void Save()
    {
        PlayerPrefs.SetInt("Keybind" + "Up", ((int)InputManager.instance.keybindings.Up));
        PlayerPrefs.SetInt("Keybind" + "Down", ((int)InputManager.instance.keybindings.Down));
        PlayerPrefs.SetInt("Keybind" + "Left", ((int)InputManager.instance.keybindings.Left));
        PlayerPrefs.SetInt("Keybind" + "Right", ((int)InputManager.instance.keybindings.Right));
        PlayerPrefs.SetInt("Keybind" + "Interact", ((int)InputManager.instance.keybindings.Interact));
        PlayerPrefs.SetInt("Keybind" + "Cancel", ((int)InputManager.instance.keybindings.Cancel));
        PlayerPrefs.SetInt("Keybind" + "Inventory", ((int)InputManager.instance.keybindings.Inventory));
        PlayerPrefs.SetInt("Keybind" + "Fullscreen", ((int)InputManager.instance.keybindings.Fullscreen));
        PlayerPrefs.SetInt("Keybind" + "Attack1", ((int)InputManager.instance.keybindings.Attack1));
        PlayerPrefs.SetInt("Keybind" + "Attack2", ((int)InputManager.instance.keybindings.Attack2));
        PlayerPrefs.SetInt("Keybind" + "Quit", ((int)InputManager.instance.keybindings.Quit));
    }

    public static void Load()
    {
        InputManager.instance.keybindings.Up = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Up");
        InputManager.instance.keybindings.Down = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Down");
        InputManager.instance.keybindings.Left = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Left");
        InputManager.instance.keybindings.Right = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Right");
        InputManager.instance.keybindings.Interact = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Interact");
        InputManager.instance.keybindings.Cancel = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Cancel");
        InputManager.instance.keybindings.Inventory = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Inventory");
        InputManager.instance.keybindings.Fullscreen = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Fullscreen");
        InputManager.instance.keybindings.Attack1 = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Attack1");
        InputManager.instance.keybindings.Attack2 = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Attack2");
        InputManager.instance.keybindings.Quit = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Quit");
    }

    public static void Reset()
    {
        PlayerPrefs.SetInt("Keybind" + "Up", 119);
        PlayerPrefs.SetInt("Keybind" + "Down", 115);
        PlayerPrefs.SetInt("Keybind" + "Left", 97);
        PlayerPrefs.SetInt("Keybind" + "Right", 100);
        PlayerPrefs.SetInt("Keybind" + "Interact", 101);
        PlayerPrefs.SetInt("Keybind" + "Cancel", 120);
        PlayerPrefs.SetInt("Keybind" + "Inventory", 9);
        PlayerPrefs.SetInt("Keybind" + "Fullscreen", 292);
        PlayerPrefs.SetInt("Keybind" + "Attack1", 106);
        PlayerPrefs.SetInt("Keybind" + "Attack2", 107);
        PlayerPrefs.SetInt("Keybind" + "Quit", 27);
        print("reset keybinds");
    }
}
