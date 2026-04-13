using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OpenItem : MonoBehaviour
{

    Button button;

    // Start is called before the first frame update
    void Start()
    {
        button=gameObject.GetComponent<Button>();

        button.onClick.AddListener(()=>
        {
            InformationPage.Instance.OpenItems(gameObject);
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
