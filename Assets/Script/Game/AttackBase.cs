using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class AttackBase : MonoBehaviour
{


    //怪物列表节点
    public Transform monsterList;

    protected void Awake()
    {
        Create();
        TipsMana.Instance.Find();
        BGMMana.Instance.StopBGM();
    }

    public virtual void Create()
    {
        monsterList = GameObject.Find("Map/BossList").transform;
    }

    //查看是否有怪物在攻击范围
    public bool IsMonsterInRange(Transform transform,out GameObject currentMonster)
    {
        currentMonster = null;
        foreach (Transform monster in monsterList)
        {
            if (Vector3.Distance(transform.position, monster.position) < 5f)
            {
                currentMonster = monster.gameObject;
                return true;
            }
        }
        return false;
    }




}
