using Project.Player;

namespace Project.Core.Upgrades
{
    public interface IBonusEffect
    {
        void Apply(PlayerMovement player);
    }
}