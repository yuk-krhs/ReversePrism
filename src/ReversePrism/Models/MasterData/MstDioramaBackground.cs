using System;

namespace ReversePrism
{
    public partial class MstDioramaBackground : MasterDataItem
    {
        public int                              Id;
        public DateTime                         BeginDate;
        public DateTime                         EndDate;
        public int                              Order;
        public float                            OverexposedAdjustmentValue;
        public float                            CameraHeightMin;
        public float                            CameraHeightMax;
    }
}
