using UnityEngine;
using Zenject;
using Project.Core;

namespace Project.Core.Upgrades
{
    public class CoinMultiplier : MonoBehaviour
    {
        [Inject] private SaveService _saveService;
        public int Multiplier { get; private set; } = 1; //Множитель (x1)

        private void Start()
        {
            int level = _saveService.GetUpgradeLevel("Multiplier"); //Чтение уровня множитилей из сохранений

            if (level > 0)
            {
                Multiplier = 1 + level;
            }
        }

        public void SetMultiplier(int level)
        {
            //Логика: 1 уровень = x2, 2 уровень = x3 и т.д.
            Multiplier = 1 + level;
        }
    }
}
