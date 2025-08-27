using System.Drawing;

namespace ImagePr
{
    public static class ImageProcessor
    {
        public static Matrix LoadImage(string path)
        {
            return ImageToMatrixConvert(Image.FromFile(path));
        }

        private static Matrix ImageToMatrixConvert(Image image)
        {
            Bitmap bmp = new Bitmap(image);

            Matrix matrix = new Matrix(bmp.Height, bmp.Width);

            for(int i = 0; i < bmp.Width; i++)
            {
                for(int j = 0; j < bmp.Height; j++)
                {
                    Color pColor = bmp.GetPixel(i, j);
                    matrix.Add(i, j, compareColor(pColor));
                }
            }

            return matrix;
        }

        private static bool compareColor(Color pColor)
        {
            return pColor.R == Color.Black.R && pColor.G == Color.Black.G && pColor.B == Color.Black.B;
        }
    }
}
