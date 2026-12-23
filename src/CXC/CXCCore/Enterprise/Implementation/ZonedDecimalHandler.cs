using System;
using System.Text;

namespace CXCCore.Enterprise.Implementation
{
    public static class ZonedDecimalHandler
    {

        public static Double ConvertToDouble(string zonedDecimalValue)
        {
            Double convertedValue = 0;

            if (string.IsNullOrEmpty(zonedDecimalValue))
                return convertedValue;

            string currentZone = zonedDecimalValue.Substring(zonedDecimalValue.Length - 1, 1);
            string endDigit = string.Empty;
            int sign = 1;

            switch (currentZone)
            {
                case "{":
                    endDigit = "0";
                    break;
                case "A":
                    endDigit = "1";
                    break;
                case "B":
                    endDigit = "2";
                    break;
                case "C":
                    endDigit = "3";
                    break;
                case "D":
                    endDigit = "4";
                    break;
                case "E":
                    endDigit = "5";
                    break;
                case "F":
                    endDigit = "6";
                    break;
                case "G":
                    endDigit = "7";
                    break;
                case "H":
                    endDigit = "8";
                    break;
                case "I":
                    endDigit = "9";
                    break;
                case "}":
                    sign = -1;
                    endDigit = "0";
                    break;
                case "J":
                    sign = -1;
                    endDigit = "1";
                    break;
                case "K":
                    sign = -1;
                    endDigit = "2";
                    break;
                case "L":
                    sign = -1;
                    endDigit = "3";
                    break;
                case "M":
                    sign = -1;
                    endDigit = "4";
                    break;
                case "N":
                    sign = -1;
                    endDigit = "5";
                    break;
                case "O":
                    sign = -1;
                    endDigit = "6";
                    break;
                case "P":
                    sign = -1;
                    endDigit = "7";
                    break;
                case "Q":
                    sign = -1;
                    endDigit = "8";
                    break;
                case "R":
                    sign = -1;
                    endDigit = "9";
                    break;
            }

            string numberVal = zonedDecimalValue.Substring(0, zonedDecimalValue.Length - 2);
            string firstDecimal = zonedDecimalValue.Substring(zonedDecimalValue.Length - 2, 1);

            string decimalVal = firstDecimal + endDigit;
            string finalValue = numberVal + "." + decimalVal;

            convertedValue = sign * (Double.Parse(finalValue));

            return convertedValue;
        }

        public static String ConvertDecimalToZD(string decimalValue)
        {
            if (string.IsNullOrEmpty(decimalValue))
                return string.Empty;
            
            // Shiva: Added a condition in case the decimal is missing
            if (!(decimalValue.Contains("."))) 
                decimalValue=decimalValue+".0";
            
            StringBuilder zdValue = new StringBuilder();

            int sign = (decimalValue.StartsWith("-")) ? -1 : 1;

            string[] splitDecimalValue = decimalValue.Split('.');

            string val = string.Empty;
            if (sign < 0)
                val = splitDecimalValue[0].Substring(1, splitDecimalValue[0].Length - 1);
            else
                val = splitDecimalValue[0];

            string dec = splitDecimalValue[1];
            if (dec.Length == 1)
            {
                dec += "0";
            }
            else if (dec.Length > 2)
            {
                dec = splitDecimalValue[1].Substring(0, 2);
            }

            string firstDec = dec.Substring(0, 1);
            string secondDec = dec.Substring(1, 1);

            string endDigit = string.Empty;

            if (sign > 0)
            {
                switch (secondDec)
                {
                    case "0":
                        endDigit = "{";
                        break;
                    case "1":
                        endDigit = "A";
                        break;
                    case "2":
                        endDigit = "B";
                        break;
                    case "3":
                        endDigit = "C";
                        break;
                    case "4":
                        endDigit = "D";
                        break;
                    case "5":
                        endDigit = "E";
                        break;
                    case "6":
                        endDigit = "F";
                        break;
                    case "7":
                        endDigit = "G";
                        break;
                    case "8":
                        endDigit = "H";
                        break;
                    case "9":
                        endDigit = "I";
                        break;
                    default:
                        break;
                }
            }
            else if (sign < 0)
            {
                switch (secondDec)
                {
                    case "0":
                        endDigit = "}";
                        break;
                    case "1":
                        endDigit = "J";
                        break;
                    case "2":
                        endDigit = "K";
                        break;
                    case "3":
                        endDigit = "L";
                        break;
                    case "4":
                        endDigit = "M";
                        break;
                    case "5":
                        endDigit = "N";
                        break;
                    case "6":
                        endDigit = "O";
                        break;
                    case "7":
                        endDigit = "P";
                        break;
                    case "8":
                        endDigit = "Q";
                        break;
                    case "9":
                        endDigit = "R";
                        break;
                }
            }

            zdValue.Append(val);
            zdValue.Append(firstDec);
            zdValue.Append(endDigit);

            StringBuilder prefixDigits = new StringBuilder();

            for (int i = 0; i < (11 - zdValue.Length); i++)
            {
                prefixDigits.Append("0");
            }

            return prefixDigits.ToString() + zdValue.ToString();
        }
    }
}
