using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopPage : SingletonMono<ShopPage>
{
    //退出按钮
    Button exit;


    //父节点
    Transform parent;
    protected override void Awake()
    {
        base.Awake();
        //开始的缩放为0
        transform.localScale = Vector3.zero;
    }
    // Start is called before the first frame update
    void Start()
    {
        Create();
        Listen();
        ChangePage();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void Create()
    {
        parent = transform.Find("BG");
        //注册组件
        exit = transform.Find("exit").GetComponent<Button>();

    }
    private void Listen()
    {
        //按退出按钮
        exit.onClick.AddListener(() =>
        {
            //缩放到0
            MainRoot.Instance.GetShopPage().transform.DOScale(0, 0.3f);
        });
    }
    //更新界面
    public void ChangePage()
    {
       
        for (int i = parent.childCount -1; i >= 0; i--)
        {
            GameObject.Destroy(parent.GetChild(i).gameObject);
        }
        if(BagMana.Shop == null)
        {
            return;
        }
        for (int i = 1; i <= BagMana.Shop.Count; i++)
        {
            //找预制体
            GameObject go = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/Item"), parent);
            go.name = i.ToString();
            go.transform.Find("Image").GetComponent<Image>().sprite = Resources.Load<Sprite>(BagMana.Shop[i].path);
            go.transform.Find("Image_2").gameObject.SetActive(false);
            go.transform.Find("Text").GetComponent<Text>().text = (BagMana.Shop[i].number).ToString();
            if(BagMana.Shop[i].number<=0)
            {
                go.transform.Find("Image_2").gameObject.SetActive(true);
                go.GetComponent<Button>().enabled = false;
            }
        }
    }
}
