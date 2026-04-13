using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Spine;
using JetBrains.Annotations;
using Unity.VisualScripting;

public class CreateOperator : MonoBehaviour
{
    // 攻击范围指示器材质,红色
    public Material rangeIndicatorMaterial;
    // 存储当前显示的范围内格子
    private List<GameObject> rangeIndicators = new List<GameObject>();

    //点击生成干员
    Button OpBtn1;
    Button OpBtn2;
    Button OpBtn3;
    Button OpBtn4;

    //遮挡器
    Image img1;
    Image img2;
    Image img3;
    Image img4;


    //存储所有预制体
    GameObject obj1;
    GameObject obj2;
    GameObject obj3;
    GameObject obj4;

    private float dragHeight = 5f;// 拖拽时的高度




    // 当前选中的预制体
    [SerializeField] GameObject selectedPrefab;
    //克隆预制体
    [SerializeField] GameObject cloneObj;
    // Start is called before the first frame update

    void Start()
    {
        Create();
        Listen();
    }

    public void Create()
    {
        OpBtn1 = transform.Find("Operator").GetComponent<Button>();
        OpBtn2 = transform.Find("Operator2").GetComponent<Button>();
        OpBtn3 = transform.Find("Operator3").GetComponent<Button>();
        OpBtn4 = transform.Find("Operator4").GetComponent<Button>();

        obj1 = Resources.Load<GameObject>("Prefabs/Nian");
        obj2 = Resources.Load<GameObject>("Prefabs/Sakiko");
        obj3 = Resources.Load<GameObject>("Prefabs/Wisadel");
        obj4 = Resources.Load<GameObject>("Prefabs/Yao");

        img1 = transform.Find("Operator/Image").GetComponent<Image>();
        img2 = transform.Find("Operator2/Image").GetComponent<Image>();
        img3 = transform.Find("Operator3/Image").GetComponent<Image>();
        img4 = transform.Find("Operator4/Image").GetComponent<Image>();
        img1.fillAmount = 0;
        img2.fillAmount = 0;
        img3.fillAmount = 0;
        img4.fillAmount = 0;

        // 如果材质未在Inspector中设置，创建一个默认的
        if (rangeIndicatorMaterial == null)
        {
            rangeIndicatorMaterial = new Material(Shader.Find("Standard"));
            rangeIndicatorMaterial.color = new Color(1f, 0f, 0f, 0.3f);
        }
    }
    public void  Listen()
    {
        // 监听按钮点击
        OpBtn1.onClick.AddListener(() =>
        {
            selectedPrefab = obj1;

        });
        OpBtn2.onClick.AddListener(() =>
        {
            selectedPrefab = obj2;

        });
        OpBtn3.onClick.AddListener(() =>
        {
            selectedPrefab = obj3;

        });
        OpBtn4.onClick.AddListener(() =>
        {
            selectedPrefab = obj4;
        });
    }


    //鼠标点击
    public void OnBeginDrag(BaseEventData data)
    {
        PointerEventData eventData = data as PointerEventData;
        cloneObj = Instantiate(selectedPrefab);

        // 获取鼠标在3D世界中的位置
        Vector3 worldPos = GetMouseWorldPosition3D(eventData.position, dragHeight);
        cloneObj.transform.position = worldPos;

       
        // 显示攻击范围
        ShowAttackRange(worldPos);

    }
    //鼠标按着没松开
    public void OnDrag(BaseEventData data)
    {
        
        if (cloneObj == null)
        {
            return;
        }
        PointerEventData eventData = data as PointerEventData;
        // 获取鼠标在3D世界中的位置
        Vector3 worldPos = GetMouseWorldPosition3D(eventData.position, dragHeight);
        cloneObj.transform.position = worldPos;
        // 显示攻击范围
        ShowAttackRange(worldPos);
    }
    //鼠标松开  
    public void OnEndDrag(BaseEventData data)
    {
        //没选择干员
        if (cloneObj == null)
        {
            return;
        }
        //没钱
        if(!CanPlant())
        {
            Destroy(cloneObj);
            ClearAttackRange();
            TipsMana.Instance.Create("没有足够金币！");
            return;
        }
        PointerEventData eventData = data as PointerEventData;

        // 创建射线检测
        Ray ray = Camera.main.ScreenPointToRay(eventData.position);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity))
        {
            //只检测可以放的位置
            if (hit.collider.CompareTag("turret"))
            {
                // 放置到炮塔上
                cloneObj.transform.parent = hit.collider.transform;
                cloneObj.transform.localPosition = new Vector3(0, 0, 0.0192f);
                StartCoroutine(StartCooldown());
            }
            else
            {
                // 如果点击的不是炮塔，销毁
                Destroy(cloneObj);
            }
        }
        else
        {
            // 如果没有点击到任何东西，销毁
            Destroy(cloneObj);
        }
        // 清除攻击范围指示器
        ClearAttackRange();
        cloneObj = null;

    }

    // 获取鼠标在3D世界中的位置
    private Vector3 GetMouseWorldPosition3D(Vector3 screenPosition, float height = 0f)
    {
        if (Camera.main == null) return Vector3.zero;
            
        // 创建射线
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        // 创建一个水平面
        Plane horizontalPlane = new Plane(Vector3.up, new Vector3(0, height, 0));

        float distance;
        if (horizontalPlane.Raycast(ray, out distance))
        {
            return ray.GetPoint(distance);
        }

        // 如果没有击中平面，返回射线上的一个点
        return ray.GetPoint(10f);
    }

    //设置冷却事件
    IEnumerator StartCooldown()
    {
        // 5秒冷却
        if (selectedPrefab == obj1)
        {
            OpBtn1.enabled = false;
            //金币减少
            GameMana.Instance.ReduceCoin(50);
            yield return StartCoroutine(CooldownCoroutine(img1, 5f));
            // 冷却结束后可以重启点击器
            OpBtn1.enabled = true;
        }
        else if (selectedPrefab == obj2)
        {
            OpBtn2.enabled = false;
            //金币减少
            GameMana.Instance.ReduceCoin(60);
            yield return StartCoroutine(CooldownCoroutine(img2, 10f));
            OpBtn2.enabled = true;
        }
        else if (selectedPrefab == obj3)
        {
            OpBtn3.enabled = false;
            //金币减少
            GameMana.Instance.ReduceCoin(100);
            yield return StartCoroutine(CooldownCoroutine(img3, 10f));
            OpBtn3.enabled = true;
        }
        else if (selectedPrefab == obj4)
        {
            OpBtn4.enabled = false;
            //金币减少
            GameMana.Instance.ReduceCoin(20);
            yield return StartCoroutine(CooldownCoroutine(img4, 10f));
            OpBtn4.enabled = true;
        }
    }

    // 冷却协程
    IEnumerator CooldownCoroutine(Image cooldownImage, float cooldownTime)
    {
        float timer = cooldownTime;

        while (timer > 0)
        {
            timer -= Time.deltaTime;
            cooldownImage.fillAmount = timer / cooldownTime;
            yield return null;
        }

        cooldownImage.fillAmount = 0;
    }

    // 显示攻击范围（周围9格）
    private void ShowAttackRange(Vector3 centerPosition)
    {
        // 先清除之前的指示器
        ClearAttackRange();

        // 假设每个格子的大小是2x2单位
        float gridSize = 2f;

        // 生成3x3的攻击范围
        for (int x = -1; x <= 1; x++)
        {
            for (int z = -1; z <= 1; z++)
            {
                Vector3 gridPosition = centerPosition + new Vector3(x * gridSize, 0, z * gridSize);
                CreateRangeIndicator(gridPosition, gridSize);
            }
        }
    }

    // 创建单个范围指示器
    private void CreateRangeIndicator(Vector3 position, float size)
    {
        GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
        indicator.name = "RangeIndicator";
        indicator.transform.position = position + new Vector3(0, 0.01f, 0); // 稍微抬高避免深度冲突
        indicator.transform.localScale = new Vector3(size * 0.9f, 0.1f, size * 0.9f); // 薄一点

        // 设置材质
        Renderer renderer = indicator.GetComponent<Renderer>();
        renderer.material = rangeIndicatorMaterial;

        // 移除碰撞体，避免影响射线检测
        Destroy(indicator.GetComponent<Collider>());

        // 设置为透明渲染模式（如果使用Standard Shader）
        renderer.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        renderer.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        renderer.material.SetInt("_ZWrite", 0);
        renderer.material.DisableKeyword("_ALPHATEST_ON");
        renderer.material.EnableKeyword("_ALPHABLEND_ON");
        renderer.material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        renderer.material.renderQueue = 3000;

        rangeIndicators.Add(indicator);
    }

    // 清除所有攻击范围指示器
    private void ClearAttackRange()
    {
        foreach (GameObject indicator in rangeIndicators)
        {
            Destroy(indicator);
        }
        rangeIndicators.Clear();
    }

    //判断是否可以种植
    public bool CanPlant()
    {
        if(selectedPrefab == obj1)
        {
            if (GameMana.Instance.GetCoin() < 50)
            {
                return false;
            }
            else
                return true;
        }
        else if(selectedPrefab == obj2)
        {
            if (GameMana.Instance.GetCoin() < 60)
            {
                return false;
            }
            else
                return true;
        }
        else if(selectedPrefab == obj3)
        {
            if (GameMana.Instance.GetCoin() < 100)
            {
                return false;
            }
            else
                return true;
        }
        else if(selectedPrefab == obj4)
        {
            if(GameMana.Instance.GetCoin() < 20)
            {
                return false;
            }
            else
                return true;
        }
        return false;
    }
}
