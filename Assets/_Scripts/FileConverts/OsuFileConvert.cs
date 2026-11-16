using NaughtyAttributes;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class Node
{
    public NoteType type;
    public int track;
    public double time;

    // private int[] laneNumber = { 51, 153, 358, 460 }; // 5 keys
    private int[] laneNumber = { 64, 192, 320, 448 }; // 4 keys

    public Node(NoteType nodeType, int lane, double timePlacement)
    {
        this.type = nodeType;
        for (int i = 0; i < laneNumber.Length; i++)
        {
            if (laneNumber[i] == lane)
            {
                this.track = i;
                break;
            }
        }
        this.time = timePlacement;
    }
}
[Serializable]
public class NodeWrapper
{
    public Node[] nodes;
    public NodeWrapper(List<Node> nodeList)
    {
        nodes = new Node[nodeList.Count];
        for(int i= 0; i< nodeList.Count;i++)
        {
            nodes[i] = nodeList[i];
        }
    }
}
public class OsuFileConvert : MonoBehaviour
{
    [SerializeField]
    private string osufileFolderName = "UncovertBeatmap";
    [SerializeField]
    private string beatmapEndFolder = "OsuBuildFolder";
    [SerializeField]
    private int timingOffset;

    private string osufolderPath = "UncovertBeatmap";
    private List<Node> nodesList;

   [Button]
   public void  BuildFiles()
   {
        osufolderPath = Application.dataPath + $"/{osufileFolderName}";
        string[] osuFilePath = Directory.GetFiles(osufolderPath);
        for (int k = 0; k< osuFilePath.Length; k++)
        {

            if (File.Exists(osuFilePath[k]))
            {
                if (Path.GetExtension(osuFilePath[k]) ==".osu")
                {
                    string[] content = File.ReadAllLines(osuFilePath[k]);
                    int j = 0;
                    for (int i = 0; i < content.Length; i++)
                    {
                        if (content[i] != "[HitObjects]")
                        {
                            continue;
                        }

                        j = i + 1;
                        break;
                    }

                    nodesList = new List<Node>();
                    for (int i = j; i < content.Length; i++)
                    {
                        ConvertOsuObject(content[i]);
                    }
                    NodeWrapper nodeWrapper = new NodeWrapper(nodesList);
                    

                    string fileName = Path.GetFileNameWithoutExtension(osuFilePath[k]);
                    string json = JsonUtility.ToJson(nodeWrapper, true);
                    File.WriteAllText(Application.dataPath + $"/{beatmapEndFolder}/{fileName}.Json", json);
                    Debug.Log(json);
                    Debug.Log("covert succeful");

                }
            }

        }
        

        void ConvertOsuObject(string osuObject)
        {
            string[] textSpilt = osuObject.Split(':');
            textSpilt = textSpilt[0].Split(",");

            NoteType nodetype = NoteType.Normal;
            int laneNumber = int.Parse(textSpilt[0]);

            int timeAsMilisecondes = int.Parse(textSpilt[2]);
            double timePlacement = (timeAsMilisecondes - timingOffset) * 0.001;

            timeAsMilisecondes = int.Parse(textSpilt[5]);
            double timePlacement2 = (timeAsMilisecondes - timingOffset) * 0.001;

            if (timePlacement < timePlacement2)
            {
                nodetype = NoteType.Long;
            }

            nodesList.Add(new Node(nodetype, laneNumber, timePlacement));
            if (NoteType.Long == nodetype)
            {
                nodesList.Add(new Node(NoteType.Normal, laneNumber, timePlacement2));
            }
        }
    }

}
