using System;
using System.Transactions;

namespace Banking_Appconsole
{
    public class BankAccount
    {
        public string accountHolderName="";
        public string accountNumber="";
        public decimal  accountBalance;
       

        List<string> Transactions = new List<string>();

        public void DisplayDetails()
        {
            Console.WriteLine("AccountHolderName:" + accountHolderName);
            Console.WriteLine("AccountNumber:" + accountNumber);
            //Console.WriteLine("AccountBalance" + accountBalance);
           
        }

        public void Deposit()
        {
            Console.WriteLine("=== deposit money ===");
            Console.WriteLine("enter your depositamount");

            if (decimal.TryParse(Console.ReadLine(), out decimal depositamount))
            {
                if(depositamount > 0)
                {
                    accountBalance += depositamount;
                    Console.WriteLine($"\"your deposit successfully");

                    string message = "deposit:" + depositamount;
                    Transactions.Add(message);
                    Console.WriteLine(message);

                }
                else
                {
                    Console.WriteLine("invalid amount");
                }
                

            }
        }
        public void withdraw()
        {
            Console.WriteLine("=== withdraw money ===");
            Console.WriteLine("enter your withdrawamount");

            if (decimal.TryParse(Console.ReadLine(), out decimal withdrawamount))
            {
                if (withdrawamount < accountBalance )
                {
                    accountBalance -= withdrawamount  ;
                    Console.WriteLine($"\"your withdraw successfully");

                    string message = "withdraw:" + withdrawamount;
                    Transactions.Add(message);
                    Console.WriteLine(message);
                }
                else
                {
                    Console.WriteLine("invalid amount");
                }

            }
        }
        public void showaccountbalance()
        {
            Console.WriteLine("currentbalance;" + accountBalance);
        }
        public void showTransactions()
        {
            Console.WriteLine("Transactions history");

            if (Transactions.Count == 0)
            {
                Console.WriteLine("no transactions found");
            }
            else
            {
                foreach (string transaction in Transactions)
                {
                    Console.WriteLine(transaction);
                }
            }
        }


        }
    



}
