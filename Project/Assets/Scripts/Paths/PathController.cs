using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Yarn.Unity;

[RequireComponent(typeof(PixelSnapper))]
public class PathController : MonoBehaviour
{
    [SerializeField] private NPCPath[] paths;

    [YarnCommand("startpath")]
    public void StartPath(string inputPathID)
    {
        int startPathID = int.Parse(inputPathID);
        paths[startPathID].StartPath();
    }
}
