using System;
using System.Collections.Generic;
using Environment.Tasks;
using UnityEngine;

namespace Environment {
    [Serializable]
    public class employeeData {
        public string Name;
        public int EmployeeId;
        public bool HasEngineRoomClearance;
        public string LastEntranceInEngineRoom;
        public string LastExitFromEngineRoom;
    }

    [Serializable]
    public class employeeArray {
        public employeeData[] Employees;
    }

    public class Computer : MonoBehaviour, IInteractable {
        [SerializeField]
        private List<Task> tasks = new List<Task>();
        private IntQueue taskQueue = new IntQueue();

        private void Start() {
            for(int i = 0; i < tasks.Count; i++) {
                taskQueue.enqueue(i);
            }
        }

        public void OnInteract() {
            if(taskQueue.isEmpty()) {
                Debug.Log("Computer: no tasks left in the queue.");
                return;
            }

            int nextIndex = taskQueue.dequeue();
            tasks[nextIndex].Execute();
        }
    }
}
