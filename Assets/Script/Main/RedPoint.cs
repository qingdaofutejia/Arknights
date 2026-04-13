using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RedPoint : MonoBehaviour
{
    //基础按钮
    public Button BaseButton;
    //完成任务按钮
    public Button FinishButton;

    //红点指示器
    public GameObject RedPointObj;
    //任务完成遮盖
    public GameObject TaskCover;



    //任务是否完成
    public bool isFinish = false;
    //是否需要红点提示
    public bool IsRed = true;

    // Start is called before the first frame update
    void Start()
    {
        Create();
        Listener();
    }
    //初始化组件
    private void Create()
    {
        //初始化按钮组件
        BaseButton = transform.GetComponent<Button>();
        FinishButton = transform.Find("FinishButton").GetComponent<Button>();

        RedPointObj = transform.Find("point").gameObject;
        TaskCover = transform.Find("cover").gameObject;
        TaskCover.SetActive(false);
    }
    
    //按钮监听事件
    private void Listener()
    {
        //确认任务，取消红点提示
        BaseButton.onClick.AddListener(()=>
        {
            IsRed = false;
            RedPointObj.SetActive(false);
            TaskUI.Instance.RedPoint();
            HomePage.Instance.ChangeRed();
        });
        //完成任务，取消红点提示，显示遮盖
        FinishButton.onClick.AddListener(() =>
        {
            isFinish = true;
            IsRed = false;
            RedPointObj.SetActive(false);
            TaskCover.SetActive(true);
            TaskUI.Instance.RedPoint();
            HomePage.Instance.ChangeRed();
        });
    }
}
