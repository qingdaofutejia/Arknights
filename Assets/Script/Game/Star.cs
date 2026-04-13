using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Star : MonoBehaviour
{
    [SerializeField]GameObject star;

    [SerializeField] Transform parent;

    //退出按钮
    Button exit;

    bool Issuccess = true;

    Text coinTxt;
    Text LvTxt;

    Vector3 postion = new Vector3(-700, 160, 0);
    // Start is called before the first frame update
    void Start()
    {
        Create();
    }

    // Update is called once per frame
    void Update()
    {
        if(Issuccess)
        {
            if (transform.localScale == new Vector3(1, 1, 1))
            {
                ShowReward();
                StartCoroutine(CreateStar());
                Issuccess = false;
            }
        }
       
    }
    public void Create()
    {
        star = Resources.Load<GameObject>("Prefabs/star");
        parent = transform.Find("BG/Image").GetComponent<Transform>();
        coinTxt = transform.Find("BG/reward/1/Text").GetComponent<Text>();
        LvTxt = transform.Find("BG/reward/2/Text").GetComponent<Text>();
        exit = transform.Find("BG/exit").GetComponent<Button>();

        exit.onClick.AddListener(() =>
        {
            AccountMana.Instance.NextSeenesIndex-=2;
            SceneManager.LoadScene(4, LoadSceneMode.Single);
        });

    }
    //1秒一个星星
    IEnumerator CreateStar()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject go = GameObject.Instantiate(star, parent);
            go.transform.position = new Vector3(-2000, 160, 0);
            go.transform.DOLocalMove(postion, 1.0f);
            postion.x += 200;
            yield return new WaitForSeconds(1.0f);
        }
    }

    //显示奖励
    public void ShowReward()
    {
        int number = Random.Range(0, 100);
        coinTxt.text = number.ToString();
        LvTxt.text = $"{MainRoot.Player.LV} -> {MainRoot.Player.LV + 1}";

        MainRoot.Player.coin += number;
        MainRoot.Player.LV++;
        AccountMana.Instance.CurrentAccount = MainRoot.Instance.PlayerId;
        AccountMana.Instance.SetUserInfo();
    }
}
