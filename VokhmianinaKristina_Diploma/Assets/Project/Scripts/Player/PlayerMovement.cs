using System;
using UnityEngine;
using Zenject;
using Project.Player.Commands;
using Project.Core.Upgrades;

namespace Project.Player
{
    [RequireComponent(typeof(CharacterController))] 
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float forwardSpeed = 10f; 
        [SerializeField] private float acceleration = 0.5f; 
        [SerializeField] private float laneDistance = 3f; 
        [SerializeField] private float sideSpeed = 15f; 
        [SerializeField] private float jumpForce = 8f;
        [SerializeField] private float gravity = -20f;

        [Header("Slide Settings")]
        [SerializeField] private float slideDuration = 0.8f;
        [SerializeField] private float slideHeight = 1f;

        private PlayerInputHandler _inputHandler;
        private CharacterController _controller;
        private Shield _shield;
        private int _currentLane = 1;
        private float _currentSpeed;
        private float _verticalVelocity;
        private float _baseForwardSpeed;
        private float _boostTimer = 0f;
        private bool _isBoosted = false;

        private SlideCommand _activeSlideCommand;
        private float _normalHeight;
        public event Action OnPlayerDied;
        public bool IsDead {get; private set; } = false;
        public bool IsJumping => !_controller.isGrounded; 
        public bool IsSliding => _activeSlideCommand != null;

        [Inject]
        public void Construct(PlayerInputHandler inputHandler)
        {
            _inputHandler = inputHandler;
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _currentSpeed = forwardSpeed;
            _normalHeight = _controller.height;
            _shield = GetComponent<Shield>();
            _baseForwardSpeed = forwardSpeed;
        }

        private void Update()
        {
            if (_isBoosted)
            {
                _boostTimer -= Time.deltaTime;
                if (_boostTimer <= 0)
                {
                    _isBoosted = false;
                    _currentSpeed = _baseForwardSpeed;
                }
            }

            if (IsDead) return;

            //Движение вперед (ускорение)
            _currentSpeed += acceleration * Time.deltaTime;
            Vector3 moveVector = Vector3.forward * _currentSpeed;

            //Смена полос (по горизонтали)
            if (_inputHandler.MoveRightPressed)
            {
                _currentLane = Mathf.Min(_currentLane + 1, 2);
            }
            else if (_inputHandler.MoveLeftPressed)
            {
                _currentLane = Mathf.Max(_currentLane - 1, 0);
            }

            float targetX = (_currentLane - 1) * laneDistance;
            moveVector.x = (targetX - transform.position.x) * sideSpeed;

            //Прыжок
            if (_controller.isGrounded)
            {
                if (_verticalVelocity < 0) _verticalVelocity = -2f; //Прижимаем к земле

                if (_inputHandler.JumpCommand != null)
                {
                    _verticalVelocity = jumpForce;
                    _inputHandler.ClearJumpCommand();
                }
            }
            _verticalVelocity += gravity * Time.deltaTime;
            moveVector.y = _verticalVelocity;


            //Подкат
            //Если игрок нажал S и находится не в подкате
            if (_inputHandler.SlideRequested && _activeSlideCommand == null && _controller.isGrounded)
            {
                _activeSlideCommand = new SlideCommand(_controller, slideDuration, _normalHeight, slideHeight);
                _activeSlideCommand.Execute();
            }

            //Если подкат уже активен - обновляем его таймер
            if (_activeSlideCommand != null)
            {
                _activeSlideCommand.Tick(Time.deltaTime);
                
                if (_activeSlideCommand.IsFinished) 
                {
                    _activeSlideCommand = null;
                }
            }

            //Движение
            _controller.Move(moveVector * Time.deltaTime);
        }

        public void Die()
        {
            if (IsDead) return;
            IsDead = true;
            OnPlayerDied?.Invoke();
            //Debug.Log("Player died");
        }
        public void ActivateBoost(float duration, float multiplier = 2f)
        {
            if (_isBoosted) return;
            
            _isBoosted = true;
            _boostTimer = duration;
            _currentSpeed = _baseForwardSpeed * multiplier; //Увеличиваем скорость
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.gameObject.name.Contains("Obstacle") || hit.gameObject.CompareTag("Obstacle"))
            {
                //Если щит активен (например от бонуса), игнорируем урон
                if (_shield != null && _shield.IsActive) 
                {
                    return; 
                }

                //Если щит не активен, но есть купленный в магазине (TryActivateShield)
                if (_shield != null && _shield.TryActivateShield())
                {
                    return;
                }

                //Если щита нет, умираем
                Die();
            }
        }
    }
}