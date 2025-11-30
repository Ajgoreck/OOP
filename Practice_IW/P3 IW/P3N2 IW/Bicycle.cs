class Bicycle
{
    private int year; // production year
    private double price; // monetary value for bicycle
    private string bikeModel;
    private int numberOfBikes;

    /// <summary>
    /// Constructor with parameters
    /// </summary>
    /// <param name="year">new value for year</param>
    /// <param name="price">new value for price</param>
    public Bicycle(string bikeModel, int numberOfBikes, int year, double price)
    {
        this.bikeModel = bikeModel;
        this.numberOfBikes = numberOfBikes;
        this.year = year;
        this.price = price;
    }
    /** Returns year */
    public string GetBikeModel() { return bikeModel; }
    public int GetNUmberOfBIkes() { return numberOfBikes; }
    public void SetBikeMode(string bikeModel) { this.bikeModel = bikeModel; }
    public void SetNumberOfBikes(int numberOfBikes) { this.numberOfBikes = numberOfBikes; }
    public int GetYear() { return year; }
    public double GetPrice() { return price; }
    public void SetYear(int year) { this.year = year; }
    public void SetPrice(double price) { this.price = price; }
    public void Increment(int number) { this.numberOfBikes += number; }
}
