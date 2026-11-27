using System;

namespace ReversePrism
{
    public partial class MstLiveCutScene : MasterDataItem
    {
        public int                              Id;
        public int                              MstSongId;
        public int                              MstRunwaySceneId;
        public string?                          CutSceneName;
        public LiveCutSceneConditionType        ConditionType;
        public string?                          CueName;
        public bool                             IsNotPlayOnRhythmGame;
        public bool                             IsNotShowPopup;
    }
}
