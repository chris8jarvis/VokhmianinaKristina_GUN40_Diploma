using UnityEngine;
using Zenject;
using Project.Core;

namespace Project.World
{
    public class SegmentFactory
    {
        private readonly LowObstacle.Pool _lowPool;
        private readonly HighObstacle.Pool _highPool;
        private readonly SlideObstacle.Pool _slidePool;
        private readonly Coin.Pool _coinPool;
        private readonly float _laneDistance = 3f;
        private readonly MagnetBonusPool _magnetPool;
        private readonly ShieldBonusPool _shieldPool;
        private readonly BoostBonusPool _boostPool;
        private GameObject _lowPrefab;
        private GameObject _highPrefab;
        private GameObject _slidePrefab;

        
        public SegmentFactory(
        LowObstacle.Pool lowPool,
        HighObstacle.Pool highPool,
        SlideObstacle.Pool slidePool,
        Coin.Pool coinPool,
        MagnetBonusPool magnetPool,
        ShieldBonusPool shieldPool,
        BoostBonusPool boostPool)
        {
            _lowPool = lowPool;
            _highPool = highPool;
            _slidePool = slidePool;
            _coinPool = coinPool;
            _magnetPool = magnetPool;
            _shieldPool = shieldPool;
            _boostPool = boostPool;
        }

        public void SetPrefabs(GameObject low, GameObject high, GameObject slide)
        {
            _lowPrefab = low;
            _highPrefab = high;
            _slidePrefab = slide;
        }

        //Метод, выдающий препятствия
        public void PopulateSegment(Transform segmentTransform, float zPosition, IZoneStrategy zoneStrategy)
        {
            //Получаем Segment на префабе дороги
            Segment segment = segmentTransform.GetComponent<Segment>();

            if (segment != null) 
            {
                segment.Clear(); 
            }
            
            if (segmentTransform.position.z < 40f)
            {
                return;
            }

            //Спавн препятствий
            GameObject[] allowedPrefabs = zoneStrategy.GetObstaclePrefabs();
    
            if (allowedPrefabs.Length > 0)
            {
                GameObject selectedPrefab = allowedPrefabs[Random.Range(0, allowedPrefabs.Length)];
                Obstacle obstacle = null;

                if (selectedPrefab == _lowPrefab) obstacle = _lowPool.Spawn();
                else if (selectedPrefab == _highPrefab) obstacle = _highPool.Spawn();
                else if (selectedPrefab == _slidePrefab) obstacle = _slidePool.Spawn();

                if (obstacle != null)
                {
                    int randomLane = Random.Range(0, 3);
                    float xPosition = (randomLane - 1) * _laneDistance;
                    
                    obstacle.transform.position = new Vector3(xPosition, obstacle.transform.position.y, segmentTransform.position.z + zPosition);
                    
                    if (segment != null) segment.AddObject(obstacle);
                }
            }

            //Спавн Монеток
            int coinCount = Random.Range(1, 3); 
            for (int i = 0; i < coinCount; i++)
            {
                int coinLane = Random.Range(0, 3);
                //if (coinLane == randomLane) coinLane = (coinLane + 1) % 3;
                float coinX = (coinLane - 1) * _laneDistance;
                
                Coin coin = _coinPool.Spawn();
                coin.transform.position = new Vector3(coinX, 1f, segmentTransform.position.z + zPosition + 5f);
                
                if (segment != null) 
                {
                    segment.AddObject(coin);
                }
            }

            //Спавн бонусов
            if (Random.Range(0f, 1f) < 0.2f)
            {
                int bonusType = Random.Range(0, 3); 
                Bonus bonus = null;

                if (bonusType == 0) bonus = _magnetPool.Spawn();
                else if (bonusType == 1) bonus = _shieldPool.Spawn();
                else bonus = _boostPool.Spawn();

                int bonusLane = Random.Range(0, 3);
                float bonusX = (bonusLane - 1) * _laneDistance;
                
                bonus.transform.position = new Vector3(bonusX, 1f, segmentTransform.position.z + zPosition + 10f);
                
                if (segment != null) segment.AddObject(bonus);
            }
        }
    }
}