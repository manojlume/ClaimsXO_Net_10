using System;
using System.Collections;
using System.Collections.Generic;
using CXCCore.Model;
using CXCCore.StateExecutor.Implementation;
using CXCCore.Utility;
using CXCEngine.Model;
using log4net;


namespace CXCEngine.Enterprise.Implementation
{
    public class FileKarma
    {
        private readonly IDictionary<string, FileInstance> fileInstances = new Dictionary<string, FileInstance>();
        private readonly IDictionary<string, LifeCycleStateExecutor> stateExecutorMap = new Dictionary<string, LifeCycleStateExecutor>();

        private static readonly ILog log = LogManager.GetLogger(typeof(FileKarma));

        public void AddFileInstance(FileInstance fileInstance)
        {
            if (!fileInstances.ContainsKey(fileInstance.Id))
            {
                fileInstances.Add(fileInstance.Id, fileInstance);

                StateExecutor stateExecutor = new StateExecutor();

                foreach (LifeCycle lc in fileInstance.GetLifeCycleList())
                {
                    LifeCycleStateExecutor lcStateExecutor = stateExecutor.Get(lc.State, lc.TPAId, lc.CarrierId);
                    lcStateExecutor.LifeCycle = lc;
                    lcStateExecutor.InitFromConfig();
                    string stateKey = fileInstance.StateKey(lc.State, lc.StateSequence);
                    if (!stateExecutorMap.ContainsKey(stateKey))
                    {
                        stateExecutorMap.Add(stateKey, lcStateExecutor);
                    }
                }
            }
        }

        public void RemoveFileInstance(FileInstance fileInstance)
        {
            fileInstances.Remove(fileInstance.Id);
        }

        public bool Run()
        {
            bool lifeContinues = true;

            IList<FileInstance> maturedFileInstances = new List<FileInstance>();

            foreach (String fiId in fileInstances.Keys)
            {
                FileInstance fi = fileInstances[fiId];

                if (fi.IsLocked)
                    continue;

                lock (fi)
                {
                    fi.IsLocked = true;
                }

                int stateStaus = NextExistence(fi.FileTypeId, fi.Id, fi.StateKey(fi.PromotesToState, fi.PromotesToStateSequence));

                fi.PromoteState(stateStaus);

                fi.IsLocked = false;

                if (fi.HasCompletedLife)
                {
                    // Remove file instance when it completes the life cycle
                    maturedFileInstances.Add(fi);
                    lifeContinues = false;
                }
            }

            RemoveMaturedFileInstances(maturedFileInstances);

            return lifeContinues;
        }


        public int RunNow()
        {
            int resultStatus = 0;
            
            foreach (String fiId in fileInstances.Keys)
            {
                FileInstance fi = fileInstances[fiId];
               
                while (fi.PromotesToStateSequence>0)
                {
                    string stateExecutorKey = fi.StateKey(fi.PromotesToState, fi.PromotesToStateSequence);
                    LifeCycleStateExecutor lcsExecutor = stateExecutorMap[stateExecutorKey];

                    if (lcsExecutor != null)
                    {
                        Console.WriteLine("\nExecuting for State: " + stateExecutorKey);
                        log.Debug("Executing for State: " + stateExecutorKey);

                        lcsExecutor.FileInstanceId = fi.Id;
                        lcsExecutor.FileTypeId = fi.FileTypeId;
                         resultStatus = lcsExecutor.ExecuteStateNow();
                        if (resultStatus < 0)
                        {
                            if (resultStatus == -1)
                            {
                                return resultStatus; 
                            }
                            else
                            {
                                return 0; 
                            }

                        }
                        fi.PromoteState(resultStatus);

                        Console.WriteLine("State exec Result Status : " + Helper.ReturnStatusStringValue(resultStatus));
                        log.Debug("State exec Result Status : " + Helper.ReturnStatusStringValue(resultStatus));
                    }
                    else
                    {
                        Console.WriteLine("State execution failed. Could not find executor for State: " + stateExecutorKey);
                        log.Error("State execution failed. Could not find executor for State: " + stateExecutorKey);
                        break;
                    }

                   
                }

            }



            return resultStatus;
        }


        private int NextExistence(string fileTypeId, string fileInstanceId, string stateExecutorKey)
        {
            int resultStatus = -2;

            LifeCycleStateExecutor lcsExecutor = stateExecutorMap[stateExecutorKey];

            if (lcsExecutor != null)
            {
                lcsExecutor.FileInstanceId = fileInstanceId;
                lcsExecutor.FileTypeId = fileTypeId;

                resultStatus = lcsExecutor.ExecuteState();

                Console.WriteLine("\nExecuting for State: " + stateExecutorKey);
                log.Debug("Executing for State: " + stateExecutorKey);
            }
            else
            {
                Console.WriteLine("State execution failed. Could not find executor for State: " + stateExecutorKey);
                log.Error("State execution failed. Could not find executor for State: " + stateExecutorKey);
            }

            Console.WriteLine("State exec Result Status : " + Helper.ReturnStatusStringValue(resultStatus));
            log.Debug("State exec Result Status : " + Helper.ReturnStatusStringValue(resultStatus));

            return resultStatus;
        }

        private void RemoveMaturedFileInstances(IList<FileInstance> maturedFileInstances)
        {
            foreach (FileInstance fi in maturedFileInstances)
            {
                if (fi.HasCompletedLife)
                {
                    RemoveFileInstance(fi);
                }
            }
        }
    }
}
