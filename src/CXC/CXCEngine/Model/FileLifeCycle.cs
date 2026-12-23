using System.Collections.Generic;
using System.Linq;
using CXCCore.Model;



namespace CXCEngine.Model
{
    public class FileLifeCycle
    {
        private readonly string fileTypeId;

        private SortedDictionary<int, LifeCycle> myLifeCycle = new SortedDictionary<int, LifeCycle>();

        public FileLifeCycle(string fileTypeId)
        {
            this.fileTypeId = fileTypeId;
        }

        public void AddToMyLifeCycle(LifeCycle lifeCycle)
        {
            myLifeCycle.Add(lifeCycle.StateSequence, lifeCycle);
        }

        public SortedDictionary<int, LifeCycle> MyLifeCycle
        {
            get { return this.myLifeCycle; }
            set { this.myLifeCycle = value; }
        }

        public LifeCycle GetLifeState(int stateIdentifier)
        {
            return myLifeCycle[stateIdentifier];
        }

        public string GetCycleId()
        {
            LifeCycle lc = this.myLifeCycle.First().Value;

            return lc.Id;
        }

        public void OffsetTimeForLifecycle(int minutes)
        {
            foreach (int cycleState in myLifeCycle.Keys)
            {
                myLifeCycle[cycleState].TimeOffset = minutes;
            }
        }

        public void ResetTimeOffsetForLifeCycle()
        {
            foreach (int cycleState in myLifeCycle.Keys)
            {
                myLifeCycle[cycleState].TimeOffset = 0;
            }
        }
    }

}
