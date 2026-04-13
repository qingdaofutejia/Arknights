using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class LoginRoot : SingletonMono<LoginRoot>
{
    //注册界面和登录界面和开始动画界面界面
    private GameObject loginPanel;
    private GameObject registerPanel;
    private GameObject startPanel;

  
    // Start is called before the first frame update
    void Start()
    {
        //初始化
        Create();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Create()
    {
        loginPanel = transform.Find("BG/Login").gameObject;
        registerPanel = transform.Find("BG/Register").gameObject;
        startPanel = transform.Find("BG/Start").gameObject;

        loginPanel.transform.localScale = Vector3.zero;
        registerPanel.transform.localScale = Vector3.zero;

    }

    public GameObject GetLoginPanel()
    {
        return loginPanel;
    }
    public GameObject GetRegisterPanel()
    {
        return registerPanel;
    }
    public GameObject GetStartPanel()
    {
        return startPanel;
    }
}
