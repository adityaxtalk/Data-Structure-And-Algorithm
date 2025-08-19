# Singly Linked List in C\#

A C# implementation of a **singly linked list** with basic and advanced operations, designed for learning and practical use.

---

## Features

* Add, remove, and retrieve elements
* Reverse linked lists
* Detect cycles and find cycle start
* Palindrome check
* Merge and manipulate lists
* Swap nodes, rotate lists, and reorder nodes

---

## Table of Methods

| Method                                                | Description                                           |
| ----------------------------------------------------- | ----------------------------------------------------- |
| `Get(int index)`                                      | Returns the value at the given index.                 |
| `AddAtHead(int val)`                                  | Adds a node at the beginning of the list.             |
| `AddAtTail(int val)`                                  | Adds a node at the end of the list.                   |
| `AddAtIndex(int index, int val)`                      | Adds a node at a specific index.                      |
| `DeleteAtIndex(int index)`                            | Deletes a node at a specific index.                   |
| `MiddleNode(Node head)`                               | Returns the middle node of the list.                  |
| `ReverseList(Node head)`                              | Reverses the linked list.                             |
| `HasCycle(Node head)`                                 | Checks for a cycle using a `HashSet`.                 |
| `HasCycleFloyd(Node head)`                            | Checks for a cycle using Floyd’s algorithm.           |
| `DetectCycleNode(Node head)`                          | Returns the node where a cycle begins.                |
| `IsPalindrome(Node head)`                             | Checks if the linked list is a palindrome.            |
| `IntersectionOfLinkedList(Node head, Node second)`    | Finds intersection node of two lists.                 |
| `RemoveNode(Node head, int val)`                      | Removes all occurrences of a value.                   |
| `RemoveNthNodeFromEndOfList(Node head, int n)`        | Removes the nth node from the end (two-pass).         |
| `RemoveNthNodeFromEndOfListOnePass(Node head, int n)` | Removes the nth node from the end (one-pass).         |
| `DeleteDuplicates(Node head)`                         | Deletes duplicates from a sorted list.                |
| `OddEvenList(Node head)`                              | Reorders nodes: odd-indexed first, then even-indexed. |
| `AddTwoNumbers(Node l1, Node l2)`                     | Adds two numbers represented by linked lists.         |
| `MergeTwoLists(Node list1, Node list2)`               | Merges two sorted linked lists.                       |
| `RotateRight(Node head, int k)`                       | Rotates the list to the right by `k` positions.       |
| `SwapPairs(Node head)`                                | Swaps adjacent nodes iteratively.                     |
| `SwapPairsRecursively(Node head)`                     | Swaps adjacent nodes recursively.                     |

---

## Usage Example

```csharp
using Data_Structure_And_Algorithm.LinkedList;

class Program
{
    static void Main()
    {
        LinkedList list = new LinkedList();
        list.AddAtHead(1);
        list.AddAtTail(2);
        list.AddAtTail(3);
        list.AddAtIndex(1, 4); // List: 1 -> 4 -> 2 -> 3

        Console.WriteLine(list.Get(2)); // Output: 2

        list.DeleteAtIndex(1); // List: 1 -> 2 -> 3

        Node reversed = LinkedList.ReverseList(list.Head);
        Node middle = LinkedList.MiddleNode(list.Head);
        Console.WriteLine(reversed.val); // Output: 3
        Console.WriteLine(middle.val);   // Output: 2

        bool isPalindrome = LinkedList.IsPalindrome(list.Head);
        Console.WriteLine(isPalindrome); // false
    }
}
```
