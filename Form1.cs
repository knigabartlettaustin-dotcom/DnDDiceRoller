using System;
using System.Text;
using System.Windows.Forms;

namespace DnDDiceRoller
{
    public partial class Form1 : Form
    {
        // Random number generator instance (created once to avoid duplicate random numbers)
        private Random random;

        public Form1()
        {
            InitializeComponent();
            // Initialize the random number generator
            random = new Random();
            // Populate the dice type combo box with enum values
            LoadDiceTypes();
        }

        /// <summary>
        /// Loads all available dice types from the DiceType enum into the combo box
        /// </summary>
        private void LoadDiceTypes()
        {
            // Get all values from the DiceType enum
            cmbDiceType.Items.AddRange(Enum.GetNames(typeof(DiceType)));
            // Set default selection to D20 (most commonly used in D&D)
            cmbDiceType.SelectedIndex = 5; // D20
        }

        /// <summary>
        /// Event handler for the Roll Dice button
        /// Validates input, rolls dice, and displays results
        /// </summary>
        private void btnRollDice_Click(object sender, EventArgs e)
        {
            // Validate all inputs before proceeding
            if (!ValidateInputs(out DiceType selectedDice, out int numberOfDice, out int modifier))
            {
                return; // Exit if validation fails
            }

            // Roll the dice and get results
            RollDice(selectedDice, numberOfDice, modifier);
        }

        /// <summary>
        /// Validates all user inputs
        /// Returns true if all inputs are valid, false otherwise
        /// </summary>
        private bool ValidateInputs(out DiceType selectedDice, out int numberOfDice, out int modifier)
        {
            // Initialize out parameters with default values
            selectedDice = DiceType.D20;
            numberOfDice = 0;
            modifier = 0;

            // Validate dice type selection
            if (cmbDiceType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a die type (D4, D6, D8, D10, D12, D20, or D100).",
                    "Invalid Dice Type", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Parse the selected dice type from the combo box
            selectedDice = (DiceType)Enum.Parse(typeof(DiceType), cmbDiceType.SelectedItem.ToString());

            // Validate number of dice
            if (!int.TryParse(txtNumberOfDice.Text, out numberOfDice))
            {
                MessageBox.Show("Please enter a valid whole number for the number of dice.",
                    "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Check if number of dice is greater than 0
            if (numberOfDice <= 0)
            {
                MessageBox.Show("The number of dice must be greater than 0.",
                    "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Check if number of dice is not greater than 10
            if (numberOfDice > 10)
            {
                MessageBox.Show("The number of dice cannot be greater than 10.",
                    "Too Many Dice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate modifier (optional, defaults to 0)
            if (!int.TryParse(txtModifier.Text, out modifier))
            {
                MessageBox.Show("Please enter a valid integer for the modifier.",
                    "Invalid Modifier", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // All validations passed
            return true;
        }

        /// <summary>
        /// Rolls the specified dice and displays the results
        /// Uses a StringBuilder to efficiently build the output text
        /// </summary>
        private void RollDice(DiceType diceType, int numberOfDice, int modifier)
        {
            // StringBuilder for efficient string concatenation
            StringBuilder output = new StringBuilder();

            // Variable to track the total of all dice rolls
            int total = 0;

            // Get the maximum value of the selected die
            int maxValue = (int)diceType;

            // Display header information
            output.AppendLine($"Rolling {numberOfDice}x {diceType}");
            output.AppendLine(new string('-', 40));
            output.AppendLine();

            // Loop through and roll each die
            for (int i = 1; i <= numberOfDice; i++)
            {
                // Generate a random number between 1 and the max value of the die
                int rollResult = random.Next(1, maxValue + 1);

                // Add the roll result to the running total
                total += rollResult;

                // Display the individual roll result
                output.AppendLine($"Roll {i}: {rollResult}");
            }

            // Add spacing before summary
            output.AppendLine();
            output.AppendLine(new string('-', 40));
            output.AppendLine("SUMMARY:");
            output.AppendLine(new string('-', 40));

            // Display the total of all dice rolls
            output.AppendLine($"Total of Dice Rolls: {total}");

            // Display the modifier value
            output.AppendLine($"Modifier: {(modifier >= 0 ? "+" : "")}{modifier}");

            // Calculate and display the final total (dice total + modifier)
            int finalTotal = total + modifier;
            output.AppendLine($"Final Total: {finalTotal}");

            // Display the complete output in the results text box
            txtResults.Text = output.ToString();
        }

        /// <summary>
        /// Event handler for the Exit button
        /// Closes the application
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            // Close the application
            this.Close();
        }
    }
}
