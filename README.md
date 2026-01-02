# CSharpFundamentals

**What is .NET | DOT NET

> It is technology or platform that is used to create multiple type of application using .NET framework and programming language.

> .NET support 90+ programming language but C#, C++, J#, F# and VB language is compatible programming language under .NET.

**Type of Application:**

1. **Desktop application:** C#, console Application, Windows Form application, WPF(Windows Presentation Foundation)

2. **Web Application:** ASP.NET Classic, ASP.NET MVC, ASP.NET CORE MVC

3. **Mobile Application:**
MAUI(create ios, Android application)

4. **Cloud Application**
Microsoft Windows Azure

5. **API based application:** WEB API, WEB SERVICES, WCF(Windows Communication Foundation)


## What is C# ?

> It is Object oriented programming language that is most compatible programming language under .NET Framework.

> It provide better security, reusability of code and easy syntax structure to developer.

**Note:** Windows `GUI(Graphical user interface)` is created using `.NET`. So every windows machine by default installed `.NET` 

**C#** -> **Compiler** -> **CIL** -> **CLR** -> **Binary(OS level)**

> `CIL:` Common Intermediate Language

> `CLR:` Common Language Runtime

`Syntax:`

```cs
using System;
class Hello
{
   public static void Main()
   {
      Console.WriteLine("Hello World");
   }
}
```
`compile:` csc filename

`Execute:` filename.exe


## How to use array in c#

***C# array use `heap memory` allocation thats why it use new keyword***
***C++ array use `stack memory` allocation no need to use new keyword***


```cs
static void Main(string[] args)
    {
        int []a = new int[5];
        for(int i = 0; i < a.Length; i++)
        {
            a[i] = i * 2;
        }

        foreach(var item in a)
        {
            Console.WriteLine(item);
            // var is a keyword for implicit type inference, not a real type.
        }
    }
```

### Why C# hides manual stack allocation
> In C++, you can make mistake like:
 - Using memory that no longer exists
 - Overwritting memory by accident

> C# **doesn't allow this**, so program crashes less.

**Advantage of C# Over c++:**
- Can't point to destroy memory
- language blocks this completely
- removes unused objects autometically
- don't have to remember to delete anything
- threads are less likely to break each other's data.

### What goes on the heap in C#?

In C#, **heap allocation happens when you use** new for:

- class
- array
- string
- object

## Two dimentional array in c#

```cs
static void Main(string[] args)
    {
        int [][]a = new int[10][];
        for(int i = 0; i < a.Length; i++)
        {
            a[i] = new int[i + 1];
        }

        for(int i = 0; i < a.Length; i++)
        {
            for(int j = 0; j < a[i].Length; j++)
            {
                a[i][j] = i + j;
            }
        }

        for(int i = 0; i < a.Length; i++)
        {
            for(int j = 0; j < a[i].Length; j++)
            {
                Console.Write(a[i][j] + " ");
            }
            Console.WriteLine();
        }
    }
```

### Array function in c#

**Sort:**
 - Array.Sort(a)
**Reverse:**
 - Array.Reverse(a)


 ### String in C#

 ```cs
 static void Main(string[] args)
    {
        string s = "Hello, World!";
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        string s2 = new string(arr);
        Console.WriteLine(s == s2);
        
        foreach (char c in arr)
        {
            Console.Write(c);
        }
    }
```

### List in C#

```cs
static void Main(string[] args)
    {
        IList<string> items = new List<string> { "apple", "banana", "cherry" };
        items.Add("mango");
        items.Remove("banana");
        items.Add("grape");
        foreach (string item in items)
        {
            Console.WriteLine(item);
        }
    }
```

