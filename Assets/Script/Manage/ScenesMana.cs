using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScenesMana :MonoBehaviour
{
    AsyncOperation async;

    //等待时间
    float timer = 0;

    //进度条
    Image progressbar;
    //条
    Image bar;

    // Start is called before the first frame update
    void Start()
    {
        timer = 0; 
        progressbar = GameObject.Find("Canvas/progress bar").GetComponent<Image>();
        bar= GameObject.Find("Canvas/progress bar/bar").GetComponent<Image>();
        bar.fillAmount = 0;

        async = SceneManager.LoadSceneAsync(AccountMana.Instance.NextSeenesIndex);
        async.allowSceneActivation = false;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        ShowProgress();
        if (async.progress >= 0.9f && timer >= 2.0f)
        {
            async.allowSceneActivation = true;
        }
    }
    //显示进度条
    public void ShowProgress()
    {
        if(async.progress<0.9f)
        {
            bar.fillAmount = async.progress;
        }
        else if(async.progress>=0.9f)
        {
            bar.fillAmount = async.progress + (0.1f * timer/2);
        }

    }
}
