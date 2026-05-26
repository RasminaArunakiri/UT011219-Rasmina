namespace Banking_Appconsole
{
    public class Program
    {

        static void Main()

        {
            BankAccount acc1 = new BankAccount();
            acc1.accountHolderName = "ashi";
            acc1.accountNumber = "231654";
            acc1.accountBalance = 2000;

            acc1.DisplayDetails();
            



            string bankName = "union bank";
            string accountHolderName = "raja  ";
            int accountNumber = 132456;
            decimal balance = 2000.00m;
            Console.WriteLine("welcome our " + bankName);
            Console.WriteLine(" account holder name:" + accountHolderName);
            Console.WriteLine(" account number" + accountNumber);
            Console.WriteLine("balance:" + balance);

         

            Console.WriteLine("--------");
            Console.WriteLine("welcome our " + bankName);
            Console.WriteLine("--------");

            bool running = (true);
            while (running)

            {


                Console.WriteLine("1)view account");
                Console.WriteLine("2)check balance");
                Console.WriteLine("3)deposit");
                Console.WriteLine("4)withdraw");
                Console.WriteLine("5)exit");

                //int select = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(" select(1-4)");
                int choise = int.Parse(Console.ReadLine());

                switch (choise)
                {


                    case 1:

                        //Console.WriteLine("enter your accountholdername");
                        //Console.WriteLine("enter your Accountholder name " + accountHolderName);
                        //string holderName = Console.ReadLine();
                        //Console.WriteLine("enter your Account number" + accountNumber);
                        //int accNumber = int.Parse(Console.ReadLine());
                        //Console.WriteLine("account balance:" + balance);
                        accountdeatils();
                        Console.WriteLine();
                        Console.ReadKey();

                        break;

                    case 2:
                        Console.WriteLine(" your account balance is" + balance);


                        break;

                    case 3:
                        Console.WriteLine("enter your deposit");
                        decimal depositAmount = decimal.Parse(Console.ReadLine());
                        if (depositAmount > 0)
                        {
                            balance += depositAmount;
                            Console.WriteLine("your deposit successfully");
                        }
                        else
                        {
                            Console.WriteLine("invalid amount");
                        }


                        break;

                    case 4:
                        Console.WriteLine("enter your withdraw");
                        decimal withdraw = decimal.Parse(Console.ReadLine());
                        if (balance > withdraw)
                        {
                            balance -= withdraw;
                        }
                        else
                        {
                            Console.WriteLine("invalid amount");
                        }
                        break;
                    case 5:
                        Console.WriteLine("thankyou");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid Try Again");
                        break;


                }
            }

            welcomemessage();
            showdeatils();
            accountdeatils();
            BankAccount deposit1 = new BankAccount();
            deposit1.Deposit();

            BankAccount withdraw1 = new BankAccount();
            withdraw1.withdraw();









        }


        static void welcomemessage()
        {
            Console.WriteLine("--------");
            Console.WriteLine("welcome our abcbank");
            Console.WriteLine("--------");

        }
        static void showdeatils()
        {
            Console.WriteLine("1)view account");
            Console.WriteLine("2)check balance");
            Console.WriteLine("3)deposit");
            Console.WriteLine("4)withdraw");
            Console.WriteLine("5)exit");
            //int select = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine(" select(1-4)");
            //string choise = Console.ReadLine();
        }
        static void accountdeatils()
        {
            Console.WriteLine("enter your accountHolderName:");
            string accountHolderName = Console.ReadLine();
            Console.WriteLine("enter your accountNumber");
            string accountNumber = Console.ReadLine();
             //Console.WriteLine("enter your balance");
            //decimal balance = decimal.Parse(Console.ReadLine());
            //Console.WriteLine("enter your deposit");
            //decimal deposit = decimal.Parse(Console.ReadLine());
            //Console.WriteLine("enter your withdrw");
            //decimal withdraw = decimal.Parse(Console.ReadLine());

        }

        

    }
    }




        









        

                   

                 
                   
                
            


            





           
        





















        
    

