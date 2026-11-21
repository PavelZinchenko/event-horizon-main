using UnityEngine;

namespace Combat.Integration.Core
{
    // Main's camera rule for the shared CoreBattleHost (Frontier's phase 9, step 2, S4): legacy ViewRect frames the player
    // ship and the target with margins.
    public sealed class CoreLegacyFraming : ICameraFraming
    {
        public Rect Rect => _rect.Rect;
        public Vector2 Center => _rect.Center;

        public void Zoom() => _rect.Zoom();

        public void Update(CoreShipView player, CoreShipView target, bool playerInTheMiddle) =>
            _rect.Update(player?.VisualPosition, target?.VisualPosition, playerInTheMiddle);

        private readonly Combat.Scene.ViewRect _rect = new Combat.Scene.ViewRect();
    }
}
