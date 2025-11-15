using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class SaveManager : MonoBehaviour
{
    private static string saveFilePath;

    void Awake()
    {
        saveFilePath = Path.Combine(Application.persistentDataPath, "npcData.json");
    }

    public void SaveNPCs(List<NPC> npcs)
    {
        List<NPCData> npcDataList = new List<NPCData>();
        foreach (NPC npc in npcs)
        {
            NPCData data = new NPCData
            {
                npcId = npc.npcId,
                positionX = npc.transform.position.x,
                positionY = npc.transform.position.y,
                positionZ = npc.transform.position.z,
                personality = npc.personality,
                trustScore = npc.memory.trustScore
            };
            npcDataList.Add(data);
        }

        string json = JsonUtility.ToJson(new NPCDataListWrapper { npcDataList = npcDataList });
        File.WriteAllText(saveFilePath, json);
        Debug.Log("NPC data saved to " + saveFilePath);
    }

    public List<NPCData> LoadNPCs()
    {
        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);
            NPCDataListWrapper wrapper = JsonUtility.FromJson<NPCDataListWrapper>(json);
            Debug.Log("NPC data loaded from " + saveFilePath);
            return wrapper.npcDataList;
        }
        else
        {
            Debug.LogWarning("Save file not found at " + saveFilePath);
            return new List<NPCData>();
        }
    }

    [System.Serializable]
    private class NPCDataListWrapper
    {
        public List<NPCData> npcDataList;
    }
}
