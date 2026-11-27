using System;

namespace ReversePrism
{
    public partial class MstRunwayMotion : MasterDataItem
    {
        public int                              Id;
        public int                              ProductType;
        public int                              MstRunwayStageId;
        public int                              CategoryId;
        public string?                          MotionName;
        public bool                             IsExistHoldHandsAnim;
        public bool                             IsForceLink;
        public bool                             IsDefault;
    }
}
