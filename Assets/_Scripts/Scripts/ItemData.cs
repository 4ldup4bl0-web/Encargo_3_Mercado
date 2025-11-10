using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor.Rendering;
using System.Collections;
using Unity.VisualScripting;

public class ItemData : MonoBehaviour
{

    public GameObject ItemSystem;
    public ItemSO itemSO;

     TMP_Text ItemName;
     TMP_Text ItemPrice;
     public int indexDialog;




   void Awake()
 {
    ItemName = GameObject.Find("Item System").transform.GetChild(0).GetComponentInChildren<TMP_Text>();
    ItemPrice = GameObject.Find("Item System").transform.GetChild(1).GetComponentInChildren<TMP_Text>();

 }




 private void Update()
    {
    if (Input.GetKeyDown(KeyCode.E))
        {
        ItemSystem.SetActive(true);
        }  


    if (Input.GetKeyDown(KeyCode.Q))
        {
        ItemSystem.SetActive(false);
        }         
    } 
    
}

 