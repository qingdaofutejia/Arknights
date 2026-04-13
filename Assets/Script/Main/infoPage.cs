using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class infoPage : MonoBehaviour
{
    //修改信息按钮和退出按钮
    Button ChangeBtn;
    Button ExitBtn;
    Button avatarBtn;


    //头像，名字，金币，等级
    GameObject avatar;
    Text _name;
    Text motto;
    Text Lv;

    //更改头像按钮
    GameObject avatarGroup;




    Vector3 vec = new Vector3(0, -1500, 0);


    // Start is called before the first frame update
    void Start()
    {
        Create();
        Listen();
        Avatargroup.OnUpdateAvatar += ChageAvatar;
        changeInfo.OnChangeInfo += ChangeInfo;
        ChangeInfo();
    }

    private void Create()
    {
        ChangeBtn = transform.Find("change").GetComponent<Button>();
        ExitBtn= transform.Find("exit").GetComponent<Button>();
        //更改头像按钮
        avatarBtn = transform.Find("avatar").GetComponent<Button>();

        //头像，名字，金币，等级
        avatar = transform.Find("avatar").gameObject;
        _name = transform.Find("name/Text").GetComponent<Text>();
        motto = transform.Find("motto/Text").GetComponent<Text>();
        Lv = transform.Find("Lv/Text").GetComponent<Text>();
        avatarGroup = transform.Find("Avatargroup").gameObject;

        //隐藏
        avatarGroup.transform.localScale = Vector3.zero;


        //显示用户头像，名称，个性签名，等级
        avatar.GetComponent<Image>().sprite = Resources.Load<Sprite>("avatar/" + MainRoot.Player.avatar);
        _name.text = MainRoot.Player.name;
        motto.text = MainRoot.Player.motto;
        Lv.text = (MainRoot.Player.LV).ToString();


    }
    private void Listen()
    {
        //修改信息
        ChangeBtn.onClick.AddListener(()=>
        {
            //显示更新界面
            MainRoot.Instance.GetChangeInfo().gameObject.SetActive(true);
            MainRoot.Instance.GetChangeInfo().GetComponent<Transform>().position=transform.position;
        });
        //修改头像
        avatarBtn.onClick.AddListener(() =>
        {
            
            //显示修改头像界面
            avatarGroup.transform.DOScale(1, 0.5f);
            //显示预制体
            Avatargroup.Instance.Show();
        });
        //退出界面
        ExitBtn.onClick.AddListener(() =>
        {
            transform.DOLocalMove(vec, 1);
        });
    }
    //更新头像
    private void ChageAvatar()
    {
        avatar.GetComponent<Image>().sprite = Resources.Load<Sprite>("avatar/" + MainRoot.Player.avatar);
    }
    //更新用户信息
    public void ChangeInfo()
    {
        _name.text = MainRoot.Player.name;
        motto.text = MainRoot.Player.motto;
        Lv.text = (MainRoot.Player.LV).ToString();
    }
}
