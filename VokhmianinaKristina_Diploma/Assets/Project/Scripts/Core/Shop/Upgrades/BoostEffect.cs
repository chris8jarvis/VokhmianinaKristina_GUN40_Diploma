using Project.Player;
namespace Project.Core.Upgrades
{
    public class BoostEffect : IBonusEffect
    {
        public void Apply(PlayerMovement player)
        {
            player.ActivateBoost(5f);
        }
    }
}
