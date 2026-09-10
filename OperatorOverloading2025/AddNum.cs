using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperatorOverloading2025
{
    class AddNum
    {
        public int Value { get; set; }
        public int Next { get; set; }

        public AddNum(int value, int next)
        {
            Value = value;
            Next = next;
        }

        //Mehthod redefines + adds 2 objects
        //Needs the operator keyword and +
        public static AddNum operator +(AddNum left, AddNum right)
        {
            return new AddNum(left.Next + right.Value, left.Value + right.Value);
        }

    }
}
