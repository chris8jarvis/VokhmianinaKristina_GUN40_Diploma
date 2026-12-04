using UnityEngine;
using UnityEngine.InputSystem;
using Project.Player.Commands;

namespace Project.Player
{
    public class PlayerInputHandler : MonoBehaviour
    {
        private PlayerInputActions _inputActions;
        public bool MoveLeftPressed {get; private set; }
        public bool MoveRightPressed {get; private set; }
        public ICommand JumpCommand { get; private set; }
        public bool SlideRequested { get; private set; }
        public bool PausePressed { get; private set; }
        public bool RestartHeld { get; private set; }

        private void Awake()
        {
            _inputActions = new PlayerInputActions();

            _inputActions.Player.MoveLeft.performed += ctx => MoveLeftPressed = true;
            _inputActions.Player.MoveRight.performed += ctx => MoveRightPressed = true;
            
            _inputActions.Player.Jump.performed += ctx => JumpCommand = new JumpCommand();
            _inputActions.Player.Slide.performed += ctx => SlideRequested = true;

            _inputActions.Player.Pause.performed += ctx => PausePressed = true;
            _inputActions.Player.Restart.performed += ctx => RestartHeld = true;
        }

        private void OnEnable() => _inputActions.Enable();
        private void OnDisable() => _inputActions.Disable();

        private void LateUpdate()
        {
            MoveLeftPressed = false;
            MoveRightPressed = false;
            SlideRequested = false;
            PausePressed = false;
            RestartHeld = false;
        }

        public void ClearJumpCommand() => JumpCommand = null;
    }
}
