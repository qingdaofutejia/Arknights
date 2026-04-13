using DG.Tweening;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomePage : SingletonMono<HomePage>
{



    //头像显示
    Image avatar;

    //信息界面按钮
    Button IntroductionBtn;
    Text _name;

    //钱数量
    public Text MoneyText;

    //设置按钮
    Button SettingsBtn;

    //打开背包按钮
    Button OpenBagBtn;
    //出击按钮
    Button AttackBtn;
    //商店按钮
    Button ShopBtn;

    //编队按钮
    Button TeamBtn;
    //任务按钮
    Button taskBtn;
    //任务红点
    GameObject point;



    // Start is called before the first frame update
    void Start()
    {
        Create();
        Listen();
        //添加事件,修改头像和信息
        Avatargroup.OnUpdateAvatar += ChageAvatar;
        changeInfo.OnChangeInfo += ChangeInfo;
        ChangeInfo();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    /// <summary>
    /// 实例化对象
    /// </summary>
    private void Create()
    {
        
        //获取各个组件
        avatar =transform.Find("Introduction/avatar").GetComponent<Image>();
        IntroductionBtn =transform.Find("Introduction/avatar").GetComponent<Button>();
        _name = transform.Find("Introduction/name").GetComponent<Text>();
        MoneyText = transform.Find("MoneyUI/MoneyNumber").GetComponent<Text>();
        OpenBagBtn = transform.Find("Bag").GetComponent<Button>();
        AttackBtn = transform.Find("attack").GetComponent<Button>();
        ShopBtn=transform.Find("shop").GetComponent<Button>();
        SettingsBtn = transform.Find("Settings").GetComponent<Button>();
        TeamBtn = transform.Find("formation").GetComponent<Button>();
        taskBtn=transform.Find("task").GetComponent<Button>();
        point = transform.Find("task/point").gameObject;

        //获取用户名称和头像
        avatar.sprite = Resources.Load<Sprite>("avatar/" + MainRoot.Player.avatar);
        _name.text = MainRoot.Player.name;
        MoneyText.text ="：" + MainRoot.Player.coin.ToString();
    }
    //更新头像
    private void ChageAvatar()
    {
        avatar.sprite = Resources.Load<Sprite>("avatar/" + MainRoot.Player.avatar);

    }
    /// <summary>
    ///点击事件
    /// </summary>
    private void Listen()
    {
        //点击头像
        IntroductionBtn.onClick.AddListener(() =>
        {
            //跳转到介绍界面
            MainRoot.Instance.GetInfo().transform.DOLocalMove(new Vector3(0, 0, 0), 1.5f);
        });
        //点击背包按钮
        OpenBagBtn.onClick.AddListener(() =>
        {
            //跳转到背包界面
            MainRoot.Instance.GetBagPage().transform.DOLocalMove(new Vector3(0, 720, 0), 1.0f);
        });
        //点击出击按钮
        AttackBtn.onClick.AddListener(() =>
        {
            //跳到出击界面
            AccountMana.Instance.NextSeenesIndex++;
            SceneManager.LoadScene(4, LoadSceneMode.Single);
        });
        //点击商店按钮
        ShopBtn.onClick.AddListener(() =>
        {
            //商店界面缩放为1
            MainRoot.Instance.GetShopPage().transform.DOScale(1,1.0f);
        });
        SettingsBtn.onClick.AddListener(() =>
        {
            //打开设置界面
            MainRoot.Instance.GetSettingPage().transform.DOScale(1, 1.0f);
        });
        TeamBtn.onClick.AddListener(() =>
        {
            //点击编队按钮
            MainRoot.Instance.GetTeamPage().transform.DOScale(1, 1.0f);
        });
        taskBtn.onClick.AddListener(() =>
        {
            //跳转到任务界面
            MainRoot.Instance.GetTaskPage().transform.DOScale(1, 1.0f);
        });
    }
    //更新用户信息
    private void ChangeInfo()
    {
        _name.text = MainRoot.Player.name;
    }
    //更新红点
    public void ChangeRed()
    {
        if(!TaskUI.Instance.IsRed)
        {
            point.SetActive(false);
        }
    }
}
