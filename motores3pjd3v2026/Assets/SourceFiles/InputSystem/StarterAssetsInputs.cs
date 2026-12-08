using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
	public class StarterAssetsInputs : MonoBehaviour
	{
		[Header("Character Input Values")]
		public Vector2 move;
		public Vector2 look;
		public bool jump;
		public bool sprint;

		[Header("Movement Settings")]
		public bool analogMovement;

		[Header("Mouse Cursor Settings")]
		public bool cursorLocked = true;
		public bool cursorInputForLook = true;
			
		
		private PlayerInput playerInput;
		

#if ENABLE_INPUT_SYSTEM
		

		
		public void OnMove(InputValue value)
		{
			MoveInput(value.Get<Vector2>());
		}

		public void OnLook(InputValue value)
		{
			if(cursorInputForLook)
			{
				LookInput(value.Get<Vector2>());
			}
		}

		public void OnJump(InputValue value)
		{
			JumpInput(value.isPressed);
		}

		public void OnSprint(InputValue value)
		{
			SprintInput(value.isPressed);
		}

		public void OnInteract(InputValue value)
		{
			if(value.isPressed) InteractOM.Interact();
		}
#endif
		
		private void Awake()
		{
			SetCursorState(cursorLocked);
			Cursor.visible = false;
		}

		private void Start()
		{
			playerInput = GetComponent<PlayerInput>();
			var actions = playerInput.actions;

			var moveAction = actions.FindAction("Move", false);
			if (moveAction != null)
			{
				moveAction.performed += context => move = context.ReadValue<Vector2>();
				moveAction.canceled += context => move = Vector2.zero;
			}

			var lookAction = actions.FindAction("Look", false);
			if (lookAction != null)
			{
				lookAction.performed += context => look = context.ReadValue<Vector2>();
			}

			var jumpAction = actions.FindAction("Jump", false);
			if (jumpAction != null)
			{
				jumpAction.started += context => jump = true;
				jumpAction.canceled += context => jump = false;
			}

			var sprintAction = actions.FindAction("Sprint", false);
			if (sprintAction != null)
			{
				sprintAction.started += context => sprint = true;
				sprintAction.canceled += context => sprint = false;
			}

			var interactAction = actions.FindAction("Interact", false);
			if (interactAction != null)
			{
				interactAction.started += context => InteractOM.Interact();
			}
		}

		private void OnLookPerformed(InputAction.CallbackContext obj)
		{
			look = obj.ReadValue<Vector2>();
		}

		private void OnMovePerformed(InputAction.CallbackContext obj)
		{
			move = obj.ReadValue<Vector2>();
		}

		public void MoveInput(Vector2 newMoveDirection)
		{
			move = newMoveDirection;
		} 

		public void LookInput(Vector2 newLookDirection)
		{
			look = newLookDirection;
		}

		public void JumpInput(bool newJumpState)
		{
			jump = newJumpState;
		}

		public void SprintInput(bool newSprintState)
		{
			sprint = newSprintState;
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			SetCursorState(cursorLocked);
		}

		private void SetCursorState(bool newState)
		{
			Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
			Cursor.visible = !newState;  
			

		}
	}
	
}