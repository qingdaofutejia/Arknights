using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Monster : MonoBehaviour
{
    public float Hp = 100;
    private float currentHp;

    [SerializeField] public Image m_HpUI;

    // Start is called before the first frame update
    void Awake()
    {
        //m_HpUI = transform.Find("Canvas/HP").GetComponent<Image>();
        currentHp = Hp; // 初始化当前血量
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHpUI();
    }

    //更新血条
    public void UpdateHpUI()
    {
        m_HpUI.fillAmount = currentHp / Hp;
    }

    // 扣血方法
    public void TakeDamage(float damage)
    {
        currentHp -= damage;

        if (currentHp <= 0)
        {
            Die();
        }

        UpdateHpUI();
    }

    // 死亡方法
    public void Die()
    {
        // 返回对象池
        ReturnToPool();
    }

    // 返回对象池
    private void ReturnToPool()
    {
        // 获取怪物类型
        string monsterType = GetMonsterType();
        if(monsterType == "Shu")
        {
            GameMana.Instance.AddCoin(30);
        }
        else if(monsterType == "Amy")
        {
            GameMana.Instance.AddCoin(40);
        }
        else if(monsterType == "Highness")
        {
            GameMana.Instance.AddCoin(50);
        }
        // 返回对象池
        PoolMana.Instance.pool.Release(monsterType, gameObject);
      
    }

    // 获取怪物类型
    private string GetMonsterType()
    {
        // 根据怪物预制体名称或标签确定类型
        if (gameObject.name.Contains("Amy")) return "Amy";
        if (gameObject.name.Contains("Highness")) return "Highness";
        if (gameObject.name.Contains("Shu")) return "Shu";

        // 如果名字不包含类型信息，尝试从对象池字典中查找
        return gameObject.name.Replace("(Clone)", "").Trim();
    }

    // 重置怪物状态
    public void ResetMonster()
    {
        currentHp = Hp;
        UpdateHpUI();

        // 重置移动路径
        MonsterMove moveComponent = GetComponent<MonsterMove>();
        if (moveComponent != null)
        {
            moveComponent.ResetPath();
        }
    }
    //播放怪物死亡动画
}
