using Project.Player;
namespace Project.Core.Upgrades
{
    public class ShieldEffect : IBonusEffect
    {
        public void Apply(PlayerMovement player)
        {
            var shield = player.GetComponent<Shield>();
            if (shield != null) shield.ActivateTemporary(5f);
        }
    }
}