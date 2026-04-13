using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class InformationPage : SingletonMono<InformationPage>
{

    //物品图片
    public Image itemImage;
    //物品介绍
    [SerializeField]public Text itemIntroduction;
    //物品价格
    public Text itemPrice;
    //购买按钮
    public Button buyButton;

    

    //当前要购买的物品
    public static GameObject _obj;
    //当前物品价格
    public int Value;

    protected override void Awake()
    {
        base.Awake();
        //缩放为0
        transform.localScale=Vector3.zero;
    }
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
    private void Create()
    {
        itemImage = transform.Find("item").GetComponent<Image>();
        itemIntroduction=transform.Find("DesBg/description").GetComponent<Text>();
        buyButton = transform.Find("BuyBtn").GetComponent<Button>();
        itemPrice = transform.Find("price").GetComponent<Text>();
    }
    private void Listen()
    {
        buyButton.onClick.AddListener(() =>
        {
            if(MainRoot.Player.coin<=0)
            {
                TipsMana.Instance.Create("无法购买无法，请补充钱币!");
                transform.DOScale(0, 0.3f);
            }
            else
            {
                BuyItem();
                transform.DOScale(0, 0.3f);
            }
        });
    }
    //打开物品信息界面
    public void OpenItems(GameObject item)
    {
        itemImage.sprite = Resources.Load<Sprite>(BagMana.Shop[int.Parse(item.name)].path);
        itemIntroduction.text = BagMana.Shop[int.Parse(item.name)].des;
        itemPrice.text= $"售价：{BagMana.Shop[int.Parse(item.name)].price.ToString()}";
        transform.DOScale(0.8f, 0.5f);
        _obj = item;
        Value = BagMana.Shop[int.Parse(item.name)].price;
    }

    //购买
    public void BuyItem()
    {
        //扣钱
        MainRoot.Player.coin -= Value;
        AccountMana.Instance.CurrentAccount = MainRoot.Instance.PlayerId;
        AccountMana.Instance.SetUserInfo();
        HomePage.Instance.MoneyText.text = "：" + MainRoot.Player.coin;

        //更新商店
        BagMana.Shop[int.Parse(_obj.name)].number--;
        BagMana.Bag[int.Parse(_obj.name)].number++;
        BagMana.Instance.WriteFile();

        //更新UI
        ShopPage.Instance.ChangePage();

        TipsMana.Instance.Create("购买成功！");
    }
}
