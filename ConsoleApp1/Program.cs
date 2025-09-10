/*
int arv1 = 100;
float arv2 = 25.5f;
int arv3 = 50;
int tulemust = arv1 + arv3;
Console.WriteLine("Tulemust: "+tulemust);
string tekst1 = "mingisugune tekst";
string tekst2 = "AM THIRST, gid water";
Console.WriteLine(tekst1 + tekst2);
bool thisthing = false;
Console.WriteLine(thisthing);
string yourname = Console.ReadLine();
Console.WriteLine("Tere hommikust, õpilane: "+yourname);
*/
// + liitmine
Console.WriteLine("Tere. Sisesta esimene arv");
int arv1 = int.Parse(Console.ReadLine());
Console.WriteLine("Tere. Sisesta teine arv");
int arv2 = int.Parse(Console.ReadLine());
Console.WriteLine("Sisesta tehtemärk: / * + -");
string tehteyyp = Console.ReadLine();

int tulemus = 0;
if (tehteyyp == "+") 
{
    tulemus = arv1 + arv2;

}
if (tehteyyp == "-")
{
    tulemus = arv1 - arv2;

}
if (tehteyyp == "/")
{
    tulemus = arv1 / arv2;

}
if (tehteyyp == "*")
{
    tulemus = arv1 * arv2;

}

Console.WriteLine(tulemus);
