using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RegisterPage : MonoBehaviour
{
    //取消按钮和注册按钮
    private Button registerBtn;
    private Button cancelBtn;

    //输入框
    private InputField usernameInput;
    private InputField passwordInput;
    private InputField passwordInputAgain;


    //两次输入密码
    [SerializeField]private string pwStr;
    [SerializeField]private string pwTwoStr;

    [SerializeField] private string _name;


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
        registerBtn = transform.Find("registerBut").GetComponent<Button>();
        cancelBtn = transform.Find("cancelBut").GetComponent<Button>();

        //初始化输入框
        usernameInput = transform.Find("nameInput").GetComponent<InputField>();
        passwordInput = transform.Find("passwordInput").GetComponent<InputField>();
        passwordInputAgain = transform.Find("passwordInputAgain").GetComponent<InputField>();

    }

    //注册按钮
    private void Listen()
    {
        //点击注册按钮
        registerBtn.onClick.AddListener(() =>
        {
            //TODO: 注册逻辑
            if(pwStr.Length<6 || pwTwoStr.Length<6)
            {
                TipsMana.Instance.Create("密码长度不能少于6位");
                return;
            }
            if(pwStr!=pwTwoStr)
            {
                TipsMana.Instance.Create("密码不一样");
            }
            else
            {
                TipsMana.Instance.Create("注册成功");
                AccountMana.Instance.RegisterUser(pwStr,out int _account,_name);
                //注册成功后，缩放到登录界面
                LoginRoot.Instance.GetLoginPanel().transform.DOScale(1, 1);
                LoginRoot.Instance.GetRegisterPanel().transform.DOScale(0, 1);
            }
        });
        //点击取消按钮
        cancelBtn.onClick.AddListener(() =>
        {
            //注册界面缩放到0，登录界面缩放到1
            LoginRoot.Instance.GetLoginPanel().transform.DOScale(1, 1);
            LoginRoot.Instance.GetRegisterPanel().transform.DOScale(0, 1);
        });

        //输入框输入监听
        passwordInput.onValueChanged.AddListener((str) =>
        {
            pwStr = str;
        });
        passwordInputAgain.onValueChanged.AddListener((str) =>
        {
            pwTwoStr = str;
        });
        usernameInput.onValueChanged.AddListener((str) =>
        {
            _name = str;
        });
    }
 
}
