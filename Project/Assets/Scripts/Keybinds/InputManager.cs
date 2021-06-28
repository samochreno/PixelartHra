using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public Keybindings keybindings;
    bool xAxisInUse, yAxisInUse, xAxisInUse2, yAxisInUse2;
    public static EventHandler OnControllerLeft, OnControllerRight, OnControllerUp, OnControllerDown;

    private void Awake()
    {
        Global.inputManager = this;

        if(PlayerPrefs.GetInt("NewGame") == 0) InputManager.Reset();
        else if(PlayerPrefs.GetInt("NewGame") == 1) InputManager.Load();

        if(OnControllerLeft != null) OnControllerLeft(this, EventArgs.Empty);
        if(OnControllerRight != null) OnControllerRight(this, EventArgs.Empty);
        if(OnControllerUp != null) OnControllerUp(this, EventArgs.Empty);
        if(OnControllerDown != null) OnControllerDown(this, EventArgs.Empty);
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

    private void Update()
    {
        if(Input.GetAxisRaw("Horizontal") > 0)
        {
            if(xAxisInUse == false)
            {
                if(OnControllerRight != null) OnControllerRight(this, EventArgs.Empty);
                xAxisInUse = true;
            }
        }
        if(Input.GetAxisRaw("Horizontal") < 0)
        {
            if(xAxisInUse == false)
            {
                if(OnControllerLeft != null) OnControllerLeft(this, EventArgs.Empty);
                xAxisInUse = true;
            }
        }
        if(Input.GetAxisRaw("Horizontal") == 0)
        {
            xAxisInUse = false;
        }

        if(Input.GetAxisRaw("Vertical") > 0)
        {
            if(yAxisInUse == false)
            {
                if(OnControllerRight != null) OnControllerDown(this, EventArgs.Empty);
                yAxisInUse = true;
            }
        }
        if(Input.GetAxisRaw("Vertical") < 0)
        {
            if(yAxisInUse == false)
            {
                if(OnControllerLeft != null) OnControllerUp(this, EventArgs.Empty);
                yAxisInUse = true;
            }
        }
        if(Input.GetAxisRaw("Vertical") == 0)
        {
            yAxisInUse = false;
        }

        if(Input.GetAxisRaw("Horizontal2") > 0)
        {
            if(xAxisInUse2 == false)
            {
                if(OnControllerRight != null) OnControllerRight(this, EventArgs.Empty);
                xAxisInUse2 = true;
            }
        }
        if(Input.GetAxisRaw("Horizontal2") < 0)
        {
            if(xAxisInUse2 == false)
            {
                if(OnControllerLeft != null) OnControllerLeft(this, EventArgs.Empty);
                xAxisInUse2 = true;
            }
        }
        if(Input.GetAxisRaw("Horizontal2") == 0)
        {
            xAxisInUse2 = false;
        }

        if(Input.GetAxisRaw("Vertical2") < 0)
        {
            if(yAxisInUse2 == false)
            {
                if(OnControllerRight != null) OnControllerDown(this, EventArgs.Empty);
                yAxisInUse2 = true;
            }
        }
        if(Input.GetAxisRaw("Vertical2") > 0)
        {
            if(yAxisInUse2 == false)
            {
                if(OnControllerLeft != null) OnControllerUp(this, EventArgs.Empty);
                yAxisInUse2 = true;
            }
        }
        if(Input.GetAxisRaw("Vertical2") == 0)
        {
            yAxisInUse2 = false;
        }
    }

    public static void Save()
    {
        PlayerPrefs.SetInt("Keybind" + "Up", ((int)Global.inputManager.keybindings.Up));
        PlayerPrefs.SetInt("Keybind" + "Down", ((int)Global.inputManager.keybindings.Down));
        PlayerPrefs.SetInt("Keybind" + "Left", ((int)Global.inputManager.keybindings.Left));
        PlayerPrefs.SetInt("Keybind" + "Right", ((int)Global.inputManager.keybindings.Right));
        PlayerPrefs.SetInt("Keybind" + "Interact", ((int)Global.inputManager.keybindings.Interact));
        PlayerPrefs.SetInt("Keybind" + "Cancel", ((int)Global.inputManager.keybindings.Cancel));
        PlayerPrefs.SetInt("Keybind" + "Inventory", ((int)Global.inputManager.keybindings.Inventory));
        PlayerPrefs.SetInt("Keybind" + "Fullscreen", ((int)Global.inputManager.keybindings.Fullscreen));
        PlayerPrefs.SetInt("Keybind" + "Attack1", ((int)Global.inputManager.keybindings.Attack1));
        PlayerPrefs.SetInt("Keybind" + "Attack2", ((int)Global.inputManager.keybindings.Attack2));
        PlayerPrefs.SetInt("Keybind" + "Quit", ((int)Global.inputManager.keybindings.Quit));
        PlayerPrefs.SetInt("Keybind" + "Block", ((int)Global.inputManager.keybindings.Block));
    }

    public static void Load()
    {
        Global.inputManager.keybindings.Up = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Up");
        Global.inputManager.keybindings.Down = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Down");
        Global.inputManager.keybindings.Left = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Left");
        Global.inputManager.keybindings.Right = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Right");
        Global.inputManager.keybindings.Interact = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Interact");
        Global.inputManager.keybindings.Cancel = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Cancel");
        Global.inputManager.keybindings.Inventory = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Inventory");
        Global.inputManager.keybindings.Fullscreen = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Fullscreen");
        Global.inputManager.keybindings.Attack1 = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Attack1");
        Global.inputManager.keybindings.Attack2 = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Attack2");
        Global.inputManager.keybindings.Quit = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Quit");
        Global.inputManager.keybindings.Block = KeyCode.None + PlayerPrefs.GetInt("Keybind" + "Block");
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
        PlayerPrefs.SetInt("Keybind" + "Block", 108);
    }
}
