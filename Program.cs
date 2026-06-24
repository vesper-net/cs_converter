do
{
    Console.WriteLine("Currency");
    Console.WriteLine("Length");
    Console.WriteLine("Time");
    Console.Write("Choose an operation: ");
    string input_op = Console.ReadLine();
    if (input_op == "Currency")
    {
        Console.Write("Enter the currency in English (TJS, EUR, RUB): ");
        string input_money = Console.ReadLine();
        Console.Write("Enter the amount: ");
        int input_money_val = Convert.ToInt32(Console.ReadLine());
        if (input_money == "TJS")
        {
            double smn_to_usd = input_money_val / 10;
            Console.WriteLine("In USD it will be: " + smn_to_usd);
        }
        else if (input_money == "EUR")
        {
            double eu_to_usd = input_money_val / 0.9;
            Console.WriteLine("In USD it will be: " + eu_to_usd);
        }
        else
        {
            double rub_to_usd = input_money_val / 103;
            Console.WriteLine("In USD it will be: " + rub_to_usd);
        }
    }
    if (input_op == "Length")
    {
        Console.Write("Enter the unit of measurement (km, cm, mm): ");
        string input_length = Console.ReadLine();
        Console.Write("Enter the length: ");
        int input_len_val = Convert.ToInt32(Console.ReadLine());
        if (input_length == "km")
        {
            double km_to_m = input_len_val * 1000;
            Console.WriteLine("In meters it will be: " + km_to_m);
        }
        else if (input_length == "cm")
        {
            double sm_to_m = input_len_val / 100;
            Console.WriteLine("In meters it will be: " + sm_to_m);
        }
        else
        {
            double mm_to_m = input_len_val / 1000;
            Console.WriteLine("In meters it will be: " + mm_to_m);
        }

    }
    if (input_op == "Time")
    {
        Console.Write("Enter the unit of measurement (h, sec): ");
        string input_length = Console.ReadLine();
        Console.Write("Enter the time: ");
        int input_len_val = Convert.ToInt32(Console.ReadLine());
        if (input_length == "h")
        {
            double hour_to_min = input_len_val * 60;
            Console.WriteLine("In minute will be: " + hour_to_min);
        }
        else
        {
            double sec_to_min = input_len_val / 60;
            Console.WriteLine("In minute will be: " + sec_to_min);
        }
    }
        Console.Write("Operation completed!");
        Console.Write("Do you want to continue? (Yes/No)");
    }
    while (Console.ReadLine().ToLower() == "Yes");
