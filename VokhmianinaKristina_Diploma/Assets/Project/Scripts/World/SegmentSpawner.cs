using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Project.Player;

namespace Project.World
{
    public class SegmentSpawner : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private GameObject _segmentPrefab;
        [SerializeField] private int _poolSize = 5;
        [SerializeField] private float _segmentLength = 20f;
        [SerializeField] private Transform _player;
        [SerializeField] private Light _directionalLight;
        
        [Header("City Zone Prefabs")]
        [SerializeField] private GameObject _cityLowPrefab;
        [SerializeField] private GameObject _cityHighPrefab;

        [Header("Cave Zone Prefabs")]
        [SerializeField] private GameObject _caveHighPrefab;
        [SerializeField] private GameObject _caveSlidePrefab;

        private List<GameObject> _segmentPool = new List<GameObject>();
        private float _spawnZ = 0f;
        private SegmentFactory _segmentFactory;
        private IZoneStrategy _currentStrategy;
        private float _timeToNextZone = 60f;
        private float _currentZoneTime = 0f;
        private bool _isCityZone = true;

        [Inject]
        public void Construct(PlayerMovement playerMovement, SegmentFactory segmentFactory)
        {
            _player = playerMovement.transform;
            _segmentFactory = segmentFactory;
            playerMovement.OnPlayerDied += StopGame; 
        }

        private void Start()
        {
            //Передаем префабы в фабрику
            _segmentFactory.SetPrefabs(_cityLowPrefab, _cityHighPrefab, _caveSlidePrefab);

            //Очищаем пул сегментов (на всякий случай)
            foreach (var segment in _segmentPool)
            {
                Segment segComponent = segment.GetComponent<Segment>();
                if (segComponent != null) segComponent.Clear();
            }

            //Создаем пул сегментов
            for (int i = 0; i < _poolSize; i++)
            {
                GameObject segment = Instantiate(_segmentPrefab, transform);
                segment.SetActive(false);
                _segmentPool.Add(segment);
            }

            //Инициализируем начальную стратегию (Город)
            _currentStrategy = new CityZone(_cityLowPrefab, _cityHighPrefab);
            _directionalLight.color = _currentStrategy.GetLightColor();
            RenderSettings.fog = false;

            //Ставим первые сегменты
            for (int i = 0; i < _poolSize; i++)
            {
                SpawnNextSegment();
            }
        }

        private void Update()
        {
            //Спавним новые сегменты впереди
            if (_player.position.z > _spawnZ - (_poolSize * _segmentLength * 0.5f))
            {
                SpawnNextSegment();
            }

            //Возвращаем старые сегменты в пул
            ReturnOldSegments();

            //Смена зон по времени (60 секунд)
            _currentZoneTime += Time.deltaTime;

            if (_currentZoneTime >= _timeToNextZone)
            {
                _currentZoneTime = 0f;
                _isCityZone = !_isCityZone;

                if (_isCityZone)
                {
                    _currentStrategy = new CityZone(_cityLowPrefab, _cityHighPrefab);
                    _directionalLight.color = _currentStrategy.GetLightColor();
                    RenderSettings.fog = false;
                    Debug.Log("Переход в зону города");
                }
                else
                {
                    _currentStrategy = new CaveZone(_caveHighPrefab, _caveSlidePrefab);
                    _directionalLight.color = _currentStrategy.GetLightColor();
                    
                    RenderSettings.fog = true;
                    RenderSettings.fogColor = new Color(0.1f, 0.05f, 0.05f);
                    RenderSettings.fogDensity = 0.05f;
                    Debug.Log("Переход в зону пещер");
                }
            }
        }

        private void SpawnNextSegment()
        {
            GameObject segment = _segmentPool.Find(s => !s.activeSelf);

            if (segment == null)
            {
                segment = Instantiate(_segmentPrefab, transform);
                _segmentPool.Add(segment);
            }

            segment.transform.position = new Vector3(0, 0, _spawnZ);
            segment.SetActive(true);

            _segmentFactory.PopulateSegment(segment.transform, 0f, _currentStrategy);

            _spawnZ += _segmentLength;
        }

        private void ReturnOldSegments()
        {
            foreach (GameObject segmentObj in _segmentPool)
            {
                if (segmentObj.activeSelf && segmentObj.transform.position.z < _player.position.z - 30f)
                {
                    Segment segment = segmentObj.GetComponent<Segment>();
                    if (segment != null) segment.Clear();
                    
                    segmentObj.SetActive(false);
                }
            }
        }

        private void StopGame()
        {
            Time.timeScale = 0f;
            Debug.Log("Game over");
        }
    }
}