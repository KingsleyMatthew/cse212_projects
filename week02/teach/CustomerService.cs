/// <summary>
/// Maintain a Customer Service Queue.  Allows new customers to be 
/// added and allows customers to be serviced.
/// </summary>
public class CustomerService {
    public static void Run() {
        // Example code to see what's in the customer service queue:
        // var cs = new CustomerService(10);
        // Console.WriteLine(cs);

        // Test Cases

        // Test 1
        // Scenario: Create a queue with a max size of 5. Add Bob and then Sue, then serve two customers.
        // Expected Result: Bob (111)  : Broken screen
        //                  Sue (222)  : Lost password
        //                  (first in, first out: the first customer added is the first customer served)
        Console.WriteLine("Test 1");
        var cs = new CustomerService(5);
        AddCustomer(cs, "Bob", "111", "Broken screen");
        AddCustomer(cs, "Sue", "222", "Lost password");
        cs.ServeCustomer();
        cs.ServeCustomer();
        // Defect(s) Found: ServeCustomer removed the front customer BEFORE reading it, so it displayed the
        //                  next customer (Sue) instead of Bob. On the second call the list was empty, so
        //                  _queue[0] crashed with an ArgumentOutOfRangeException. Fixed by reading the
        //                  customer at index 0 first and then removing it.

        Console.WriteLine("=================");

        // Test 2
        // Scenario: Create an empty queue and try to serve a customer.
        // Expected Result: An error message is displayed ("No Customers in the queue.") and the program keeps running.
        Console.WriteLine("Test 2");
        cs = new CustomerService(5);
        cs.ServeCustomer();
        // Defect(s) Found: There was no check for an empty queue, so RemoveAt(0) crashed with an
        //                  ArgumentOutOfRangeException instead of showing an error message. Fixed by checking
        //                  _queue.Count first and displaying "No Customers in the queue." when it is empty.

        Console.WriteLine("=================");

        // Test 3
        // Scenario: Create queues with a max size of 0, -5, and 5.
        // Expected Result: [size=0 max_size=10 => ]
        //                  [size=0 max_size=10 => ]
        //                  [size=0 max_size=5 => ]
        //                  (a size of 0 or less defaults to 10; a valid size is kept)
        Console.WriteLine("Test 3");
        Console.WriteLine(new CustomerService(0));
        Console.WriteLine(new CustomerService(-5));
        Console.WriteLine(new CustomerService(5));
        // Defect(s) Found: None. The constructor already handled this requirement correctly.

        Console.WriteLine("=================");

        // Test 4
        // Scenario: Create a queue with a max size of 2. Try to add three customers (Ann, Ben, Cal).
        // Expected Result: "Maximum Number of Customers in Queue." is displayed when adding Cal, and the queue
        //                  stays at 2 customers:
        //                  [size=2 max_size=2 => Ann (1)  : No signal, Ben (2)  : Billing error]
        Console.WriteLine("Test 4");
        cs = new CustomerService(2);
        AddCustomer(cs, "Ann", "1", "No signal");
        AddCustomer(cs, "Ben", "2", "Billing error");
        AddCustomer(cs, "Cal", "3", "Slow internet");
        Console.WriteLine(cs);
        // Defect(s) Found: The full-queue check used _queue.Count > _maxSize, so a queue with a max size of 2
        //                  accepted a third customer (size=3). A queue is full when Count reaches _maxSize,
        //                  so the check must be >=.

        Console.WriteLine("=================");

        // Add more Test Cases As Needed Below
    }

    /// <summary>
    /// Test helper: supplies the answers to the prompts in AddNewCustomer so a test can add
    /// a customer without anyone typing at the keyboard.
    /// </summary>
    private static void AddCustomer(CustomerService cs, string name, string accountId, string problem) {
        Console.SetIn(new StringReader($"{name}\n{accountId}\n{problem}\n"));
        cs.AddNewCustomer();
        Console.WriteLine(); // finish the line left open by the prompts
    }

    private readonly List<Customer> _queue = new();
    private readonly int _maxSize;

    public CustomerService(int maxSize) {
        if (maxSize <= 0)
            _maxSize = 10;
        else
            _maxSize = maxSize;
    }

    /// <summary>
    /// Defines a Customer record for the service queue.
    /// This is an inner class.  Its real name is CustomerService.Customer
    /// </summary>
    private class Customer {
        public Customer(string name, string accountId, string problem) {
            Name = name;
            AccountId = accountId;
            Problem = problem;
        }

        private string Name { get; }
        private string AccountId { get; }
        private string Problem { get; }

        public override string ToString() {
            return $"{Name} ({AccountId})  : {Problem}";
        }
    }

    /// <summary>
    /// Prompt the user for the customer and problem information.  Put the 
    /// new record into the queue.
    /// </summary>
    private void AddNewCustomer() {
        // Verify there is room in the service queue
        if (_queue.Count >= _maxSize) {
            Console.WriteLine("Maximum Number of Customers in Queue.");
            return;
        }

        Console.Write("Customer Name: ");
        var name = Console.ReadLine()!.Trim();
        Console.Write("Account Id: ");
        var accountId = Console.ReadLine()!.Trim();
        Console.Write("Problem: ");
        var problem = Console.ReadLine()!.Trim();

        // Create the customer object and add it to the queue
        var customer = new Customer(name, accountId, problem);
        _queue.Add(customer);
    }

    /// <summary>
    /// Dequeue the next customer and display the information.
    /// </summary>
    private void ServeCustomer() {
        // Verify there is someone to serve
        if (_queue.Count <= 0) {
            Console.WriteLine("No Customers in the queue.");
            return;
        }

        // Read the next customer first, then remove them from the front of the queue
        var customer = _queue[0];
        _queue.RemoveAt(0);
        Console.WriteLine(customer);
    }

    /// <summary>
    /// Support the WriteLine function to provide a string representation of the
    /// customer service queue object. This is useful for debugging. If you have a 
    /// CustomerService object called cs, then you run Console.WriteLine(cs) to
    /// see the contents.
    /// </summary>
    /// <returns>A string representation of the queue</returns>
    public override string ToString() {
        return $"[size={_queue.Count} max_size={_maxSize} => " + string.Join(", ", _queue) + "]";
    }
}