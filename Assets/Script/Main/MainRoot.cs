using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using UnityEngine;

public class MainRoot : SingletonMono<MainRoot>
{

    //主界面和用户信息页
    private GameObject HomePage;
    private GameObject InformationPage;
    //更改信息界面
    private GameObject ChangeInfomationPage;
    //背包界面
    private GameObject BagPage;
    //商店界面
    private GameObject ShopPage;
    //设置界面
    private GameObject SettingPage;
    //编队界面
    private GameObject TeamPage;
    //任务界面
    private GameObject TaskPage;


    //获取当前玩ID
    string path;
    public int PlayerId;
    //获取角色信息
    public static UserInfo Player;

    protected override void Awake()
    {
        base.Awake();
        Create();
        TipsMana.Instance.Find();
        BGMMana.Instance.Start();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void Create()
    {

        HomePage = transform.Find("RawImage/Home").gameObject;
        InformationPage =transform.Find("RawImage/information").gameObject;
        ChangeInfomationPage= transform.Find("RawImage/information_2").gameObject;
        BagPage = transform.Find("RawImage/Bag").gameObject;
        ShopPage = transform.Find("RawImage/ShopUI").gameObject;
        SettingPage = transform.Find("RawImage/Settings").gameObject;
        TeamPage = transform.Find("RawImage/character").gameObject;
        TaskPage = transform.Find("RawImage/TaskUI").gameObject;


        //获取用户ID
        path = "E:\\unity\\Project\\My\\Assets\\_Assets\\Config\\CurrentPlayer.json";
        PlayerId = JsonConvert.DeserializeObject<int>(File.ReadAllText(path));
        Player = AccountMana.Instance.UserInfoDict[PlayerId];


    }

    public GameObject GetHome()
    {
        return HomePage;
    }
    public GameObject GetInfo()
    {
        return InformationPage;
    }
    public GameObject GetChangeInfo()
    {
        return ChangeInfomationPage;
    }
    public GameObject GetBagPage()
    {
        return BagPage;
    }
    public GameObject GetShopPage()
    {
        return ShopPage;
    }
    public GameObject GetSettingPage()
    {
        return SettingPage;
    }
    public GameObject GetTeamPage()
    {
        return TeamPage;
    }
    public GameObject GetTaskPage()
    {
        return TaskPage;
    }
}
