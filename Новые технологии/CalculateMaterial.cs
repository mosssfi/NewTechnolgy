using System;
using System.Linq;

namespace Новые_технологии
{
    public class CalculateMaterial
    {
        public static int GetMaterialAmount( int productTypeId, int materialTypeId, int requiredCount, int stockCount, double param1, double param2)
        {
            //проверка входных данных
            if (productTypeId <= 0 || materialTypeId <= 0 || requiredCount < 0 || stockCount < 0 || param1 <= 0 || param2 <= 0)
            return -1;

            NewTechnologyEntities db = new NewTechnologyEntities();

            //проверка типа продукции
            var productType = db.Product_types.FirstOrDefault(p => p.Id == productTypeId);
            if (productType == null)
            return -1;

            //проверка типа материала
            var materialType = db.Material_types.FirstOrDefault(m => m.Id == materialTypeId);
            if (materialType == null)
            return -1;

            //получение коэффициентов
            double coefficient = productType.Ratio ?? 1.0;
            double defectPercent = materialType.Scrap_rate ?? 0.0;

            //материал на одну единицу продукции
            double materialPerUnit = param1 * param2 * coefficient;

            //учитываем брак
            double materialWithDefect = materialPerUnit * (1 + defectPercent);

            // сколько нужно произвести
            int toProduce = Math.Max(0, requiredCount - stockCount);
            if (toProduce == 0)
            return 0;

            //сколько материала требуется всего
            double totalMaterial = materialWithDefect * toProduce;

            //округление
            return (int)Math.Ceiling(totalMaterial);
        }
    }
}
