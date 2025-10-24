using System.Collections.ObjectModel;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace PROG6221_POE_Part_3
{

    public partial class MainWindow : Window
    {
        //(w3schools, 2019)
        private RecipeManager recipeManager;
        private Recipe currentRecipe;


        // Initialize the main window
        public MainWindow()
        {
            InitializeComponent();
            recipeManager = new RecipeManager();
            currentRecipe = new Recipe(RecipeNameTextBox.Text);
            DataContext = recipeManager; //(Tactic Devs, 2023)

        }



        /***********************Add recipe components******************************/

        //Add recipe components
        private void AddRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            // Show visibility of AddRecipeGrid and hide other grids
            AddRecipeGrid.Visibility = Visibility.Visible;
            DisplayRecipeGrid.Visibility = Visibility.Collapsed;
            ClearRecipeGrid.Visibility = Visibility.Collapsed;
            AlphabeticalGrid.Visibility = Visibility.Collapsed;
            ResetToOriginalGrid.Visibility = Visibility.Collapsed;
            ScalingGrid.Visibility = Visibility.Collapsed;
            FilterGrid.Visibility = Visibility.Collapsed;

            

        }

        //Add recipe components
        private void AddIngredientButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate and add the ingredient to the current recipe
            string name = IngredientNameTextBox.Text;
            

            if (decimal.TryParse(IngredientQuantityTextBox.Text, out decimal quantity))
            {
                // Use ComboBoxItem to get the selected item
                string unit = (IngredientUnitComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(); //(Tactic Devs, 2023)
                string foodGroup = (IngredientFoodGroupComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? string.Empty; ; //(Tactic Devs, 2023)

                if (int.TryParse(IngredientCaloriesTextBox.Text, out int calories))
                {
                    currentRecipe.AddIngredient(quantity, name, unit, foodGroup);
                    currentRecipe.Calories += calories;

                    // Display the ingredient details in the IngredientsAndStepsTextBox
                    IngredientsAndStepsTextBox.Text += $"Ingredient: {name}, Quantity: {quantity}, Unit: {unit}, Food Group: {foodGroup}, Calories: {calories}\n";

                    // Clear the ingredient details after adding
                    IngredientNameTextBox.Text = string.Empty;
                    IngredientQuantityTextBox.Text = string.Empty;
                    IngredientCaloriesTextBox.Text = string.Empty;
                    IngredientFoodGroupComboBox.SelectedIndex = -1;
                    IngredientUnitComboBox.SelectedIndex = -1;
                }
                else
                {
                    // Show an error message if the calorie value is invalid
                    MessageBox.Show("Please enter a valid calorie value.");
                }
            }
            else
            {
                // Show an error message if the quantity value is invalid
                MessageBox.Show("Please enter a valid quantity.");
            }
        }

        //(IAmTimCorey, 2017)‌
        //Add recipe components
        private void AddStepButton_Click(object sender, RoutedEventArgs e)
        {
            string step = InstructionsTextBox.Text;
            currentRecipe.AddStep(step);

            
            IngredientsAndStepsTextBox.Text += $"Step: {step}\n";

            InstructionsTextBox.Text = string.Empty;//(Tactic Devs, 2023)
        }

        //(IAmTimCorey, 2017)‌
        //Add recipe components
        private void SaveRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            string recipeName = RecipeNameTextBox.Text;

            // Changed: Ensure unique recipe name
            if (recipeManager.Recipes.Any(r => r.RecipeName == recipeName))
            {
                MessageBox.Show("A recipe with this name already exists. Please choose a different name.");
                return;
            }
            //(Tactic Devs, 2023)
            currentRecipe.RecipeName = recipeName;

            recipeManager.AddRecipe(currentRecipe);

            RecipeNameTextBox.Text = string.Empty;
            IngredientCaloriesTextBox.Text = string.Empty;
            IngredientFoodGroupComboBox.SelectedIndex = -1;
            IngredientsAndStepsTextBox.Text = string.Empty;
            //(Adegeo, 2023b).‌
            MessageBox.Show("Recipe saved successfully.");

            // Changed: Reset currentRecipe to prepare for adding a new recipe
            currentRecipe = new Recipe(string.Empty);

        }

        //Add recipe components
        private void CancelRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            //Reset currentRecipe to prepare for adding a new recipe
            currentRecipe = new Recipe(RecipeNameTextBox.Text);
            IngredientsAndStepsTextBox.Clear();
            InstructionsTextBox.Clear();
            MessageBox.Show("Recipe creation canceled.");
            IngredientsAndStepsTextBox.Text = string.Empty;
        }

        //Add recipe components
        private void RecipeNameTextBox_TextChanged(object sender, TextChangedEventArgs e) { }

        //Add recipe components
        private void IngredientNameTextBox_TextChanged(object sender, TextChangedEventArgs e) { }

        //Add recipe components
        private void IngredientQuantityTextBox_TextChanged(object sender, TextChangedEventArgs e) { }

        //(IAmTimCorey, 2017)‌
        //Add recipe components
        private void IngredientUnitComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        //Add recipe components
        private void IngredientCaloriesTextBox_TextChanged(object sender, TextChangedEventArgs e) { }

        //Add recipe components
        private void IngredientFoodGroupComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }

        //Add recipe components
        private void IngredientsAndStepsTextBox_TextChanged(object sender, TextChangedEventArgs e) { }

        //Add recipe components
        private void InstructionsTextBox_TextChanged(object sender, TextChangedEventArgs e) { }




        /***********************Display recipe components******************************/

        //Display recipe components
        private void DisplayRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            // Show visibility of DisplayRecipeGrid and hide other grids
            DisplayRecipeGrid.Visibility = Visibility.Visible;
            AddRecipeGrid.Visibility = Visibility.Collapsed;
            ClearRecipeGrid.Visibility = Visibility.Collapsed;
            AlphabeticalGrid.Visibility = Visibility.Collapsed;
            ResetToOriginalGrid.Visibility = Visibility.Collapsed;
            ScalingGrid.Visibility = Visibility.Collapsed;
            FilterGrid.Visibility = Visibility.Collapsed;

            //Reset the combobox and display the recipes
            RecipeComboBox.ItemsSource = null;
            RecipeComboBox.ItemsSource = recipeManager.Recipes;
            RecipeComboBox.DisplayMemberPath = "RecipeName";
            RecipeComboBox.SelectedIndex = -1;
        }

        //Display recipe components
        private void RecipeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Display the selected recipe details
            if (RecipeComboBox.SelectedIndex != -1)
            {
                // Get the selected recipe from the combobox
                Recipe selectedRecipe = RecipeComboBox.SelectedItem as Recipe;
                

                // Display the selected recipe details 
                StringBuilder recipeDetails = new StringBuilder();
                recipeDetails.AppendLine($"Recipe Name: {selectedRecipe.RecipeName}");
                recipeDetails.AppendLine("\nIngredients:");

                //(w3schools, 2019)
                // Display the ingredients details
                for (int i = 0; i < selectedRecipe.IngredientsName.Count; i++)
                {
                    recipeDetails.AppendLine($"{selectedRecipe.IngredientsQuantity[i]} {selectedRecipe.IngredientsUnit[i]} {selectedRecipe.IngredientsName[i]}");
                }

                // Display the total calories and food group
                recipeDetails.AppendLine($"\nTotal Calories: {selectedRecipe.Calories}");
                recipeDetails.AppendLine($"Food Group: {selectedRecipe.FoodGroup.Last()}");

                // Display the steps
                recipeDetails.AppendLine("\nSteps:");
                foreach (var step in selectedRecipe.Steps)
                {
                    recipeDetails.AppendLine(step);
                }

                // Display the recipe details in the RecipeDisplayTextBox2
                RecipeDisplayTextBox2.Text = recipeDetails.ToString().Trim();
            }
        }

        //Display recipe components
        private void RecipeDisplayTextBox2_TextChanged(object sender, TextChangedEventArgs e) { }



        /***********************Clear recipe components******************************/
        
        //clear recipe
        private void ClearRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            // Show visibility of ClearRecipeGrid and hide other grids
            ClearRecipeGrid.Visibility = Visibility.Visible;
            AddRecipeGrid.Visibility = Visibility.Collapsed;
            DisplayRecipeGrid.Visibility = Visibility.Collapsed;
            AlphabeticalGrid.Visibility = Visibility.Collapsed;
            ResetToOriginalGrid.Visibility = Visibility.Collapsed;
            ScalingGrid.Visibility = Visibility.Collapsed;
            FilterGrid.Visibility = Visibility.Collapsed;

            //Reset the combobox and display the recipes
            ClearRecipeComboBox.ItemsSource = recipeManager.Recipes;
            ClearRecipeComboBox.DisplayMemberPath = "RecipeName";
            ClearRecipeComboBox.SelectedIndex = -1;
        }

        //clear recipe
        private void ClearRecipeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Display the selected recipe details in the RecipeDisplayTextBox2
            if (ClearRecipeComboBox.SelectedIndex != -1)
            {
                // Get the selected recipe from the combobox
                Recipe selectedRecipe = ClearRecipeComboBox.SelectedItem as Recipe;

                // Display the selected recipe details
                StringBuilder recipeDetails = new StringBuilder();
                recipeDetails.AppendLine($"Recipe Name: {selectedRecipe.RecipeName}");

                // Display the ingredients details
                recipeDetails.AppendLine("\nIngredients:");
                for (int i = 0; i < selectedRecipe.IngredientsName.Count; i++)
                {
                    recipeDetails.AppendLine($"{selectedRecipe.IngredientsQuantity[i]} {selectedRecipe.IngredientsUnit[i]} {selectedRecipe.IngredientsName[i]}");
                }
                // Display the total calories and food group
                recipeDetails.AppendLine($"\nTotal Calories: {selectedRecipe.Calories}");
                recipeDetails.AppendLine($"Food Group: {selectedRecipe.FoodGroup.Last()}");

                // Display the steps
                recipeDetails.AppendLine("\nSteps:");
                foreach (var step in selectedRecipe.Steps)
                {
                    recipeDetails.AppendLine(step);
                }

                RecipeDisplayTextBox2.Text = recipeDetails.ToString().Trim();
            }
        }

        //clear recipe
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            // Clear the selected recipe
            if (ClearRecipeComboBox.SelectedIndex != -1)
            {
                // Get the selected recipe from the combobox
                Recipe selectedRecipe = ClearRecipeComboBox.SelectedItem as Recipe;

                // Remove the selected recipe from RecipeManager and OriginalRecipe
                recipeManager.Recipes.Remove(selectedRecipe);
                var originalRecipe = recipeManager.GetOriginalRecipe(selectedRecipe.RecipeName);
                if (originalRecipe != null)
                {
                    recipeManager.OriginalRecipes.Remove(originalRecipe);
                }

                // Clear the selection and reset UI
                ClearRecipeComboBox.SelectedIndex = -1;
               
                
                MessageBox.Show("Recipe cleared successfully.");
            }
            else
            {
                MessageBox.Show("Please select a recipe to clear.");
            }
        }


        /****************** Display recipe alphabetically components **********************/
        //(stackoverflow, 2021)
        //display alphabetically
        private void DisplayAlphabeticallyButton_Click(object sender, RoutedEventArgs e)
        {
            // Show visibility of AlphabeticalGrid and hide other grids
            AlphabeticalGrid.Visibility = Visibility.Visible;
            AddRecipeGrid.Visibility = Visibility.Collapsed;
            DisplayRecipeGrid.Visibility = Visibility.Collapsed;
            ClearRecipeGrid.Visibility = Visibility.Collapsed;
            ResetToOriginalGrid.Visibility = Visibility.Collapsed;
            ScalingGrid.Visibility = Visibility.Collapsed;
            FilterGrid.Visibility = Visibility.Collapsed;

            // Display the recipe names in the AlphabetListBox
            var recipeNames = recipeManager.Recipes.Select(r => r.RecipeName).OrderBy(RecipeName => RecipeName).ToList();
            AlphabetListBox.ItemsSource = recipeNames;
        }

        //(stackoverflow, 2021)
        //display alphabetically
        private void AlphabetListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Display the selected recipe details
            if (AlphabetListBox.SelectedItem != null)
            {
                // Get the selected recipe name from the listbox
                string selectedRecipeName = AlphabetListBox.SelectedItem.ToString();
                var selectedRecipe = recipeManager.Recipes.FirstOrDefault(r => r.RecipeName == selectedRecipeName);

                // Display the selected recipe details
                string ingredientsDetails = string.Join("\n", selectedRecipe.IngredientsName);

                // Display the steps
                string stepsDetails = string.Join("\n", selectedRecipe.Steps);

                // Display the selected recipe details in a message box
                string message = $"Selected Recipe: {selectedRecipe.RecipeName}\n" +
                                 $"Ingredients:\n{ingredientsDetails}\n" +
                                 $"Steps:\n{stepsDetails}\n" +
                                 $"Calories: {selectedRecipe.Calories}\n" +
                                 $"Food Group: {selectedRecipe.FoodGroup}";

                MessageBox.Show(message, "Recipe Details", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }



        /****************** Reset to original value components **********************/

        //reset to original value
        private void ResetToOriginalComboBox_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            // Display the selected recipe details
            if (ResetToOriginalComboBox.SelectedIndex != -1)
            {
                //(tutorialsEU, 2021).‌

                // Get the selected recipe from the combobox
                Recipe selectedRecipe = ResetToOriginalComboBox.SelectedItem as Recipe;

                // Display the selected recipe details
                StringBuilder recipeDetails = new StringBuilder();
                recipeDetails.AppendLine($"Recipe Name: {selectedRecipe.RecipeName}");
                recipeDetails.AppendLine("\nIngredients:");
                for (int i = 0; i < selectedRecipe.IngredientsName.Count; i++)
                {
                    recipeDetails.AppendLine($"{selectedRecipe.IngredientsQuantity[i]} {selectedRecipe.IngredientsUnit[i]} {selectedRecipe.IngredientsName[i]}");
                }
                recipeDetails.AppendLine($"\nTotal Calories: {selectedRecipe.Calories}");
                recipeDetails.AppendLine($"Food Group: {selectedRecipe.FoodGroup.Last()}");
                recipeDetails.AppendLine("\nSteps:");
                foreach (var step in selectedRecipe.Steps)
                {
                    recipeDetails.AppendLine(step);
                }

                ResetToOriginalDisplayTextBox.Text = recipeDetails.ToString().Trim();
            }
            ResetToOriginalDisplayTextBox.Text = string.Empty;
        }

        //(IAmTimCorey, 2017)‌
        //reset to original value
        private void ResetToOriginalButton_Click(object sender, RoutedEventArgs e)
        {
            if (ResetToOriginalComboBox.SelectedIndex != -1)
            {
                // Get the selected recipe from the combobox
                Recipe selectedRecipe = ResetToOriginalComboBox.SelectedItem as Recipe;
                OriginalRecipe originalRecipe = recipeManager.GetOriginalRecipe(selectedRecipe.RecipeName);

                // Reset the selected recipe to the original values
                if (originalRecipe != null)
                {
                    recipeManager.ResetToOriginal(selectedRecipe, originalRecipe);

                    DisplayResetRecipeDetails(selectedRecipe);
                }
            }
        }

        //reset to original value
        private void DisplayResetRecipeDetails(Recipe recipe)
        {
            //(Adegeo, 2023b).‌
            // Display the selected recipe details
            StringBuilder recipeDetails = new StringBuilder();
            recipeDetails.AppendLine($"Recipe Name: {recipe.RecipeName}");
            recipeDetails.AppendLine("\nIngredients:");

            // Display the ingredients details
            for (int i = 0; i < recipe.IngredientsName.Count; i++)
            {
                recipeDetails.AppendLine($"{recipe.IngredientsQuantity[i]} {recipe.IngredientsUnit[i]} {recipe.IngredientsName[i]}");
            }

            //(Adegeo, 2023b).‌
            // Display the total calories and food group
            recipeDetails.AppendLine($"\nTotal Calories: {recipe.Calories}");
            recipeDetails.AppendLine($"Food Group: {recipe.FoodGroup.Last()}");

            // Display the steps
            recipeDetails.AppendLine("\nSteps:");
            foreach (var step in recipe.Steps)
            {
                recipeDetails.AppendLine(step);
            }

            ResetToOriginalDisplayTextBox.Text = recipeDetails.ToString().Trim();
        }

        //reset to original value
        private void ResetToOriginalDisplayTextBox_TextChanged(object sender, TextChangedEventArgs e) { }


        //reset to original value
        private void ResetRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            // Show visibility of ResetToOriginalGrid and hide other grids
            ResetToOriginalGrid.Visibility = Visibility.Visible;
            AddRecipeGrid.Visibility = Visibility.Collapsed;
            DisplayRecipeGrid.Visibility = Visibility.Collapsed;
            ClearRecipeGrid.Visibility = Visibility.Collapsed;
            AlphabeticalGrid.Visibility = Visibility.Collapsed;
            ScalingGrid.Visibility = Visibility.Collapsed;
            FilterGrid.Visibility = Visibility.Collapsed;

            // Display the recipes in the ResetToOriginalComboBox
            ResetToOriginalComboBox.ItemsSource = recipeManager.Recipes;
            ResetToOriginalComboBox.DisplayMemberPath = "RecipeName";
            ResetToOriginalComboBox.SelectedIndex = -1;
        }




        /****************** Scale recipe components **********************/
        // Scale recipe components
        private void ScaleRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            //(tutorialsEU, 2021).‌

            // Show visibility of ScalingGrid and hide other grids
            ResetToOriginalGrid.Visibility = Visibility.Collapsed;
            AddRecipeGrid.Visibility = Visibility.Collapsed;
            DisplayRecipeGrid.Visibility = Visibility.Collapsed;
            ClearRecipeGrid.Visibility = Visibility.Collapsed;
            AlphabeticalGrid.Visibility = Visibility.Collapsed;
            ScalingGrid.Visibility = Visibility.Visible;
            FilterGrid.Visibility = Visibility.Collapsed;

            // Display the recipes in the RecipeSelectionComboBox
            RecipeSelectionComboBox.ItemsSource = recipeManager.Recipes;
            RecipeSelectionComboBox.DisplayMemberPath = "RecipeName";
            RecipeSelectionComboBox.SelectedIndex = -1;
        }

        // Scale recipe components
        private void RecipeSelectionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RecipeSelectionComboBox.SelectedIndex != -1)
            {
                //(Adegeo, 2023b).‌
                // Get the selected recipe from the combobox
                Recipe selectedRecipe = RecipeSelectionComboBox.SelectedItem as Recipe;
                StringBuilder recipeDetails = new StringBuilder();
                recipeDetails.AppendLine($"Recipe Name: {selectedRecipe.RecipeName}");
                recipeDetails.AppendLine("\nIngredients:");
                for (int i = 0; i < selectedRecipe.IngredientsName.Count; i++)
                {
                    recipeDetails.AppendLine($"{selectedRecipe.IngredientsQuantity[i]} {selectedRecipe.IngredientsUnit[i]} {selectedRecipe.IngredientsName[i]}");
                }
                recipeDetails.AppendLine($"\nTotal Calories: {selectedRecipe.Calories}");
                recipeDetails.AppendLine($"Food Group: {selectedRecipe.FoodGroup.Last()}");
                recipeDetails.AppendLine("\nSteps:");
                foreach (var step in selectedRecipe.Steps)
                {
                    recipeDetails.AppendLine(step);
                }

                RecipeDisplayTextBox.Text = recipeDetails.ToString().Trim();
            }
            
            RecipeSelectionComboBox.Text = string.Empty;
        }

        // Scale recipe components
        private void ScaleHalfButton_Click(object sender, RoutedEventArgs e)
        {
            // Scale the selected recipe by 0.5
            if (RecipeSelectionComboBox.SelectedIndex != -1)
            {
                Recipe selectedRecipe = RecipeSelectionComboBox.SelectedItem as Recipe;
                ScaleAndDisplayRecipe(selectedRecipe, 0.5);
            }
        }

        // Scale recipe components
        private void ScaleDoubleButton_Click(object sender, RoutedEventArgs e)
        {
            //(tutorialsEU, 2021).‌

            // Scale the selected recipe by 2
            if (RecipeSelectionComboBox.SelectedIndex != -1)
            {
                Recipe selectedRecipe = RecipeSelectionComboBox.SelectedItem as Recipe;
                ScaleAndDisplayRecipe(selectedRecipe, 2.0);
            }
        }

        // Scale recipe components
        private void ScaleTripleButton_Click(object sender, RoutedEventArgs e)
        {
            // Scale the selected recipe by 3
            if (RecipeSelectionComboBox.SelectedIndex != -1)
            {
                Recipe selectedRecipe = RecipeSelectionComboBox.SelectedItem as Recipe;
                ScaleAndDisplayRecipe(selectedRecipe, 3.0);
            }
        }
        // Scale recipe components
        private void RecipeDisplayTextBox_TextChanged(object sender, TextChangedEventArgs e) { }

        // Scale recipe components
        private void ScaleAndDisplayRecipe(Recipe recipe, double scale)
        {
            // Scale the recipe and display the scaled recipe
            Recipe scaledRecipe = recipeManager.ScaleRecipe(recipe, scale);
            DisplayScaledRecipe(scaledRecipe);
            MessageBox.Show($"Recipe scaled {scale}x successfully.");
        }

        //  Scale recipe components
        private void DisplayScaledRecipe(Recipe scaledRecipe)
        {
            // Display the scaled recipe details
            StringBuilder recipeDetails = new StringBuilder();
            recipeDetails.AppendLine($"Scaled Recipe Name: {scaledRecipe.RecipeName}");

            // Display the ingredients details
            recipeDetails.AppendLine("\nIngredients:");
            for (int i = 0; i < scaledRecipe.IngredientsName.Count; i++)
            {
                recipeDetails.AppendLine($"{scaledRecipe.IngredientsQuantity[i]} {scaledRecipe.IngredientsUnit[i]} {scaledRecipe.IngredientsName[i]}");
            }

            // Display the total calories and food group    
            recipeDetails.AppendLine($"\nTotal Calories: {scaledRecipe.Calories}");
            recipeDetails.AppendLine($"Food Group: {scaledRecipe.FoodGroup.Last()}");

            // Display the steps
            recipeDetails.AppendLine("\nSteps:");
            foreach (var step in scaledRecipe.Steps)
            {
                recipeDetails.AppendLine(step);
            }
            // Display the scaled recipe details in the RecipeDisplayTextBox
            RecipeDisplayTextBox.Text = recipeDetails.ToString().Trim();
        }







        /****************** Filter components **********************/

        //filter
        private void TextBoxIngredient_TextChanged(object sender, TextChangedEventArgs e) { }
        //filter
        private void FilterFoodGroups_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        //filter
        private void TextBoxMaxCalories_TextChanged_1(object sender, TextChangedEventArgs e) { }

        //filter
        private void FilterButtonn_Click(object sender, RoutedEventArgs e)
        {
            //(freeCodeCamp, 2022)‌
            FilterRecipes();
        }

        //filter
        private void FilterRecipes()
        {
            //(freeCodeCamp, 2022)‌
            // Get the filter criteria
            string ingredientName = TextBoxIngredient.Text.Trim();
            string foodGroup = (FilterFoodGroups.SelectedItem as ComboBoxItem)?.Content.ToString() ?? string.Empty;
            int maxCalories;
            if (!int.TryParse(TextBoxMaxCalories.Text.Trim(), out maxCalories))
            {
                maxCalories = int.MaxValue; 
            }
            // Perform filtering based on the criteria
            var filteredRecipes = recipeManager.FilterRecipes(ingredientName, foodGroup, maxCalories);

            // Update the ListBox with filtered recipes
            ListBoxRecipes.ItemsSource = filteredRecipes;
        }

        //filter
        private void ListBoxRecipes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //  Display the selected recipe details
            if (ListBoxRecipes.SelectedItem != null && ListBoxRecipes.SelectedItem is Recipe selectedRecipe)
            {
                //(freeCodeCamp, 2022)‌
                string ingredientsDetails = string.Join("\n", selectedRecipe.IngredientsName);
                // Display the steps
                string stepsDetails = string.Join("\n", selectedRecipe.Steps);
                //  Display the selected recipe details in a message box
                string message = $"Selected Recipe: {selectedRecipe.RecipeName}\n" +
                                 $"Ingredients:\n{ingredientsDetails}\n" +
                                 $"Steps:\n{stepsDetails}\n" +
                                 $"Calories: {selectedRecipe.Calories}\n" +
                                 $"Food Group: {selectedRecipe.FoodGroup}";

                MessageBox.Show(message, "Recipe Details", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        //filter
        private void FilterRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            //(tutorialsEU, 2021).‌
            // Show visibility of FilterGrid and hide other grids
            ResetToOriginalGrid.Visibility = Visibility.Collapsed;
            AddRecipeGrid.Visibility = Visibility.Collapsed;
            DisplayRecipeGrid.Visibility = Visibility.Collapsed;
            ClearRecipeGrid.Visibility = Visibility.Collapsed;
            AlphabeticalGrid.Visibility = Visibility.Collapsed;
            ScalingGrid.Visibility = Visibility.Collapsed;
            FilterGrid.Visibility = Visibility.Visible;

            
        }

        //filter
        private void ClearFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            // Clear the filter criteria and display all recipes
            TextBoxIngredient.Text = string.Empty;
            FilterFoodGroups.SelectedIndex = -1;
            TextBoxMaxCalories.Text = string.Empty;
            ListBoxRecipes.ItemsSource = null;
            ListBoxRecipes.Items.Clear();
            ListBoxRecipes.ItemsSource = recipeManager.Recipes;
            //(Troelsen,2022)
        }
    }
}

/*
 ***********All References of project***********
 
-Adegeo (2023a). Menu Overview - WPF .NET Framework. [online] learn.microsoft.com. Available at: https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/grid?view=netframeworkdesktop-4.8 [Accessed 27 Jun. 2024].

-adegeo (2023b). How to display a message box - WPF .NET. [online] learn.microsoft.com. Available at: https://learn.microsoft.com/en-us/dotnet/desktop/wpf/windows/how-to-open-message-box?view=netdesktop-8.0.‌

-IAmTimCorey. (2017). Intro to WPF: Learn the basics and best practices of WPF for C#. [online] YouTube. Available at: https://www.youtube.com/watch?v=gSfMNjWNoX0&t=3503s [Accessed 27 Jun. 2024].

-Tactic Devs. (2023). The Basics of Data Binding in WPF. [online] YouTube. Available at: https://www.youtube.com/watch?v=hZmpa53b5R8 [Accessed 27 Jun. 2024].

-Lindsay D.M. (2022). This Chart Shows You How to Convert Cooking Measurements. [online] Taste of Home. Available at: https://www.tasteofhome.com/article/cooking-measurement-conversion/.

- Troelsen, A. and Japikse, P. (2022). Pro C# 10 with .NET 6. Apress.

-Stack Overflow. (2021). How does this ‘Sort((x, y) => x.compareTo(y))’ work? [online] Available at: https://stackoverflow.com/questions/66182228/how-does-this-sortx-y-x-comparetoy-work [Accessed 30 May 2024].

-w3schools. (2019). C# Arrays. [online] www.w3schools.com. Available at: https://www.w3schools.com/cs/cs_arrays.php.‌

-tutorialsEU. (2021). 🔥 C# GUI Tutorial using WPF | XAML | - Windows Presentation Foundation. [online] Available at: https://www.youtube.com/watch?v=oSeYvMEH7jc.

-freeCodeCamp. (2022). Filtering in C# – How to Filter a List with Code Examples. [online] Available at: https://www.freecodecamp.org/news/filtering-in-csharp-how-to-filter-a-list-with-code-examples/ [Accessed 27 Jun. 2024].

 
 */
