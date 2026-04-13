using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemFind : MonoBehaviour
{

    Image image;

    


    // Start is called before the first frame update
    void Start()
    {
        image = transform.Find("Image").GetComponent<Image>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
