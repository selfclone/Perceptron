using ImagePr;
using System.Configuration;

namespace AItest1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string pathToLearn = ConfigurationManager.AppSettings["pathToLearn"];

            var files = Directory.GetFiles(pathToLearn);

            List<Matrix> matrix = new List<Matrix>();

            foreach (var item in files)
            {
                matrix.Add(ImageProcessor.LoadImage(item));
            }

            int a = 5;
        }
    }
}
