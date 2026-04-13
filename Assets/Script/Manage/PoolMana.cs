using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolMana : SingletonMono<PoolMana>
{
    public ObjPool pool;
    protected override void Awake()
    {
        if (Instance == null)
            Instance = this;
        pool = new ObjPool(CreateFun, GetAction, ReleaseAction);
        PreloadMonsters();
    }


    private void ReleaseAction(string arg1, GameObject obj)
    {
        if (obj != null)
        {
            obj.transform.SetParent(GameObject.Find("GameObject").transform);
            obj.SetActive(false);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
        }
    }

    // 预加载所有怪物
    private void PreloadMonsters()
    {
        // 三种怪物，每种5个
        string[] types = { "Amy", "Highness", "Shu" };

        foreach (string type in types)
        {
            for (int i = 0; i < 5; i++)
            {
                // 创建怪物
                GameObject monster = CreateFun(type);
                // 放入对象池
                pool.Release(type, monster);
            }
        }
    }

    private void GetAction(string arg1, GameObject obj)
    {
        obj.SetActive(true);

        // 重置怪物状态
        Monster monsterScript = obj.GetComponent<Monster>();
        if (monsterScript != null)
        {
            monsterScript.ResetMonster();
        }
    }

    private GameObject CreateFun(string arg)
    {
        GameObject go = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/" + arg));
        go.transform.SetParent(GameObject.Find("GameObject").transform);
        go.name = arg;

        return go;
    }


    // Update is called once per frame
    void Update()
    {

    }
}
