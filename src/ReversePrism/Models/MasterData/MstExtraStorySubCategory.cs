using System;

namespace ReversePrism
{
    public partial class MstExtraStorySubCategory : MasterDataItem
    {
        public int                              Id;
        public int                              MstExtraStoryCategoryId;
        public int                              SortId;
        public int                              JumpType;
        public bool                             IsTitleOverride;
    }
}
