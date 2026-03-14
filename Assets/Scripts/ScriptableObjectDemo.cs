using UnityEngine;

/// <summary>
/// ScriptableObject数据容器
/// </summary>

// 定义ScriptableObject
[CreateAssetMenu(fileName = "ItemData", menuName = "Game/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public string description;
    public Sprite icon;
    public int price;
    public bool isStackable;
}

// 使用示例
public class ScriptableObjectDemo : MonoBehaviour
{
    public ItemData item; // 在Inspector中拖入

    void Start()
    {
        Debug.Log("物品: " + item.itemName);
        Debug.Log("价格: " + item.price);
    }
}

// 批量创建
public class CreateItems : MonoBehaviour
{
    [ContextMenu("Create Items")]
    void Create()
    {
        ItemData sword = ScriptableObject.CreateInstance<ItemData>();
        sword.itemName = "剑";
        sword.price = 100;

        // 保存到Resources
        // UnityEditor.AssetDatabase.CreateAsset(sword, "Assets/Resources/Items/Sword.asset");
    }
}
