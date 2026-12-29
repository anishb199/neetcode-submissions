public class Solution {
    public bool IsValid(string s) {
        var stack = new Stack<char>();
        var validPairs = new Dictionary<char, char> { { ']', '[' }, { ')', '(' }, { '}', '{' } };
        foreach (char c in s)
            {
                if (!validPairs.ContainsKey(c))
     { 
         stack.Push(c); 
     }
     else if(stack.Count == 0 || stack.Pop() != validPairs[c])
     {
         return false;
     }
 }

 return stack.Count == 0;
    }
}
