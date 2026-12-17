using System.Text;
using UnityEngine;

public enum itemType
{
    Material,
    Equipment
}



[CreateAssetMenu(fileName = "New Item Data",menuName = "Data/Item")]
public class ItemData : ScriptableObject
{
    public itemType itemType;
    public string itemName;
    public Sprite itemIcon;

    [Range(0,100)]
    public float dropChance;

    protected StringBuilder sb = new StringBuilder();

    public virtual string GetDescription()
    {
        return "";
    }
}
