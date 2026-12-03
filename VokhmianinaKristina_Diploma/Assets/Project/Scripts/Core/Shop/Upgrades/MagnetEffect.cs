using Project.Player;
namespace Project.Core.Upgrades
{
    public class MagnetEffect : IBonusEffect
    {
        public void Apply(PlayerMovement player)
        {
            var magnet = player.GetComponent<Magnet>();
            if (magnet != null) magnet.ActivateTemporary(5f);
        }
    }
}
