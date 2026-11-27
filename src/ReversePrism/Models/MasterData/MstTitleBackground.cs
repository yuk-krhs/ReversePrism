using System;

namespace ReversePrism
{
    public partial class MstTitleBackground : MasterDataItem
    {
        public int                              BackgroundType;
        public string?                          BackgroundKey;
        public string?                          BgmCueSheetName;
        public string?                          BgmCueName;
        public string?                          TitleCallCueSheetName;
        public string?                          TitleCallCueName;
        public DateTime                         BeginDate;
        public DateTime                         EndDate;
    }
}
