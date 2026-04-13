using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ObjPool : MonoBehaviour
{

    public Dictionary<string, List<GameObject>> dict;
    public Func<string, GameObject> m_createFun;
    public Action<string, GameObject> m_getOnAction;
    public Action<string, GameObject> m_releaseOnAction;
    public ObjPool(Func<string, GameObject> createFun, Action<string, GameObject> getAction, Action<string, GameObject> releaseAction)
    {
        dict = new Dictionary<string, List<GameObject>>();
        m_createFun = createFun;
        m_getOnAction = getAction;
        m_releaseOnAction = releaseAction;
    }

    public GameObject Get(string id)
    {
        GameObject obj;
        //判断池子中是否有对象
        if (dict.Count == 0)
        {
            obj = m_createFun(id);
        }
        else
        {
            if (dict.ContainsKey(id))
            {
                if (dict[id].Count == 0)
                {
                    obj = m_createFun(id);
                }
                else
                {
                    obj = dict[id][dict[id].Count - 1];
                    dict[id].RemoveAt(dict[id].Count - 1);
                }
            }
            else
            {
                obj = m_createFun(id);
            }
        }
        m_getOnAction?.Invoke(id, obj);
        return obj;
    }
    public void Release(string id, GameObject obj)
    {
        m_releaseOnAction?.Invoke(id, obj);
        if (dict.ContainsKey(id))
        {
            dict[id].Add(obj);
        }
        else
        {
            dict.Add(id, new List<GameObject>() { obj });
        }
    }

}
