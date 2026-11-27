using System;

namespace ReversePrism
{
    public partial class MstRunwayScene : MasterDataItem
    {
        public int                              Id;
        public int                              MstRunwayStageId;
        public string?                          SceneName;
        public bool                             HasLighting;
        public bool                             IsDefault;
    }
}
