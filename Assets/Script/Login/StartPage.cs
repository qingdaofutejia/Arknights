using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class StartPage : MonoBehaviour
{

    private Button startButton;
    // Start is called before the first frame update
    void Start()
    {
        BGMMana.Instance.PlayBGM("BGM_2", true);
        Create();
        Listen();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //初始化
    private void Create()
    {
        startButton = transform.Find("Begin").GetComponent<Button>();
    }
    //设置监听按钮
    private void Listen()
    {
        startButton.onClick.AddListener(() =>
        {
            //登录界面缩放到1
            LoginRoot.Instance.GetLoginPanel().transform.DOScale(1, 1);
        });
    }
}
