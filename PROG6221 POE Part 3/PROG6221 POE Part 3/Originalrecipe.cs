using System.Collections.Generic;

namespace PROG6221_POE_Part_3
{
    public class OriginalRecipe
    {
        // created lists to store the ingredients quantity, name, unit and steps
        //(Troelsen, 2022)
        public string RecipeName { get; }
        public List<decimal> IngredientsQuantity { get; set; }
        public List<string> IngredientsName { get; set; }
        public List<string> IngredientsUnit { get; set; }
        public int Calories { get; set; }
        public List<string> FoodGroup { get; set; }
        public List<string> Steps { get; set; }

        //(Troelsen, 2022)
        public OriginalRecipe(string recipeName)
        {
            RecipeName = recipeName;
            IngredientsQuantity = new List<decimal>();
            IngredientsName = new List<string>();
            IngredientsUnit = new List<string>();
            FoodGroup = new List<string>();
            Steps = new List<string>();
        }
        //(Troelsen, 2022)
        public void SetOriginalValues(List<decimal> quantities, List<string> names, List<string> units, int calories, List<string> foodGroups, List<string> steps)
        {
            IngredientsQuantity = quantities;
            IngredientsName = names;
            IngredientsUnit = units;
            Calories = calories;
            FoodGroup = foodGroups;
        }
    }
}
