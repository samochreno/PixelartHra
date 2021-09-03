using UnityEngine;
using System.Collections;

public class WaterFlow : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private string variableName;
    [SerializeField] private string soundName;
    [SerializeField] private bool hasMirrorReflection;
    [SerializeField] private Animator mirrorReflection;
    private ItemDescription itemDescription;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        itemDescription = GetComponent<ItemDescription>();
    }

    public void ToggleWater()
    {
        if(Global.variableStorage.GetStringValue(variableName) == "false")
        {
            anim.SetBool("Water", true);
            Global.variableStorage.TempSave(variableName + "_true");
            Global.audioManager.Play(soundName);

            StartCoroutine(DialogueCheck());

            if(hasMirrorReflection == true) mirrorReflection.SetBool("Water", true);
        }
        else if(Global.variableStorage.GetStringValue(variableName) == "true")
        {
            anim.SetBool("Water", false);
            Global.variableStorage.TempSave(variableName + "_false");
            Global.audioManager.Stop(soundName);

            if(hasMirrorReflection == true) mirrorReflection.SetBool("Water", false);
        }
    }

    private IEnumerator DialogueCheck()
    {
        if(Global.variableStorage.GetStringValue("BathroomBath") == "true")
        {
            if(Global.variableStorage.GetStringValue("BathroomSink") == "true")
            {
                if(Global.variableStorage.GetStringValue("WashingMachine") == "true")
                {
                    if(Global.variableStorage.GetStringValue("BathroomWaterDialogue") == "false")
                    {
                        Global.variableStorage.TempSave("BathroomWaterDialogue_true");
                        itemDescription.description = "(Your dad isn't gonna be happy about this month's water bill.)";

                        yield return null;
                        itemDescription.StartDialogue();
                    }
                }
            }
        }
    }

    public void OnRoomEnter()
    {
        if(Global.variableStorage.GetStringValue(variableName) == "true")
        {
            anim.SetBool("Water", true);
            StartCoroutine(Global.audioManager.FadeIn(soundName));

            if(hasMirrorReflection == true) mirrorReflection.SetBool("Water", true);
        }
        else if(Global.variableStorage.GetStringValue(variableName) == "false")
        {
            anim.SetBool("Water", false);
            Global.audioManager.Stop(soundName);

            if(hasMirrorReflection == true) mirrorReflection.SetBool("Water", false);
        }
    }

    public void OnRoomExit()
    {
        if(Global.variableStorage.GetStringValue(variableName) == "true")
        {
            StartCoroutine(Global.audioManager.FadeOut(soundName));
        }
    }
}
