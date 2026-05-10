

//Створити програму, де:

//3 потоки генерують випадкові числа
//кожен потік додає числа у ConcurrentQueue<int> (рандомні)
//окремий потік читає числа з черги
//при читанні число виводиться у консоль
//програма працює 15 секунд

using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using System.Text.Json;
using ThreadSafeCollections;

var random = new Random();
static int GetRandomNumber(Random random)
{
    return random.Next(0, 1000);
}

var tasks = new List<Task>();
var queue = new ConcurrentQueue<int>();

var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));

//for (int i = 0; i < 3; i++)
//{
//    tasks.Add(Task.Run(async () =>
//    {
//        while (!cts.Token.IsCancellationRequested)
//        {
//            var randomNum = GetRandomNumber(random);
//            queue.Enqueue(randomNum);
//            await Task.Delay(10);
//        }
//    }, cts.Token));
//}

//tasks.Add(Task.Run(async () =>
//{
//    while (!cts.Token.IsCancellationRequested)
//    {
//        if (queue.TryDequeue(out int readNum))
//        {
//            Console.WriteLine("Number read: {0}", readNum);
//            await Task.Delay(10);
//        }
//    }
//}, cts.Token));

//Task.WaitAll(tasks.ToArray());


//Console.WriteLine("Task2");

//static string GetRandomDish()
//{
//    var random = new Random();
//    var next = random.Next(0, 4);
//    if (next == 0) { return "Borshch"; }
//    else if (next == 1) { return "Pizza"; }
//    else if (next == 2) { return "Salad"; }
//    else { return "Sushi"; }

//}

//var dishes = new BlockingCollection<string>();

//var tasks2 = new List<Task>();

//var tKitchen = Task.Run(async () =>
//{
//    for (int i = 0; i < 20; i++)
//    {
//        var dish = GetRandomDish();
//        dishes.Add(dish);
//        Console.WriteLine("Kitchen has cooked {0}", dish);
//        await Task.Delay(200);
//    }
//    dishes.CompleteAdding();
//});

//var tWaiter = Task.Run(async () =>
//{
//    foreach (var dish in dishes.GetConsumingEnumerable())
//    {
//        Console.WriteLine($"Waiter has got {dish}");
//    }
//    await Task.Delay(100);
//});


//tasks2.Add(tKitchen);
//tasks2.Add(tWaiter);

//Task.WaitAll(tasks2);


//Завдання — ConcurrentDictionary

//Створити систему підрахунку слів.

//У програмі:

//є масив слів (можете використати незмінний масив)
//слова завантажте в пам'ять при запуску з файлу (наприклад, words.txt)
//візьміть будь-який текст в інтернеті (наприклад, статтю з Wikipedia) і збережіть його у файл (наприклад, text.txt)
//5 потоків випадково вибирають слова
//кожне слово записується у ConcurrentDictionary<string, int>
//потрібно підрахувати:
//скільки разів зустрілось кожне слово

//Після завершення вивести статистику.

Console.WriteLine("Task3");


string jsonString = File.ReadAllText("D:\\IT STEP\\SystemProgramming\\ThreadSafeCollections\\ThreadSafeCollections\\settings.json");
var config = JsonSerializer.Deserialize<Config>(jsonString);

var words = File.ReadAllLines(config.WordsFilePath);
var text = File.ReadAllText(config.TextFilePath);

var dictionary = new ConcurrentDictionary<string, int>();

var wordSet = new HashSet<string>(text.Split(' ', StringSplitOptions.RemoveEmptyEntries));

var cts3 = new CancellationTokenSource();

for (int i = 0; i < 5; i++)
{
    tasks.Add(Task.Run( async () =>
    {
        var random = new Random();
        while (!cts3.Token.IsCancellationRequested)
        {
            var randomWord = words[random.Next(words.Length)];
            if (wordSet.Contains(randomWord))
            {
                dictionary.AddOrUpdate(randomWord, 1, (key, oldValue) => oldValue + 1);
            }
        }
    }, cts3.Token));
}

cts3.CancelAfter(TimeSpan.FromSeconds(10));

Task.WaitAll(tasks.ToArray());
Console.WriteLine("Word count:");
foreach (var kvp in dictionary)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}











