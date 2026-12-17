public class Solution {
    public string MakeGood(string s) {
        var stack = new Stack<char>();
        foreach (var c in s) {
            if (stack.Count == 0) {
                stack.Push(c);
                continue;
            }

            if (validPair(stack.Peek(), c))
                stack.Pop();
            else
                stack.Push(c);
        }

        return string.Join("", stack.Reverse());
    }

    bool validPair(char a, char b) {
        return char.ToLower(a) == char.ToLower(b) &&
               ((char.IsUpper(a) && char.IsLower(b)) || (char.IsUpper(b) && char.IsLower(a)));
    }
}
