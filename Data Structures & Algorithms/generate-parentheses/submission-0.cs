public class Solution {  
    public List<string> GenerateParenthesis(int n) {
        List<string> res = new();
        string s = "";
        Helper(0, 0, n, res, s);
        return res;
    }

    public void Helper(int openP, int closeP, int n, List<string> res, string s)
    {
        if(openP == n && openP == closeP)
        {
            res.Add(s);
            return;
        }
        if(openP < n)
        {
            Helper(openP + 1, closeP, n, res, s + '(');
        }
        if(closeP < openP)
        {
            Helper(openP, closeP + 1, n, res, s + ')');
        }
    }
}
