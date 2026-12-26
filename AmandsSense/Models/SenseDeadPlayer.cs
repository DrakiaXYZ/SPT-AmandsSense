using EFT;

namespace AmandsSense.Models
{
    public struct SenseDeadPlayer
    {
        public Player victim;
        public IPlayer aggressor;

        public SenseDeadPlayer(Player Victim, IPlayer Aggressor)
        {
            victim = Victim;
            aggressor = Aggressor;
        }
    }
}
