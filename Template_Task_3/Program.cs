using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera 
        SeedProducts();

        bool running = true;

       do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while(running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {

        products["KAF"] = new Product("KAF", "Kaffe", 15.00m, 50);
        products["TE"] = new Product("TE", "Te", 12.00m, 40);
        products["BUL"] = new Product("BUL", "Bulle", 18.00m, 30);
        products["MCK"] = new Product("MCK", "Mjölk", 35.00m, 20);
        products["BRO"] = new Product("BRO", "Bröd", 25.00m, 25);
        products["OST"] = new Product("OST", "Ost", 45.00m, 15);
        products["SMO"] = new Product("SMO", "Smör", 32.00m, 18);
        products["JUS"] = new Product("JUS", "Juice", 22.00m, 35);
        products["CHO"] = new Product("CHO", "Choklad", 20.00m, 40);
        products["BAN"] = new Product("BAN", "Banan", 5.00m, 100);


    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");


        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        //Svar:  Dictionary passar bra för ett produktregister eftersom vi snabbt kan hitta en produkt med hjälp av dess kod. Varje produktkod är unik och fungerar som en nyckel.

        Console.WriteLine("=== Produkter ===");

        decimal totalValue = 0;

        foreach (Product product in products.Values)
        {
            Console.WriteLine(product);
            totalValue += product.Price * product.Stock;
        }

        Console.WriteLine();
        Console.WriteLine($"Totalt lagervärde: {totalValue:C}");
    }

    static void FindProduct()
    {
        Console.Write("Ange produktkod: ");


        string code = ReadLine.ToUpper();

        if (products.TryGetValue(code, out Product product))
        {
            Console.WriteLine("Produkten hittades:");
            Console.WriteLine(product);
        }
        else
        {
            Console.WriteLine("Produkten finns inte.");
        }

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?

        // Svar:TryGetValue är bättre än products[code] eftersom metoden kontrollerar om nyckeln finns om produkten saknas får vi inget KeyNotFoundException.

    }

    static void AddProduct()
    {

        Console.Write("Ange produktkod: ");
        string code = ReadLine.ToUpper();

        if (products.ContainsKey(code))
        {
            Console.WriteLine("Produktkoden finns redan.");
            return;
        }

        Console.Write("Ange produktnamn: ");
        string name = ReadLine;

        decimal price = InputHelpers.ReadDecimal("Ange pris: ");
        int stock = InputHelpers.ReadInt("Ange lagersaldo: ");

        Product product = new Product(code, name, price, stock);

        products.Add(code, product);

        logMessages.Add($"Produkten {name} ({code}) lades till.");

        Console.WriteLine("Produkten har lagts till.");

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        // Svar:
        // Nyckeln i Dictionary är produktkoden (string).
        // Värdet är själva Product-objektet.

    }

    static void ChangeStock()
    {

        Console.Write("Ange produktkod: ");
        string code = ReadLine.ToUpper();

        if (!products.TryGetValue(code, out Product product))
        {
            Console.WriteLine("Produkten finns inte.");
            return;
        }

        Console.Write("Ange nytt lagersaldo: ");

        if (!int.TryParse(ReadLine, out int newStock) || newStock < 0)
        {
            Console.WriteLine("Ogiltigt lagersaldo.");
            return;
        }

        product.Stock = newStock;

        logMessages.Add(
            $"Lagersaldot för {product.Name} ändrades till {newStock}.");

        Console.WriteLine("Lagersaldot har ändrats.");

    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {

        Dictionary<string, decimal> prices =
       new Dictionary<string, decimal>()
       {
            { "KAF", 15m },
            { "TE", 12m },
            { "BUL", 18m },
            { "MCK", 35m }
       };

        if (prices.TryGetValue(code, out decimal price))
        {
            Console.WriteLine($"Priset är {price:C}");
            return price;
        }

        Console.WriteLine("Produkten hittades inte.");

        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        // Svar:
        // Dictionary är bättre eftersom vi enkelt kan lägga till
        // fler produkter utan att behöva skriva fler if/else-satser.

        return -1;
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        string name = InputHelpers.ReadString("Ange kundens namn: ");

        Customer customer = new Customer(name);

        customerQueue.Enqueue(customer);

        Console.WriteLine($"{name} har lagts till i kön.");
        Console.WriteLine($"Kundens plats i kön: {customerQueue.Count}"); //kanske ta bort.

        logMessages.Add($"{name} lades till i kundkön.");


        // Fråga:
        // Vad betyder FIFO?
        //Svar:
        // FIFO betyder First In, First Out.
        // Den första kunden som ställer sig i kön
        // är den första som blir betjänad.
    }

    static void ServeNextCustomer()
    {

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom.");
            return;
        }

        Customer customer = customerQueue.Dequeue();

        Console.WriteLine($"{customer.Name} har blivit betjänad.");

        logMessages.Add($"{customer.Name} blev betjänad.");


        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?

        // Svar:
        // Queue passar bättre än Stack eftersom kunderna
        // ska betjänas i den ordning de kom.
        // Stack använder LIFO, vilket skulle innebära
        // att den senaste kunden betjänas först.
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom.");
            return;
        }

        int position = 1;

        foreach (Customer customer in customerQueue)
        {
            Console.WriteLine($"{position}. {customer}");
            position++;
        }

    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Det finns inga kunder i kön.");
            return;
        }

        Customer customer = customerQueue.Peek();

        Console.Write("Ange produktkod: ");
        string code = ReadLine.ToUpper();

        if (!products.TryGetValue(code, out Product? product))
        {
            Console.WriteLine("Produkten hittades inte.");
            return;
        }

        if (product.Stock <= 0)
        {
            Console.WriteLine("Produkten finns inte i lager.");
            return;
        }

        product.Stock--;

        Sale sale = new Sale(
            product.Code,
            product.Name,
            product.Price,
            customer.Name
        );

        saleHistory.Push(sale);

        logMessages.Add(sale.ToString());

        Console.WriteLine($"Försäljningen genomfördes: {sale}");

        customerQueue.Dequeue();

    // Fråga:
    // Varför sparar vi försäljningar i en Stack?
   
    // Svar: Stack används eftersom den följer LIFO.
    // Det innebär att den senast sparade försäljningen
    // är den första som kan ångras.
    }

    static void UndoLastSale()
    {
        if (saleHistory.Count == 0)
        {
            Console.WriteLine("Det finns inga försäljningar att ångra.");
            return;
        }

        Sale sale = saleHistory.Pop();

        if (products.TryGetValue(sale.ProductCode, out Product? product))
        {
            product.Stock++;

            logMessages.Add($"Försäljningen ångrades: {sale}");

            Console.WriteLine($"Försäljningen har ångrats: {sale}");
        }

        // Fråga:
        // Vad betyder LIFO?

        // Svar: LIFO betyder Last In, First Out.
        // Det senast tillagda elementet är det första som tas bort.
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");
        Console.Write("Skriv en text: ");
        string text = ReadLine;

        Stack<char> characters = new Stack<char>();

        foreach (char character in text)
        {
            characters.Push(character);
        }

        Console.Write("Text baklänges: ");

        while (characters.Count > 0)
        {
            Console.Write(characters.Pop());
        }

        Console.WriteLine();

    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");


        if (logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
        }
        else
        {
            foreach (string message in logMessages)
            {
                Console.WriteLine(message);
            }
        }
        // Fråga:
        // Varför passar List bra för loggmeddelanden?

        // Svar: List passar bra för loggmeddelanden eftersom
        // den kan lagra flera meddelanden i ordning.
        // Det är enkelt att lägga till nya meddelanden med Add()
        // och gå igenom alla meddelanden med foreach.
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");


        for (int i = 0; i < 4; i++)
        {
            Console.Write($"Ange vara {i + 1}: ");
            string item = ReadLine;
            shoppingList.Add(item);
        }

        Console.WriteLine("=== Inköpslista ===");

        foreach (string item in shoppingList)
        {
            Console.WriteLine(item);
        }

        // Fråga 1:
        // Vad betyder Count?
        // Svar 1: Count visar antalet element i listan.

        // Fråga 2:
        // Vad betyder Capacity?
        //Svar 2: Capacity visar listans nuvarande kapacitet.

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
       // Svar 3: Capacity ökar i större steg för att göra listan effektivare.

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        // Svar 4: Nej, Capacity minskar inte automatiskt när element tas bort.");
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];


        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }


        foreach (string day in weekdays)
        {
            Console.WriteLine(day);
        }

        // Fråga 1:
        // När passar en array bättre än en List?
        // Svar 1: En array passar när antalet element är bestämt.

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        // Svar 2: Det ger ett IndexOutOfRangeException eftersom index 5 inte finns.

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        // Svar 3: Arrayens storlek är fast och kan inte ändras automatiskt.
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?

        // Svar: Dictionary passar bra eftersom varje ord kan användas
        // som en nyckel och antalet gånger ordet förekommer som värde.
        // Det gör det enkelt att hitta och uppdatera antalet för varje ord.
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        string[] words = text.Split(
            new char[] { ' ', '.', '!', '?', ':', ';' },
            StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string word in words)
        {
            string lowerWord = word.ToLower();

            if (wordCounts.ContainsKey(lowerWord))
            {
                wordCounts[lowerWord]++;
            }
            else
            {
                wordCounts.Add(lowerWord, 1);
            }
        }
        return wordCounts;

        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?

        // Svar: Nyckeln är ordet och värdet är antalet gånger
        // ordet förekommer i texten.
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }

        
    }

    static bool CheckParentheses(string text)
    {

        Stack<char> brackets = new Stack<char>();

        Dictionary<char, char> matchingBrackets = new Dictionary<char, char>
    {
        { ')', '(' },
        { ']', '[' },
        { '}', '{' }
    };

        foreach (char character in text)
        {
            if (character == '(' || character == '[' || character == '{')
            {
                brackets.Push(character);
            }

            else if (matchingBrackets.ContainsKey(character))
            {
                if (brackets.Count == 0)
                {
                    return false;
                }

                char lastBracket = brackets.Pop();

                if (lastBracket != matchingBrackets[character])
                {
                    return false;
                }
            }
        }

        if (brackets.Count > 0)
        {
            return false;
        }

        return true;
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?

        // Svar 1: number1 ändras inte eftersom int är en value type.
        // number2 får en egen kopia av värdet.

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?

        // Svar 2: score1.Points ändras inte eftersom struct är en value type.
        // score2 får en egen kopia av hela structen.

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?

        // Svar 3: product1.Stock ändras eftersom båda variablerna
        // refererar till samma Product-objekt.

        // Fråga 4:
        // Är Product en value type eller reference type?

        // Svar 4: Product är en class och därmed en reference type.


        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?

        // Svar 5: Själva Product-objektet ligger på heapen.


        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?

        // Svar 6: Det betyder att flera variabler kan referera
        // till samma objekt i minnet.

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?

        // Svar 7: Minnets stack används för att hantera metodanrop och lokala variabler.
        // Stack<T> är däremot en datastruktur som följer LIFO.
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
