using System;
using System.Collections.Generic;
using UnityEngine;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "BinarySearchTask", menuName = "BinarySearchTask")]
    public class BinarySearchTask : Task {
        [SerializeField]
        private QuickSortTask source = null;
        [SerializeField]
        private string rangeStart = "2234-08-09T22:00:00";
        [SerializeField]
        private string rangeEnd = "2234-08-09T23:00:00";

        public override void Execute() {
            if(!source || source.sorted == null) {
                Debug.LogError("BinarySearchTask Missing");
                return;
            }

            DateTime from = DateTime.Parse(rangeStart);
            DateTime to = DateTime.Parse(rangeEnd);

            employeeData[] data = source.sorted;
            DateTime[] entrances = new DateTime[data.Length];
            DateTime[] exits = new DateTime[data.Length];
            for(int i = 0; i < data.Length; i++) {
                entrances[i] = DateTime.Parse(data[i].LastEntranceInEngineRoom);
                exits[i] = DateTime.Parse(data[i].LastExitFromEngineRoom);
            }

            List<employeeData> results = Search(data, entrances, exits, from, to);
            for(int i = 0; i < results.Count; i++) {
                Debug.Log("Suspect: " + results[i].Name + " (ID " + results[i].EmployeeId + ")");
            }

            Benchmark benchmark = new Benchmark();
            benchmark.Measure("Binary search", () => Search(data, entrances, exits, from, to));
        }

        private List<employeeData> Search(employeeData[] a, DateTime[] entrances, DateTime[] exits,
                                          DateTime from, DateTime to) {
            int lo = 0;
            int hi = a.Length;
            while(lo < hi) {
                int mid = lo + (hi - lo) / 2;
                if(entrances[mid] < from) {
                    lo = mid + 1;
                }
                else {
                    hi = mid;
                }
            }

            List<employeeData> found = new List<employeeData>();
            for(int i = lo; i < a.Length; i++) {
                if(entrances[i] > to) {
                    break;
                }
                if(exits[i] >= from && exits[i] <= to) {
                    found.Add(a[i]);
                }
            }
            return found;
        }
    }
}
