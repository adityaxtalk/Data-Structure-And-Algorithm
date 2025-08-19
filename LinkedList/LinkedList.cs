
using System.Xml.Linq;

namespace Data_Structure_And_Algorithm.LinkedList
{

    /// <summary>
    /// Node class for LinkedList.
    /// </summary>
    public class Node
    {
        public int val;

        public Node next;

        public Node(int val)
        {
            this.val = val;
        }

    }

    /// <summary>
    /// LinkedList class that implements operations of a singly linked list.
    /// </summary>
    public class LinkedList
    {
        

        private Node head;

        private int size;


        /// <summary>
        /// Constructor for LinkedList.
        /// </summary>
        public LinkedList()
        {
            this.head = null;
            this.size = 0;

        }

        /// <summary>
        /// Gets the element at the specified index.
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public int Get(int index)
        {
            if (index < 0 || index >= size) return -1; // Index out of bounds
            Node current = head;
            for (int i=0; i<index; i++)
            {
                current = current.next;

            }

            return current.val;
        }

        /// <summary>
        /// Adds a new element at the start of the LinkedList.
        /// </summary>
        /// <param name="val"></param>
        public void AddAtHead(int val) {
            Node newNode = new Node(val);
            newNode.next = head;
            head = newNode;
            size++;
        }


        /// <summary>
        /// Add a new element at the end of the LinkedList.
        /// </summary>
        /// <param name="val"></param>
        public void AddAtTail(int val)
        {
            Node newNode = new Node(val);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.next != null)
                {
                    current = current.next;
                }

                current.next = newNode;
            }
            size++;
        }

        /// <summary>
        /// Adds a new element at the specified index.
        /// </summary>
        /// <param name="index"></param>
        /// <param name="val"></param>
        public void AddAtIndex(int index, int val) {
            if (index < 0 || index > size) return; // Index out of bounds
            if (index == 0)
            {
                AddAtHead(val);
                return;
            }
            if (index == size)
            {
                AddAtTail(val);
                return;
            }

            Node current = head;

            for (int i =0; i< index -1; i++)
            {
                current = current.next;
            }

            Node newNode = new Node(val);
            newNode.next = current.next;
            current.next = newNode;

            size++;

        }

        /// <summary>
        /// Deletes the element at the specified index.
        /// </summary>
        /// <param name="index"></param>
        public void DeleteAtIndex(int index)
        {
            if (index < 0 || index >= size) return; // Index out of bounds
            if (index == 0)
            {
                head = head.next;
            }
            else
            {
                Node current = head;
                for (int i =0; i< index -1; i++)
                {
                    current = current.next;
                }

                current.next = current.next?.next; 
            }

            size--;
        }


        /// <summary>
        /// Finds the middle node of the LinkedList.
        /// </summary>
        /// <returns></returns>
        public static Node MiddleNode(Node head)
        {
            Node slow = head;
            Node fast = head;

            while (fast!= null && fast.next != null)
            {
                slow = slow.next;
                fast = fast.next.next;
            }

            return slow;
        }

        /// <summary>
        /// Reverses the LinkedList.
        /// </summary>
        /// <returns></returns>
        public static Node ReverseList(Node head)
        {

            Node prev = null;
            Node current = head;

            while (current != null)
            {
                Node next = current.next;
                current.next = prev;
                prev = current;
                current = next;
            }

            return prev;
        }

        /// <summary>
        /// Checks if the LinkedList has a cycle using HashSet.
        /// Time Complexity: O(n), Space Complexity: O(n)
        /// </summary>
        /// <returns></returns>
        public static bool HasCycle(Node head)
        {
            HashSet<Node> visited = new HashSet<Node>();

            Node current = head;
            while (current != null)
            {
                if (visited.Contains(current))
                {
                    return true; // Cycle detected
                }

                visited.Add(current);
                current = current.next;
            }

            return false;
        }


        /// <summary>
        /// Checks if the LinkedList has a cycle using Floyd's Tortoise and Hare algorithm.
        /// </summary>
        /// <returns></returns>
        public static bool HasCycleFloyd(Node head) {
            if (head == null || head.next == null) return false;

            Node slow = head;
            Node fast = head;

            while(fast != null && fast.next != null)
            {
                slow = slow.next;
                fast = fast.next.next;
                if (slow == fast) {
                    return true;
                }
                
            }

            return false; // No cycle detected
        }

        /// <summary>
        /// Detects the node where the cycle begins in the LinkedList using Floyd's Tortoise and Hare algorithm.
        /// </summary>
        /// <returns></returns>
        public static Node DetectCycleNode(Node head) {
            if (head == null || head.next == null) return null;
            Node slow= head;
            Node fast = head;
            bool hasCycle = false;
            while (fast != null && fast.next != null) {

                slow = slow.next;
                fast = fast.next.next;
                if (slow == fast) {
                    
                    hasCycle = true;
                    break;
                }

            }

            if (hasCycle)
            {
                slow = head;
                while (slow != fast)
                {
                    slow = slow.next;
                    fast = fast.next;
                }

                return slow;
            }
            return null;
        }


        /// <summary>
        /// Check if the linked list is a palindrome.
        /// </summary>
        /// <param name="head"></param>
        /// <returns></returns>
        public static bool IsPalindrome(Node head)
        {
            

            // Find the middle of the LinkedList
            Node middleNode = MiddleNode(head);

            // Reverse the second half of the LinkedList
            Node reversedSecondHalf = ReverseList(middleNode);
            
            // Compare the reversed second half with the first half
            Node first = head;
            Node second = reversedSecondHalf;

            while (second != null) { 
              if (first.val != second.val)
                {
                    return false; // Not a palindrome
                }
                first = first.next;
                second = second.next;
            }
            return true;
        }


        /// <summary>
        /// Find the intersection of two linked lists.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static Node IntersectionOfLinkedList(Node head, Node second)
        {
            if (head == null || second == null) return null;
            Node current1 = head;
            Node current2 = second;
            int length1 = 0;
            int length2 = 0;

            while (current1 != null)
            {
                current1 = current1.next;
                length1++;
            }

            while (current2 != null)
            {
                current2 = current2.next;
                length2++;
            }

            // Reset pointers to the heads of the lists
            current1 = head;
            current2 = second;

            int lengthDiff;
            Node longerList, smallerList;
            // Move the pointer of the longer list ahead by the difference in lengths

            if (length1 > length2)
            {
                lengthDiff = length1 -length2;
                longerList = head;
                smallerList = second;
            }
            else
            {
                lengthDiff = length2 - length1;
                longerList = second;
                smallerList = head;
            }

            for (int i =0; i< lengthDiff; i++)
            {
                longerList = longerList.next;
            }

            // Traverse both lists together until they meet
            while (longerList != null && smallerList != null)
            {
                if (longerList == smallerList)
                {
                    return longerList;
                }
                longerList = longerList.next;
                smallerList = smallerList.next;
            }

            return null;
        }

        /// <summary>
        /// Removes all occurrences of a given value from the LinkedList.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public static Node RemoveNode(Node head, int val)
        {
            if (head == null) return null;

            Node sentinel = new Node(-1);

            sentinel.next = head;
            Node current = sentinel;
            while (current != null && current.next != null)
            {
                if (current.next.val == val)
                {
                    current.next = current.next.next;
                }
                else { 
                  current = current.next;
                }
            }

           return sentinel.next;
        }


        /// <summary>
        /// Removes the nth node from the end of the LinkedList using two pass.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="n"></param>
        /// <returns></returns>
        public static Node RemoveNthNodeFromEndOfList(Node head, int n) {
            if (head == null || n<=0) return head;

            Node sentinel = new Node(-1);
            sentinel.next = head;

            int length = 0;
            Node current= head;
            while(current != null)
            {
                length++;
                current = current.next;
            }

            current = sentinel;
            for (int i = 0; i < length - n; i++)
            {
                current = current.next;
            }

            current.next = current.next.next;
            return sentinel.next;
        }


        /// <summary>
        /// Removes the nth node from the end of the LinkedList using one pass.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="n"></param>
        /// <returns></returns>
        public static Node RemoveNthNodeFromEndOfListOnePass(Node head, int n) { 
          Node sentinel = new Node(-1);
          sentinel.next = head;

          Node first = sentinel;

            for (int i = 0; i < n; i++) { 
              first = first.next;
            }

            Node second = sentinel;
            while (first.next != null) {
                first = first.next;
                second = second.next;
            }

            second.next = second.next?.next;
            
            return sentinel.next;

        }

        /// <summary>
        /// Deletes duplicates from a sorted LinkedList.
        /// </summary>
        /// <param name="head"></param>
        /// <returns></returns>
        public static Node DeleteDuplicates(Node head) { 
          Node temp= head;
            while (temp != null && temp.next != null) { 
               if (temp.val == temp.next.val) {
                    // Skip the duplicate node
                    temp.next = temp.next.next;
                }
                else {
                    // Move to the next node
                    temp = temp.next;
                }
            }
            return head; // Return the modified list

        }

        /// <summary>
        /// Program to rearrange the LinkedList such that all odd indexed nodes come before even indexed nodes.
        /// </summary>
        /// <param name="head"></param>
        /// <returns></returns>
        public static Node OddEvenList(Node head) {
            if (head == null || head.next == null) return head;
            Node odd = head, even = head.next, evenHead=head.next;

            while (even != null && even.next != null) {
                odd.next = even.next;
                odd = odd.next;

                even.next = odd.next;
                even = even.next;
            }
            
            odd.next = evenHead; // Connect the end of odd list to the head of even list

            return head; // Return the modified list
        }
        /// <summary>
        /// Program to add two numbers represented by linked lists.
        /// </summary>
        /// <param name="l1"></param>
        /// <param name="l2"></param>
        /// <returns></returns>
        public static Node AddTwoNumbers(Node l1, Node l2)
        {
            Node sentinel = new Node(-1);
            Node temp = sentinel;


            int carry = 0;
            while (l1 != null && l2 != null)
            {
                int sum = (l1.val + l2.val + carry);
                carry = sum / 10;
                l1 = l1.next;
                l2 = l2.next;
                temp.next = new Node(sum % 10);
                temp = temp.next;
            }

            while (l1 != null)
            {
                int sum = (l1.val + carry);
                carry = sum / 10;
                l1 = l1.next;
                temp.next = new Node(sum % 10);
                temp = temp.next;
            }

            while (l2 != null)
            {
                int sum = (l2.val + carry);
                carry = sum / 10;
                l2 = l2.next;
                temp.next = new Node(sum % 10);
                temp = temp.next;
            }

            if (carry > 0)
            {
                temp.next = new Node(carry);
            }

            return sentinel.next;
        }

        /// <summary>
        /// Merges two sorted linked lists into one sorted linked list.
        /// </summary>
        /// <param name="list1"></param>
        /// <param name="list2"></param>
        /// <returns></returns>
        public static Node MergeTwoLists(Node list1, Node list2)
        {
            Node sentinel = new Node(-1);
            if (list1 == null) return list2;
            if (list2 == null) return list1;
            Node temp = sentinel;
            while (list1 != null && list2 != null)
            {
                if (list1.val <= list2.val)
                {
                    temp.next = new Node(list1.val);
                    list1 = list1.next;
                    temp = temp.next;
                }
                else
                {
                    temp.next = new Node(list2.val);
                    list2 = list2.next;
                    temp = temp.next;
                }
            }

            while (list1 != null)
            {
                temp.next = new Node(list1.val);
                list1 = list1.next;
                temp = temp.next;
            }

            while (list2 != null)
            {

                temp.next = new Node(list2.val);
                list2 = list2.next;
                temp = temp.next;
            }

            return sentinel.next;
        }

        /// <summary>
        /// Rotates the linked list to the right by k places.
        /// </summary>
        /// <param name="head"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public static Node RotateRight(Node head, int k)
        {

            if (head == null || head.next == null || k == 0)
            {
                return head;
            }

            Node tail = head;
            int length = 1;
            while (tail.next != null)
            {
                tail = tail.next;
                length++;
            }

            k = k % length;

            if (k == 0)
            {
                return head;
            }

            Node newTail = head;
            for (int i = 0; i < length - k - 1; i++)
            {
                newTail = newTail.next;
            }
            Node newHead = newTail.next;
            newTail.next = null;
            tail.next = head;
            return newHead;
        }

        /// <summary>
        /// Swap pair nodes iteratively
        /// </summary>
        /// <param name="head"></param>
        /// <returns></returns>
        public static Node SwapPairs(Node head)
        {
            if (head == null || head.next == null)
            {
                return head;
            }
            Node sentinel = new Node(-1);
            sentinel.next = head;
            Node temp = sentinel;

            while (temp.next != null && temp.next.next != null)
            {

                Node first = temp.next, second = temp.next.next;
                temp.next = second;
                first.next = second.next;
                second.next = first;
                temp = first;
            }


            return sentinel.next;
        }


        /// <summary>
        /// Swap pair nodes recursively
        /// </summary>
        /// <param name="head"></param>
        /// <returns></returns>
        public static Node SwapPairsRecursively(Node head)
        {
            if (head == null || head.next == null)
            {
                return head;
            }
            Node first = head, second = head.next;
            Node temp = SwapPairsRecursively(second.next);
            first.next = temp;
            second.next = first;
            return second;
        }
    }
}
