using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeamPage : MonoBehaviour
{

    //四个人物按钮
    Button NianBtn;
    Button WBtn;
    Button YaoBtn;
    Button SakiBtn;

    //退出按钮
    Button exit;

    //角色立绘
    Image illustration;

    //角色费用，攻击力，攻击速度
    Text cost;
    Text attack;
    Text attackSpeed;
    // Start is called before the first frame update
    void Start()
    {
        Create();
        Listen();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Create()
    {
        NianBtn = transform.Find("Image/Nian").GetComponent<Button>();
        WBtn = transform.Find("Image/W").GetComponent<Button>();
        YaoBtn = transform.Find("Image/Yao").GetComponent<Button>();
        SakiBtn = transform.Find("Image/F").GetComponent<Button>();

        exit = transform.Find("exit").GetComponent<Button>();

        illustration = transform.Find("illustration").GetComponent<Image>();
        cost = transform.Find("cost").GetComponent<Text>();
        attack = transform.Find("attack").GetComponent<Text>();
        attackSpeed = transform.Find("attack speed").GetComponent<Text>();

        transform.localScale = Vector3.zero;
    }
    void Listen()
    {
        NianBtn.onClick.AddListener(() =>
        {
            illustration.sprite=Resources.Load<Sprite>("Textures/立绘_年_1");
            cost.text = $"费用：50";
            attack.text = $"攻击力：20";
            attackSpeed.text = $"攻击速度：2秒";
        });
        WBtn.onClick.AddListener(() =>
        {
            illustration.sprite = Resources.Load<Sprite>("Textures/立绘_维什戴尔_2");
            cost.text = $"费用：100";
            attack.text = $"攻击力：15";
            attackSpeed.text = $"攻击速度：1.2秒";
        });
        YaoBtn.onClick.AddListener(() =>
        {
            illustration.sprite = Resources.Load<Sprite>("Textures/立绘_遥_1");
            cost.text = $"费用：20";
            attack.text = $"攻击力：5";
            attackSpeed.text = $"攻击速度：1秒";
        });
        SakiBtn.onClick.AddListener(() =>
        {
            illustration.sprite = Resources.Load<Sprite>("Textures/立绘_丰川祥子_skin1");
            cost.text = $"费用：60";
            attack.text = $"攻击力：10";
            attackSpeed.text = $"攻击速度：1.5秒";
        });
        exit.onClick.AddListener(() =>
        {
            MainRoot.Instance.GetTeamPage().transform.DOScale(0, 0.5f);
            illustration.sprite = Resources.Load<Sprite>("Textures/1");
            cost.text = $"";
            attack.text = $"";
            attackSpeed.text = $"";
        });
    }
}
