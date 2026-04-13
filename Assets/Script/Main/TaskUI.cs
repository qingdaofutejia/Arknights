using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TaskUI : SingletonMono<TaskUI>
{

    //生成预制体父节点
    public Transform taskParent;

    //退出按钮
    public Button exitBtn;

    //检测红点
    public bool IsRed = true;


    // Start is called before the first frame update
    void Start()
    {
        taskParent=transform.Find("Scroll View/Viewport/Content").transform;
        //初始化任务列表
        for (int i = 0; i < 10; i++)
        {
            GameObject taskItem = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/taskItem"));
            taskItem.name="taskItem";
            taskItem.transform.SetParent(taskParent, false);
        }
        RedPoint();



        //初始化退出按钮
        exitBtn = transform.Find("exit").GetComponent<Button>();
        //设置按钮的点击事件
        exitBtn.onClick.AddListener(()=>
        {
            Debug.Log("点击");
            //退出任务界面
            MainRoot.Instance.GetTaskPage().transform.DOScale(0, 0.3f);
        });
    }
    public bool RedPoint()
    {
        for (int i = 0; i < taskParent.transform.childCount; i++)
        {
            Transform child = taskParent.transform.GetChild(i);

            // 检查是否是 taskItem
            if (child.name == "taskItem" || child.name.StartsWith("taskItem"))
            {
                // 查找point
                Transform point = child.Find("point");

                if (point != null)
                {
                    if(point.gameObject.activeSelf)
                    {
                        return IsRed;
                    }
                }
            }
        }
        IsRed = false;
        return IsRed;
    }
   
}
