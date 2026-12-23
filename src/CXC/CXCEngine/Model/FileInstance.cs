using System.Collections.Generic;
using System.Linq;
using CXCCore.Model;

namespace CXCEngine.Model
{
    public class FileInstance
    {
        private readonly string id;
        private readonly string cycleId;
        private readonly FileLifeCycle fileLifeCycle;
        private string fileTypeId;
        private string promotesToState = string.Empty;
        private int promotesToStateSeq = 0;
        private int promotesInNminutes;
        private bool hasCompletedLife = false;
        private bool isLocked = false;

        

        public FileInstance(string fileTypeId, string cycleId, string scheduleId, FileLifeCycle flc)
        {
            this.id = fileTypeId + scheduleId;
            this.cycleId = cycleId;
            this.fileTypeId = fileTypeId;
            this.fileLifeCycle = flc;

            //Promote to first State by default
            PromoteState(0);
        }

        public string Id
        {
            get { return this.id; }
        }

        public string FileTypeId
        {
            get { return this.fileTypeId; }
            set { this.fileTypeId = value; }
        }

        public string PromotesToState
        {
            get { return this.promotesToState; }
        }

        public int PromotesToStateSequence
        {
            get { return this.promotesToStateSeq; }
        }

        public int PromotesInNMinutes
        {
            get { return this.promotesInNminutes; }
            set { this.promotesInNminutes = value; }
        }

        public bool IsLocked
        {
            get { return this.isLocked; }
            set { this.isLocked = value; }
        }

        public bool HasCompletedLife
        {
            get { return this.hasCompletedLife; }
        }

        public IList<LifeCycle> GetLifeCycleList()
        {
            IList<LifeCycle> lcList = new List<LifeCycle>();

            foreach (KeyValuePair<int, LifeCycle> lc in this.fileLifeCycle.MyLifeCycle)
            {
                lcList.Add(lc.Value);
            }

            return lcList;
        }

        public void ResetFLCOverride()
        {
            this.fileLifeCycle.ResetTimeOffsetForLifeCycle();
        }

        public string StateKey(string state, int stateSeq)
        {
            string lcStateKey = string.Empty;

            LifeCycle lc = this.fileLifeCycle.GetLifeState(stateSeq);

            lcStateKey = lc.Id + lc.State + lc.StateSequence;

            return lcStateKey;
        }

        public bool PromoteState(int resultStatus)
        {
            bool hasPromoted = false;

            if (!CanPromoteState(resultStatus))
                return hasPromoted;

          
            ICollection<int> lcStateSeqKeys = fileLifeCycle.MyLifeCycle.Keys;

            foreach(int lcStateSeq in lcStateSeqKeys)
            {
                if (lcStateSeq > this.promotesToStateSeq)
                {
                    SetNextStateProps(lcStateSeq);

                    hasPromoted = true;
                    break;
                }

                if (lcStateSeq == lcStateSeqKeys.Max())
                {
                    SetLifeCompleteProps();

                    hasPromoted = true;
                    break;
                }
            }

            return hasPromoted;
        }

        public bool CanPromoteState(int resultStatus)
        {
            bool canPromote = false;

            if (HasExpired(resultStatus))
                return canPromote;

            switch (resultStatus)
            {
                case -1:
                    break;
                case 0:
                    canPromote = true;
                    break;
                case 1:
                    break;
                default:
                    break;
            }

            return canPromote;
        }

        private bool HasExpired(int resultStatus)
        {
            bool hasExpired = false;

            if (resultStatus == 2)
            {
                SetLifeCompleteProps();

                hasExpired = true;
            }

            return hasExpired;
        }

        private void SetLifeCompleteProps()
        {
            this.hasCompletedLife = true;
            this.promotesToState = string.Empty;
            this.promotesToStateSeq = 0;
            this.isLocked = true;

            this.ResetFLCOverride();
        }

        private void SetNextStateProps(int stateSeq)
        {
            this.promotesToState = fileLifeCycle.MyLifeCycle[stateSeq].State;
            this.promotesToStateSeq = stateSeq;
        }
    }
}
