
using UnityEngine;
using System.IO;

[System.Serializable]
public class GameData
{
    public int money;
    public float fuel;
    public float health;
}

public class GameSaveSystem : MonoBehaviour
{
    public PlayerEconomy economy;
    public CarFuel fuel;
    public CarDamage damage;

    string SavePath =>
        Path.Combine(Application.persistentDataPath, "save.json");

    public void SaveGame()
    {
        if (economy == null || fuel == null || damage == null)
            return;

        GameData data = new GameData();

        data.money = economy.money;
        data.fuel = fuel.currentFuel;
        data.health = damage.health;

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(SavePath, json);

        Debug.Log("Game Saved!");
    }

    public void LoadGame()
    {
        if (!File.Exists(SavePath)) return;

        GameData data =
            JsonUtility.FromJson<GameData>(
                File.ReadAllText(SavePath)
            );

        if (economy == null || fuel == null || damage == null)
            return;

        economy.money = data.money;
        fuel.currentFuel = data.fuel;
        damage.health = data.health;

        Debug.Log("Game Loaded!");
    }
}
