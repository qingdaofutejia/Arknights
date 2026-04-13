using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class changeInfo : SingletonMono<changeInfo>
{
    //两个输入框
    InputField nameInput;
    InputField mottoInput;

    string newName;
    string newMotto;

    //退出按钮
    Button exitBtn;

    //更新信息事件
    public static event Action OnChangeInfo;


    protected override void Awake()
    {
        base.Awake();
    }
    // Start is called before the first frame update
    void Start()
    {
        Create();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Create()
    {
        nameInput= transform.Find("name/Inputname").GetComponent<InputField>();
        mottoInput = transform.Find("motto/Inputmotto").GetComponent<InputField>();
        exitBtn = transform.Find("exit").GetComponent<Button>();

        exitBtn.onClick.AddListener(() =>
        {
            transform.gameObject.SetActive(false);

            //修改用户信息
            if (newName != null && newMotto != null)
            {
                MainRoot.Player.name = newName;
                MainRoot.Player.motto = newMotto;
                AccountMana.Instance.CurrentAccount = MainRoot.Instance.PlayerId;
                AccountMana.Instance.SetUserInfo();
                OnChangeInfo.Invoke();
            }
        });
        nameInput.onValueChanged.AddListener((str) =>
        {
            newName = str;
        });
        mottoInput.onValueChanged.AddListener((str) =>
        {
            newMotto = str;
        });
    }


}
