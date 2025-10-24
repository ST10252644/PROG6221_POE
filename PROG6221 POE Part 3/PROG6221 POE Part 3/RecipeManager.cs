using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PROG6221_POE_Part_3
{
    public class RecipeManager
    {
        private List<Recipe> recipes;
        private List<OriginalRecipe> originalRecipes;

        //(Troelsen,2022)
        public RecipeManager()
        {
            recipes = new List<Recipe>();
            originalRecipes = new List<OriginalRecipe>();
        }

        //(Troelsen,2022)
        public List<Recipe> Recipes => recipes;
        public List<OriginalRecipe> OriginalRecipes => originalRecipes;

        public List<Recipe> GetAllRecipes()
        {
            return recipes;
        }

        //Recipe will be added to array list
        public void AddRecipe(Recipe recipe)
        {
            recipes.Add(recipe);

            OriginalRecipe originalRecipe = new OriginalRecipe(recipe.RecipeName)
            {
                //(Troelsen,2022)
                IngredientsQuantity = new List<decimal>(recipe.IngredientsQuantity),
                IngredientsName = new List<string>(recipe.IngredientsName),
                IngredientsUnit = new List<string>(recipe.IngredientsUnit),
                FoodGroup = new List<string>(recipe.FoodGroup),
                Calories = recipe.Calories
                
            };
            originalRecipes.Add(originalRecipe);
        }

        //method to get original recipes
        public OriginalRecipe GetOriginalRecipe(string recipeName)
        {
            return originalRecipes.Find(or => or.RecipeName == recipeName);
        }


        //Recipe wil be reset to original value
        public void ResetToOriginal(Recipe recipe, OriginalRecipe originalRecipe)
        {
            // Ensure the recipes are matching by name or some other identifier
            if (recipe.RecipeName == originalRecipe.RecipeName)
            {
                recipe.IngredientsName = new List<string>(originalRecipe.IngredientsName);
                recipe.IngredientsQuantity = new List<decimal>(originalRecipe.IngredientsQuantity);
                recipe.IngredientsUnit = new List<string>(originalRecipe.IngredientsUnit);

                //(Troelsen,2022)
                recipe.Calories = originalRecipe.Calories;
                recipe.FoodGroup = new List<string>(originalRecipe.FoodGroup);
            }
        }

        
        //scale recipe in half, double or triple
        public Recipe ScaleRecipe(Recipe recipe, double scale)
        {
            Recipe scaledRecipe = new Recipe(recipe.RecipeName + $" (Scaled {scale}x)");

            // Scale ingredients
            for (int i = 0; i < recipe.IngredientsName.Count; i++)
            {
                decimal scaledQuantity = recipe.IngredientsQuantity[i] * (decimal)scale;
                scaledRecipe.AddIngredient(scaledQuantity, recipe.IngredientsName[i], recipe.IngredientsUnit[i], recipe.FoodGroup[i]);
            }

            // Scale calories 
            scaledRecipe.Calories = (int)Math.Round(recipe.Calories * scale);

            //(Troelsen,2022)
            foreach (var step in recipe.Steps)
            {
                scaledRecipe.AddStep(step);
            }

            return scaledRecipe;
        }

        //filter recipe by ingredient name, food group or max calories
        public List<Recipe> FilterRecipes(string ingredientName, string foodGroup, int maxCalories)
        {
            var filteredRecipes = recipes;

            //(freeCodeCamp, 2022)‌
            // Filter by ingredient
            if (!string.IsNullOrEmpty(ingredientName))
            {
                ingredientName = ingredientName.Trim(); // Trim whitespace
                filteredRecipes = filteredRecipes.Where(r => r.IngredientsName.Contains(ingredientName)).ToList();
            }

            //(freeCodeCamp, 2022)‌
            // Filter by food group 
            if (!string.IsNullOrEmpty(foodGroup))
            {
                filteredRecipes = filteredRecipes.Where(r => r.FoodGroup != null && r.FoodGroup.Equals(foodGroup)).ToList();
            }

            //(freeCodeCamp, 2022)‌
            // Filter by max calories
            if (maxCalories > 0)
            {
                filteredRecipes = filteredRecipes.Where(r => r.Calories <= maxCalories).ToList();
                
            }

            return filteredRecipes;
        }



    }


   
}