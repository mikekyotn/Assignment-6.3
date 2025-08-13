namespace Assignment_6._3
{
    //A program to manage a call queue of customers using self-created Queue.
    //Creates a queue of callers with methods to enqueue, iterate over elements and dequeue.
    //Must use Linked List: Nodes are Class of Callers
    //Status: Complete
    internal class Program
    {
        static void Main(string[] args)
        {
            Caller j101 = new Caller(101, "James", "Johnson", 4231112222);
            Caller s102 = new Caller(102, "Steven", "Smith", 8082224444);
            Caller e103 = new Caller(103, "Evan", "Earnst", 6158889999);
            Caller m201 = new Caller(201, "Mike", "Martin", 3037772222);
            CallerQ q = new();

            q.Enqueue(j101);
            q.Enqueue(s102);
            q.Enqueue(e103);
            q.DisplayQueue(); //3 callers
            q.Dequeue();
            q.DisplayQueue(); //2 callers
            q.Dequeue();
            q.Dequeue();
            q.Dequeue(); //no callers
            q.DisplayQueue(); //no callers
            q.Enqueue(m201);
            q.DisplayQueue();

            Console.ReadKey();            
        }
    }
}
