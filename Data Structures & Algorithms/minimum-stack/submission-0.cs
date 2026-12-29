public class MinStack {

    private List<int> _Stack;

    private List<int> _Minimums;

    public MinStack() {
        _Stack = new List<int>();
        _Minimums = new List<int>();
    }
    
    public void Push(int val) {
        _Stack.Insert(0, val);
        if (_Minimums.Count == 0 || val <= _Minimums[0])
        {
            _Minimums.Insert(0, val);
        }
    }
    
    public void Pop() {
        var val = _Stack[0];
        _Stack.RemoveAt(0);
        if (val == _Minimums[0])
        {
            _Minimums.RemoveAt(0);
        }
    }
    
    public int Top() {
        return _Stack[0];
    }
    
    public int GetMin() {
        return _Minimums[0];
    }
}
