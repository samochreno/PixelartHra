using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    private float inGameTime;

    [System.Serializable]
    private class DayNightSprite
    {
        public SpriteRenderer spriteRenderer;
        public Sprite daySprite;
        public Sprite midSprite;
        public Sprite nightSprite;
    }

    [SerializeField] private DayNightSprite[] dayNightSprites;

    public enum DayPart
    {
        Day,
        Mid,
        Night
    }

    private DayPart currentDayPart;

    private void Update()
    {
        inGameTime += Time.deltaTime;
    }

    public void SetDayPart(DayPart input)
    {
        currentDayPart = input;

        switch(currentDayPart)
        {
            case DayPart.Day:
                foreach(var element in dayNightSprites)
                {
                    element.spriteRenderer.sprite = element.daySprite;
                }
                break;
            case DayPart.Mid:
                foreach(var element in dayNightSprites)
                {
                    element.spriteRenderer.sprite = element.midSprite;
                }
                break;
            case DayPart.Night:
                foreach(var element in dayNightSprites)
                {
                    element.spriteRenderer.sprite = element.nightSprite;
                }
                break;
        }
    }

    public void Save()
    {
        PlayerPrefs.SetFloat("TimeSecondsSave", inGameTime);
        PlayerPrefs.SetInt("CurrentDayPart", (int)currentDayPart);
    }

    public void Load()
    {
        inGameTime = PlayerPrefs.GetFloat("TimeSecondsSave");

        switch(PlayerPrefs.GetInt("CurrentDayPart"))
        {
            case 0:
                SetDayPart(DayPart.Day);
                break;
            case 1:
                SetDayPart(DayPart.Mid);
                break;
            case 2:
                SetDayPart(DayPart.Night);
                break;
            default:
                Debug.LogError("Invalid day part.");
                break;
        }
    }

    public void Reset()
    {
        PlayerPrefs.SetFloat("TimeSecondsSave", 0f);
        PlayerPrefs.SetInt("CurrentDayPart", 0);
    }
}
