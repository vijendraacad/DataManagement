using UnityEngine;
using System.IO;

public class SaveSystem : MonoBehaviour
{
    public PlayerData playerData;

    private string savePath;

    private void Awake()
    {
        // Get JSON file path
        savePath = Path.Combine(Application.streamingAssetsPath, "playerdata.txt");

        // Create folder if it does not exist
        Directory.CreateDirectory(Application.streamingAssetsPath);

        // Check if save file exists
        if (File.Exists(savePath))
        {
            Debug.Log("Save file already exists.");

            // Load existing player data
            LoadGame();
        }
        else
        {
            Debug.Log("Save file not found. Creating new file.");

            // Create default player data
            playerData = new PlayerData
            {
                playerName = "Player",
                level = 1,
                score = 0,
                health = 100f
            };

            // Create new JSON file
            SaveGame();
        }
    }

    // Save player data
    public void SaveGame()
    {
        try
        {
            string json = JsonUtility.ToJson(playerData, true);

            File.WriteAllText(savePath, json);

            Debug.Log("Game Saved Successfully!");
            Debug.Log("Save Path: " + savePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Save Failed: " + e.Message);
        }
    }

    // Load player data
    public void LoadGame()
    {
        try
        {
            if (File.Exists(savePath))
            {
                string json = File.ReadAllText(savePath);

                playerData = JsonUtility.FromJson<PlayerData>(json);

                if (playerData == null)
                {
                    Debug.LogError("Invalid player data!");
                    return;
                }

                Debug.Log("Game Loaded Successfully!");
                Debug.Log("Player Name: " + playerData.playerName);
                Debug.Log("Level: " + playerData.level);
                Debug.Log("Score: " + playerData.score);
                Debug.Log("Health: " + playerData.health);
            }
            else
            {
                Debug.LogWarning("Save File Not Found!");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Load Failed: " + e.Message);
        }
    }
}

// Player Data Structure
[System.Serializable]
public class PlayerData
{
    public string playerName;
    public int level;
    public int score;
    public float health;
}
