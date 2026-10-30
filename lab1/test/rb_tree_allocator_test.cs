using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

enum NodeColor { Red, Black }

sealed class AllocNode
{
    public long Id;
    public int Size;
    public NodeColor Color;
    public AllocNode? Left, Right, Parent;

    public AllocNode(long id, int size)
    {
        Id = id;
        Size = size;
        Color = NodeColor.Red;
    }
}

sealed class RBTreeAllocator
{
    AllocNode? _root;
    long _nextId = 1;
    int _allocatedBytes;
    readonly Dictionary<long, byte[]> _blocks = new Dictionary<long, byte[]>();

    public int AllocatedBytes => _allocatedBytes;
    public bool IsEmpty => _root == null;

    public long Allocate(int size)
    {
        if (size <= 0) return 0;
        long id = _nextId++;
        _blocks[id] = new byte[size];
        Insert(new AllocNode(id, size));
        _allocatedBytes += size;
        return id;
    }

    public void Deallocate(long id)
    {
        if (id == 0) return;
        AllocNode? node = Find(_root, id);
        if (node == null)
            throw new InvalidOperationException("unknown id");
        _allocatedBytes -= node.Size;
        _blocks.Remove(id);
        Remove(node);
    }

    static bool IsRed([NotNullWhen(true)] AllocNode? n) => n != null && n.Color == NodeColor.Red;

    void RotateLeft(AllocNode x)
    {
        AllocNode y = x.Right ?? throw new InvalidOperationException("left rotation requires a right child");
        x.Right = y.Left;
        if (y.Left != null) y.Left.Parent = x;
        y.Parent = x.Parent;
        if (x.Parent == null) _root = y;
        else if (x == x.Parent.Left) x.Parent.Left = y;
        else x.Parent.Right = y;
        y.Left = x;
        x.Parent = y;
    }

    void RotateRight(AllocNode y)
    {
        AllocNode x = y.Left ?? throw new InvalidOperationException("right rotation requires a left child");
        y.Left = x.Right;
        if (x.Right != null) x.Right.Parent = y;
        x.Parent = y.Parent;
        if (y.Parent == null) _root = x;
        else if (y == y.Parent.Left) y.Parent.Left = x;
        else y.Parent.Right = x;
        x.Right = y;
        y.Parent = x;
    }

    void Insert(AllocNode z)
    {
        AllocNode? y = null;
        AllocNode? x = _root;
        while (x != null)
        {
            y = x;
            x = z.Id < x.Id ? x.Left : x.Right;
        }
        z.Parent = y;
        if (y == null) _root = z;
        else if (z.Id < y.Id) y.Left = z;
        else y.Right = z;
        FixInsert(z);
    }

    void FixInsert(AllocNode z)
    {
        while (z.Parent is { Color: NodeColor.Red } parent)
        {
            AllocNode grandparent = parent.Parent
                ?? throw new InvalidOperationException("red parent cannot be the root");

            if (parent == grandparent.Left)
            {
                AllocNode? uncle = grandparent.Right;
                if (uncle is { Color: NodeColor.Red })
                {
                    parent.Color = NodeColor.Black;
                    uncle.Color = NodeColor.Black;
                    grandparent.Color = NodeColor.Red;
                    z = grandparent;
                }
                else
                {
                    if (z == parent.Right)
                    {
                        z = parent;
                        RotateLeft(z);
                        parent = z.Parent!;
                        grandparent = parent.Parent!;
                    }
                    parent.Color = NodeColor.Black;
                    grandparent.Color = NodeColor.Red;
                    RotateRight(grandparent);
                }
            }
            else
            {
                AllocNode? uncle = grandparent.Left;
                if (uncle is { Color: NodeColor.Red })
                {
                    parent.Color = NodeColor.Black;
                    uncle.Color = NodeColor.Black;
                    grandparent.Color = NodeColor.Red;
                    z = grandparent;
                }
                else
                {
                    if (z == parent.Left)
                    {
                        z = parent;
                        RotateRight(z);
                        parent = z.Parent!;
                        grandparent = parent.Parent!;
                    }
                    parent.Color = NodeColor.Black;
                    grandparent.Color = NodeColor.Red;
                    RotateLeft(grandparent);
                }
            }
        }
        _root!.Color = NodeColor.Black;
    }

    AllocNode? Find(AllocNode? n, long id)
    {
        while (n != null)
        {
            if (id == n.Id) return n;
            n = id < n.Id ? n.Left : n.Right;
        }
        return null;
    }

    AllocNode Minimum(AllocNode n)
    {
        while (n.Left != null) n = n.Left;
        return n;
    }

    void Transplant(AllocNode u, AllocNode? v)
    {
        if (u.Parent == null) _root = v;
        else if (u == u.Parent.Left) u.Parent.Left = v;
        else u.Parent.Right = v;
        if (v != null) v.Parent = u.Parent;
    }

    void Remove(AllocNode z)
    {
        AllocNode y = z;
        NodeColor yOrig = y.Color;
        AllocNode? x, xParent;

        if (z.Left == null)
        {
            x = z.Right; xParent = z.Parent;
            Transplant(z, z.Right);
        }
        else if (z.Right == null)
        {
            x = z.Left; xParent = z.Parent;
            Transplant(z, z.Left);
        }
        else
        {
            y = Minimum(z.Right);
            yOrig = y.Color;
            x = y.Right;
            if (y.Parent == z)
            {
                xParent = y;
                if (x != null) x.Parent = y;
            }
            else
            {
                xParent = y.Parent;
                Transplant(y, y.Right);
                y.Right = z.Right;
                if (y.Right != null) y.Right.Parent = y;
            }
            Transplant(z, y);
            y.Left = z.Left;
            if (y.Left != null) y.Left.Parent = y;
            y.Color = z.Color;
        }
        if (yOrig == NodeColor.Black)
            FixDelete(x, xParent);
    }

    void FixDelete(AllocNode? x, AllocNode? parent)
    {
        while (x != _root && !IsRed(x))
        {
            if (parent != null && x == parent.Left)
            {
                AllocNode? w = parent.Right;
                if (w is { Color: NodeColor.Red })
                {
                    w.Color = NodeColor.Black;
                    parent.Color = NodeColor.Red;
                    RotateLeft(parent);
                    w = parent.Right;
                }
                if (w != null && !IsRed(w.Left) && !IsRed(w.Right))
                {
                    w.Color = NodeColor.Red;
                    x = parent; parent = x.Parent;
                }
                else
                {
                    if (w != null && !IsRed(w.Right))
                    {
                        if (w.Left != null) w.Left.Color = NodeColor.Black;
                        w.Color = NodeColor.Red;
                        RotateRight(w);
                        w = parent.Right;
                    }
                    if (w != null)
                    {
                        w.Color = parent.Color;
                        if (w.Right != null) w.Right.Color = NodeColor.Black;
                    }
                    parent.Color = NodeColor.Black;
                    RotateLeft(parent);
                    x = _root; parent = null;
                }
            }
            else if (parent != null)
            {
                AllocNode? w = parent.Left;
                if (w is { Color: NodeColor.Red })
                {
                    w.Color = NodeColor.Black;
                    parent.Color = NodeColor.Red;
                    RotateRight(parent);
                    w = parent.Left;
                }
                if (w != null && !IsRed(w.Left) && !IsRed(w.Right))
                {
                    w.Color = NodeColor.Red;
                    x = parent; parent = x.Parent;
                }
                else
                {
                    if (w != null && !IsRed(w.Left))
                    {
                        if (w.Right != null) w.Right.Color = NodeColor.Black;
                        w.Color = NodeColor.Red;
                        RotateLeft(w);
                        w = parent.Left;
                    }
                    if (w != null)
                    {
                        w.Color = parent.Color;
                        if (w.Left != null) w.Left.Color = NodeColor.Black;
                    }
                    parent.Color = NodeColor.Black;
                    RotateRight(parent);
                    x = _root; parent = null;
                }
            }
            else break;
        }
        if (x != null) x.Color = NodeColor.Black;
    }
}

static class RBTreeAllocatorTests
{
    public static void RunAll()
    {
        Console.WriteLine("RB-tree allocator tests:");
        TestBasic();
        TestMany();
        TestZeroNull();
        Console.WriteLine("All tests passed.");
    }

    static void TestBasic()
    {
        var a = new RBTreeAllocator();
        long p1 = a.Allocate(64);
        long p2 = a.Allocate(128);
        long p3 = a.Allocate(32);
        if (p1 == 0 || p2 == 0 || p3 == 0) throw new Exception("alloc");
        if (a.AllocatedBytes != 224) throw new Exception("bytes");
        a.Deallocate(p2);
        if (a.AllocatedBytes != 96) throw new Exception("bytes");
        a.Deallocate(p1);
        a.Deallocate(p3);
        if (!a.IsEmpty) throw new Exception("empty");
        Console.WriteLine("  TestBasic OK");
    }

    static void TestMany()
    {
        var a = new RBTreeAllocator();
        var ids = new List<long>();
        for (int i = 0; i < 200; i++)
            ids.Add(a.Allocate(16 + i % 64));
        for (int i = 0; i < 200; i += 2) a.Deallocate(ids[i]);
        for (int i = 1; i < 200; i += 2) a.Deallocate(ids[i]);
        if (!a.IsEmpty) throw new Exception("empty");
        Console.WriteLine("  TestMany OK");
    }

    static void TestZeroNull()
    {
        var a = new RBTreeAllocator();
        if (a.Allocate(0) != 0) throw new Exception("zero");
        a.Deallocate(0);
        if (!a.IsEmpty) throw new Exception("empty");
        Console.WriteLine("  TestZeroNull OK");
    }
}