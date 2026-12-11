namespace ConsoleApp111
{
    internal class Program
    {
        static void Main(string[] args)
        {int[] recordBooks = { 1042, 1058, 1071, 1093, 1105 };
int target = 9999; // Число, которого нет в массиве
bool found = false;

foreach (int number in recordBooks) {
    if (number == target) {
        found = true;
        break;
    }
}

Console.WriteLine(found ? "Студент найден" : "Студент не найден");



         int variant = 1; // Проверьте также для 2 и 17
bool isPrime = true;

if (variant < 2) {
    isPrime = false;
} else {
    for (int divisor = 2; divisor < variant; divisor++) {
        if (variant % divisor == 0) {
            isPrime = false;
            break;
        }
    }
}

if (variant == 1) {
    Console.WriteLine("Единица не является ни простым, ни составным числом");
} else {
    Console.WriteLine(isPrime ? "Номер варианта простой" : "Номер варианта составной");
}




         int[] pointsPerLab = { 8, -1, 10, 9, -1, 7 };
int sum = 0;
int submittedCount = 0;

foreach (int points in pointsPerLab) {
    if (points < 0) {
        continue; // -1 означает несданную работу
    }
    sum += points;
    submittedCount++;
}

Console.WriteLine($"Сумма баллов за сданные работы: {sum}");
Console.WriteLine($"Количество сданных работ: {submittedCount}");



         int[] groupIds = { 101, 104, 107, 104, 110 };
bool hasDuplicates = false;

for (int i = 0; i < groupIds.Length && !hasDuplicates; i++) {
    for (int j = i + 1; j < groupIds.Length; j++) {
        if (groupIds[i] == groupIds[j]) {
            hasDuplicates = true;
            Console.WriteLine($"Найдена пара дубликатов: {groupIds[i]} и {groupIds[j]}");
            break;
        }
    }
}

Console.WriteLine(hasDuplicates ? "Есть повторяющиеся номера" : "Все номера уникальны");



         int days = 5;
int lessonsPerDay = 6;
bool found = false;

for (int day = 1; day <= days && !found; day++) {
    for (int lesson = 1; lesson <= lessonsPerDay; lesson++) {
        bool isFree = (day == 3 && lesson == 4);

        if (isFree) {
            Console.WriteLine($"Свободный слот: день {day}, урок {lesson}");
            found = true;
            break;
        }
    }
}

if (!found) {
    Console.WriteLine("Свободных слотов нет");
}






         int[] numbers = { 15, 42, 8, 23, 4 };
int target = 23;
int foundIndex = -1;
bool found = false;

for (int i = 0; i < numbers.Length; i++) {
    if (numbers[i] == target) {
        found = true;
        foundIndex = i;
        break;
    }
}

Console.WriteLine(found ? $"Индекс числа: {foundIndex}" : "Число не найдено");



         int number = 29;
bool isPrime = number >= 2;

for (int i = 2; i < number; i++) {
    if (number % i == 0) {
        isPrime = false;
        break;
    }
}

Console.WriteLine(isPrime ? "Число простое" : "Число не является простым");


         
           
        }
    }
}
