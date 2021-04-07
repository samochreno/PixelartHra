using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using Yarn.Unity;

public class EventManager : MonoBehaviour
{
    #region Variables
    public struct Event {
        public string name;
        public string value;
    }
    public Event[] events;
    #endregion

    #region GetValue
    [YarnCommand("menoCommandu")]
    public void MenoFunkcie(string menoStringu) 
    {

    }
    #endregion

    #region SetValue
    #endregion
}
