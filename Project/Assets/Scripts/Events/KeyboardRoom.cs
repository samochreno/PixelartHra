using UnityEngine;

public class KeyboardRoom : MonoBehaviour
{
    [SerializeField] private Keyboard keyboard;
    private SpriteRenderer playerSprite;

    private void Start()
    {
        playerSprite = Global.player.GetComponent<SpriteRenderer>();
    }
    
    public void Enter()
    {
        keyboard.enabled = true;
        playerSprite.enabled = false;
        Global.gameState = GameState.KeyboardRoom;
        Global.player.transform.position = Global.keyboardRoomPos;
        keyboard.ResetText();
    }

    public void Exit()
    {
        keyboard.enabled = false;
        playerSprite.enabled = true;
        Global.player.transform.position = Global.playerController.startingPosition;
    }
}
