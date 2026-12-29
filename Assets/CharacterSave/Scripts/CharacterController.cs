using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public string playerName = "Rahul";
    public int level = 10;
    public int health = 80;
    public int gold = 500;

    private void Awake()
    {
        // Load character data when game starts
        CharacterSaveSystem.Load(this);
    }

    private void OnApplicationQuit()
    {
        // Save character data when game closes
        CharacterSaveSystem.Save(this);
    }
}