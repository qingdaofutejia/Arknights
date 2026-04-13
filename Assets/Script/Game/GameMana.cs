using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class GameMana : SingletonMono<GameMana>
{
    //暂停按钮
    Button pause;
    //开始按钮
    Button start;
    //二倍速按钮
    Button doubleSpeed;

    //结算界面
    GameObject setPage;

    //失败界面
    GameObject failPage;


    // 怪物类型定义
    public enum MonsterType
    {
        Amy,
        Highness,
        Shu
    }

    // 怪物生成设置
    public int totalMonsters = 5;         // 总共生成数量
    public float spawnInterval = 3f;      // 生成间隔
    public Vector3 spawnPosition = Vector3.zero; // 生成位置

    //金币数量,波次,总波次
    int coin = 100;
    int wave = 1;
    int totalWave = 4;
    //金币UI
    Text coinText;
    //波次UI
    Text waveText;

    //是否开始游戏
    public bool IsStart = false;

    //是否开启二倍速
    bool IsDouble = false;



    // 父节点
    private Transform parent;
    protected override void Awake()
    {
        base.Awake();
        //重新启动游戏
        ResetGame();

        pause = GameObject.Find("Canvas/pause").GetComponent<Button>();
        start = GameObject.Find("Canvas/play").GetComponent<Button>();
        doubleSpeed= GameObject.Find("Canvas/accelerate").GetComponent<Button>();

        //停止游戏
        pause.onClick.AddListener(() =>
        {
            Time.timeScale = 0;
        });
        //开始游戏
        start.onClick.AddListener(() =>
        {
            Time.timeScale = 1;
        });
        //切换怪物速度
        doubleSpeed.onClick.AddListener(() =>
        {
        
            MonsterMove monsterMove = new MonsterMove();
            if (IsDouble)
            {
                monsterMove.ChangeOneSpeed();
                IsDouble = false;
            }
            else
            {
                monsterMove.ChangeTwoSpeed();
                IsDouble = true;
            }
        });


        failPage = GameObject.Find("Canvas/failure").gameObject;
        setPage = GameObject.Find("Canvas/settlement").gameObject;
        failPage.transform.localScale = Vector3.zero;
        setPage.transform.localScale = Vector3.zero;
        // 生成在BossList下
        parent = GameObject.Find("Map/BossList").transform;
        coinText = GameObject.Find("Canvas/Money/coin").GetComponent<Text>();
        waveText = GameObject.Find("Canvas/Money/number").GetComponent<Text>();
        // 设置初始金币数量
        coinText.text = "金币:" + coin.ToString();
        waveText.text = wave.ToString() + "/" + totalWave.ToString();
    }

    // Start is called before the first frame update
    

   
    private void Update()
    {   
        //显示金币和波次
        RenderUI();

        //按k开始游戏
        if(Input.GetKeyDown(KeyCode.K))
        {
            StartCoroutine(CreateMonsterCoroutine());
            IsStart = true;
            //每秒5金币
            StartCoroutine(AddCoinCoroutine());
        }

        if(IsStart)
        {
            if(CheckIsArrive())
            {
                failPage.transform.DOScale(1, 0.3f);
                DestroyAll();
                IsStart = false;
            }
            if(parent.childCount == 0 && wave ==totalWave)
            {
                setPage.transform.DOScale(1, 0.3f);
            }
            if (parent.childCount == 0 && wave < totalWave)
            {
                totalMonsters++;
                wave++;
                StartCoroutine(CreateMonsterCoroutine());
            }
        }
        
    }

    // 每秒创建一个
    IEnumerator CreateMonsterCoroutine()
    {
        for (int i = 0; i < totalMonsters; i++)
        {
            // 随机选择怪物类型
            int monsterIndex = Random.Range(0, 3);

            // 从对象池获取怪物
            GameObject monster = GetMonsterFromPool((MonsterType)monsterIndex);

            if (monster != null)
            {
                // 设置怪物位置和父物体
                monster.transform.position = transform.position + spawnPosition;
                monster.transform.SetParent(parent);

            }
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    // 从对象池获取怪物
    private GameObject GetMonsterFromPool(MonsterType type)
    {
        string monsterId = type.ToString();

        // 获取怪物
        GameObject monster = PoolMana.Instance.pool.Get(monsterId);

        return monster;
    }


    // 批量生成怪物
    public void SpawnMonsterBatch(MonsterType type, int count, Vector3 startPosition, float spacing = 2f)
    {
        StartCoroutine(SpawnBatchCoroutine(type, count, startPosition, spacing));
    }

    IEnumerator SpawnBatchCoroutine(MonsterType type, int count, Vector3 startPosition, float spacing)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 position = startPosition + new Vector3(i * spacing, 0, 0);

            yield return new WaitForSeconds(0.5f); // 批量生成间隔
        }
    }

    // 停止生成
    public void StopSpawning()
    {
        StopAllCoroutines();
    }
    //减少金币
    public void ReduceCoin(int value)
    {
        coin -= value;
    }
    //增加金币
    public void AddCoin(int value)
    {
        coin += value;
    }
    //渲染UI
    public void RenderUI()
    {
        // 设置金币数量
        coinText.text = "金币:" + coin.ToString();
        waveText.text = wave.ToString() + "/" + totalWave.ToString();
    }
    public int GetCoin()
    {
        return coin;
    }
    //每秒增加5金币
    IEnumerator AddCoinCoroutine()
    {
        while(true)
        {
            coin += 5;
            yield return new WaitForSeconds(1f);
        }
    }
    //检测是否有对象到目的地
    public bool CheckIsArrive()
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            if (parent.GetChild(i).GetComponent<MonsterMove>().IsEnd)
                return true;
            else
                return false;
        }
        return false;
    }

    //销毁所有对象
    public void DestroyAll()
    {
        for(int i=0;i<parent.childCount;i++)
        {
            parent.GetChild(i).GetComponent<MonsterMove>().IsEnd=false;
            parent.GetChild(i).GetComponent<Monster>().Die();
        }
    }

    public void ResetGame()
    {
        //重置游戏
        Time.timeScale = 1;
        // 怪物生成设置
        totalMonsters = 5;         // 总共生成数量
        spawnInterval = 3f;      // 生成间隔
        spawnPosition = Vector3.zero; // 生成位置

        //金币数量,波次,总波次
        coin = 100;
        wave = 1;
        totalWave = 4;
    }
}