namespace brain
{
    public class simpleBrain1
    {
        float[,] data;

        public bool dataIsSet = false;

        public void LoadCurrentValues(float[,] val)
        {
            data = val;
            dataIsSet = true;
        }

        public float[,] ExportModel()
        {
            return data;
        }

        public bool MakePrediction(bool[,] prediction)
        {
            float res = 1;

            for (int i = 0; i < data.GetLength(0); i++)
            {
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    var w = data[i, j];

                    if (prediction[i,j])
                    {
                        res += w;
                    }
                    else
                    {
                        res -= w;
                    }
                }
            }

            return res > 0;
        }

        public void Correction(bool[,] prediction, bool isPredicted, float correctionWeight = 0.1F)
        {
            if (!isPredicted)
            {
                correctionWeight = 0 - correctionWeight;
            }

            for (int i = 0; i < prediction.GetLength(0); i++)
            {
                for (int j = 0; j < prediction.GetLength(1); j++)
                {
                    if (!prediction[i, j])
                    {
                        continue;
                    }

                    data[i, j] += correctionWeight;
                }
            }
        }
    }
}
