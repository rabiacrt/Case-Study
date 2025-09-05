using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;
using System.Collections.Generic;

public class Program
{
    public static string FilterPeopleFromXml(string xmlData)
    {
        if (string.IsNullOrWhiteSpace(xmlData))
            return "{}";

        var peopleXml = XDocument.Parse(xmlData);

        var persons = peopleXml.Descendants("Person")
            .Select(p => new
            {
                Name = (string)p.Element("Name"),
                Age = (int)p.Element("Age"),
                Department = (string)p.Element("Department"),
                Salary = (decimal)p.Element("Salary"),
                HireDate = DateTime.Parse((string)p.Element("HireDate"))
            })
            .Where(p =>
                p.Age > 30 &&
                p.Department == "IT" &&
                p.Salary > 5000 &&
                p.HireDate.Year < 2019
            )
            .ToList();

        if (!persons.Any())
            return JsonSerializer.Serialize(new
            {
                Names = new List<string>(),
                TotalSalary = 0,
                AverageSalary = 0,
                MaxSalary = 0,
                Count = 0
            });

        var names = persons.Select(p => p.Name).OrderBy(n => n).ToList();
        var totalSalary = persons.Sum(p => p.Salary);
        var averageSalary = persons.Average(p => p.Salary);
        var maxSalary = persons.Max(p => p.Salary);
        var count = persons.Count;

        var result = new
        {
            Names = names,
            TotalSalary = totalSalary,
            AverageSalary = averageSalary,
            MaxSalary = maxSalary,
            Count = count
        };

        return JsonSerializer.Serialize(result);
    }

    public static void Main()
    {
        var xml1 = @"<People>
<Person><Name>Ali</Name><Age>35</Age><Department>IT</Department><Salary>6000</Salary><HireDate>2018-06-01</HireDate></Person>
<Person><Name>Ayşe</Name><Age>28</Age><Department>HR</Department><Salary>4500</Salary><HireDate>2020-04-15</HireDate></Person>
</People>";

        var xml2 = @"<People>
<Person><Name>Mehmet</Name><Age>40</Age><Department>IT</Department><Salary>7500</Salary><HireDate>2017-02-01</HireDate></Person>
</People>";

        var xml3 = @"<People>
<Person><Name>Zeynep</Name><Age>45</Age><Department>IT</Department><Salary>9000</Salary><HireDate>2010-01-10</HireDate></Person>
<Person><Name>Ahmet</Name><Age>50</Age><Department>IT</Department><Salary>8000</Salary><HireDate>2015-05-20</HireDate></Person>
</People>";

        var xml4 = @"<People>
<Person><Name>Fatma</Name><Age>33</Age><Department>Finance</Department><Salary>6000</Salary><HireDate>2018-11-01</HireDate></Person>
</People>";

        var xml5 = @"<People>
<Person><Name>Selim</Name><Age>32</Age><Department>IT</Department><Salary>5500</Salary><HireDate>2018-08-05</HireDate></Person>
</People>";

        Console.WriteLine(FilterPeopleFromXml(xml1));
  

        Console.WriteLine(FilterPeopleFromXml(xml2));


        Console.WriteLine(FilterPeopleFromXml(xml3));
  

        Console.WriteLine(FilterPeopleFromXml(xml4));


        Console.WriteLine(FilterPeopleFromXml(xml5));
 
    }
}