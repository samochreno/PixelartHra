using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Yarn.Unity;

public class CustomVariableStorage : VariableStorageBehaviour
{

    /*

        Get value => if(Global.variableStorage.GetStringValue("variableName") == "string")
        Normal set value saved only after a savepoint => Global.variableStorage.TempSave("FirstFight_false");
        Value automatically saved without a savepoint only a reset undoes it => Global.variableStorage.HardSave("FirstFight_false"); 
        
        If a variable is marked 'neverReset' it will never reset value.
        If a variable is NOT marked 'neverReset' it will be set to its 'defaultValue' after a save reset.

    */

    #region Variable storage
	[System.Serializable]
	public class DefaultVariable
	{
		public string name;
		public string defaultValue;
        public string currentValue;
        public bool neverReset;
	}

    private Dictionary<string, Yarn.Value> variables = new Dictionary<string, Yarn.Value>();
    public DefaultVariable[] defaultVariables;

	private void Awake()
	{
		ResetToDefaults();
	}

	public override void ResetToDefaults()
	{
		Clear();
		foreach (var variable in defaultVariables) 
        {
            object value;
            value = variable.currentValue;
            var v = new Yarn.Value(value);
            SetValue("$" + variable.name, v);
		}
	}

    public override void SetValue(string variableName, Yarn.Value value)
    {
        variables[variableName] = new Yarn.Value(value);
    }

    public override Yarn.Value GetValue(string variableName)
    {
        if (variables.ContainsKey(variableName) == false)
            return Yarn.Value.NULL;
        
        return variables[variableName];
    }

	public override void Clear()
	{
		variables.Clear();
	}
    #endregion

    #region Saving
    [YarnCommand("tempsave")]
    public void TempSave(string name_value)
    {
        string[] nameValueStrings = name_value.Split(char.Parse("_"));
        SetValue("$" + nameValueStrings[0], nameValueStrings[1]);
        foreach(DefaultVariable variable in defaultVariables)
        {
            if(variable.name == nameValueStrings[0])
            {
                variable.currentValue = nameValueStrings[1];
                break;
            }
        }
    }

    [YarnCommand("hardsave")]
    public void HardSave(string name_value)
    {
        string[] nameValueStrings = name_value.Split(char.Parse("_"));
        SetValue("$" + nameValueStrings[0], nameValueStrings[1]);
        foreach(DefaultVariable variable in defaultVariables)
        {
            if(variable.name == nameValueStrings[0])
            {
                variable.currentValue = nameValueStrings[1];
                PlayerPrefs.SetString(variable.name, nameValueStrings[1]);
                break;
            }
        }
    }

    public string GetStringValue(string variableName)
    {
        string returnString = null;

        foreach(DefaultVariable variable in defaultVariables)
        {
            if(variable.name == variableName)
            {
                returnString = variable.currentValue;
            }
        }

        return returnString;
    }

    public void Save()
    {
        foreach(DefaultVariable variable in defaultVariables)
        {
            PlayerPrefs.SetString(variable.name, variable.currentValue);
        }
    }

    public void Load()
    {
        StartCoroutine(CoLoad());
    }

    private IEnumerator CoLoad()
    {
        yield return null;
        foreach(DefaultVariable variable in defaultVariables)
        {
            SetValue("$" + variable.name, PlayerPrefs.GetString(variable.name));
            variable.currentValue = PlayerPrefs.GetString(variable.name);
        }
    }

    public void Reset()
    {
        if(PlayerPrefs.GetInt("FirstSession") == 1)
        {
            foreach(DefaultVariable variable in defaultVariables)
            {
                PlayerPrefs.SetString(variable.name, variable.defaultValue);
            }
        }
        else if(PlayerPrefs.GetInt("FirstSession") == 0)
        {
            foreach(DefaultVariable variable in defaultVariables)
            {
                if(variable.neverReset == false) PlayerPrefs.SetString(variable.name, variable.defaultValue);
            }
        }
    }
    #endregion
}
