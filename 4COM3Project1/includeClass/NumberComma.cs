using System;
using System.Linq;
using System.Windows.Forms;

namespace _4COM3Project1.includeClass
{
    class NumberComma
    {
        public static void NumberFormat(TextBox txtField, bool decimalNumber = false)
        {
            if (!decimalNumber)
            {
                NumberInput.IntValidator(txtField);
            }
            else
            {
                NumberInput.DoubleValidator(txtField);
            }


            if (string.IsNullOrEmpty(txtField.Text))
            {
                return;
            }

            // Save original caret position
            int originalCaretPos = txtField.SelectionStart;
            string originalText = txtField.Text;

            string inputNum = txtField.Text.Replace(",", "");
            string commafiedNum = "";
            char firstChar = inputNum[0];

            if (firstChar == '+' || firstChar == '-')
            {
                commafiedNum = commafiedNum + firstChar.ToString();
                inputNum = inputNum.Replace("+", "").Replace("-", "");
            }

            string[] splittedNum = inputNum.Split('.');
            string decimalNum = "";

            if (splittedNum.Length == 2)
            {
                inputNum = splittedNum[0];
                decimalNum = "." + splittedNum[1];
            }

            int numLength = inputNum.Length;
            for (int i = 0; i < numLength; i++)
            {
                if ((numLength - i) % 3 == 0 && i != 0)
                {
                    commafiedNum += ",";
                }
                commafiedNum += inputNum[i];
            }

            if (commafiedNum.Length > 0 && !char.IsDigit(commafiedNum[0]))
            {
                commafiedNum = commafiedNum.Substring(1);
            }

            string newText = commafiedNum + decimalNum;

            // Calculate new caret position
            int commasBeforeCaret = originalText.Substring(0, originalCaretPos).Count(c => c == ',');
            int commasInNew = newText.Substring(0, Math.Min(originalCaretPos, newText.Length)).Count(c => c == ',');
            int newCaretPos = originalCaretPos + (commasInNew - commasBeforeCaret);

            txtField.Text = newText;
            txtField.SelectionStart = Math.Min(Math.Max(newCaretPos, 0), txtField.Text.Length);
        }

    }

    public class NumberInput
    {
        private static bool intValidatorAttached = false;
        private static bool doubleValidatorAttached = false;

        public static void IntValidator(TextBox txtField)
        {
            // Avoid attaching multiple times
            if (intValidatorAttached) return;
            intValidatorAttached = true;

            txtField.KeyPress += (sender, e) =>
            {
                char c = e.KeyChar;

                if (c == '.')
                {
                    e.Handled = true; // block the dot key
                    return;
                }

                // Allow: digits, backspace, delete, enter
                if (!(char.IsDigit(c) ||
                      c == (char)Keys.Back ||
                      c == (char)Keys.Delete ||
                      c == (char)Keys.Enter))
                {
                    e.Handled = true; // Consume the event
                }
            };
        }

        public static void DoubleValidator(TextBox txtField)
        {
            // Avoid attaching multiple times
            if (doubleValidatorAttached) return;
            doubleValidatorAttached = true;

            txtField.KeyPress += (sender, e) =>
            {
                char c = e.KeyChar;
                TextBox txt = (TextBox)sender;

                // Block additional period if one already exists
                if (c == '.' && txt.Text.Contains("."))
                {
                    e.Handled = true;
                    return;
                }

                // Allow: digits, backspace, delete, period, enter
                if (!(char.IsDigit(c) ||
                      c == (char)Keys.Back ||
                      c == (char)Keys.Delete ||
                      c == '.' ||
                      c == (char)Keys.Enter))
                {
                    e.Handled = true; // Consume the event
                }
            };
        }
    }
}