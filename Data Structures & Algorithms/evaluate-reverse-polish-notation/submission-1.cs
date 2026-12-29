public class Solution {
    public int EvalRPN(string[] tokens) {
        Stack<int> stack = new();
        foreach(string s in tokens)
        {
            if(int.TryParse(s, out int num))
            {
                stack.Push(num);
            }
            else
            {
                int a = stack.Pop();
                int b = stack.Pop();
                switch(s)
                {
                    case "+": stack.Push(a + b);break;
                    case "-": stack.Push(b-a);break;
                    case "*": stack.Push(b*a);break;
                    case "/": stack.Push(b/a);break;
                }
            }
        }
        return stack.Pop();

    }
}
