using System;

namespace ReversePrism
{
    public partial class MstEpisodeZeroStory : MasterDataItem
    {
        public int                              Id;
        public string?                          MstAdvInfoId;
        public int                              SortId;
        public int                              MstIdolId;
        public int                              ScenarioNumber;
        public int                              EpisodeNumber;
        public int[]?                           MstCharacterInfoIdList;
        public int                              UnlockPremiseMstEpisodeZeroStoryId;
        public DateTime                         ReleaseDate;
        public int                              PreviousMstEpisodeZeroStoryId;
        public bool                             EnableCasualCostume;
    }
}
