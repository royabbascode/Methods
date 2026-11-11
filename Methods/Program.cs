
// RUN EDEREK CONSOLE-DA BUTUN TASKLARI YOXLAYA BILERSINIZ))


#region task1

//Metod kitabın adını və müəllifini qəbul etsin. Etiketdə kitabın adı birinci sətirdə, müəllifi isə
//ikinci sətirdə göstərilsin.

void PrintBookLabel(string bookName, string writer)
{
    Console.WriteLine($"Kitabin adi: {bookName}");
    Console.WriteLine($"Mulellifi: {writer}");
}

// return: CreateBookLabel iki sətirlik etiket mətnini string olaraq qaytarsın.

string CreateBookLabel(string bookName, string writer)
{
    return $"Kitabin adi: {bookName} \nMulellifi: {writer}";
}

#endregion



#region task2

//Metod bir məhsulun qiymətini və sayını qəbul edib sifarişin ümumi məbləğini hesablasın.

// void: PrintOrderTotal ümumi məbləği ekrana yazsın.

void PrintOrderTotal(decimal price, int count)
{
    Console.WriteLine($"Total mebleg: {price * count}");
}

// return: CalculateTotal ümumi məbləği decimal olaraq qaytarsın.

decimal CalculateTotal(decimal price, int count)
{
    return price * count;
}

#endregion



#region task3

//Metod günlərin sayını və hər gün yığılan məbləği qəbul etsin. Dövr vasitəsilə hər günün
//sonunda yığılan ümumi məbləği hesablasın.

// void: PrintSavingsPlan hər günün nömrəsini və həmin günün sonundakı məbləği
//ayrı sətirdə ekrana yazsın.

void PrintSavingsPlan(int days, double price)
{
    double total = 0;

    for (int i = 1; i <= days; i++)
    {
        total += price;
        Console.WriteLine($"{i}-ci gun {total} azn");
    }
}

// return: CreateSavingsPlan hər gün üçün bir sətirdən ibarət yığım planını string
//olaraq qaytarsın.

string CreateSavingsPlan(int days, double price)
{
    double total = 0;
    string plan = "";

    for (int i = 1; i <= days; i++)
    {
        total += price;
        plan += $"{i}-ci gün: {total} AZN\n";
    }

    return plan;
}

#endregion



#region task4

//Metod bir şifrə qəbul etsin. Şifrə ən azı 8 simvoldan ibarətdirsə və içində ən azı bir rəqəm
//varsa, tələblərə uyğundur.

// void: PrintPasswordResult nəticəyə uyğun olaraq Şifrə uyğundur. və ya Şifrə
//uyğun deyil. mesajını ekrana yazsın.

void PrintPasswordResult(string password)
{
    if (IsValidPassword(password))
    {
        Console.WriteLine("Sifre uygundur");
    }
    else
    {
        Console.WriteLine("Sifre uygun deyil");
    }
}

// return: IsValidPassword şifrə uyğundursa true, digər hallarda false qaytarsın.
//Metodun qaytardığı dəyərin tipi bool olsun.

bool IsValidPassword(string password)
{
    bool hasDigit = false;

    if (password != null && password.Length < 8)
    {
        return false;
    }

    foreach (char c in password)
    {
        if (char.IsDigit(c))
        {
            hasDigit = true;
            break;
        }
    }

    return hasDigit;
}

#endregion



#region task5

//Metod tamaşaçıların yaşlarından ibarət massiv qəbul etsin. Biletin qiyməti yaşa görə dəyişir:
// 12 yaşdan kiçiklər üçün 4 AZN
// 12–64 yaş aralığı üçün 8 AZN
// 65 yaş və yuxarı üçün 6 AZN

// void: PrintReceipt bilet sayını və bütün biletlərin ümumi məbləğini hesablayıb iki
//ayrı sətirdə ekrana yazsın.

void PrintReceipt(int[] ages)
{
    Console.WriteLine($"Bilet sayi: {ages.Length}");
    Console.WriteLine($"Biletlerin total meblegi: {CalculateGroupTotal(ages)}");
}

// return: GetTicketPrice bir tamaşaçının bilet qiymətini decimal olaraq qaytarsın.
//CalculateGroupTotal yaşlar massivindəki hər tamaşaçı üçün GetTicketPrice
//metodunu çağırıb ümumi məbləği decimal olaraq qaytarsın. Main metodunda bilet
//sayını və qaytarılan məbləği iki ayrı sətirdə ekrana yazın.

decimal GetTicketPrice(int age)
{
    if (age < 12)
        return 4;
    if (age >= 12 && age <= 64)
        return 8;
    if (age >= 65)
        return 6;

    return 0;
}

decimal CalculateGroupTotal(int[] ages)
{
    decimal totalPrice = 0;
    foreach (var age in ages)
    {
        totalPrice += GetTicketPrice(age);
    }

    return totalPrice;
}

#endregion





bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n========== TASK MENU ==========");
    Console.WriteLine("1. Task 1 - Book Label");
    Console.WriteLine("2. Task 2 - Order Total");
    Console.WriteLine("3. Task 3 - Savings Plan");
    Console.WriteLine("4. Task 4 - Password Check");
    Console.WriteLine("5. Task 5 - Ticket Price");
    Console.WriteLine("0. Exit");
    Console.WriteLine("================================");

    Console.Write("Istifade etmek istediyiniz taski secin: ");
    int choice = int.Parse(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Console.WriteLine("\n--- TASK 1 ---");

            Console.Write("Kitabin adini daxil edin: ");
            string bookName = Console.ReadLine();

            Console.Write("Muellifin adini daxil edin: ");
            string writer = Console.ReadLine();

            Console.WriteLine("\nPrintBookLabel:");
            PrintBookLabel(bookName, writer);

            Console.WriteLine("\nCreateBookLabel:");
            Console.WriteLine(CreateBookLabel(bookName, writer));
            break;

        case 2:
            Console.WriteLine("\n--- TASK 2 ---");

            Console.Write("Mehsulun qiymetini daxil edin: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Mehsulun sayini daxil edin: ");
            int count = int.Parse(Console.ReadLine());

            PrintOrderTotal(price, count);

            Console.WriteLine($"CalculateTotal: {CalculateTotal(price, count)}");
            break;

        case 3:
            Console.WriteLine("\n--- TASK 3 ---");

            Console.Write("Gun sayini daxil edin: ");
            int days = int.Parse(Console.ReadLine());

            Console.Write("Gunluk yigilan meblegi daxil edin: ");
            double dailyAmount = double.Parse(Console.ReadLine());

            Console.WriteLine("\nPrintSavingsPlan:");
            PrintSavingsPlan(days, dailyAmount);

            Console.WriteLine("\nCreateSavingsPlan:");
            Console.WriteLine(CreateSavingsPlan(days, dailyAmount));
            break;

        case 4:
            Console.WriteLine("\n--- TASK 4 ---");

            Console.Write("Sifreni daxil edin: ");
            string password = Console.ReadLine();

            PrintPasswordResult(password);
            break;

        case 5:
            Console.WriteLine("\n--- TASK 5 ---");

            Console.Write("Tamasacilarin sayini daxil edin: ");
            int ticketCount = int.Parse(Console.ReadLine());

            int[] ages = new int[ticketCount];

            for (int i = 0; i < ages.Length; i++)
            {
                Console.Write($"{i + 1}-ci tamasacinin yasini daxil edin: ");
                ages[i] = int.Parse(Console.ReadLine());
            }

            PrintReceipt(ages);
            break;

        case 0:
            isRunning = false;
            Console.WriteLine("Proqramdan cixildi!");
            break;

        default:
            Console.WriteLine("Yanlis secim! Yeniden cehd edin.");
            break;
    }

    if (isRunning)
    {
        Console.WriteLine("\n--------------------------------");
        Console.WriteLine("Davam etmek isteyirsiniz?");
        Console.WriteLine("1 - Basqa task sec");
        Console.WriteLine("0 - Proqramdan cix");

        Console.Write("Seciminiz: ");
        int answer = int.Parse(Console.ReadLine());

        if (answer == 0)
        {
            isRunning = false;
            Console.WriteLine("Proqramdan cixildi!");
        }
    }
}