using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Projet2.Utils
{
    public static class Utils
    {

        public static bool IsNotEmpty(string input, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show($"{fieldName} cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }


        public static bool IsValidInteger(string input, string fieldName, out int result)
        {
            if (!int.TryParse(input, out result))
            {
                MessageBox.Show($"Please enter a valid whole number for {fieldName}.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        public static bool IsValidDecimal(string input, string fieldName, out decimal result)
        {
            if (!decimal.TryParse(input, out result))
            {
                MessageBox.Show($"Please enter a valid amount for {fieldName}.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        public static bool IsValidPhoneNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || !Regex.IsMatch(input, @"^[\d\+\-]+$"))
            {
                MessageBox.Show("Please enter a valid phone number (digits only).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }


        public static bool IsValidEmail(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Email cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                var addr = new System.Net.Mail.MailAddress(input);
                if (addr.Address != input)
                {
                    throw new Exception();
                }
                return true;
            }
            catch
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }


        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}