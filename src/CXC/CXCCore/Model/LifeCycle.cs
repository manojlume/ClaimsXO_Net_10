using System;

namespace CXCCore.Model
{
    public class LifeCycle
    {
        private readonly string id;
        private readonly string state;
        private readonly int stateSequence;

        private string entryPoint;
        private string exitPoint;
        private DateTime startTime;
        private DateTime endTime;
        private bool continueIfStateFails;
        private int timeOffset = 0;
      

        public string Pattern { get; set; }
        public string TPAId { get; set; }
        public string CarrierId { get; set; }
        public string ServiceType { get; set; }
        public string EIN { get; set; }
        public string Program { get; set; }

        public string ConfigFile { get; set; }
        public string MapType { get; set; }

        public LifeCycle(string id, string state, int stateSeq)
        {
            this.id = id;
            this.state = state;
            this.stateSequence = stateSeq;
        }

        public string Id
        {
            get { return this.id; }
        }
        public string State
        {
            get { return this.state; }
        }

        public int StateSequence
        {
            get { return this.stateSequence; }
        }

        public string EntryPoint
        {
            get { return this.entryPoint; }
            set { this.entryPoint = value; }
        }

        public string ExitPoint
        {
            get { return this.exitPoint; }
            set { this.exitPoint = value; }
        }

        public DateTime StartTime
        {
            get { return this.startTime.AddMinutes(this.timeOffset); }
            set { this.startTime = value; }
        }

        public DateTime EndTime
        {
            get { return this.endTime.AddMinutes(this.timeOffset); }
            set { this.endTime = value; }
        }

        public int TimeOffset
        {
            get { return this.timeOffset; }
            set { this.timeOffset = value; } 
        }

        public bool ContinueIfStateFails
        {
            get { return this.continueIfStateFails; }
            set { this.continueIfStateFails = value; }
        }

    }

}
