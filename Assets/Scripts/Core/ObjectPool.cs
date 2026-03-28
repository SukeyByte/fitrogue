using UnityEngine;
using System.Collections.Generic;

namespace FitRogue.Core
{
    public class ObjectPool : MonoBehaviour
    {
        public GameObject prefab;
        public int initialSize = 10;

        private Queue<GameObject> pool = new Queue<GameObject>();

        public void Initialize(GameObject prefabRef, int size)
        {
            prefab = prefabRef;
            initialSize = size;

            for (int i = 0; i < size; i++)
            {
                var obj = CreateNew();
                obj.SetActive(false);
                pool.Enqueue(obj);
            }
        }

        public GameObject Get()
        {
            if (pool.Count > 0)
            {
                var obj = pool.Dequeue();
                obj.SetActive(true);
                return obj;
            }

            return CreateNew();
        }

        public void Return(GameObject obj)
        {
            obj.SetActive(false);
            obj.transform.SetParent(transform);
            pool.Enqueue(obj);
        }

        private GameObject CreateNew()
        {
            var obj = Instantiate(prefab);
            obj.transform.SetParent(transform);
            return obj;
        }
    }
}
