using UnityEngine;

namespace Actor.Player
{
    public class TopDownViewPlayerController : JGK.Actor.Player.PlayerController
    {
        protected override void Update()
        {
            base.Awake();

            if (inputHandler.IsDragging)
            {
                Debug.Log(inputHandler.PointInput);
            }
        }
    }
}