using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG6221_POE_Part_3
{
    public class Recipe
    {
        // created lists to store the ingredients quantity, name, unit and steps
        //(Troelsen, 2022)
        public string RecipeName { get; set; }
        public List<decimal> IngredientsQuantity { get; set; }
        public List<string> IngredientsName { get; set; }
        public List<string> IngredientsUnit { get; set; }
        public List<string> Steps { get; set; }
        public int Calories { get; set; } 
        public List<string> FoodGroup { get; set; }




        //(Troelsen, 2022)
        public Recipe(string recipeName)
        {
            RecipeName = recipeName;
            IngredientsQuantity = new List<decimal>();
            IngredientsName = new List<string>();
            IngredientsUnit = new List<string>();
            Steps = new List<string>();
            FoodGroup = new List<string>();
            Calories = 0;
        }

        //(Troelsen, 2022)
        public void AddIngredient(decimal quantity, string name, string unit, string foodGroup)
        {
            IngredientsQuantity.Add(quantity);
            IngredientsName.Add(name);
            IngredientsUnit.Add(unit);
            FoodGroup.Add(foodGroup);
        }

        public void AddStep(string step)
        {
            Steps.Add(step);
        }
    }
}
