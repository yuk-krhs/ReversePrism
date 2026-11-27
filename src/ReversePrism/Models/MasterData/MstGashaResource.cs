using System;

namespace ReversePrism
{
    public partial class MstGashaResource : MasterDataItem
    {
        public string?                          Id;
        public DateTime                         EndDate;
        public string?                          LogoImage;
        public int                              GashaCategoryId;
        public string[]?                        MovieList;
        public string[]?                        MovieValueList;
        public string[]?                        ImageList;
        public string?                          StepCatchphraseImage;
    }
}
