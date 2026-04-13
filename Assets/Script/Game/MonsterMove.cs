using DG.Tweening.Plugins.Options;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class MonsterMove : MonoBehaviour
{
    // 使用 Vector3 存储坐标
    private Vector3 home;
    private Vector3 target1;
    private Vector3 target2;
    private Vector3 target3;
    private Vector3 target4;
    private Vector3 target5;
    private Vector3 target6;
    private Vector3 target7;
    private Vector3 target8;

    private int currentTargetIndex = 0;
    private Vector3[] targets;

    [SerializeField] static float MoveSpeed = 1.2f;

    //是否到达终点
    public bool IsEnd = false;

    void Start()
    {
        Init();
    }

    void Update()
    {
        Move();
    }

    public void Init()
    {
        // 直接设置坐标
        home = new Vector3(20, 2, 6.5f);
        target1 = new Vector3(20, 2, 14);
        target2 = new Vector3(24, 2, 14);
        target3 = new Vector3(24, 2, 5);
        target4 = new Vector3(50, 2, 5);
        target5 = new Vector3(50, 2, 13);
        target6 = new Vector3(36, 2, 13);//楼梯点
        target7 = new Vector3(20, 2, 1);//传送点
        target8 = new Vector3(36, 2, 1);//终点

      

        // 将目标点放入数组
        targets = new Vector3[] { home,target1, target2, target3, target4, target5, target6, target7, target8};

        ResetPath();
    }

    public void Move()
    {
        if (targets == null || targets.Length == 0) return;

        // 移动到当前目标点
        transform.position = Vector3.MoveTowards(
            transform.position,
            targets[currentTargetIndex],
            MoveSpeed * Time.deltaTime
        );

        // 检查是否到达目标点
        if (Vector3.Distance(transform.position, targets[currentTargetIndex]) < 0.1f)
        {
            // 已经到达最后一个目标点，停止移动
            if (currentTargetIndex == targets.Length - 1)
            {
                IsEnd = true;
                return;
            }
            //到楼梯，换位置
            if (currentTargetIndex == 6)
            {
                transform.position = targets[7];
                currentTargetIndex = 7;
                transform.eulerAngles = new Vector3(0, 0, 0);
                return;
            }
            //人物转180
            if(currentTargetIndex == 5)
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
            }
            // 切换到下一个目标点
            currentTargetIndex = (currentTargetIndex + 1);
        }
    }

    public void ResetPath()
    {
        currentTargetIndex = 0;
        if (targets != null && targets.Length > 0)
        {
            transform.position = targets[0];
            transform.eulerAngles = Vector3.zero; // 重置朝向
        }
    }
    //单倍速
    public void ChangeOneSpeed()
    {
        MoveSpeed /= 2;
    }
      //二倍速
    public void ChangeTwoSpeed()
    {
        MoveSpeed *= 2;
    }
}
