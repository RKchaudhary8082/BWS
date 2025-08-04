

using System;
using System.Web;
using System.Data;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using System.Globalization;
using Newtonsoft.Json;

namespace BWS
{
    /// <summary>
    /// Summary description for UploadHandler
    /// </summary>
    //public class UploadHandler : IHttpHandler
    //{

    //    public void ProcessRequest(HttpContext context)
    //    {
    //        context.Response.ContentType = "application/json";
    //        var response = new { success = false, message = "", data = (object)null };
    //        try
    //        {
    //            HttpPostedFile file = context.Request.Files["file"];

    //            if (file == null || file.ContentLength == 0)
    //            {
    //                response = new { success = false, message = "No file uploaded.",data= (object)null };
    //                context.Response.Write(JsonConvert.SerializeObject(response));
    //                return;
    //            }

    //            string filename = Path.GetFileName(file.FileName);
    //            string ext = Path.GetExtension(filename).ToLower();

    //            if (ext != ".xls" && ext != ".xlsx")
    //            {
    //                response = new { success = false, message = "No file uploaded.", data = (object)null };
    //                context.Response.Write(JsonConvert.SerializeObject(response));
    //                return;
    //            }

    //            // Read Excel
    //            DataTable dt = new DataTable();

    //            using (var stream = new MemoryStream())
    //            {
    //                file.InputStream.CopyTo(stream);
    //                stream.Position = 0;

    //                using (var workbook = new XLWorkbook(stream))
    //                {
    //                    var worksheet = workbook.Worksheets.First();
    //                    var firstRow = worksheet.Row(1);

    //                    var requiredHeaders = new[] {
    //                    "S.No", "Bill No.", "Bill Date", "Date of Receipt", "Vendor Code",
    //                    "Vendor Name", "Bill Amount", "Central Receipt Number", "Plant Code*",
    //                    "Purchase Order Number*", "Currency Type*", "Forward to Employee CPF*",
    //                    "Reason for Delay", "Remarks"
    //                };

    //                    for (int j = 0; j < requiredHeaders.Length; j++)
    //                    {
    //                        string header = firstRow.Cell(j + 1).GetValue<string>().Trim();
    //                        if (string.IsNullOrWhiteSpace(header))
    //                        {
    //                            response = (success: false, message: $"Column {j + 1} is empty. Expected: '{requiredHeaders[j]}'", data = (object)null);
    //                            context.Response.Write(JsonConvert.SerializeObject(response));
    //                            return;
    //                        }

    //                        if (header != requiredHeaders[j])
    //                        {
    //                            response = (success: false, message: $"Mismatch at column {j + 1}: Expected '{requiredHeaders[j]}', but found '{header}'", data = (object)null);
    //                            context.Response.Write(JsonConvert.SerializeObject(response));
    //                            return;
    //                        }

    //                        // Add column
    //                        if (header == "Bill No.") dt.Columns.Add("INVOICE_NO");
    //                        else if (header == "Bill Date") dt.Columns.Add("INVOICE_DATE1");
    //                        else if (header == "Date of Receipt") dt.Columns.Add("DATE_OF_ENTRY1");
    //                        else if (header == "Vendor Code") dt.Columns.Add("VENDOR_CODE");
    //                        else if (header == "Vendor Name") dt.Columns.Add("vendorname");
    //                        else if (header == "Bill Amount") dt.Columns.Add("INVOICE_AMOUNT");
    //                        else if (header == "Central Receipt Number") dt.Columns.Add("CENTRAL_DAK_NO");
    //                        else if (header == "Plant Code*") dt.Columns.Add("PLANT_CODE");
    //                        else if (header == "Purchase Order Number*") dt.Columns.Add("Purchase_Order_Number");
    //                        else if (header == "Currency Type*") dt.Columns.Add("Currency_Type");
    //                        else if (header == "Forward to Employee CPF*") dt.Columns.Add("Forwarded_to");
    //                        else if (header == "Reason for Delay") dt.Columns.Add("Reason_Delay");
    //                        else if (header == "Remarks") dt.Columns.Add("Remarks");
    //                        else dt.Columns.Add(header); // default
    //                    }

    //                    foreach (var dataRow in worksheet.RowsUsed().Skip(1))
    //                    {
    //                        var newRow = dt.NewRow();
    //                        for (int i = 0; i < dt.Columns.Count; i++)
    //                        {
    //                            var val = dataRow.Cell(i + 1).Value.ToString();

    //                            if (dt.Columns[i].ColumnName == "INVOICE_DATE1" || dt.Columns[i].ColumnName == "DATE_OF_ENTRY1")
    //                            {
    //                                if (DateTime.TryParse(val, out DateTime parsedDate))
    //                                    newRow[i] = parsedDate.ToString("dd/MM/yyyy");
    //                                else
    //                                    newRow[i] = "";
    //                            }
    //                            else
    //                            {
    //                                newRow[i] = val;
    //                            }
    //                        }
    //                        dt.Rows.Add(newRow);
    //                    }

    //                    var list = dt.AsEnumerable()
    // .Select(row => dt.Columns.Cast<DataColumn>()
    //     .ToDictionary(col => col.ColumnName, col => row[col]?.ToString()))
    // .ToList();

    //                    response = new { success = true, message = "Excel processed successfully.", data = list };
    //                }
    //            }

    //        }
    //        catch (Exception ex)
    //        {
    //            response = new { success = false, message = "Error: " + ex.Message, data = (object)null };
    //        }

    //        context.Response.Write(JsonConvert.SerializeObject(response));
    //    }

    //    public bool IsReusable
    //    {
    //        get
    //        {
    //            return false;
    //        }
    //    }
    //}
}