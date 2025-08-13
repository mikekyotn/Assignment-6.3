using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6._3
{
    class Node
    {
        public Caller callerInfo;
        public Node next;
        public Node(Caller newCallerInfo)
        {
            callerInfo = newCallerInfo;
            next = null;
        }
    }
}
