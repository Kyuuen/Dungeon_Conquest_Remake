using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystem
{
    public static void SavePlayer(Player player)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.dataPath + "/player.txt";
        FileStream stream;
        if (File.Exists(path))
        {
            stream = new FileStream(path, FileMode.Open);
        }
        else { 
            stream = new FileStream(path, FileMode.Create);
        }

        PlayerData data = new PlayerData(player);
        formatter.Serialize(stream, data);
        stream.Close();
    }
    public static void SaveGameData(int enemiesKilled, int currentLevel)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.dataPath + "/gamedata.txt";
        FileStream stream;
        if (File.Exists(path))
        {
            stream = new FileStream(path, FileMode.Open);
        }
        else
        {
            stream = new FileStream(path, FileMode.Create);
        }

        SavedGameData data = new SavedGameData(enemiesKilled, currentLevel);
        formatter.Serialize(stream, data);
        stream.Close();
    }
    public static void SaveShop(Shop_Manager manager)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.dataPath + "/shop.txt";
        FileStream stream;
        if (File.Exists(path))
        {
            stream = new FileStream(path, FileMode.Open);
        }
        else
        {
            stream = new FileStream(path, FileMode.Create);
        }

        ShopData data = new ShopData(manager);
        formatter.Serialize(stream, data);
        stream.Close();
    }

    public static PlayerData LoadPlayer()
    {
        string path = Application.dataPath + "/player.txt";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);
            PlayerData data = formatter.Deserialize(stream) as PlayerData;
            stream.Close();
            return data;  
        }
        else
        {
            Debug.LogError("Save file not found!");
            return null;
        }
    }
    public static ShopData LoadShop()
    {
        string path = Application.dataPath + "/shop.txt";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);
            ShopData data = formatter.Deserialize(stream) as ShopData;
            stream.Close();
            return data;
        }
        else
        {
            Debug.LogError("Save file not found!");
            return null;
        }
    }
    public static SavedGameData LoadGameData()
    {
        string path = Application.dataPath + "/gamedata.txt";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);
            SavedGameData data = formatter.Deserialize(stream) as SavedGameData;
            stream.Close();
            return data;
        }
        else
        {
            Debug.LogError("Save file not found!");
            return null;
        }
    }

    public static void DeletePlayer()
    {
        string path = Application.dataPath + "/player.txt";
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Deleted oh file");
        }
        else
        {
            //Debug.LogError("Save file not found!");
        }
    }
    public static void DeleteShop()
    {
        string path = Application.dataPath + "/shop.txt";
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Deleted oh file");
        }
        else
        {
            Debug.LogError("Save file not found!");
        }
    }
}
