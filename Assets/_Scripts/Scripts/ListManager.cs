using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ListManager : MonoBehaviour
{
    public GameObject PanelList; 

    void Start()
    {

        PanelList.SetActive(false);
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.L))
        {
            PanelList.SetActive(!PanelList.activeSelf);
        }
    }
}
