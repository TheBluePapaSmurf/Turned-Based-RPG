using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory
{
    public enum SummonRewardType
    {
        Monster,
        Fragments
    }

    public class SummonReward
    {
        public SummonRewardType RewardType { get; private set; }
        public MonsterInstance Monster { get; private set; }
        public MonsterData FragmentMonsterData { get; private set; }
        public int FragmentAmount { get; private set; }
        public int FragmentStars { get; private set; }

        public static SummonReward CreateMonsterReward(MonsterInstance monster)
        {
            return new SummonReward
            {
                RewardType = SummonRewardType.Monster,
                Monster = monster
            };
        }

        public static SummonReward CreateFragmentReward(MonsterData monsterData, int amount, int stars)
        {
            return new SummonReward
            {
                RewardType = SummonRewardType.Fragments,
                FragmentMonsterData = monsterData,
                FragmentAmount = amount,
                FragmentStars = stars
            };
        }
    }
}
