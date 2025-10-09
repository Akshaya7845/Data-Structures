using System.Collections.Generic;
using TitanicDataArray.Model;
namespace TitanicDataArray.Controller
{
    public class ArrayManager
    {
        public int[] Ids;
        public string[] Names;
        public string[] Genders;
        public double[] Ages;
        public double[] Fares;
        public int[] Pclasses;
        public int[] Survived;

        public object[,] RectArray;
        public object[][] JaggedArray;
        public void CreateArrays(List<Passenger> passengers)
        {
            int n = passengers.Count;
            Ids = new int[n];
            Names = new string[n];
            Genders = new string[n];
            Ages = new double[n];
            Fares = new double[n];
            Pclasses = new int[n];
            Survived = new int[n];
            for (int i = 0; i < n; i++)
            {
                Ids[i] = passengers[i].PassengerId;
                Names[i] = passengers[i].Name;
                Genders[i] = passengers[i].Sex;
                Ages[i] = passengers[i].Age;
                Fares[i] = passengers[i].Fare;
                Pclasses[i] = passengers[i].Pclass;
                Survived[i] = passengers[i].Survived;
            }
            RectArray = new object[n, 7];
            for (int i = 0; i < n; i++)
            {
                RectArray[i, 0] = Ids[i];
                RectArray[i, 1] = Names[i];
                RectArray[i, 2] = Genders[i];
                RectArray[i, 3] = Ages[i];
                RectArray[i, 4] = Fares[i];
                RectArray[i, 5] = Pclasses[i];
                RectArray[i, 6] = Survived[i];
            }
            JaggedArray = new object[n][];
            for (int i = 0; i < n; i++)
            {
                JaggedArray[i] = new object[]
                {
                    Ids[i],
                    Names[i],
                    Genders[i],
                    Ages[i],
                    Fares[i],
                    Pclasses[i],
                    Survived[i]
                };
            }
        }
    }
}
