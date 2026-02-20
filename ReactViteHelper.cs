using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCSGlobal.BusinessRules.Logging
{
    internal class ReactViteHelper
    {







        /// <summary>
        /// Packs Exception details into a formatted string for logging
        /// </summary>
        /// <param name="exD">Exception to pack</param>
        /// <returns>Formatted string with all exception details</returns>
        public string PackException(Exception exD)
        {
            string packedException = string.Empty;

            try
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();

                sb.AppendLine("=== EXCEPTION DETAILS ===");
                sb.AppendLine("Exception Type: " + Convert.ToString(exD.GetType().FullName));
                sb.AppendLine("Message: " + Convert.ToString(exD.Message));
                sb.AppendLine("Source: " + Convert.ToString(exD.Source));
                sb.AppendLine("TargetSite: " + Convert.ToString(exD.TargetSite));
                sb.AppendLine("HelpLink: " + Convert.ToString(exD.HelpLink));
                sb.AppendLine("HResult: " + Convert.ToString(exD.HResult));

                if (exD.StackTrace != null)
                {
                    sb.AppendLine("StackTrace: " + Convert.ToString(exD.StackTrace));
                }

                if (exD.Data != null && exD.Data.Count > 0)
                {
                    sb.AppendLine("Data:");
                    foreach (System.Collections.DictionaryEntry entry in exD.Data)
                    {
                        string key = Convert.ToString(entry.Key);
                        string value = Convert.ToString(entry.Value);
                        sb.AppendLine("  " + key + " = " + value);
                    }
                }

                if (exD.InnerException != null)
                {
                    sb.AppendLine("=== INNER EXCEPTION ===");
                    sb.AppendLine(PackException(exD.InnerException));
                }

                packedException = sb.ToString();
            }
            catch (Exception ex)
            {
                packedException = "Error packing exception: " + Convert.ToString(ex.Message);
            }

            return packedException;
        }
    }
}
