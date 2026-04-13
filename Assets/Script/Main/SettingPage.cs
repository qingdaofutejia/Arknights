using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingPage : SingletonMono<SettingPage>
{
    //音乐混合器
    [SerializeField]AudioMixer audioMixer;

    //两个滑动UI条
    Slider AudioSli;
    Slider BGMSli;

    //文本
    Text AudioTxt;
    Text BGMTxt;

    //退出按钮
    Button exit;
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

    public void Create()
    {
        AudioSli = transform.Find("Audio/Slider").GetComponent<Slider>();
        BGMSli = transform.Find("BGM/Slider").GetComponent<Slider>();
        AudioTxt = transform.Find("Audio/Text").GetComponent<Text>();
        BGMTxt = transform.Find("BGM/Text").GetComponent<Text>();
        exit = transform.Find("exit").GetComponent<Button>();

    }
    public void Listen()
    {
        AudioSli.onValueChanged.AddListener((str) =>
        {
            AudioTxt.text = ((int)(100*str)).ToString();
            audioMixer.SetFloat("Audio", ((int)(80*str)) - 80);
        });
        BGMSli.onValueChanged.AddListener((str) =>
        {
            BGMTxt.text= ((int)(100 * str)).ToString();
            audioMixer.SetFloat("BGM", ((int)(80 * str)) - 80);
        });
        exit.onClick.AddListener(() =>
        {
            MainRoot.Instance.GetSettingPage().transform.transform.DOScale(0, 0.5f);
        });
    }
}
