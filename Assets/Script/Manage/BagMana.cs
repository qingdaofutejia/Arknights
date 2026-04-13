using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;


//物品结构
public class Items
{
    //物品Id,存储路径,介绍,价格,物品数量
    public int id;
    public string path;
    public string des;
    public int price;
    public int number;

    public Items(int _id, string _path, int _number)
    {
        id = _id;
        path = _path;
        number = _number;
    }
}


public class BagMana : SingletonMono<BagMana>
{
    //存储物品的列表
    public static Dictionary<int, Items> Bag = new Dictionary<int, Items>();

    //商店物品列表
    public static Dictionary<int, Items> Shop = new Dictionary<int, Items>();


    //存储文件路径
    public string MyFilePath = "E:\\unity\\Project\\My\\Assets\\_Assets\\Config\\Bag.json";
    //商店存储路劲
    public string ShopPath = "E:\\unity\\Project\\My\\Assets\\_Assets\\Config\\Shop.json";

    // Start is called before the first frame update
    void Start()
    {
        //一开始就读取文件
        ReadFile();
    }
    //读取文件
    public void ReadFile()
    {
        Bag = JsonConvert.DeserializeObject<Dictionary<int, Items>>(File.ReadAllText(MyFilePath));
        Shop= JsonConvert.DeserializeObject<Dictionary<int, Items>>(File.ReadAllText(ShopPath));
    }
    //更新文件
    public void WriteFile()
    {
        string json = JsonConvert.SerializeObject(Bag, Formatting.Indented);
        File.WriteAllText(MyFilePath, json);
        json = JsonConvert.SerializeObject(Shop, Formatting.Indented);
        File.WriteAllText(ShopPath, json);
    }
}
