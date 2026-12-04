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
		public bool shoot;
		public bool dash;
		public bool pause;

		public void OnMove(InputValue value)
		{
			MoveInput(value.Get<Vector2>());
		}
		public void OnShoot(InputValue value)
		{
			ShootInput(value.isPressed);
		}
		public void OnDash(InputValue value)
		{
			DashInput(value.isPressed);
		}
		public void OnPause(InputValue value)
		{
			PauseInput(value.isPressed);
		}


		public void MoveInput(Vector2 newMoveDirection)
		{
			move = newMoveDirection;
		} 
		public void ShootInput(bool newShootState)
		{
			shoot = newShootState;
		}
		public void DashInput(bool newDashState)
		{
			dash = newDashState;
		}
		public void PauseInput(bool newPauseState)
		{
			pause = newPauseState;
		}
	}
}