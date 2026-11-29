
using System;
using System.Collections.Generic;

abstract class bankaccount
{
    private int balance;
    private string name;
    private int cnic;

    public bankaccount(int b, string n, int c)
    {
        this.balance = b;
        this.name = n;
        this.cnic = c;
        Console.WriteLine("--welcome to habib bank--");
    }

    public int getbal() { return balance; }
    public int getcnic() { return cnic; }
    public string getname() { return name; }

    public abstract void withdraw(int b);
    public abstract void deposit(int b);

    public void setbal(int b) { balance = b; }
}

class saving : bankaccount
{
    public saving(int b, string n, int c) : base(b, n, c) { }

    public override void withdraw(int b)
    {
        if (getbal() >= b)
        {
            setbal(getbal() - b);
            Console.WriteLine("--withdraw successfully--");
        }
    }

    public override void deposit(int b)
    {
        setbal(getbal() + 100 + b);
        Console.WriteLine("--deposit successfully--");
    }
}

class current : bankaccount
{
    public current(int b, string n, int c) : base(b, n, c) { }

    public override void withdraw(int b)
    {
        if (getbal() >= b)
        {
            setbal(getbal() - b);
            Console.WriteLine("--withdraw successfully--");
        }
    }

    public override void deposit(int b)
    {
        setbal(getbal() + b);
        Console.WriteLine("--deposit successfully--");
    }
}

class program
{
    static void Main(string[] args)
    {
        bankaccount a = new current(100, "aryan", 31201);

        a.deposit(500);
        a.withdraw(200);

        Console.WriteLine(a.getbal());
    }
}
