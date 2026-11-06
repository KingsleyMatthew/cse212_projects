using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Enqueue Low (priority 1), High (priority 5), then Mid (priority 3), in that order.
    // Dequeue three times.
    // Expected Result: High, Mid, Low (the highest priority comes out first, no matter the order added)
    // Defect(s) Found: FAILED before the fix. High came out three times in a row. Dequeue found the right
    //                   item but never removed it from the queue (the RemoveAt call was missing), so the same
    //                   item was returned every time. Fixed by calling _queue.RemoveAt(highPriorityIndex).
    public void TestPriorityQueue_1()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Low", 1);
        priorityQueue.Enqueue("High", 5);
        priorityQueue.Enqueue("Mid", 3);

        Assert.AreEqual("High", priorityQueue.Dequeue());
        Assert.AreEqual("Mid", priorityQueue.Dequeue());
        Assert.AreEqual("Low", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Enqueue First (priority 5), Second (priority 5), then Third (priority 2).
    // Two items tie for the highest priority. Dequeue three times.
    // Expected Result: First, Second, Third (ties are broken FIFO, so the one closest to the front wins)
    // Defect(s) Found: FAILED before the fix. Second came out before First. The comparison used >= so a
    //                   later item with an equal priority replaced the earlier one as the "highest".
    //                   Fixed by changing >= to > so the first item with the highest priority is kept.
    public void TestPriorityQueue_2()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("First", 5);
        priorityQueue.Enqueue("Second", 5);
        priorityQueue.Enqueue("Third", 2);

        Assert.AreEqual("First", priorityQueue.Dequeue());
        Assert.AreEqual("Second", priorityQueue.Dequeue());
        Assert.AreEqual("Third", priorityQueue.Dequeue());
    }

    // Add more test cases as needed below.

    [TestMethod]
    // Scenario: Enqueue A (priority 1), B (priority 2), then C (priority 9). The highest priority item
    // is the LAST one in the queue. Dequeue three times.
    // Expected Result: C, B, A
    // Defect(s) Found: FAILED before the fix. B came out first instead of C. The search loop stopped one
    //                   item early (index < _queue.Count - 1), so it never looked at the last item in the
    //                   queue. Fixed by changing the loop condition to index < _queue.Count.
    public void TestPriorityQueue_HighestPriorityAtBack()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("A", 1);
        priorityQueue.Enqueue("B", 2);
        priorityQueue.Enqueue("C", 9);

        Assert.AreEqual("C", priorityQueue.Dequeue());
        Assert.AreEqual("B", priorityQueue.Dequeue());
        Assert.AreEqual("A", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Create a new queue and call Dequeue without adding anything.
    // Expected Result: An InvalidOperationException is thrown with the message "The queue is empty."
    // Defect(s) Found: None. This test passed both before and after the fixes.
    public void TestPriorityQueue_EmptyQueue()
    {
        var priorityQueue = new PriorityQueue();

        var exception = Assert.ThrowsException<InvalidOperationException>(() => priorityQueue.Dequeue());
        Assert.AreEqual("The queue is empty.", exception.Message);
    }

    [TestMethod]
    // Scenario: Enqueue a single item (Only, priority 1), Dequeue it, then Dequeue again.
    // Expected Result: The first Dequeue returns Only. The second Dequeue throws an InvalidOperationException
    // with the message "The queue is empty." because the item was really removed.
    // Defect(s) Found: FAILED before the fix. The second Dequeue returned Only again instead of throwing,
    //                   because the item was never removed (same missing RemoveAt defect as the first test).
    public void TestPriorityQueue_EmptiesAfterDequeue()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Only", 1);

        Assert.AreEqual("Only", priorityQueue.Dequeue());

        var exception = Assert.ThrowsException<InvalidOperationException>(() => priorityQueue.Dequeue());
        Assert.AreEqual("The queue is empty.", exception.Message);
    }
}
