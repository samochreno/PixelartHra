using UnityEngine;
using System.Collections;

public class Lamp : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer1;
    [SerializeField] private SpriteRenderer spriteRenderer2;
    [SerializeField] private Sprite L_LivingRoom1;
    [SerializeField] private Sprite L_LivingRoom2;
    [SerializeField] private Sprite D_LivingRoom1;
    [SerializeField] private Sprite D_LivingRoom2;
    [SerializeField] private ItemDescription itemDescription;

    public void OnRoomEnter()
    {
        if(Global.variableStorage.GetStringValue("LivingRoomLamp") == "true")
        {
            SetSprite(true);
        }
        else if(Global.variableStorage.GetStringValue("LivingRoomLamp") == "false")
        {
            SetSprite(false);
        }
    }

    public void ToggleLamp()
    {
        print("lampa");

        StartCoroutine(DialogueCheck());

        if(Global.variableStorage.GetStringValue("LivingRoomLampDialogue") == "true") return;

        if(Global.variableStorage.GetStringValue("LivingRoomLamp") == "false")
        {
            SetSprite(true);
            Global.variableStorage.TempSave("LivingRoomLamp_true");
            var count = int.Parse(Global.variableStorage.GetStringValue("LivingRoomLampCount"));
            count += 1;
            Global.variableStorage.TempSave("LivingRoomLampCount_" + count.ToString());
            Global.audioManager.Play("lightclick2");
        }
        else if(Global.variableStorage.GetStringValue("LivingRoomLamp") == "true")
        {
            SetSprite(false);
            Global.variableStorage.TempSave("LivingRoomLamp_false");
            var count = int.Parse(Global.variableStorage.GetStringValue("LivingRoomLampCount"));
            count += 1;
            Global.variableStorage.TempSave("LivingRoomLampCount_" + count.ToString());
            Global.audioManager.Play("lightclick1");
        }
    }
    private void SetSprite(bool input)
    {
        if(input == false)
        {
            spriteRenderer1.sprite = L_LivingRoom1;
            spriteRenderer2.sprite = L_LivingRoom2;
        }
        else if(input == true)
        {
            spriteRenderer1.sprite = D_LivingRoom1;
            spriteRenderer2.sprite = D_LivingRoom2;
        }
    }

    private IEnumerator DialogueCheck()
    {
        yield return null;

        if(Global.variableStorage.GetStringValue("LivingRoomLampDialogue") == "false")
        {
            if(Global.variableStorage.GetStringValue("LivingRoomLamp") == "true")
            {
                if(int.Parse(Global.variableStorage.GetStringValue("LivingRoomLampCount")) >= 10)
                {
                    Global.audioManager.Play("click");
                    Global.audioManager.Stop("lightclick1");
                    Global.audioManager.Stop("lightclick2");
                    itemDescription.description = "(You broke the lightswitch.)";
                    
                    yield return null;
                    itemDescription.StartDialogue();
                    Global.variableStorage.TempSave("LivingRoomLampDialogue_true");
                }
            }
        }
        else if(Global.variableStorage.GetStringValue("LivingRoomLampDialogue") == "true")
        {
            itemDescription.description = "(The lightswitch is broken.)";
            
            yield return null;
            itemDescription.StartDialogue();
        }
    }
}
