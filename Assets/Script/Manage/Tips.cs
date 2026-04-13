using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tips : MonoBehaviour
{

    private Text tips;
    private float AniTime = 1.5f;
    // Start is called before the first frame update
    private void Start()
    {
        //移动到屏幕外后关闭,保留1.2秒
        transform.DOLocalMoveY(600, 1.2f).SetDelay(AniTime).OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void Init(string str)
    {
        tips = transform.Find("Text").GetComponent<Text>();
        tips.text = str;
    }
}
