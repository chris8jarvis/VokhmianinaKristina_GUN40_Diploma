using UnityEngine;
using System;
using Zenject;
using Project.Core;

namespace Project.Core.Shop
{
    public class ShopService
    {
        //Событие: когда данные в магазине меняются (для обновления UI)
        public event Action OnShopUpdated;

        private GameManager _gameManager; //Ссылка на GameManager
        private SaveService _saveService;

        [Inject]
        public void Construct(GameManager gameManager, SaveService saveService)
        {
            _gameManager = gameManager;
            _saveService = saveService;
        }

        //Получить текущий уровень апгрейда
        public int GetLevel(UpgradeData data)
        {
            return _saveService.GetUpgradeLevel(data.UpgradeName);
        }

        //Получить цену следующего уровня
        public int GetCurrentPrice(UpgradeData data)
        {
            int level = GetLevel(data);
            return data.BasePrice + (level * data.PriceIncrease);
        }

        //Попытка купить апгрейд
        public bool TryBuyUpgrade(UpgradeData data)
        {
            int level = GetLevel(data);
            
            if (level >= data.MaxLevel) return false; //Уже максимум

            int price = GetCurrentPrice(data);
            
            //Проверяем, хватает ли денег в кошельке
            if (_gameManager.TotalCoins >= price)
            {
                //Списываем деньги
                _gameManager.SpendCoins(price);
                
                //Повышаем уровень и сохраняем
                _saveService.SetUpgradeLevel(data.UpgradeName, level + 1);

                OnShopUpdated?.Invoke(); //Обновление
                return true;
            }

            return false; //Не хватает денег
        }
    }
}
