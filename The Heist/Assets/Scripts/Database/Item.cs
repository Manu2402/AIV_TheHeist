using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    
    [Range(1, 90)] 
    [SerializeField] private int quantity;
    
    [SerializeField] private bool pickuppable;

    public ItemData ItemData
    {
        get { return itemData; }
    }

    public int Quantity
    {
        get { return quantity; }
    }

    public bool Pickuppable
    {
        get { return pickuppable; }
        set { pickuppable = value; }
    }
}