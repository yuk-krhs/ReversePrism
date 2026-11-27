using System;

namespace ReversePrism
{
    public partial class MstChainGroup : MasterDataItem
    {
        public int                              Id;
        public int                              GroupType;
        public ChainGroupTextColorType          TextColorType;
        public int[]?                           MstChainUserId;
    }
}
