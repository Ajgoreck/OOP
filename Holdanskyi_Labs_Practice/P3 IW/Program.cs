using System.Globalization;

static void Read(John[] J)
{
    string name;
    double money;
    double rate;
    using (StreamReader reader = new StreamReader(fv))
    {
        line = reader.ReadLine();
        parts = line.Split(';');
        name = int.Parse(parts[0]);
        money = double.Parse(parts[1], CultureInfo.InvariantCulture);
        rate = double.Parse(parts[2], CultureInfo.InvariantCulture);
        B[i] = new John(name, money, rate);
    }
}