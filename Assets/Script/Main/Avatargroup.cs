using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Avatargroup : SingletonMono<Avatargroup>
{
    //头像存储地址
    string path = "avatar/";

    //退出按钮
    [SerializeField]Button exitBtn;

    //添加更新头像事件
    public static event Action OnUpdateAvatar;

    protected override void Awake()
    {
        base.Awake();
    }
    // Start is called before the first frame update
    private void Start()
    {
   

        exitBtn = transform.Find("exit").GetComponent<Button>();
        exitBtn.onClick.AddListener(() =>
        {
            transform.DOScale(0, 0.5f);
        });

    }

    public void Show()
    {
        StartCoroutine(ShowAvatar());
    }

    IEnumerator ShowAvatar()
    {
        Transform parent = transform.Find("Scroll View/Viewport/Content");

        //删除所有头像
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
        //TODO:生成预制体
        for (int i = 1; i <= 28; i++)
        {
            //生成预制体
            GameObject go = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/Avatar"));
            //预制体图片
            go.GetComponent<Image>().sprite = Resources.Load<Sprite>(path + i.ToString());
            //设置父节点
            go.name = i.ToString();
            go.transform.SetParent(parent, false);
            go.transform.localScale = Vector3.zero;
            go.transform.DOScale(1, 0.3f);

            //设置点击事件
            Button avatarBtn=go.GetComponent<Button>();
            avatarBtn.onClick.AddListener(() =>
            {
                //修改用户头像
                MainRoot.Player.avatar = go.name;
                AccountMana.Instance.CurrentAccount = MainRoot.Instance.PlayerId;
                AccountMana.Instance.SetUserInfo();
                //更新头像
                OnUpdateAvatar.Invoke();
            });

            yield return new WaitForSeconds(0.1f);
        }
    }
}
