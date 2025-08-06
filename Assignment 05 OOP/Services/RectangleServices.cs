using Assignment_05_OOP.Interface;


namespace Assignment_05_OOP.Services
{
    public class RectangleServices : IRectangleServices
    {
        #region Question 01:

        public double Width { get; }
        public double Hight {get;}

        public RectangleServices(double width , double hight)
        {
            Width = width;
            Hight = hight;
        }

        public double Area => Width * Hight;

        public void DisplayShapeInfo() => Console.WriteLine($"Rectangle with Width: {Width}, Height: {Hight}, Area: {Area}");


        #endregion
    }
}
