using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Soulcast.Combat.UI
{
    public enum DamageNumberType
    {
        Damage,
        Healing,
        Miss,
        Immune
    }

    public class DamageNumberSpawner : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private GameObject damageNumberPrefab;

        [Header("Settings")]
        [SerializeField] private float floatDuration = 1.5f;
        [SerializeField] private float floatHeight = 2f;
        [SerializeField] private Vector3 randomOffset = new Vector3(0.5f, 0.5f, 0f);

        [Header("Colors")]
        [SerializeField] private Color damageColor = Color.red;
        [SerializeField] private Color criticalColor = new Color(1f, 0.5f, 0f);
        [SerializeField] private Color healingColor = Color.green;
        [SerializeField] private Color missColor = Color.gray;
        [SerializeField] private Color immuneColor = Color.yellow;

        [Header("Sizes")]
        [SerializeField] private float normalSize = 1f;
        [SerializeField] private float criticalSize = 1.5f;

        [Header("Object Pooling")]
        [SerializeField] private int poolSize = 20;
        private Queue<GameObject> numberPool = new Queue<GameObject>();

        private void Awake()
        {
            InitializePool();
        }

        private void InitializePool()
        {
            if (damageNumberPrefab == null)
            {
                Debug.LogWarning("Damage number prefab not assigned!");
                return;
            }

            for (int i = 0; i < poolSize; i++)
            {
                var numberObj = Instantiate(damageNumberPrefab, transform);
                numberObj.SetActive(false);
                numberPool.Enqueue(numberObj);
            }
        }

        public void SpawnDamageNumber(
            Vector3 position,
            int value,
            DamageNumberType type,
            bool isCritical = false)
        {
            GameObject numberObj = GetPooledObject();
            if (numberObj == null)
                return;

            Vector3 randomizedPos = position + new Vector3(
                Random.Range(-randomOffset.x, randomOffset.x),
                Random.Range(0, randomOffset.y),
                Random.Range(-randomOffset.z, randomOffset.z)
            );

            numberObj.transform.position = randomizedPos;
            numberObj.SetActive(true);

            var textComponent = numberObj.GetComponentInChildren<TextMeshProUGUI>();
            if (textComponent != null)
            {
                ConfigureText(textComponent, value, type, isCritical);
            }

            StartCoroutine(AnimateDamageNumber(numberObj, randomizedPos));
        }

        private void ConfigureText(
            TextMeshProUGUI textComponent,
            int value,
            DamageNumberType type,
            bool isCritical)
        {
            string text = GetNumberText(value, type);
            Color color = GetNumberColor(type, isCritical);
            float scale = isCritical ? criticalSize : normalSize;

            textComponent.text = text;
            textComponent.color = color;
            textComponent.transform.localScale = Vector3.one * scale;
        }

        private string GetNumberText(int value, DamageNumberType type)
        {
            return type switch
            {
                DamageNumberType.Miss => "MISS",
                DamageNumberType.Immune => "IMMUNE",
                _ => value.ToString()
            };
        }

        private Color GetNumberColor(DamageNumberType type, bool isCritical)
        {
            if (isCritical && type == DamageNumberType.Damage)
                return criticalColor;

            return type switch
            {
                DamageNumberType.Damage => damageColor,
                DamageNumberType.Healing => healingColor,
                DamageNumberType.Miss => missColor,
                DamageNumberType.Immune => immuneColor,
                _ => Color.white
            };
        }

        private IEnumerator AnimateDamageNumber(GameObject numberObj, Vector3 startPos)
        {
            float elapsed = 0f;
            Vector3 targetPos = startPos + Vector3.up * floatHeight;

            var textComponent = numberObj.GetComponentInChildren<TextMeshProUGUI>();

            while (elapsed < floatDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / floatDuration;

                numberObj.transform.position = Vector3.Lerp(startPos, targetPos, t);

                if (textComponent != null)
                {
                    Color color = textComponent.color;
                    color.a = 1f - t;
                    textComponent.color = color;
                }

                yield return null;
            }

            ReturnToPool(numberObj);
        }

        private GameObject GetPooledObject()
        {
            if (numberPool.Count > 0)
            {
                return numberPool.Dequeue();
            }

            if (damageNumberPrefab != null)
            {
                return Instantiate(damageNumberPrefab, transform);
            }

            return null;
        }

        private void ReturnToPool(GameObject obj)
        {
            obj.SetActive(false);
            numberPool.Enqueue(obj);
        }
    }
}
