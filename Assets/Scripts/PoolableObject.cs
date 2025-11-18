using System.Collections.Generic;
using UnityEngine;

namespace FlappyBird
{
    public class PoolableObject<T> where T : Component
    {
        private readonly T objectPrefab;
        private readonly Transform parent;
        private readonly int initialCount;

        private readonly Queue<T> poolList = new Queue<T>();

        public PoolableObject(T objectPrefab, Transform parent, int initialCount)
        {
            this.objectPrefab = objectPrefab;
            this.parent = parent;
            this.initialCount = Mathf.Max(1, initialCount);
        }

        public void Initialize()
        {
            for (int i = 0; i < initialCount; i++)
            {
                AddNewObject();
            }
        }

        private void AddNewObject()
        {
            var newObject = Object.Instantiate(objectPrefab, parent);
            newObject.gameObject.SetActive(false);
            poolList.Enqueue(newObject);
        }

        public T GetObject()
        {
            if (poolList.Count == 0)
            {
                AddNewObject();
            }

            var obj = poolList.Dequeue();
            obj.gameObject.SetActive(true);
            return obj;
        }

        public void ReturnObject(T obj)
        {
            if (obj == null) return;

            obj.gameObject.SetActive(false);
            poolList.Enqueue(obj);
        }
    }
}