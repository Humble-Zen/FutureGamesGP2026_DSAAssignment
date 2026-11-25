using UnityEngine;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "jsonTask", menuName = "jsonTask")]
    public class jsonTask : Task {
        [SerializeField]
        private TextAsset jsonFile = null;
        public employeeData[] employees;

        public override void Execute() {
            if(!jsonFile) {
                Debug.LogError("jsonTask: json file not set");
                return;
            }

            employees = JsonUtility.FromJson<employeeArray>(jsonFile.text).Employees;
            Debug.Log("jsonTask executing, id: " + GetEntityId());
            for(int i = 0; i < employees.Length; i++) {
                Debug.Log
                    (
                        "Employee Detail\n" +
                        "Name: " + employees[i].Name + "\n" +
                        "Employee ID: " + employees[i].EmployeeId + "\n" +
                        "Clearance Level: " + employees[i].HasEngineRoomClearance + "\n" +
                        "Last Entrance: " + employees[i].LastEntranceInEngineRoom + "\n" +
                        "Last Exit: " + employees[i].LastExitFromEngineRoom
                    );
            }
        }
    }
}
