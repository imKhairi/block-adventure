using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public static class BinaryDataStream
{
    public static void Save<T>(T serializedObject, string fileName)
    {
        string path = Application.persistentDataPath + "/saves/";
        Directory.CreateDirectory(path);

        BinaryFormatter formatter = new();
        FileStream fileStream = new(path + fileName + ".dat", FileMode.Create);

        try
        {
            formatter.Serialize(fileStream, serializedObject);
            Debug.Log($"Successfully saved object to {fileName}.dat");
        }
        catch (SerializationException e)
        {
            Debug.LogError($"Failed to save object to {fileName}.dat: {e.Message}");
        }
        finally
        {
            fileStream.Close();
        }
    }

    public static bool Exist(string fileName)
    {
        string path = Application.persistentDataPath + "/saves/";
        string fullFileName = fileName + ".dat";
        return File.Exists(path + fullFileName);
    }

    public static T Read<T>(string fileName)
    {
        string path = Application.persistentDataPath + "/saves/";
        BinaryFormatter formatter = new();
        FileStream fileStream = new(path + fileName + ".dat", FileMode.Open);
        T returnType = default;

        try
        {
            returnType = (T)formatter.Deserialize(fileStream);
        }
        catch (SerializationException e)
        {
            Debug.LogError($"Failed to read object from {fileName}.dat: {e.Message}");
        }
        finally
        {
            fileStream.Close();
        }

        return returnType;
    }
}
