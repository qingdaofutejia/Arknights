using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Mana : MonoBehaviour
{

    Button button1;
    Button button2;
    Button button3;
    // Start is called before the first frame update
    void Start()
    {
        button1 = transform.Find("BG/1").GetComponent<Button>();
        button2 = transform.Find("BG/2").GetComponent<Button>();
        button3 = transform.Find("BG/3").GetComponent<Button>();
        button1.onClick.AddListener(() =>
        {
            AccountMana.Instance.NextSeenesIndex++;
            SceneManager.LoadScene(4, LoadSceneMode.Single);
        });
        button2.onClick.AddListener(() =>
        {
            AccountMana.Instance.NextSeenesIndex++;
            SceneManager.LoadScene(4, LoadSceneMode.Single);
        });
        button3.onClick.AddListener(() =>
        {
            AccountMana.Instance.NextSeenesIndex++;
            SceneManager.LoadScene(4, LoadSceneMode.Single);
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
