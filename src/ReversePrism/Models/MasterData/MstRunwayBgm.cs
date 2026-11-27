using System;

namespace ReversePrism
{
    public partial class MstRunwayBgm : MasterDataItem
    {
        public int                              Id;
        public int                              MstRunwayStageId;
        public int                              MstSongId;
        public string?                          CueSheet;
        public int                              Order;
        public bool                             IsDefault;
    }
}
