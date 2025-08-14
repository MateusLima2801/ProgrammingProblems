namespace Problems.Tree.NumberOfIslands {
    public static class Solution {
        private static void DFS(Node? tree) {
            if (tree == null || tree.Value == 0) return;
            tree.Value = 0;
            DFS(tree.Left);
            DFS(tree.Right);
        }

        private static Node? DFSFind(Node? tree, int value) {
            if (tree == null) return null;
            if (tree.Value == value)
                return tree;
            return DFSFind(tree.Left, value) ?? DFSFind(tree.Right, value);
        }

        public static int Solve(Node tree) {
            int cnt = 0;
            Node? node = null;
            while ((node = DFSFind(tree, 1)) != null) {
                cnt++;
                DFS(node);
            }
            return cnt;
        }
    }

    public class Node {
        public Node(int val) {
            Value = val;
        }
        public int Value { get; set; }
        public Node? Left { get; set; }
        public Node? Right { get; set; }
    }
}
