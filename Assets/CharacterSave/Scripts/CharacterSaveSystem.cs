using UnityEngine;
using System.IO;

public static class CharacterSaveSystem
{
    static string savePath = Application.streamingAssetsPath + "/characterdata.json";

    public static void Save(CharacterController player)
    {
        CharacterData data = new CharacterData();

        data.playerName = player.playerName;
        data.level = player.level;
        data.health = player.health;
        data.gold = player.gold;

        data.positionX = player.transform.position.x;
        data.positionY = player.transform.position.y;
        data.positionZ = player.transform.position.z;

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);

        Debug.Log("Character Saved!");
    }

    public static void Load(CharacterController player)
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);

            CharacterData data = JsonUtility.FromJson<CharacterData>(json);

            player.playerName = data.playerName;
            player.level = data.level;
            player.health = data.health;
            player.gold = data.gold;

            player.transform.position = new Vector3(data.positionX, data.positionY, data.positionZ);

            Debug.Log("Character Loaded!");
        }
        else
        {
            Debug.Log("Save File Not Found!");
        }
    }
}