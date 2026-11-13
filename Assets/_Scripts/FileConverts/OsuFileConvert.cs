using NaughtyAttributes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;
using UnityEngine;

[Serializable]
public class Node
{
    [JsonPropertyName(nameof(Note.type))] public NoteType nodeType;
    [JsonPropertyName(nameof(Note.track))] public int lane;
    [JsonPropertyName(nameof(Note.time))] public float timePlacement;

    private int[] laneNumber = { 51, 153, 358, 460 };
    public Node(NoteType nodeType, int lane, float timePlacement)
    {
        this.nodeType = nodeType;
        for (int i = 0; i < laneNumber.Length; i++)
        {
            if (laneNumber[i] == lane)
            {
                this.lane = i;
                break;
            }
        }
        this.timePlacement = timePlacement;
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
                    string json = JsonUtility.ToJson(nodeWrapper,true);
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
            float timePlacement = timeAsMilisecondes * 0.001f;

            timeAsMilisecondes = int.Parse(textSpilt[5]);
            float timePlacement2 = timeAsMilisecondes * 0.001f;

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
