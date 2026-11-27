using System;

namespace ReversePrism
{
    public partial class MstCostumeResource : MasterDataItem
    {
        public int                              Id;
        public string?                          PrefabName;
        public bool                             IsHoodedCostume;
        public bool                             ContainsCustomMaterial;
        public int                              GroupId;
    }
}
