class Bicycle
{
    private int year; // production year
    private double price; // monetary value for bicycle
    /// <summary>
    /// Constructor with parameters
    /// </summary>
    /// <param name="year">new value for year</param>
    /// <param name="price">new value for price</param>
    public Bicycle(int year, double price)
    {
        this.year = year;
        this.price = price;
    }
    /** Returns year */
    public int GetYear() { return year; }
    /** Returns price */
    public double GetPrice() { return price; }
    /** Stores (sets) year value */
    public void SetYear(int year) { this.year = year; }
    /** Stores (sets) price value */
    public void SetPrice(double price) { this.price = price; }
}