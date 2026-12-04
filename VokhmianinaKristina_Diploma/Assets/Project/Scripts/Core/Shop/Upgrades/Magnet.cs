using UnityEngine;
using System.Collections.Generic;
using Project.World;
using Zenject;
using Project.Core;

namespace Project.Player
{
    public class Magnet : MonoBehaviour
    {
        [Header("Magnet Settings")]
        [SerializeField] private float _baseRadius = 5f; 
        [SerializeField] private float _pullSpeed = 20f; 
        [Inject] private SaveService _saveService; 

        private float _temporaryTimer = 0f; //Таймер для временного бонуса
        private bool _isTemporaryActive = false; //Флаг, что бонус активен
        private float _currentRadius;
        private Collider[] _hitColliders = new Collider[20]; //Массив для результатов поиска

        private void Start()
        {
            int magnetLevel = _saveService.GetUpgradeLevel("Magnet");

            if (magnetLevel > 0)
            {
                //Если магнит куплен, вычисляем радиус (базовый + бонус за уровни)
                _currentRadius = _baseRadius + (magnetLevel * 1.5f);
            }
            else
            {
                //Если не куплен, магнит не работает (радиус 0)
                _currentRadius = 0f; 
            }
        }

        public void ActivateTemporary(float duration)
        {
            _isTemporaryActive = true;
            _temporaryTimer = duration;
            
            //Включаем радиус (если он был 0)
            if (_currentRadius <= 0) 
            {
                _currentRadius = _baseRadius; //Базовый радиус (например, 5)
            }
            
            Debug.Log($"Магнит активирован на {duration} секунд");
        }

        private void Update()
        {
            if (_isTemporaryActive)
            {
                _temporaryTimer -= Time.deltaTime;
                
                if (_temporaryTimer <= 0)
                {
                    _isTemporaryActive = false;
                    int magnetLevel = _saveService.GetUpgradeLevel("Magnet");
                    if (magnetLevel > 0)
                        _currentRadius = _baseRadius + (magnetLevel * 1.5f);
                    else
                    _currentRadius = 0f;
                    Debug.Log("Временный магнит закончился");
                }
            }

            //Ищем все коллайдеры в радиусе от центра игрока
            int numFound = Physics.OverlapSphereNonAlloc(transform.position, _currentRadius, _hitColliders);

            //Проходимся по найденным объектам
            for (int i = 0; i < numFound; i++)
            {
                Collider hit = _hitColliders[i];

                //Если это монетка (проверяем по тегу)
                if (hit.CompareTag("Coin"))
                {
                    Transform coin = hit.transform;

                    //Двигаем монетку к игроку
                    coin.position = Vector3.MoveTowards(coin.position, transform.position, _pullSpeed * Time.deltaTime);

                    //Если подлетела близко — собираем
                    if (Vector3.Distance(coin.position, transform.position) < 1.5f)
                    {
                        Coin coinScript = coin.GetComponent<Coin>();
                        if (coinScript != null && !coinScript.IsCollected && coin.gameObject.activeSelf) 
                        {
                            coinScript.Collect();
                        }
                    }
                }
            }
        }

        public void SetRadius(float newRadius)
        {
            if (_isTemporaryActive) return;
            _currentRadius = newRadius;
        }
    }
}