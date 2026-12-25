
using UnityEngine;
using System.IO;

[System.Serializable]
public class PlayerSaveData
{
    public long money;
    public float fuel;
    public float carHealth;
    public string selectedCar;
}

public class SaveSystem : MonoBehaviour
{
    public PlayerEconomy economy;
    public CarFuel fuel;
    public CarDamage damage;

    private string SavePath =>
        Path.Combine(Application.persistentDataPath, "player.json");

    public void SaveGame()
    {
        PlayerSaveData data = new PlayerSaveData();

        data.money = economy.money;
        data.fuel = fuel.currentFuel;
        data.carHealth = damage.health;
        data.selectedCar = "DefaultCar";

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(SavePath, json);

        Debug.Log("Game Saved!");
    }

    public void LoadGame()
    {
        if (!File.Exists(SavePath))
            return;

        string json = File.ReadAllText(SavePath);
        PlayerSaveData data =
            JsonUtility.FromJson<PlayerSaveData>(json);

        economy.money = data.money;
        fuel.currentFuel = data.fuel;
        damage.health = data.carHealth;

        Debug.Log("Game Loaded!");
    }
}
