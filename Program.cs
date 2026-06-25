string greeting = "      Hello World!       ";
Console.WriteLine($"[{greeting}]");

string trimmedGreeting = greeting.TrimStart();
Console.WriteLine($"[{trimmedGreeting}]");

trimmedGreeting = greeting.TrimEnd();
Console.WriteLine($"[{trimmedGreeting}]");

trimmedGreeting = greeting.Trim();
Console.WriteLine($"[{trimmedGreeting}]");

string sayHello = "Hello World!";
Console.WriteLine(sayHello.ToUpper());
sayHello = sayHello.Replace("Hello", "Greetings");
Console.WriteLine(sayHello.ToLower());

string songLyrics = "I become so numb, I can't feel you there";
Console.WriteLine(songLyrics.StartsWith("I become"));
Console.WriteLine(songLyrics.EndsWith("there"));
Console.WriteLine(songLyrics.StartsWith("numb"));
Console.WriteLine(songLyrics.EndsWith("feel"));





