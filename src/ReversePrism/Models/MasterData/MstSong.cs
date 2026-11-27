using System;

namespace ReversePrism
{
    public partial class MstSong : MasterDataItem
    {
        public int                              Id;
        public string?                          MvScene;
        public int                              MstSongTypeId;
        public int                              MstUnitId;
        public int                              SortId;
        public int                              Attribute;
        public bool                             IsSongParts;
        public bool                             IsSongPartsSolo;
        public string[]?                        LimitedSongPartsUnlockProductList;
        public bool                             IsFocusCamera;
        public bool                             Is2D;
        public bool                             IsHDR;
        public bool                             IsLDR;
        public bool                             IsMvOnly;
        public bool                             HasFocusCameraVertical;
        public int                              FixedCameraCount;
        public bool                             HasAudienceCall;
        public int                              ResultBg;
        public string?                          PurchaseLink;
        public DateTime                         PurchaseLinkActiveDate;
        public DateTime                         EndDate;
        public DateTime                         PublicDate;
        public int                              StageAudioType;
    }
}
