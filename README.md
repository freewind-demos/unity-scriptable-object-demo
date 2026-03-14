# Unity ScriptableObject Demo

## 简介

演示ScriptableObject数据容器。

## 教程

### 创建

```csharp
[CreateAssetMenu(fileName = "Data", menuName = "Game/Data")]
public class MyData : ScriptableObject
{
    public string name;
    public int value;
}
```

### 用途

- 数据配置（物品、关卡等）
- 减少MonoBehaviour数量
- 跨场景共享数据
