using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YaoAttack : AttackBase
{
    //攻击力
    public int attackPower = 5;

    //追踪第一个怪
    GameObject currentMonster;

    //攻击特效
    [SerializeField] GameObject effects;

    //获取Spine对象
    private SkeletonAnimation skeletonAnimation;

    //攻击间隔
    public float attackCooldown = 1f; // 冷却时间
    private float currentCooldown = 0f; // 当前冷却时间


    // Start is called before the first frame update
    void Start()
    {
        Create();
    }

    // Update is called once per frame
    void Update()
    {
        // 更新冷却时间
        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
        }
        bool monsterRange = IsMonsterInRange(transform, out currentMonster);

        //如果怪物到到左边去了，转向
        if (monsterRange)
        {
            if (currentMonster.transform.position.x < transform.position.x)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
        }

        //如果在攻击范围内，播放攻击动画，否则播放待机动画
        if (monsterRange && currentCooldown <= 0)
        {
            skeletonAnimation.AnimationState.SetAnimation(0, "Attack", true);

            // 对怪物造成伤害
            if (currentMonster != null)
            {
                Monster monsterScript = currentMonster.GetComponent<Monster>();
                if (monsterScript != null)
                {
                    monsterScript.TakeDamage(attackPower);
                }
                else
                {
                    transform.rotation = Quaternion.Euler(0, 0, 0);
                }
            }

            //设置特效，0.5秒删除
            GameObject go = GameObject.Instantiate(effects);
            Vector3 vec = currentMonster.transform.position;
            vec.y += 3;
            go.transform.position = vec;
            Destroy(go, 0.5f);

            // 重置冷却时间
            currentCooldown = attackCooldown;

            //如果怪物到到左边去了，转向
            if (currentMonster.transform.position.x < transform.position.x)
            {
                transform.Rotate(0, 180, 0);
            }
        }
        else if (!monsterRange && currentCooldown > 0)
        {
            skeletonAnimation.AnimationState.SetAnimation(0, "Idle", true);
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
    public new void Create()
    {
        effects = Resources.Load<GameObject>("Prefabs/YaoEff");
        skeletonAnimation = GetComponent<SkeletonAnimation>();
    }
}
