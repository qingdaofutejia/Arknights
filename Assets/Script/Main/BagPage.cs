using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BagPage : MonoBehaviour
{
    //退出按钮
    private Button exit;

    Vector3 vec = new Vector3(3000, 720, 0);

    //父节点
    Transform parent;

    // Start is called before the first frame update
    void Start()
    {
        Create();
        Listen();
        for (int i = 1; i <= BagMana.Bag.Count; i++)
        {
            //找预制体
            GameObject go = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/Item"), parent);
            go.transform.Find("Image").GetComponent<Image>().sprite = Resources.Load<Sprite>(BagMana.Bag[i].path);
            go.transform.Find("Image_2").gameObject.SetActive(false);
            go.transform.Find("Text").GetComponent<Text>().text = (BagMana.Bag[i].number).ToString();
            //禁用按钮
            go.GetComponent<Button>().enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Create()
    {
        parent = transform.Find("Scroll View/Viewport/Content");
        exit = transform.Find("exit").GetComponent<Button>();

    }
    private void Listen()
    {
        exit.onClick.AddListener(() =>
        {
            transform.DOLocalMove(vec, 1);
        });
    }
}
