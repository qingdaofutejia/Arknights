using DG.Tweening;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoginPage : MonoBehaviour
{
    //登录按钮和注册按钮
    private Button loginBtn;
    private Button registerBtn;

    //输入框
    private InputField accountInput;
    private InputField passwordInput;

    private int _account;
    private string _password;

    //读取上次登录数据
    string ReadPath = "E:\\unity\\Project\\My\\Assets\\_Assets\\Config\\CurrentPlayer.json";
    //上次登录玩家Id
    int Player = 0;

    // Start is called before the first frame update
    void Start()
    {
        Create();
        Listen();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //初始化对象
    private void Create()
    {
        //初始化按钮
        loginBtn=transform.Find("loginBut").GetComponent<Button>();
        registerBtn=transform.Find("registerBut").GetComponent<Button>();


        //初始化输入框
        accountInput=transform.Find("accountInput").GetComponent<InputField>();
        passwordInput=transform.Find("passwordInput").GetComponent<InputField>();

        //读取上次登录信息
        Player = JsonConvert.DeserializeObject<int>(File.ReadAllText(ReadPath));
        if(Player!=0)
        {
            accountInput.text = Player.ToString();
            _account = Player;
            passwordInput.text = AccountMana.Instance.UserDict[Player].password;
            _password= AccountMana.Instance.UserDict[Player].password;
        }
    }
    //注册按钮
    private void Listen()
    {
        //点击登录按钮
        loginBtn.onClick.AddListener(() =>
        {
            if (AccountMana.Instance.UserDict.ContainsKey(_account))
            {
                if (_password == AccountMana.Instance.UserDict[_account].password)
                {

                    AccountMana.Instance.CurrentAccount = _account;
                    AccountMana.Instance.CurrentUserInfo = AccountMana.Instance.UserInfoDict[_account];

                    //记录当前登入玩家
                    string path = "E:\\unity\\Project\\My\\Assets\\_Assets\\Config\\CurrentPlayer.json";
                    string json = JsonConvert.SerializeObject(_account, Formatting.Indented);
                    File.WriteAllText(path, json);

                    //跳转到游戏界面
                    AccountMana.Instance.NextSeenesIndex++;
                    SceneManager.LoadScene(4, LoadSceneMode.Single);
                }
            }
            else
            {
                TipsMana.Instance.Create("登录失败");
         
            }
        });
        //点击注册按钮
        registerBtn.onClick.AddListener(() =>
        {
            //登录界面缩放到0，注册界面缩放到1
            LoginRoot.Instance.GetLoginPanel().transform.DOScale(0, 1);
            LoginRoot.Instance.GetRegisterPanel().transform.DOScale(1, 1);
        });
        accountInput.onValueChanged.AddListener((str) =>
        {
            _account = int.Parse(str);
        });
        passwordInput.onValueChanged.AddListener((str) =>
        {
            _password = str;
        });
    }
}
