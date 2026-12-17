public class Solution {
    public int MinOperations(string[] logs) {
        Stack<string> stack = new();
        for (int i = 0; i < logs.Length; i++) {
            if (logs[i] == "./")
                continue;
            if (logs[i] == "../") {
                if (stack.Count != 0) {
                    stack.Pop();
                }

            }

            else
                stack.Push(logs[i]);
        }
        return stack.Count;
    }
}