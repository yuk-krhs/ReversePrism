using System;

namespace ReversePrism
{
    public partial class MstDiscussionOption : MasterDataItem
    {
        public int                              Id;
        public int                              MstDiscussionId;
        public int                              UnlockConditionOperatorType;
        public bool                             IsEnding;
        public int                              EndingNumber;
    }
}
