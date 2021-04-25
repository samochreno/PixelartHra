using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Yarn.Unity;

public class CustomVariableStorage : VariableStorageBehaviour
{
    #region Variable storage

	[System.Serializable]
	public class DefaultVariable
	{
		public string name;
		public string defaultValue;
        [HideInInspector] public string currentValue;
	}

    Dictionary<string, Yarn.Value> variables = new Dictionary<string, Yarn.Value>();
    public DefaultVariable[] defaultVariables;

	void Awake()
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

    public override void SetValue(string variableName, Yarn.Value value) // Callnut po tomto aj TempSave inak to nebude fungovat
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
    public void TempSave(string nameValueString)
    {
        string[] nameValueStrings = nameValueString.Split(char.Parse("_"));

        foreach(DefaultVariable variable in defaultVariables)
        {
            if(variable.name == nameValueStrings[0])
            {
                variable.currentValue = nameValueStrings[1];
                break;
            }
        }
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

    IEnumerator CoLoad()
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
        foreach(DefaultVariable variable in defaultVariables)
        {
            PlayerPrefs.SetString(variable.name, variable.defaultValue);
        }
    }
    #endregion
}
