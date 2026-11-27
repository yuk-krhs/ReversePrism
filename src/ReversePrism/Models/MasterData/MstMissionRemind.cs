using System;

namespace ReversePrism
{
    public partial class MstMissionRemind : MasterDataItem
    {
        public int                              Id;
        public int                              MstMissionGroupId;
        public int                              RemindIntervalDays;
        public int                              MaxRemindTimes;
        public int                              RemindDaysBeforeEnd;
    }
}
