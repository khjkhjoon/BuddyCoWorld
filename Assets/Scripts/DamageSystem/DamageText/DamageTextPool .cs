using UnityEngine;
using System.Collections.Generic;

namespace Buddyco
{
    public class DamageTextPool : MonoBehaviour
    {
        public static DamageTextPool Instance { get; private set; }

        [SerializeField] private GameObject damageTextPrefab;
        [SerializeField] private int poolSize = 10;

        private Queue<DamageText> pool = new Queue<DamageText>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                InitializePool();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializePool()
        {
            for (int i = 0; i < poolSize; i++)
            {
                CreateNewTextObject();
            }
        }

        private void CreateNewTextObject()
        {
            var obj = Instantiate(damageTextPrefab, transform);
            var damageText = obj.GetComponent<DamageText>();
            obj.SetActive(false);
            pool.Enqueue(damageText);
        }

        public DamageText GetDamageText()
        {
            if (pool.Count == 0)
            {
                CreateNewTextObject();
            }

            var text = pool.Dequeue();
            text.gameObject.SetActive(true);
            return text;
        }

        public void ReturnDamageText(DamageText text)
        {
            text.gameObject.SetActive(false);
            text.transform.SetParent(transform);
            pool.Enqueue(text);
        }
    }
}