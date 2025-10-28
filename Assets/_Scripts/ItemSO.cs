using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/ItemSO")]
public class ItemSO : ScriptableObject
{
     public ITEMINFO[] itemInfo;

     [System.Serializable]
    public struct ITEMINFO
    {
        public string name;
        public string price;
    }
}
