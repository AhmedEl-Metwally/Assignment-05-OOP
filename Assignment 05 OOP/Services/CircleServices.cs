using Assignment_05_OOP.Interface;


namespace Assignment_05_OOP.Services
{
    public class CircleServices : ICircleServices
    {
        #region Question 01:

        public double Radius { get; }

        public CircleServices(double radius)
        {
            Radius = radius;
        }

        public double Area => Math.PI* Radius * Radius;

        public void DisplayShapeInfo() => Console.WriteLine($"Circle with Radius: {Radius}, Area: {Area}");

        #endregion
    }
}
