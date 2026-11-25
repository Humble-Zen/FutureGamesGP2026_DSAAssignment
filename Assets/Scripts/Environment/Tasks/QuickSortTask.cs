using System;
using UnityEngine;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "QuickSortTask", menuName = "QuickSortTask")]
    public class QuickSortTask : Task {
        [SerializeField]
        private CopyEmployeesTask source = null;
        public employeeData[] sorted;

        public override void Execute() {
            if(!source || source.employees == null) {
                Debug.LogError("QuickSortTask Missing");
                return;
            }
            sorted = new employeeData[source.employees.Length];
            for(int i = 0; i < sorted.Length; i++) {
                sorted[i] = source.employees[i];
            }

            QuickSort(sorted, 0, sorted.Length - 1);

            for(int i = 0; i < sorted.Length; i++) {
                Debug.Log("QuickSort-" + i + ": " + sorted[i].Name + " | " + sorted[i].LastEntranceInEngineRoom);
            }
        }

        private void QuickSort(employeeData[] a, int low, int high) {
            if(low >= high) return;

            int p = Partition(a, low, high);
            QuickSort(a, low, p - 1);
            QuickSort(a, p + 1, high);
        }
        private int Partition(employeeData[] a, int low, int high) {
            employeeData pivot = a[high];
            DateTime pivotTime = DateTime.Parse(pivot.LastEntranceInEngineRoom);
            int i = low;

            for(int j = low; j < high; j++) {
                DateTime current = DateTime.Parse(a[j].LastEntranceInEngineRoom);

                if(current <= pivotTime) {
                    employeeData tmp = a[i];
                    a[i] = a[j];
                    a[j] = tmp;

                    i++;
                }
            }

            employeeData t = a[i];
            a[i] = a[high];
            a[high] = t;

            return i;
        }
    }
}
