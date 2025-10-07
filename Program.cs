// See https://aka.ms/new-console-template for more information
Console.WriteLine("Islam's carpet cleaning service");
Console.WriteLine("_________________________________");

const double smallRoomPrice = 25.0;
const double largrroomprice = 35.0;
const double taxrate = 0.06;

Console.WriteLine("Number of small rooms:");
int smallRooms = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Number of large rooms:");
int largeRooms = Convert.ToInt32(Console.ReadLine());


double cost = (smallRooms * smallRoomPrice) + (largeRooms * largrroomprice);
double tax = cost * taxrate;
double totalEstimate = cost + tax;
Console.WriteLine($"Estimate for carpet cleaning service");
Console.WriteLine($"Number of small rooms: {smallRooms}");
Console.WriteLine($"Number of large rooms: {largeRooms}");
Console.WriteLine($"cost: ${cost}");
Console.WriteLine($"tax: ${tax}");
Console.WriteLine($"===============================");
Console.WriteLine($"Total estimate: ${totalEstimate}");
Console.WriteLine($"This estimate is valid for 30 days");