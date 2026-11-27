using System;

namespace ReversePrism
{
    public partial class MstDioramaPoseVariation : MasterDataItem
    {
        public int                              Id;
        public int                              PoseId;
        public int                              VariationId;
        public int                              CostumeResourceSetId;
        public int                              CharacterSetId;
        public DateTime                         BeginDate;
    }
}
