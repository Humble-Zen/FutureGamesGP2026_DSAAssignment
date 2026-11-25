using System;
using System.Collections.Generic;
using UnityEngine;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "EmployeeTreeTask", menuName = "EmployeeTreeTask")]
    public class EmployeeTreeTask : Task {
        private class Node {
            public DateTime Entrance;
            public DateTime Exit;
            public employeeData Data;
            public Node Left;
            public Node Right;
        }

        [SerializeField]
        private CopyEmployeesTask source = null;
        [SerializeField]
        private string rangeStart = "2234-08-09T22:00:00";
        [SerializeField]
        private string rangeEnd = "2234-08-09T23:00:00";

        private Node root;

        public override void Execute() {
            if(!source || source.employees == null) {
                Debug.LogError("EmployeeTreeTask Missing");
                return;
            }

            root = null;
            for(int i = 0; i < source.employees.Length; i++) {
                Insert(source.employees[i]);
            }

            DateTime from = DateTime.Parse(rangeStart);
            DateTime to = DateTime.Parse(rangeEnd);

            List<employeeData> results = Dfs(from, to);
            for(int i = 0; i < results.Count; i++) {
                Debug.Log("Suspect: " + results[i].Name + " (ID " + results[i].EmployeeId + ")");
            }

            Benchmark benchmark = new Benchmark();
            benchmark.Measure("Tree DFS", () => Dfs(from, to));
            benchmark.Measure("Tree BFS", () => Bfs(from, to));
        }

        private void Insert(employeeData data) {
            Node node = new Node();
            node.Entrance = DateTime.Parse(data.LastEntranceInEngineRoom);
            node.Exit = DateTime.Parse(data.LastExitFromEngineRoom);
            node.Data = data;

            if(root == null) {
                root = node;
                return;
            }

            Node current = root;
            while(true) {
                if(node.Entrance < current.Entrance) {
                    if(current.Left == null) {
                        current.Left = node;
                        return;
                    }
                    current = current.Left;
                }
                else {
                    if(current.Right == null) {
                        current.Right = node;
                        return;
                    }
                    current = current.Right;
                }
            }
        }

        private bool IsSuspect(Node n, DateTime from, DateTime to) {
            if(n.Entrance < from) {
                return false;
            }
            if(n.Entrance > to) {
                return false;
            }
            if(n.Exit < from) {
                return false;
            }
            if(n.Exit > to) {
                return false;
            }
            return true;
        }

        private List<employeeData> Dfs(DateTime from, DateTime to) {
            List<employeeData> found = new List<employeeData>();
            Stack<Node> stack = new Stack<Node>();
            stack.Push(root);

            while(stack.Count > 0) {
                Node n = stack.Pop();

                if(IsSuspect(n, from, to)) {
                    found.Add(n.Data);
                }

                if(n.Right != null) {
                    stack.Push(n.Right);
                }
                if(n.Left != null) {
                    stack.Push(n.Left);
                }
            }
            return found;
        }

        private List<employeeData> Bfs(DateTime from, DateTime to) {
            List<employeeData> found = new List<employeeData>();
            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(root);

            while(queue.Count > 0) {
                Node n = queue.Dequeue();

                if(IsSuspect(n, from, to)) {
                    found.Add(n.Data);
                }

                if(n.Left != null) {
                    queue.Enqueue(n.Left);
                }
                if(n.Right != null) {
                    queue.Enqueue(n.Right);
                }
            }
            return found;
        }
    }
}
