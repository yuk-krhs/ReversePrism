using System;

namespace ReversePrism
{
    public partial class MstAccessory : MasterDataItem
    {
        public int                              Id;
        public int                              MstCharacterInfoId;
        public int                              CostumeType;
        public int                              AccessoryType;
        public int                              ResourceId;
        public bool                             IsLimitedTimeUnlock;
    }
}
