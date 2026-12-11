using UnityEngine;

namespace Utils
{
    public static class GameLayers
    {
        public static readonly int BallStopper = LayerMask.NameToLayer("BallStopper");
        public static readonly int Wall = LayerMask.NameToLayer("Wall");
        public static readonly int Brick = LayerMask.NameToLayer("Brick");
        public static readonly int Ball = LayerMask.NameToLayer("Ball");
    }
}