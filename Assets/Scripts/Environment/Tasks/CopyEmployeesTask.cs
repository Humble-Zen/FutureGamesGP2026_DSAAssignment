using UnityEngine;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "copyEmployeesTask", menuName = "copyEmployeesTask")]
    public class CopyEmployeesTask : Task {
        [SerializeField]
        private jsonTask source = null;
        public employeeData[] employees;

        public override void Execute() {
            if(!source || source.employees == null) {
                Debug.LogError("CopyEmployeesTask Missing");
                return;
            }

            employees = new employeeData[source.employees.Length];

            for(int i = 0; i < employees.Length; i++) {
                employees[i] = source.employees[i];
            }

            Debug.Log("CopyEmployeesTask: copied " + employees.Length + " employees");
        }
    }
}
