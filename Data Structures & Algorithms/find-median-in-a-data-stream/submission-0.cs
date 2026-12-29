public class MedianFinder {

    public PriorityQueue<double, double> _MaxHeapLeft;
    public PriorityQueue<double, double> _MinHeapRight;

    public int _ArrayCount;

    public MedianFinder() {
        _ArrayCount = 0;
        _MaxHeapLeft = new PriorityQueue<double, double>(Comparer<double>.Create((x, y) => y.CompareTo(x)));
        _MinHeapRight = new PriorityQueue<double, double>();
    }
    
    public void AddNum(int num) {
        // [1] {1} {1}
        // [1, 2] {1} {2}
        // [0, 1, 2] {1} {1}
        // [-1, 0, 1, 2] {0} {1}
        // [1, 2, 3] {2} {2}
        // [1, 2, 3, 4] {2} {3} requires pop from right
        // [0, 1, 2, 3, 4] {2} {2}
        if (_ArrayCount == 0)
        {
            _MinHeapRight.Enqueue(num, num);
            _MaxHeapLeft.Enqueue(num, num);
        }
        else if (num > _MaxHeapLeft.Peek())
        {
            if (_ArrayCount % 2 == 1)
            {
                var val = _MinHeapRight.Dequeue();
                Console.WriteLine($"Dequeued {val} from right min heap");
            }

            Console.WriteLine($"Enqueing {num} to right min heap");

            _MinHeapRight.Enqueue(num, num);

            if (_ArrayCount % 2 == 0)
            {
                var nuMinRight = _MinHeapRight.Peek();
                Console.WriteLine($"Enqueing {nuMinRight} to left max heap");
                _MaxHeapLeft.Enqueue(nuMinRight, nuMinRight);
            }
        }
        else
        {
            if (_ArrayCount % 2 == 1)
            {
                var _ = _MaxHeapLeft.Dequeue();
            }

            _MaxHeapLeft.Enqueue(num, num);

            if (_ArrayCount % 2 == 0)
            {
                var nuMaxLeft = _MaxHeapLeft.Peek();
                _MinHeapRight.Enqueue(nuMaxLeft, nuMaxLeft);
            }
        }
        _ArrayCount++;
    }
    
    public double FindMedian() {
        var maxLeft = _MaxHeapLeft.Peek();
        var minRight =  _MinHeapRight.Peek();
        var median = (maxLeft + minRight) / 2.0;
        Console.WriteLine($"maxLeft: {maxLeft}, minRight: {minRight}, median: {median}");


        return median;
    }
}
