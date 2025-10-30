using System;
using System.Security.Cryptography.X509Certificates;
class Company
{
    public string name;
    public int persons;
    public int money;

    public void show()
    {
        Console.WriteLine("В компании " + name +
        "трудятся " + persons + " сотрудников " +
        "фонд заработной платы " + money);
    }

    public int averageSalary()
    {
        return money/persons;
    }

    public int maxPersons(int salary)
    {
        return money/persons;
    }

    public int minus (int minus1, int minus2)
    {
        return money * (minus1 + minus2) / 100;
    }
}

class InsCompany : Company
{
    int counts;
    int summaplus;
    int summaminus;

    public int averageInsSumma()
    {
        return summaplus/counts;
    }
}

class AvtoCompany : Company
{
    int counts;
    int haul;

    public int averageAvto()
    {
        return haul/counts;
    }
}