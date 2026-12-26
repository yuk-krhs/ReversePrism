using System;

namespace ReversePrism
{
    public partial class MstRunwayFilter : MasterDataItem
    {
        public int                              Id;
        public int                              MstRunwayStageId;
        public string?                          FilterName;
        public int                              Order;
        public int                              CategoryId;
        public bool                             IsPostprocessing;
        public bool                             IsDefault;
        public DateTime                         ReleaseDate;
    }
}
