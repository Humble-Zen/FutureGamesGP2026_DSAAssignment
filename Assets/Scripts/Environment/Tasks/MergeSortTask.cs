using System;
using UnityEngine;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "mergeSortTask", menuName = "mergeSortTask")]
    public class MergeSortTask : Task {
        [SerializeField]
        private CopyEmployeesTask source = null;
        public employeeData[] sorted;

        public override void Execute() {
            if(!source || source.employees == null) {
                Debug.LogError("MergeSortTask: source not set or not executed yet");
                return;
            }
            sorted = new employeeData[source.employees.Length];
            for(int i = 0; i < sorted.Length; i++) {
                sorted[i] = source.employees[i];
            }

            MergeSort(sorted, 0, sorted.Length - 1);

            for(int i = 0; i < sorted.Length; i++) {
                Debug.Log("MergeSort-" + i + ": " + sorted[i].Name + " | " + sorted[i].LastEntranceInEngineRoom);
            }
        }

        private void MergeSort(employeeData[] a, int left, int right) {
            if(left >= right) return;

            int mid = (left + right) / 2;
            MergeSort(a, left, mid);
            MergeSort(a, mid + 1, right);
            Merge(a, left, mid, right);
        }

        private void Merge(employeeData[] a, int left, int mid, int right) {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            employeeData[] L = new employeeData[n1];
            employeeData[] R = new employeeData[n2];

            for(int x = 0; x < n1; x++) L[x] = a[left + x];
            for(int y = 0; y < n2; y++) R[y] = a[mid + 1 + y];

            int i = 0, j = 0, k = left;

            while(i < n1 && j < n2) {
                DateTime leftTime = DateTime.Parse(L[i].LastEntranceInEngineRoom);
                DateTime rightTime = DateTime.Parse(R[j].LastEntranceInEngineRoom);

                if(leftTime <= rightTime) {
                    a[k++] = L[i++];
                }
                else {
                    a[k++] = R[j++];
                }
            }

            while(i < n1) a[k++] = L[i++];
            while(j < n2) a[k++] = R[j++];
        }
    }
}
