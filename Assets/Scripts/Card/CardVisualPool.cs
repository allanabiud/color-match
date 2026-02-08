using UnityEngine;
using System.Collections.Generic;

public static class CardVisualPool
{
  private static readonly Dictionary<GameObject, Stack<GameObject>> Pools = new Dictionary<GameObject, Stack<GameObject>>();

  public static GameObject Get(GameObject prefab, Transform parent = null)
  {
    if (prefab == null) return null;

    Stack<GameObject> pool;
    if (Pools.TryGetValue(prefab, out pool) && pool.Count > 0)
    {
      GameObject obj = pool.Pop();
      if (obj == null) return Object.Instantiate(prefab, parent);
      obj.SetActive(true);
      if (parent != null)
      {
        obj.transform.SetParent(parent, false);
      }
      return obj;
    }

    return Object.Instantiate(prefab, parent);
  }

  public static void Return(GameObject prefab, GameObject obj)
  {
    if (prefab == null || obj == null) return;

    Stack<GameObject> pool;
    if (!Pools.TryGetValue(prefab, out pool))
    {
      pool = new Stack<GameObject>();
      Pools[prefab] = pool;
    }

    obj.SetActive(false);
    obj.transform.SetParent(null, false);
    pool.Push(obj);
  }
}
