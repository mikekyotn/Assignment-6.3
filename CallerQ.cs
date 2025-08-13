using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6._3
{
    //Queue is FIFO; Linked List implementation of Queue
    internal class CallerQ
    {
        Node front;
        Node rear;
        int size;
        //constructor
        public CallerQ()
        {
            front = null;
            rear = null;
            size = 0;
        }
        
        public bool IsEmpty()
        {
            return size == 0;
        }
        //O(1): Add new caller to end of the queue
        public void Enqueue (Caller caller)
        {
            Node newNode = new Node(caller);
            if (IsEmpty())
                front = newNode;       
            else
                rear.next = newNode;
            
            rear = newNode;
            size++;
        }
        //O(1): Front of line caller is being serviced so remove from queue 
        public void Dequeue()
        {
            if (IsEmpty())
            {
                Console.WriteLine("The queue is empty. There are no callers for servicing.");
                return;
            }
            Console.WriteLine($"Now servicing caller ID {front.callerInfo.IdNumber}: {front.callerInfo.FirstName}");
            front = front.next;
            size--;
            if (IsEmpty())
                rear = null;
        }

        //O(n): iterate through queue to print to screen
        public void DisplayQueue()
        {
            if (IsEmpty())
            {
                Console.WriteLine("The queue is empty. There are no callers for servicing.");
                return;
            }
            Node temp = front;
            Console.WriteLine($"The queue contains {size} callers:");
            while (temp != null)
            {
                Console.Write(temp.callerInfo.IdNumber + " ");
                Console.Write(temp.callerInfo.FirstName + " ");
                Console.Write(temp.callerInfo.LastName + " ");
                Console.Write(temp.callerInfo.PhoneNumber + " ");
                Console.WriteLine();
                temp = temp.next;
            }
        }
    }
}
