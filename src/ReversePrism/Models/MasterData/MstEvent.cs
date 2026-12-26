using System;

namespace ReversePrism
{
    public partial class MstEvent : MasterDataItem
    {
        public int                              Id;
        public int                              EventType;
        public int                              EventNumber;
        public bool                             HasStory;
        public bool                             IsAnotherStory;
        public int                              OriginalEventId;
        public int                              MstUnitId;
        public DateTime                         BeginDate;
        public DateTime                         EndDate;
        public DateTime                         DisplayEndDate;
        public bool                             IsProduce;
        public bool                             IsLive;
        public int                              CharacterImageCount;
        public string?                          ResultImageKey;
        public int                              LinkedMstEventId;
        public int                              BirthdayCostumeSetId;
        public int                              SortId;
    }
}
