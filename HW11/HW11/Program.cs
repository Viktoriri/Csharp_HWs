namespace HW11
{
    public class MyList<T>
    {
        private T[] _buffer;
        private int _size;
        private int _capacity;

        public MyList() : this(4) { }

        public MyList(int cap)
        {
            _buffer = new T[cap];
            _capacity = cap;
            _size = 0;
        }

        public int Size => _size;

        public int Capacity
        {
            get => _capacity;
            set
            {
                if (value < _size) _size = value;
                T[] newBuffer = new T[value];
                Array.Copy(_buffer, newBuffer, _size);
                _buffer = newBuffer;
                _capacity = value;
            }
        }

        public void Add(T el)
        {
            if (_size == _capacity)
            {
                int newCap = _capacity == 0 ? 4 : _capacity * 2;
                T[] newBuffer = new T[newCap];
                Array.Copy(_buffer, newBuffer, _size);
                _buffer = newBuffer;
                _capacity = newCap;
            }
            _buffer[_size++] = el;
        }

        public void Erase(int idx)
        {
            for (int i = idx; i < _size - 1; i++)
                _buffer[i] = _buffer[i + 1];
            _buffer[--_size] = default!;
        }
        public T this[int index]
        {
            get => _buffer[index];
            set => _buffer[index] = value;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
