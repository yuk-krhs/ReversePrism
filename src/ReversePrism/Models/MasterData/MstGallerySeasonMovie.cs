using System;

namespace ReversePrism
{
    public partial class MstGallerySeasonMovie : MasterDataItem
    {
        public int                              Id;
        public int                              MstGallerySeasonMovieCategoryId;
        public int                              TokenId;
        public int                              MstCharacterInfoId;
        public int                              SortId;
        public string?                          ThumbnailResourceId;
        public string?                          MovieResourceId;
        public DateTime                         DisplayBeginDate;
        public bool                             IsUnlock;
        public bool                             IsPortrait;
    }
}
