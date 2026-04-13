using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TipsMana : SingletonMono<TipsMana>
{
    private Transform UIRoot;

    public void Start()
    {
        Find();
    }
    public void Create(string str)
    {
        GameObject go = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/Tips"), UIRoot);
        go.transform.localPosition = new Vector3(0, 50, 0);
        go.GetComponent<Tips>().Init(str);
    }
    public void Find()
    {
        UIRoot = GameObject.Find("Canvas").GetComponent<Transform>();
    }
}
