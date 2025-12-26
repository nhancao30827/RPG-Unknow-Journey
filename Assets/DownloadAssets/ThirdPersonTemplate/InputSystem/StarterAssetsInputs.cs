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
		public bool attack;
		public bool roll;
		public bool toggleWeapon;

        [Header("Movement Settings")]
		public bool analogMovement;

		[Header("Mouse Cursor Settings")]
		public bool cursorLocked = true;
		public bool cursorInputForLook = true;

#if ENABLE_INPUT_SYSTEM
		public void OnMove(InputValue value)
		{
			//Debug.Log("Move input received: " + value.Get<Vector2>());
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

		public void OnAttack(InputValue value)
		{
			Debug.Log("Attack input received: " + value.isPressed);
            AttackInput(value.isPressed);
        }

		public void OnRoll(InputValue value)
		{
            RollInput(value.isPressed);
			Debug.Log("Roll input received: " + value.isPressed);
        }

		private void OnToggleWeapon(InputValue value)
		{
			ToggleWeaponValue(value.isPressed);
			Debug.Log("Toggle Weapon input received: " + value.isPressed);
        }
#endif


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

		public void AttackInput(bool newAttackState)
		{
            attack = newAttackState;
        }

		public void RollInput(bool newRollState)
		{
			roll = newRollState;
        }

		public void ToggleWeaponValue(bool newToggleWeaponState)
		{
			toggleWeapon = newToggleWeaponState;
        }

        private void OnApplicationFocus(bool hasFocus)
		{
			SetCursorState(cursorLocked);
		}

		private void SetCursorState(bool newState)
		{
			Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
            //sCursor.visible = !newState;
        }
	}
	
}