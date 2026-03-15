using System.Collections.Generic;
using UnityEngine;

namespace DimensionRift.Utils
{
    /// <summary>
    /// 제네릭 오브젝트 풀링 시스템
    /// 투사체, 이펙트 등 빈번히 생성/파괴되는 오브젝트의 성능 최적화용
    /// 자율 추가: 로그라이크 게임에서 대량의 투사체 처리 시 GC 부하를 줄이기 위해 필수
    /// </summary>
    public class ObjectPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Transform parent;
        private readonly Queue<T> pool = new Queue<T>();
        private readonly int initialSize;

        public ObjectPool(T prefab, Transform parent, int initialSize = 10)
        {
            this.prefab = prefab;
            this.parent = parent;
            this.initialSize = initialSize;
            Prewarm();
        }

        private void Prewarm()
        {
            for (int i = 0; i < initialSize; i++)
            {
                T obj = Object.Instantiate(prefab, parent);
                obj.gameObject.SetActive(false);
                pool.Enqueue(obj);
            }
        }

        public T Get()
        {
            T obj;
            if (pool.Count > 0)
            {
                obj = pool.Dequeue();
            }
            else
            {
                obj = Object.Instantiate(prefab, parent);
            }
            obj.gameObject.SetActive(true);
            return obj;
        }

        public void Return(T obj)
        {
            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
        }

        public void Clear()
        {
            while (pool.Count > 0)
            {
                T obj = pool.Dequeue();
                if (obj != null)
                    Object.Destroy(obj.gameObject);
            }
        }
    }

    /// <summary>
    /// MonoBehaviour 기반 오브젝트 풀 매니저 (싱글톤)
    /// 씬에 배치하여 사용
    /// </summary>
    public class ObjectPoolManager : MonoBehaviour
    {
        public static ObjectPoolManager Instance { get; private set; }

        private Dictionary<string, Queue<GameObject>> pools = new Dictionary<string, Queue<GameObject>>();
        private Dictionary<string, Transform> poolParents = new Dictionary<string, Transform>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void CreatePool(string poolName, GameObject prefab, int initialSize)
        {
            if (pools.ContainsKey(poolName)) return;

            Transform parent = new GameObject($"Pool_{poolName}").transform;
            parent.SetParent(transform);
            poolParents[poolName] = parent;

            Queue<GameObject> queue = new Queue<GameObject>();
            for (int i = 0; i < initialSize; i++)
            {
                GameObject obj = Instantiate(prefab, parent);
                obj.SetActive(false);
                queue.Enqueue(obj);
            }
            pools[poolName] = queue;
        }

        public GameObject Get(string poolName, GameObject prefab = null)
        {
            if (!pools.ContainsKey(poolName))
            {
                if (prefab != null)
                    CreatePool(poolName, prefab, 5);
                else
                    return null;
            }

            Queue<GameObject> queue = pools[poolName];
            GameObject obj;
            if (queue.Count > 0)
            {
                obj = queue.Dequeue();
            }
            else
            {
                Transform parent = poolParents.ContainsKey(poolName) ? poolParents[poolName] : transform;
                obj = Instantiate(prefab != null ? prefab : new GameObject(poolName), parent);
            }
            obj.SetActive(true);
            return obj;
        }

        public void Return(string poolName, GameObject obj)
        {
            obj.SetActive(false);
            if (!pools.ContainsKey(poolName))
                pools[poolName] = new Queue<GameObject>();
            pools[poolName].Enqueue(obj);
        }

        public void ClearPool(string poolName)
        {
            if (!pools.ContainsKey(poolName)) return;
            Queue<GameObject> queue = pools[poolName];
            while (queue.Count > 0)
            {
                GameObject obj = queue.Dequeue();
                if (obj != null) Destroy(obj);
            }
            pools.Remove(poolName);
        }

        public void ClearAllPools()
        {
            foreach (var kvp in pools)
            {
                while (kvp.Value.Count > 0)
                {
                    GameObject obj = kvp.Value.Dequeue();
                    if (obj != null) Destroy(obj);
                }
            }
            pools.Clear();
        }
    }
}
