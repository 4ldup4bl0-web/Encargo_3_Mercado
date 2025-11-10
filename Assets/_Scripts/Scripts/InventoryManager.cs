using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    
    public string[] itemNames;
    public GameObject fullInventoryObject;


    void Start()
    {
        itemNames = new string[4];

        itemNames[0] = null;
        itemNames[1] = null;
        itemNames[2] = null;
        itemNames[3] = null;

         if (fullInventoryObject != null)
            fullInventoryObject.SetActive(false);

    }


    void Update()
    {
        if (IsFull())
        {
            if (fullInventoryObject != null)
                fullInventoryObject.SetActive(true);
        }
        else
        {
            if (fullInventoryObject != null)
                fullInventoryObject.SetActive(false); 
        }
    }


    public void AddItem(string ItemNameToAdd)
    {
       for (int i = 0; i < itemNames.Length; i++)
       {
        if (itemNames[i] == null)
        {
            itemNames[i] = ItemNameToAdd;
            break;
        }
       }

        if (IsFull())
        {

            return;
        }


    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<MA3_Item>())
        {
            AddItem(other.GetComponent<MA3_Item>().ItemName);
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("Cart"))
        {
            Destroy(other.gameObject);
        }
    }



     private bool IsFull()
    {
        for (int i = 0; i < itemNames.Length; i++)
        {
            if (itemNames[i] == null)
                return false;
        }
        return true;
    }


}


