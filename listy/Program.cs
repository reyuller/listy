using System;

List<string> zakupy = new List<string>();

zakupy.Add("jablko");

zakupy.Add("mleko");

zakupy.Add("kiełbaski");

zakupy.Add("ziemniaki");

zakupy.Add("slodycze");

zakupy.Sort();

zakupy.Remove(zakupy[3]);

zakupy.Remove(zakupy[2]);

foreach (var name in zakupy)

{

	Console.WriteLine($"zacne {name}!");

}

Dictionary<string, string> miesiącePL_EN = new Dictionary<string, string>();

miesiącePL_EN.Add("Styczeń", "January");

miesiącePL_EN.Add("Luty", "February");

miesiącePL_EN.Add("Marzec", "March");

miesiącePL_EN.Add("Kwiecień", "April");

miesiącePL_EN.Add("Maj", "May");

miesiącePL_EN.Add("Czerwiec", "June");

miesiącePL_EN.Add("Lipiec", "July");

miesiącePL_EN.Add("Sierpień", "August");

miesiącePL_EN.Add("Wrzesień", "September");

miesiącePL_EN.Add("Pazdziernik", "October");

miesiącePL_EN.Add("Listopad", "November");

miesiącePL_EN.Add("Grudzień", "December");

Console.WriteLine("podaj numer miesiąca");
Console.Write("Podaj miesiąc (np. Styczen): ");
string input = Console.ReadLine();

if (Enum.TryParse(input, out miesiącePL miesiac))
{
	Console.WriteLine($"Numer miesiąca: {(int)miesiac}");
}
else
{
	Console.WriteLine("Niepoprawna nazwa miesiąca!");
}
if (miesiącePL_EN.TryGetValue(input, out string angielski))
{
	Console.WriteLine(angielski);// January
}
else
{
	Console.WriteLine("Nie znaleziono miesiąca");
}
enum miesiącePL

{

	Styczeń = 1,

	luty,

	Marzec,

	Kwiecień,

	Maj,

	Czerwiec ,

	Lipiec,

	Sierpień,

	Wrzesień,

	Pazdziernik,

	Listopad,

	Grudzień,

}
//nie mam pojęcia jak ja to zrobiłem, ale działa
//Pan Patryk the GOAT
