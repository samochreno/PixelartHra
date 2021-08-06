using UnityEngine;
using Cinemachine;
using UnityEngine.Events;

public enum RoomType
{
    NormalSpawn,
    NormalNoSpawn,
    Shop,
    FightRoom,
    Keyboard,
    House,
    Basement
}

public class Room : MonoBehaviour
{
    public RoomType roomType;
    [SerializeField] private UnityEvent onRoomEnter;
    [SerializeField] private UnityEvent onRoomExit;
    private bool isParallaxRoom = false;
    private Parallax parallax;
    private CinemachineVirtualCamera cam;

    private void Awake()
    {
        parallax = GetComponent<Parallax>();

        if(parallax != null) isParallaxRoom = true;

        foreach(Transform child in transform)
        {
            if(child.tag == "VCam") cam = child.gameObject.GetComponent<CinemachineVirtualCamera>();
            else continue;
        }

        SetActiveChildren(false);
        SetActiveCam(false);
        SetActiveParallax(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox" || other.gameObject.tag == "FightPlayersHitbox")
        {
            SetActiveChildren(true);
            SetActiveCam(true);
            SetActiveParallax(true);

            if(onRoomEnter != null) onRoomEnter.Invoke();

            Global.currentRoom = this;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayersHitbox" || other.gameObject.tag == "FightPlayersHitbox")
        {
            SetActiveChildren(false);
            SetActiveCam(false);
            SetActiveParallax(false);

            if(onRoomExit != null) onRoomExit.Invoke();
        }
    }

    private void SetActiveChildren(bool inputValue)
    {
        if(roomType == RoomType.FightRoom || roomType == RoomType.Keyboard) return;

        foreach(Transform child in transform)
        {
            child.gameObject.SetActive(inputValue);
        }
    }

    private void SetActiveCam(bool inputValue)
    {
        cam.enabled = inputValue;

        if(inputValue == true) Global.currentCam = cam;
    }

    private void SetActiveParallax(bool inputValue)
    {
        if(isParallaxRoom == false) return;

        parallax.enabled = inputValue;

        if(inputValue == true) parallax.Enable();
        else if(inputValue == false) parallax.Disable();
    }
}