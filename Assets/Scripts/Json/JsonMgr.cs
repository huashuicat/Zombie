using LitJson;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public enum JsonType
{
    JsonUtlity,
    LitJson
}

public class JsonMgr
{
    // 单例模式
    private static JsonMgr instance = new JsonMgr();
    //public static JsonMgr Instance
    //{
    //    get { return instance; }
    //}
    public static JsonMgr Instance => instance;
    private JsonMgr() { }

    public void SaveData(object data, string fileName, JsonType type = JsonType.LitJson)
    {
        // 存储路径
        string path = Application.persistentDataPath + "/" + fileName + ".json";
        // 序列化得到json字符串
        string jsonStr = "";
        switch (type)
        {
            case JsonType.JsonUtlity:
                jsonStr = JsonUtility.ToJson(data);
                break;
            case JsonType.LitJson:
                jsonStr = JsonMapper.ToJson(data);
                break;
        }
        // 将序列化的json字符串存储到路径文件中
        File.WriteAllText(path, jsonStr);
    }

    public T LoadData<T>(string fileName, JsonType type = JsonType.LitJson)where T:new()
    {
        string path = Application.streamingAssetsPath + "/" + fileName + ".json";
        // 如果默认路径下没有文件，则去持久化路径下找
        if (!File.Exists(path))
            path = Application.persistentDataPath + "/" + fileName + ".json";
        // 如果两个路径下都没有文件，则返回一个默认对象
        if (!File.Exists(path))
            return new T();

        string jsonStr = File.ReadAllText(path); //反序列化得到json字符串
        T data = default(T); //数据对象
        switch (type)
        {
            case JsonType.JsonUtlity:
                data = JsonUtility.FromJson<T>(jsonStr);
                break;
            case JsonType.LitJson:
                data = JsonMapper.ToObject<T>(jsonStr);
                break;
        }

        return data;
    }
}
