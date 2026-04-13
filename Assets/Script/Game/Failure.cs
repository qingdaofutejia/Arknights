using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Failure : MonoBehaviour
{


    //重来按钮
    Button retryButton;
    //主菜单按钮
    Button mainMenuButton;

    public static bool IsStart = false;
    // Start is called before the first frame update
    void Start()
    {
        Create();
    }
    void Create()
    {
        retryButton = transform.Find("Start over").GetComponent<Button>();
        mainMenuButton = transform.Find("Home").GetComponent<Button>();
        retryButton.onClick.AddListener(() =>
        {
            // 清理所有单例实例
            if (GameMana.Instance != null)
            {
                // 停止所有协程
                GameMana.Instance.StopAllCoroutines();
                // 重置游戏数据
                GameMana.Instance.ResetGame();
                //销毁所有对象
                GameMana.Instance.DestroyAll();

            }
            // 重新开始
            SceneManager.LoadScene(3, LoadSceneMode.Single);
        });
        mainMenuButton.onClick.AddListener(() =>
        {
            //返回主菜单
            AccountMana.Instance.NextSeenesIndex-=2;
            SceneManager.LoadScene(4, LoadSceneMode.Single);
        });
    }
}
