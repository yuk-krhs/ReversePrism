using System;

namespace ReversePrism
{
    public partial class MstDioramaBackgroundSituation : MasterDataItem
    {
        public int                              Id;
        public int                              MstDioramaBackgroundId;
        public int                              MaxCharacterCount;
        public int                              TimeOfDay;
        public int                              Weather;
        public string?                          AmbiCueSheetName;
        public string?                          AmbiCueName;
        public float                            AmbiVolume;
        public int                              Order;
        public int                              MoveRangeGroupId;
    }
}
