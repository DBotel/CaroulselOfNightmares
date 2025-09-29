using System;
using System.IO;
using UnityEngine;

[Serializable]
public class PlayerData
{
    public int dungeonLevel;
    public int coins;
    public bool[] upgrades;
}

public static class SaveSystem
{
    private static readonly string fileName = "playerdata.json";

    private static string FilePath => Path.Combine(Application.persistentDataPath, fileName);

    /// <summary>
    /// Saves the player's coin count and upgrade states to a JSON file in the persistent data path.
    /// </summary>
    /// <param name="coins">The number of coins the player has.</param>
    /// <param name="upgrades">An array of six booleans representing unlocked upgrades.</param>
    public static void Save(int dungeonLevel, int coins, bool[] upgrades)
    {
        if (upgrades == null || upgrades.Length != 6)
        {
            Debug.LogError("Upgrades array must be exactly 6 elements long.");
            return;
        }

        PlayerData data = new PlayerData
        {
            dungeonLevel = dungeonLevel,
            coins = coins,
            upgrades = upgrades
        };

        try
        {
            string json = JsonUtility.ToJson(data, prettyPrint: true);
            File.WriteAllText(FilePath, json);
            Debug.Log($"Saved player data to {FilePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save player data: {e}");
        }
    }

    /// <summary>
    /// Loads the player's data from the JSON file. If no file exists, returns default values (0 coins, all upgrades false).
    /// </summary>
    /// <returns>A PlayerData object with saved values or defaults.</returns>
    public static PlayerData Load()
    {
        if (!File.Exists(FilePath))
        {
            Debug.LogWarning($"Save file not found at {FilePath}, returning default data.");
            return new PlayerData { coins = 0, upgrades = new bool[6] };
        }

        try
        {
            string json = File.ReadAllText(FilePath);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);
            if (data.upgrades == null || data.upgrades.Length != 6)
            {
                // Ensure upgrades array is valid
                data.upgrades = new bool[6];
                Debug.LogWarning("Upgrades array was invalid or missing. Resetting to defaults.");
            }
            Debug.Log($"Loaded player data from {FilePath}");
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load player data: {e}");
            return new PlayerData { coins = 0, upgrades = new bool[6] };
        }
    }
}
