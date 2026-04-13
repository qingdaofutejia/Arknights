using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeAni : MonoBehaviour
{
    //获取Spine对象
    private SkeletonGraphic skeletonGraphic;

    //获取按钮
    [SerializeField]Button btn;

    //语音
    [SerializeField]AudioSource audioSource;

    int number;

    // Start is called before the first frame update
    void Start()
    {

        skeletonGraphic = GetComponent<SkeletonGraphic>();
        audioSource = GetComponent<AudioSource>();

        btn =GameObject.Find("Canvas/RawImage/Button").GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            //更改动画
            switch(number)
            {
                case 1:
                    skeletonGraphic.AnimationState.SetAnimation(0, "Idle", true);
                    audioSource.clip= Resources.Load<AudioClip>("Music/CN_029");
                    audioSource.Play();
                    break;
                case 2:
                    skeletonGraphic.AnimationState.SetAnimation(0, "Interact", true);
                    audioSource.clip = Resources.Load<AudioClip>("Music/CN_042");
                    audioSource.Play();
                    break;
                case 3:
                    skeletonGraphic.AnimationState.SetAnimation(0, "Special", true);
                    audioSource.clip = Resources.Load<AudioClip>("Music/CN_030");
                    audioSource.Play();
                    break;
            }
        });
    }

    // Update is called once per frame
    void Update()
    {
        number = Random.Range(1, 4);
    }
    private void ConfigureLocalAudioSource()
    {
        audioSource.playOnAwake = false;  // 不自动播放
        audioSource.loop = false;         // 不循环
        audioSource.volume = 0.7f;        // 设置音量
    }
}
