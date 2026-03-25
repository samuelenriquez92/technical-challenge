using System;
using System.Collections.Generic;

namespace DoublyLinkedListApp
{
    public class DoublyLinkedList<T>
    {
        private DoublyLinkedListNode<T> head;
        private DoublyLinkedListNode<T> tail;
        private int count;

        public void InsertHead(T data)
        {
            var newNode = new DoublyLinkedListNode<T>(data);
            if (head == null)
            {
                head = tail = newNode;
            }
            else
            {
                newNode.Next = head;
                head.Prev = newNode;
                head = newNode;
            }
            count++;
        }

        public void InsertTail(T data)
        {
            var newNode = new DoublyLinkedListNode<T>(data);
            if (tail == null)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
            count++;
        }

        public bool RemoveByValue(T data)
        {
            var current = head;
            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Data, data))
                {
                    RemoveNode(current);
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        public bool RemoveAt(int index)
        {
            if (index < 0 || index >= count) return false;
            var current = head;
            for (int i = 0; i < index; i++)
                current = current.Next;
            RemoveNode(current);
            return true;
        }

        private void RemoveNode(DoublyLinkedListNode<T> node)
        {
            if (node.Prev != null)
                node.Prev.Next = node.Next;
            else
                head = node.Next;
            if (node.Next != null)
                node.Next.Prev = node.Prev;
            else
                tail = node.Prev;
            count--;
        }

        public void RemoveDuplicates()
        {
            var set = new HashSet<T>();
            var current = head;
            while (current != null)
            {
                if (set.Contains(current.Data))
                {
                    var toRemove = current;
                    current = current.Next;
                    RemoveNode(toRemove);
                }
                else
                {
                    set.Add(current.Data);
                    current = current.Next;
                }
            }
        }

        public int IndexOf(T data)
        {
            int index = 0;
            var current = head;
            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Data, data))
                    return index;
                current = current.Next;
                index++;
            }
            return -1;
        }

        public int Size() => count;

        public void PrintList()
        {
            var current = head;
            while (current != null)
            {
                Console.Write(current.Data + (current.Next != null ? " <-> " : "\n"));
                current = current.Next;
            }
        }
    }
}
