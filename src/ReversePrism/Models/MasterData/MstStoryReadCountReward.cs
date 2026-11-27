using System;

namespace ReversePrism
{
    public partial class MstStoryReadCountReward : MasterDataItem
    {
        public int                              StoryType;
        public int                              ReadCount;
        public int                              SortId;
        public string[]?                        RewardProductList;
    }
}
