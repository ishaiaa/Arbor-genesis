using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;

public static class SaveSystem
{
    public static void SaveGameState(SaveData saveData)
    {
        string path = Application.persistentDataPath + "/agsavedata.xml";

        XmlSerializer serializer = new XmlSerializer(typeof(SaveData));
        System.IO.StreamWriter writer = new System.IO.StreamWriter(path);
        serializer.Serialize(writer, saveData);
        writer.Close();
    }

    public static void DeleteGameSave()
    {
        string path = Application.persistentDataPath + "/agsavedata.xml";
        if(File.Exists(path)) File.Delete(path);
    }

    public static SaveData LoadGameState()
    {
        string path = Application.persistentDataPath + "/agsavedata.xml";
        if(File.Exists(path))
        {
            XmlSerializer serializer = new XmlSerializer(typeof(SaveData));
            System.IO.StreamReader reader = new System.IO.StreamReader(path);
            SaveData data = (SaveData)serializer.Deserialize(reader); // only difference
            reader.Close();
            return data;
        }
        Debug.LogError("Save file not found in " + path);
        return null;
    }


        /*public static void SavePlayer(MainMenu mainMenu)
        {
            BinaryFormatter formatter = new BinaryFormatter();

            string path = Application.persistentDataPath + "/player.fun";
            FileStream stream = new FileStream(path, FileMode.Create);

            PlayerData data = new PlayerData(mainMenu);

            formatter.Serialize(stream, data);
            stream.Close();

        }
        public static PlayerData LoadPlayer()
        {
            string path = Application.persistentDataPath + "/player.fun";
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
                Debug.Log("Save file not found in " + path);
                return null;
            }
        }*/

    }
