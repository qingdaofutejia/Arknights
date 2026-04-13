using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

//用户账号
public class User
{
    //用户账号和密码
    public int account;
    public string password;
}
public class UserInfo
{
    //头像,用户名,个性签名，金币，等级
    public string avatar;
    public string name;
    public string motto;
    public int coin;
    public int LV;

}




public class AccountMana : SingletonMono<AccountMana>
{
    public int NextSeenesIndex = 0;


    //存储账号密码
    public Dictionary<int,User> UserDict = new Dictionary<int, User>();
    //存储用户信息
    public Dictionary<int,UserInfo> UserInfoDict = new Dictionary<int, UserInfo>();

    //存储路径
    string SaveAccPath = "E:\\unity\\Project\\My\\Assets\\_Assets\\Config\\Account.json";
    string SaveInfoPath = "E:\\unity\\Project\\My\\Assets\\_Assets\\Config\\Info.json";

    //当前登录用户
    public int CurrentAccount;
    //当前用户信息
    public UserInfo CurrentUserInfo;

    protected override void Awake()
    {
        base.Awake();
        //读取账号密码
        UserDict = JsonConvert.DeserializeObject<Dictionary<int, User>>(File.ReadAllText(SaveAccPath));
        UserInfoDict = JsonConvert.DeserializeObject<Dictionary<int, UserInfo>>(File.ReadAllText(SaveInfoPath));
    }

    public void RegisterUser(string _password,out int _account,string _name)
    {
        //根据时间生成账号
        _account = int.Parse(DateTime.Now.ToString("ddHHmmss"));

        //创建用户
        User user = new User()
        {
            account = _account,
            password = _password
        };

        //添加到字典
        UserDict.Add(user.account, user);

        //存储到json文件
        string json = JsonConvert.SerializeObject(UserDict, Formatting.Indented);
        File.WriteAllText(SaveAccPath, json);

        //创建用户信息
        UserInfo userInfo = new UserInfo()
        {
            avatar = "1",
            name = _name,
            motto = "这个人很懒，什么都没留下",
            coin = 100,
            LV = 1
        };

        //添加到字典
        UserInfoDict.Add(user.account, userInfo);
        //存储到json文件
        string jsonInfo = JsonConvert.SerializeObject(UserInfoDict, Formatting.Indented);
        File.WriteAllText(SaveInfoPath, jsonInfo);
        AssetDatabase.Refresh();
    }

    public void SetUserInfo()
    {
        //修改用户信息
        UserInfoDict[CurrentAccount] = CurrentUserInfo;
        string jsonInfo = JsonConvert.SerializeObject(UserInfoDict, Formatting.Indented);
        File.WriteAllText(SaveInfoPath, jsonInfo);
        AssetDatabase.Refresh();
    }
}
