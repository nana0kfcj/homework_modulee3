//using System.Diagnostics;

//public class Order
//{
//    public string ProductName { get; set; }
//    public int Quantity { get; set; }
//    public double Price { get; set; }

//    public double CalculateTotalPrice()
//    {
//        // Рассчет стоимости с учетом скидок
//        return Quantity * Price * 0.9;
//    }

//    public void ProcessPayment(string paymentDetails)
//    {
//        // Логика обработки платежа
//        Console.WriteLine("Payment processed using: " + paymentDetails);
//    }

//    public void SendConfirmationEmail(string email)
//    {
//        // Логика отправки уведомления
//        Console.WriteLine("Confirmation email sent to: " + email);
//    }
//}

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello world");
    }
}



//SRP
//базовй класс заказа
public class Order
{
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
}


public class CalculateAllPrices
{
    public double CalculateTotalPrice()
    {
        // рассчет стоимости с учетом скидок
        return Quantity * Price * 0.9;
    }
}

public class ProcessAllPayments
{
    public void ProcessPayment(string paymentDetails)
    {
        // обработка платежа
        Console.WriteLine("Payment processed using: " + paymentDetails);
    }
}

public class SendAllConfirmationEmails
{
    public void SendConfirmationEmail(string email)
    {
        // отправка соо
        Console.WriteLine("Confirmation email sent to: " + email);
    }
}



//OSP

//public class Employee
//{
//    public string Name { get; set; }
//    public double BaseSalary { get; set; }
//    public string EmployeeType { get; set; } // "Permanent", "Contract", "Intern"
//}

//public class EmployeeSalaryCalculator
//{
//    public double CalculateSalary(Employee employee)
//    {
//        if (employee.EmployeeType == "Permanent")
//        {
//            return employee.BaseSalary * 1.2; // Permanent employee gets 20% bonus
//        }
//        else if (employee.EmployeeType == "Contract")
//        {
//            return employee.BaseSalary * 1.1; // Contract employee gets 10% bonus
//        }
//        else if (employee.EmployeeType == "Intern")
//        {
//            return employee.BaseSalary * 0.8; // Intern gets 80% of the base salary
//        }
//        else
//        {
//            throw new NotSupportedException("Employee type not supported");
//        }
//    }
//}

// базовый класс сотрудника 
public class Employee
{
    public string Name { get; set; }
    public double BaseSalary { get; set; }

    // виртуальный метод для расчета зарплаты
    public virtual double CalculateSalary()
    {
        return BaseSalary;
    }
}

// постоянный сотрудник
public class PermanentEmployee : Employee
{
    public override double CalculateSalary()
    {
        return BaseSalary * 1.2; // 20% бонус
    }
}

// контрактный сотрудник
public class ContractEmployee : Employee
{
    public override double CalculateSalary()
    {
        return BaseSalary * 1.1; // 10% бонус
    }
}

// стажер
public class InternEmployee : Employee
{
    public override double CalculateSalary()
    {
        return BaseSalary * 0.8; // 80% от базовой зарплаты
    }
}

// новый тип сотрудника добаляет без изменения всего остального кода
public class FreelancerEmployee : Employee
{
    public override double CalculateSalary()
    {
        return BaseSalary * 1.15; // 15% бонус
    }
}

// калькулятор теперь работает с любым типом сотрудника
public class EmployeeSalaryCalculator
{
    public double CalculateSalary(Employee employee)
    {
        return employee.CalculateSalary();
    }
}



//ISP
//public interface IPrinter
//{
//    void Print(string content);
//}


//public interface IScan
//{
//    void Scan(string content);
//}

//public interface IFax
//{
//    void Fax(string content);
//}

//public class AllInOnePrinter  : IPrinter , IScan , IFax
//{
//    public void Print(string content)
//    {
//        Console.WriteLine("Printing: " + content);
//    }

//    public void Scan(string content)
//    {
//        Console.WriteLine("Scanning: " + content);
//    }

//    public void Fax(string content)
//    {
//        Console.WriteLine("Faxing: " + content);
//    }
//}

//{
//    public void Print(string content)
//    {
//        Console.WriteLine("Printing: " + content);
//    }

//    public void Scan(string content)
//    {
//        throw new NotImplementedException();
//    }

//    public void Fax(string content)
//    {
//        throw new NotImplementedException();
//    }
//}


// разделяет интерфейсы на маленькие
public interface IPrinter
{
    void Print(string content);
}

public interface IScanner
{
    void Scan(string content);
}

public interface IFax
{
    void Fax(string content);
}

// навороченный  принтер реализует все интерфейсы
public class AllInOnePrinter : IPrinter, IScanner, IFax
{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }

    public void Scan(string content)
    {
        Console.WriteLine("Scanning: " + content);
    }

    public void Fax(string content)
    {
        Console.WriteLine("Faxing: " + content);
    }
}

// простой  принтер реализует только нужный интерфейс
public class BasicPrinter : IPrinter
{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }
}

// Принтер со сканером
public class PrinterWithScanner : IPrinter, IScanner
{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }

    public void Scan(string content)
    {
        Console.WriteLine("Scanning: " + content);
    }
}






//дип
//public class EmailSender
//{
//    public void SendEmail(string message)
//    {
//        Console.WriteLine("Email sent: " + message);
//    }
//}

//public class SmsSender
//{
//    public void SendSms(string message)
//    {
//        Console.WriteLine("SMS sent: " + message);
//    }
//}

//public class NotificationService
//{
//    private EmailSender emailSender = new EmailSender();
//    private SmsSender smsSender = new SmsSender();

//    public void SendNotification(string message)
//    {
//        emailSender.SendEmail(message);
//        smsSender.SendSms(message);
//    }
//}


public interface INotification
{
    void Send(string message);

    //абстракция (интерфейс) для отправки сообщений
    public interface INotificationSender
    {
        void Send(string message);
    }

    // конкретная реализация для имейла 
    public class EmailSender : INotificationSender
    {
        public void Send(string message)
        {
            Console.WriteLine("Email sent: " + message);
        }
    }

    // отдельная релаизация под смс 
    public class SmsSender : INotificationSender
    {
        public void Send(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }
    }

    // новый тип увед без изменений нотификейшен сервис 
    public class MessengerSender : INotificationSender
    {
        public void Send(string message)
        {
            Console.WriteLine("Messenger sent: " + message);
        }
    }

    // еще один новый тип увед 
    public class PushNotificationSender : INotificationSender
    {
        public void Send(string message)
        {
            Console.WriteLine("Push notification sent: " + message);
        }
    }

    // нотификейшен сервис теперь зависит от абстракции, а не от конкретных классов
    public class NotificationService
    {
        private List<INotificationSender> senders;

        // принимать список отправителей через конструктор
        public NotificationService(List<INotificationSender> notificationSenders)
        {
            senders = notificationSenders;
        }

        public void SendNotification(string message)
        {
            foreach (var sender in senders)
            {
                sender.Send(message);
            }
        }
    }

}