using UnityEngine;

namespace Project.Core
{
    public class SaveService
    {
        // --- Монеты ---
        public int GetTotalCoins() => PlayerPrefs.GetInt("TotalCoins", 0);
        public void SetTotalCoins(int amount)
        {
            PlayerPrefs.SetInt("TotalCoins", amount);
            PlayerPrefs.Save();
        }

        // --- Рекорд ---
        public int GetHighScore() => PlayerPrefs.GetInt("HighScore", 0);
        public void SetHighScore(int score)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
        }

        // --- Уровни улучшений ---
        public int GetUpgradeLevel(string upgradeName) => PlayerPrefs.GetInt(upgradeName + "_Level", 0);
        
        public void SetUpgradeLevel(string upgradeName, int level)
        {
            PlayerPrefs.SetInt(upgradeName + "_Level", level);
            PlayerPrefs.Save();
        }

        // --- Сброс прогресса ---
        public void ResetProgress()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}