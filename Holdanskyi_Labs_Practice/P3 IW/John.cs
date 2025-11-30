class John
{
    private string name;
    private double money;
    private double rate;
    public John(string name, double money, double rate)
    {
        this.name = name;
        this.money = money;
        this.rate = rate;
    }
    public string GetName() { return name; }
    public double GetMoney() { return money; }
    public double GetRate() { return rate; }
}