using UnityEngine;
using Yarn.Unity;

[RequireComponent(typeof(PixelSnapper))]
public class PathController : MonoBehaviour
{
    public NPCPath[] paths;

    [YarnCommand("startpath")]
    public void StartPath(string inputPathID)
    {
        int startPathID = int.Parse(inputPathID);
        paths[startPathID].StartPath();
    }
}
