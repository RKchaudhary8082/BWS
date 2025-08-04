using ClosedXML.Excel;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BWS
{
    public partial class Bill_Entry_With_PO : System.Web.UI.Page
    {
        BL bl = new BL();
        private static readonly List<string> requiredHeaders = new List<string>
    {
        "S.No",
        "Bill No.",
        "Bill Date",
        "Date of Receipt",
        "Vendor Code",
        "Vendor Name",
        "Bill Amount",
        "Central Receipt Number",
        "Plant Code*",
        "Purchase Order Number*",
        "Currency Type*",
        "Forward to Employee CPF*",       
        "Remarks",
        "Reason for Delay"
    };
        protected void Page_Load(object sender, EventArgs e)
        {
            hfIsPostBack.Value = Page.IsPostBack.ToString().ToLower();
            if (!IsPostBack)
            {
                bindgrid();
            }
        }

        public void bindgrid()
        {
            string query = @"select INVOICE_NO,CENTRAL_DAK_NO,to_char(INVOICE_DATE,'dd/MM/yyyy') as INVOICE_DATE1,
                                    to_char(DATE_OF_ENTRY,'dd/MM/yyyy') as DATE_OF_ENTRY1,VENDOR_CODE,
                                    (Select VENDOR_NAME from SAP_VENDOR_MASTER sv where sv.VENDOR_CODE=cd.VENDOR_CODE ) as vendorname,
                                    INVOICE_AMOUNT,RECEIPT_NO
                             from central_dak_entry cd  where round(address_cpf) = round('" + Session["Emp_id"] + "') and central_dak_no not in (select central_dak_no from sap_bws_hdr)";

            DataTable dt = bl.getIntoDatatable(query);

            if (dt.Rows.Count > 0)
            {
                grd_Bill_Entry.DataSource = dt;
                grd_Bill_Entry.DataBind();
                btn_upload.Visible = true;
                btn_download_format.Visible = true;
                btnExcel.Visible = true;
                btnreceive.Visible = true;
                div_data_Upload.Visible = true;
                show_messgae_error.Visible = false;
                DataTable dtplantcode = bl.getIntoDatatable("select PLANT_CODE, PLANT_NAME, PLANT_CODE || ' ' || '[' || PLANT_NAME || ']' as fullplantname from sap_plant_master order by PLANT_CODE");
                DataTable dtcurrencytype = bl.getIntoDatatable("select CURRENCYCODE from SAP_CURRENCIES_TYPE");
                DataTable dt_Employee = bl.getIntoDatatable("select Emp_No,EMP_NAME, EMP_NAME || ' - ' || EMP_NO || ' - ( ' || DESIGNATION || ' ) - ( ' || DEPARTMENT || ' ) - ( ' || Location || ' )' as fullempname from gailinter.ERP_HR_DAT order by EMP_NAME asc");
                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    DropDownList ddl_Plant_Code = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Plant_Code");
                //    DropDownList ddl_Currency_type = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Currency_type");
                //    DropDownList ddl_forward_Employee = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_forward_Employee");
                //    HiddenField hd_Central_Dak_No = (HiddenField)grd_Bill_Entry.Rows[i].FindControl("hd_Central_Dak_No");
                //    BindDropDownList(ddl_Plant_Code, dtplantcode, "fullplantname", "PLANT_CODE");
                //    BindDropDownList(ddl_Currency_type, dtcurrencytype, "CURRENCYCODE", "CURRENCYCODE");
                //    ddl_Currency_type.SelectedValue = "INR";
                //    BindDropDownList(ddl_forward_Employee, dt_Employee, "fullempname", "Emp_No");
                //}
            }
            else
            {

                div_data_Upload.Visible = false;
                btn_upload.Visible = false;
                btn_download_format.Visible = false;
                btnExcel.Visible = false;
                btnreceive.Visible = false;
                show_messgae_error.Visible = true;

                grd_Bill_Entry.DataSource = null;
                grd_Bill_Entry.DataBind();
            }



            //string query = @"select INVOICE_NO,CENTRAL_DAK_NO,to_char(INVOICE_DATE,'dd/MM/yyyy') as INVOICE_DATE1,to_char(DATE_OF_ENTRY,'dd/MM/yyyy') as DATE_OF_ENTRY1,VENDOR_CODE,(Select VENDOR_NAME  From SAP_VENDOR_MASTER sv Where sv.VENDOR_CODE=cd.VENDOR_CODE )  as vendorname,INVOICE_AMOUNT,RECEIPT_NO
            //from central_dak_entry cd where round(address_cpf) = round('" + Session["Emp_id"] + "') and central_dak_no not in (select central_dak_no from sap_bws_hdr )";
            //DataTable dt = bl.getIntoDatatable(query);
            //if (dt.Rows.Count > 0)
            //{
            //    grd_Bill_Entry.DataSource = dt;
            //    grd_Bill_Entry.DataBind();

            //    btn_upload.Visible = true;
            //    btn_download_format.Visible = true;
            //    btnExcel.Visible = true;
            //    btnreceive.Visible = true;
            //    div_data_Upload.Visible = true;
            //    show_messgae_error.Visible = false;
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        DropDownList ddl_Plant_Code = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Plant_Code");
            //        DropDownList ddl_Currency_type = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Currency_type");
            //        DropDownList ddl_forward_Employee = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_forward_Employee");
            //        HiddenField hd_Central_Dak_No = (HiddenField)grd_Bill_Entry.Rows[i].FindControl("hd_Central_Dak_No");



            //        DataTable dtplantcode = bl.getIntoDatatable("select PLANT_CODE, PLANT_NAME, PLANT_CODE || ' ' || '[' || PLANT_NAME || ']' as fullplantname from sap_plant_master order by PLANT_CODE");
            //        if (dtplantcode.Rows.Count > 0)
            //        {
            //            ddl_Plant_Code.DataSource = dtplantcode;
            //            ddl_Plant_Code.DataTextField = "fullplantname";
            //            ddl_Plant_Code.DataValueField = "PLANT_CODE";
            //            ddl_Plant_Code.DataBind();
            //            ddl_Plant_Code.Items.Insert(0, new ListItem("Please select", ""));
            //        }
            //        else
            //        {
            //            ddl_Plant_Code.DataSource = null;

            //            ddl_Plant_Code.DataBind();
            //            ddl_Plant_Code.Items.Insert(0, new ListItem("Please select", ""));
            //        }

            //        DataTable dtcurrencytype = bl.getIntoDatatable("select CURRENCYCODE from SAP_CURRENCIES_TYPE");
            //        if (dtcurrencytype.Rows.Count > 0)
            //        {
            //            ddl_Currency_type.DataSource = dtcurrencytype;
            //            ddl_Currency_type.DataTextField = "CURRENCYCODE";
            //            ddl_Currency_type.DataValueField = "CURRENCYCODE";
            //            ddl_Currency_type.DataBind();
            //            ddl_Currency_type.Items.Insert(0, new ListItem("Please select", ""));
            //            ddl_Currency_type.SelectedValue = "INR";
            //        }
            //        else
            //        {
            //            ddl_Currency_type.DataSource = null;

            //            ddl_Currency_type.DataBind();
            //            ddl_Currency_type.Items.Insert(0, new ListItem("Please select", ""));
            //        }

            //        DataTable dt_Employee = bl.getIntoDatatable("select Emp_No,EMP_NAME, EMP_NAME || ' - ' || EMP_NO || ' - ( ' || DESIGNATION || ' ) - ( ' || DEPARTMENT || ' ) - ( ' || Location || ' )' as fullempname  from gailinter.ERP_HR_DAT order by EMP_NAME asc");
            //        if (dt_Employee.Rows.Count > 0)
            //        {
            //            ddl_forward_Employee.DataSource = dt_Employee;
            //            ddl_forward_Employee.DataTextField = "fullempname";
            //            ddl_forward_Employee.DataValueField = "Emp_No";
            //            ddl_forward_Employee.DataBind();
            //            ddl_forward_Employee.Items.Insert(0, new ListItem("Please select", ""));
            //        }
            //        else
            //        {
            //            ddl_forward_Employee.DataSource = null;

            //            ddl_forward_Employee.DataBind();
            //            ddl_forward_Employee.Items.Insert(0, new ListItem("Please select", ""));
            //        }

            //    }


            //}
            //else
            //{
            //    div_data_Upload.Visible = false;
            //    btn_upload.Visible = false;
            //    btn_download_format.Visible = false;
            //    btnExcel.Visible = false;
            //    btnreceive.Visible = false;
            //    show_messgae_error.Visible = true;
            //    grd_Bill_Entry.DataSource = null;
            //    grd_Bill_Entry.DataBind();
            //}

        }
        private void BindDropDownList(DropDownList ddl, DataTable dt, string textField, string valueField)
        {
            if (dt.Rows.Count > 0)
            {
                ddl.DataSource = dt;
                ddl.DataTextField = textField;
                ddl.DataValueField = valueField;
                ddl.DataBind();
                ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Please select", ""));
            }
            else
            {
                ddl.DataSource = null;
                ddl.DataBind();
                ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Please select", ""));
            }
        }

        protected void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                ExportGridToExcel();
            }
            catch (Exception ex)
            {
            }
        }
        private void ExportGridToExcel()
        {
            try
            {
                DataTable dt = new DataTable("DATAGRIDVIEW");
                foreach (DataControlField col in grd_Bill_Entry.Columns)
                {
                    if ((col.HeaderText == "Selection Box"))
                    {

                    }
                    else
                    {
                        dt.Columns.Add(col.HeaderText);
                    }


                }



                for (int i = 0; i < grd_Bill_Entry.Rows.Count; i++)
                {
                    dt.Rows.Add();
                    //DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    Label lblSno = (Label)grd_Bill_Entry.Rows[i].FindControl("lblsno");
                    dt.Rows[i][0] = lblSno.Text;

                    Label lblapplino = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Bill_No");
                    dt.Rows[i][1] = lblapplino.Text;

                    Label lblAppDate = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Bill_Date");
                    dt.Rows[i][2] = lblAppDate.Text;

                    Label lblnationalproject = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Date_receipt");
                    dt.Rows[i][3] = lblnationalproject.Text;

                    Label lblproject = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Vendor_Code");
                    dt.Rows[i][4] = lblproject.Text;

                    Label lblpurpose11 = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Vendor_Name");
                    dt.Rows[i][5] = lblpurpose11.Text;

                    Label lbltypepurpose11 = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Bill_Amount");
                    dt.Rows[i][6] = lbltypepurpose11.Text;

                    Label lblregion = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Receipt_no");
                    dt.Rows[i][7] = lblregion.Text;

                    DropDownList lblMaintBase = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Plant_Code");
                    dt.Rows[i][8] = lblMaintBase.SelectedValue;

                    DropDownList ddl_PO_Number = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_PO_Number");
                    dt.Rows[i][9] = ddl_PO_Number.SelectedValue;

                    DropDownList lblpurpose = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Currency_type");
                    dt.Rows[i][10] = lblpurpose.SelectedValue;


                    DropDownList lblcrossutility = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_forward_Employee");
                    dt.Rows[i][11] = lblcrossutility.SelectedValue;

                    TextBox lblpiplinestate = (TextBox)grd_Bill_Entry.Rows[i].FindControl("txt_Reason_Delay");
                    dt.Rows[i][12] = lblpiplinestate.Text;

                    TextBox lblpiplinedistrict = (TextBox)grd_Bill_Entry.Rows[i].FindControl("txt_Remarks");
                    dt.Rows[i][13] = lblpiplinedistrict.Text;



                }

                using (ClosedXML.Excel.XLWorkbook wb = new ClosedXML.Excel.XLWorkbook())
                {


                    wb.Worksheets.Add(dt);

                    // Export to response stream
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=BWS_With_PO_Download.xlsx");

                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            { }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }

        protected void btn_download_format_Click(object sender, EventArgs e)
        {
            DownloadFormatToExcel();
        }
        private void DownloadFormatToExcel()
        {
            try
            {
                DataTable dt = new DataTable("DATAGRIDVIEW");
                foreach (DataControlField col in grd_Bill_Entry.Columns)
                {
                    if ((col.HeaderText == "Selection Box"))
                    {

                    }
                    else
                    {
                        dt.Columns.Add(col.HeaderText);
                    }


                }



                for (int i = 0; i < grd_Bill_Entry.Rows.Count; i++)
                {
                    dt.Rows.Add();
                    //DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    Label lblSno = (Label)grd_Bill_Entry.Rows[i].FindControl("lblsno");
                    dt.Rows[i][0] = lblSno.Text;

                    Label lblapplino = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Bill_No");
                    dt.Rows[i][1] = lblapplino.Text;

                    Label lblAppDate = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Bill_Date");
                    dt.Rows[i][2] = lblAppDate.Text;

                    Label lblnationalproject = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Date_receipt");
                    dt.Rows[i][3] = lblnationalproject.Text;

                    Label lblproject = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Vendor_Code");
                    dt.Rows[i][4] = lblproject.Text;

                    Label lblpurpose11 = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Vendor_Name");
                    dt.Rows[i][5] = lblpurpose11.Text;

                    Label lbltypepurpose11 = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Bill_Amount");
                    dt.Rows[i][6] = lbltypepurpose11.Text;

                    Label lblregion = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Receipt_no");
                    dt.Rows[i][7] = lblregion.Text;

                    DropDownList lblMaintBase = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Plant_Code");
                    dt.Rows[i][8] = lblMaintBase.SelectedValue;

                    DropDownList ddl_PO_Number = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_PO_Number");
                    dt.Rows[i][9] = ddl_PO_Number.SelectedValue;

                    DropDownList lblpurpose = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Currency_type");
                    dt.Rows[i][10] = lblpurpose.SelectedValue;


                    DropDownList lblcrossutility = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_forward_Employee");
                    dt.Rows[i][11] = lblcrossutility.SelectedValue;

                    TextBox lblpiplinestate = (TextBox)grd_Bill_Entry.Rows[i].FindControl("txt_Reason_Delay");
                    dt.Rows[i][12] = lblpiplinestate.Text;

                    TextBox lblpiplinedistrict = (TextBox)grd_Bill_Entry.Rows[i].FindControl("txt_Remarks");
                    dt.Rows[i][13] = lblpiplinedistrict.Text;



                }

                using (ClosedXML.Excel.XLWorkbook wb = new ClosedXML.Excel.XLWorkbook())
                {
                    var worksheet = wb.Worksheets.Add(dt, "Sheet1");


                    worksheet.Cells().Style.Protection.SetLocked(false);

                    for (int j = 1; j < 2; j++)
                    {
                        worksheet.Cell("A" + j).Value = "S.No";
                        worksheet.Cell("B" + j).Value = "Bill No.";
                        worksheet.Cell("C" + j).Value = "Bill Date";
                        worksheet.Cell("D" + j).Value = "Date of Receipt";
                        worksheet.Cell("E" + j).Value = "Vendor Code";
                        worksheet.Cell("F" + j).Value = "Vendor Name";
                        worksheet.Cell("G" + j).Value = "Bill Amount";
                        worksheet.Cell("H" + j).Value = "Central Receipt Number";

                        worksheet.Cell("I" + j).Value = "Plant Code*";
                        worksheet.Cell("J" + j).Value = "Purchase Order Number*";
                        worksheet.Cell("K" + j).Value = "Currency Type*";
                        worksheet.Cell("L" + j).Value = "Forward to Employee CPF*";
                        
                        worksheet.Cell("M" + j).Value = "Remarks";
                        worksheet.Cell("N" + j).Value = "Reason for Delay";
                        worksheet.Range("A" + j + ":H" + j).Style.Protection.SetLocked(true);

                        worksheet.Range("I" + j + ":N" + j).Style.Protection.SetLocked(false);

                        // Optional: highlight locked cells
                        worksheet.Range("A" + j + ":H" + j).Style.Fill.BackgroundColor = XLColor.FromHtml("#265A88");
                        worksheet.Range("I" + j + ":N" + j).Style.Fill.BackgroundColor = XLColor.FromHtml("#265A88");
                    }

                    int datacount = Convert.ToInt32(dt.Rows.Count) + 2;
                    int dtdatacount = 0;
                    for (int i = 2; i < datacount; i++)
                    {
                        worksheet.Column("B").Style.NumberFormat.Format = "@";
                        worksheet.Range("B" + i).Style.NumberFormat.Format = "@";

                        worksheet.Column("H").Style.NumberFormat.Format = "@";
                        worksheet.Range("H" + i).Style.NumberFormat.Format = "@";

                        worksheet.Cell("A" + i).Value = dt.Rows[dtdatacount][0] + "";
                        worksheet.Cell("B" + i).Value = dt.Rows[dtdatacount][1] + "";
                        worksheet.Cell("C" + i).Value = dt.Rows[dtdatacount][2] + "";
                        worksheet.Cell("D" + i).Value = dt.Rows[dtdatacount][3] + ""; ;
                        worksheet.Cell("E" + i).Value = dt.Rows[dtdatacount][4] + "";
                        worksheet.Cell("F" + i).Value = dt.Rows[dtdatacount][5] + "";
                        worksheet.Cell("G" + i).Value = dt.Rows[dtdatacount][6] + "";
                        worksheet.Cell("H" + i).Value = dt.Rows[dtdatacount][7] + "";

                        worksheet.Cell("I" + i).Value = dt.Rows[dtdatacount][8] + "";
                        worksheet.Cell("J" + i).Value = dt.Rows[dtdatacount][9] + "";
                        worksheet.Cell("K" + i).Value = dt.Rows[dtdatacount][10] + "";
                        worksheet.Cell("L" + i).Value = dt.Rows[dtdatacount][11] + "";
                        worksheet.Cell("M" + i).Value = dt.Rows[dtdatacount][12] + "";
                        worksheet.Cell("N" + i).Value = dt.Rows[dtdatacount][13] + "";

                        // Lock columns A to H on row i (no space in range string)
                        worksheet.Range("A" + i + ":H" + i).Style.Protection.SetLocked(true);
                        worksheet.Range("I" + i + ":N" + i).Style.NumberFormat.SetFormat("@");
                        worksheet.Range("I" + i + ":N" + i).Style.Protection.SetLocked(false);

                        // Optional: highlight locked cells
                        worksheet.Range("A" + i + ":H" + i).Style.Fill.BackgroundColor = XLColor.LightGray;

                        dtdatacount = dtdatacount + 1;


                    }

                    var lastUsedRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;

                    // Define max row to unlock (e.g., up to 1000 or entire sheet)
                    int maxRow = 100; // or worksheet.Rows().Count() for all rows

                    for (int k = lastUsedRow + 1; k <= maxRow; k++)
                    {
                        //// Unlock cells A to H in row i
                        worksheet.Range("B" + k).Style.NumberFormat.Format = "@";
                        worksheet.Range("H" + k).Style.NumberFormat.Format = "@";
                        worksheet.Range("I" + k + ":N" + k).Style.NumberFormat.SetFormat("@");
                        worksheet.Range("I" + k + ":N" + k).Style.Protection.SetLocked(false);





                    }




                    worksheet.Protect("your_password_here");
                    worksheet.Protection.SelectUnlockedCells = true;
                    worksheet.Protection.SelectLockedCells = false;
                    worksheet.Protection.FormatCells = false;
                    worksheet.Protection.FormatColumns = false;
                    worksheet.Protection.FormatRows = false;
                    worksheet.Protection.InsertRows = false;
                    worksheet.Protection.InsertColumns = false;
                    worksheet.Protection.DeleteRows = false;
                    worksheet.Protection.DeleteColumns = false;
                    worksheet.Protection.Sort = false;
                    worksheet.Protection.AutoFilter = false;
                    worksheet.Protection.PivotTables = false;


                    // Export to response stream
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=BWS_With_PO.xlsx");

                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            { }
        }

        protected void btn_upload_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["Dt"] = null;
                string filename = Path.GetFileName(file_upload_Non_PO.FileName);
                string ext = Path.GetExtension(filename);
                if (file_upload_Non_PO.HasFile)
                {
                    if ((ext.Trim().ToLower() == ".xls") || (ext.Trim().ToLower() == ".xlsx"))
                    {
                        using (var stream = new MemoryStream(file_upload_Non_PO.FileBytes))
                        using (var workbook = new XLWorkbook(stream))
                        {
                            // Get the first worksheet
                            var worksheet = workbook.Worksheets.First();

                            var firstRow_data = worksheet.Row(1);

                            for (int j = 0; j < requiredHeaders.Count; j++)
                            {
                                string actualHeader = firstRow_data.Cell(j + 1).GetValue<string>().Trim();

                                if (string.IsNullOrWhiteSpace(actualHeader))
                                {
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Column {" + (j + 1) + "}: is empty. Expected: \"{" + requiredHeaders[j] + "}\"', 'Error');", true);

                                    
                                    return;
                                }
                                //return $"Column {j + 1} is empty. Expected: '{requiredHeaders[j]}'";

                                if (actualHeader != requiredHeaders[j])
                                {
                                    //Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Mismatch at column " + (j + 1) + ": Expected '" + (requiredHeaders[j]) + "', but found " + (actualHeader) + "', 'Error');", true);

                                    Page.ClientScript.RegisterStartupScript(this.GetType(),"clearControls","ShowMessage('Mismatch at column {"+(j + 1)+"}: Expected \"{"+requiredHeaders[j]+"}\", but found \"{"+actualHeader+"}\"', 'Error');",true);
                                    return;
                                }

                            }


                            // Create DataTable
                            DataTable dt = new DataTable();

                            // Read the headers
                            bool firstRow = true;
                            foreach (var row in worksheet.RowsUsed())
                            {
                                if (firstRow)
                                {
                                    foreach (var cell in row.Cells())
                                    {
                                        if (cell.Value.ToString() == "S.No")
                                        {
                                            dt.Columns.Add(cell.Value.ToString());
                                        }
                                        if (cell.Value.ToString() == "Bill No.")
                                        {
                                            dt.Columns.Add("INVOICE_NO");
                                        }
                                        if (cell.Value.ToString() == "Bill Date")
                                        {
                                            dt.Columns.Add("INVOICE_DATE1");
                                        }
                                        if (cell.Value.ToString() == "Date of Receipt")
                                        {
                                            dt.Columns.Add("DATE_OF_ENTRY1");
                                        }
                                        if (cell.Value.ToString() == "Vendor Code")
                                        {
                                            dt.Columns.Add("VENDOR_CODE");
                                        }
                                        if (cell.Value.ToString() == "Vendor Name")
                                        {
                                            dt.Columns.Add("vendorname");
                                        }
                                        if (cell.Value.ToString() == "Bill Amount")
                                        {
                                            dt.Columns.Add("INVOICE_AMOUNT");
                                        }
                                        if (cell.Value.ToString() == "Central Receipt Number")
                                        {
                                            dt.Columns.Add("CENTRAL_DAK_NO");
                                        }
                                        if (cell.Value.ToString() == "Plant Code*")
                                        {
                                            dt.Columns.Add("Plant_Code");
                                        }
                                        if (cell.Value.ToString() == "Purchase Order Number*")
                                        {
                                            dt.Columns.Add("Purchase_Order_Number");
                                        }
                                        if (cell.Value.ToString() == "Currency Type*")
                                        {
                                            dt.Columns.Add("Currency_Type");
                                        }
                                        if (cell.Value.ToString() == "Forward to Employee CPF*")
                                        {
                                            dt.Columns.Add("Forwarded_to");
                                        }
                                        
                                        if (cell.Value.ToString() == "Remarks")
                                        {
                                            dt.Columns.Add("Remarks");
                                        }
                                        if (cell.Value.ToString() == "Reason for Delay")
                                        {
                                            dt.Columns.Add("Reason_Delay");
                                        }
                                    }

                                    firstRow = false;
                                }
                                else
                                {
                                    dt.Rows.Add();
                                    int i = 0;
                                    foreach (var cell in row.Cells(1, dt.Columns.Count))
                                    {
                                        string colName = dt.Columns[i].ColumnName;
                                        if (colName == "INVOICE_DATE1")
                                        {
                                            //string dateString = cell.Value.ToString(); // "03/31/2024 00:00:00"
                                            //string format = "MM/dd/yyyy HH:mm:ss"; // match your date string format with time
                                            //CultureInfo culture = CultureInfo.InvariantCulture; // since format is US-style, no need for fr-FR

                                            //DateTime date = DateTime.ParseExact(dateString, format, culture);

                                            //dt.Rows[dt.Rows.Count - 1][i++] = date.ToString("dd/MM/yyyy");


                                            string dateString = cell.Value.ToString();

                                            // List of acceptable formats
                                            string[] formats = { "MM/dd/yyyy HH:mm:ss", "dd/MM/yyyy", "MM/dd/yyyy", "dd/MM/yyyy HH:mm:ss" };

                                            // Use InvariantCulture or CultureInfo depending on context
                                            CultureInfo culture = CultureInfo.InvariantCulture;

                                            DateTime date;
                                            bool success = DateTime.TryParseExact(dateString, formats, culture, DateTimeStyles.None, out date);

                                            if (success)
                                            {
                                                dt.Rows[dt.Rows.Count - 1][i++] = date.ToString("dd/MM/yyyy");
                                            }
                                            else
                                            {
                                               
                                            }

                                        }
                                        else if (colName == "DATE_OF_ENTRY1")
                                        {
                                            //string dateString = cell.Value.ToString(); // "03/31/2024 00:00:00"
                                            //string format = "MM/dd/yyyy HH:mm:ss"; // match your date string format with time
                                            //CultureInfo culture = CultureInfo.InvariantCulture; // since format is US-style, no need for fr-FR

                                            //DateTime date = DateTime.ParseExact(dateString, format, culture);

                                            //dt.Rows[dt.Rows.Count - 1][i++] = date.ToString("dd/MM/yyyy");

                                            string dateString = cell.Value.ToString();

                                            // List of acceptable formats
                                            string[] formats = { "MM/dd/yyyy HH:mm:ss", "dd/MM/yyyy", "MM/dd/yyyy", "dd/MM/yyyy HH:mm:ss" };

                                            // Use InvariantCulture or CultureInfo depending on context
                                            CultureInfo culture = CultureInfo.InvariantCulture;

                                            DateTime date;
                                            bool success = DateTime.TryParseExact(dateString, formats, culture, DateTimeStyles.None, out date);

                                            if (success)
                                            {
                                                dt.Rows[dt.Rows.Count - 1][i++] = date.ToString("dd/MM/yyyy");
                                            }
                                            else
                                            {

                                            }
                                        }
                                        else
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i++] = cell.Value.ToString();
                                        }

                                        
                                    }
                                        
                                }
                            }


                            grd_Bill_Entry.DataSource = dt;
                            grd_Bill_Entry.DataBind();
                            DataTable dtplantcode = bl.getIntoDatatable("select PLANT_CODE, PLANT_NAME, PLANT_CODE || ' ' || '[' || PLANT_NAME || ']' as fullplantname from sap_plant_master order by PLANT_CODE");
                            DataTable dtcurrencytype = bl.getIntoDatatable("select CURRENCYCODE from SAP_CURRENCIES_TYPE");
                            DataTable dt_Employee = bl.getIntoDatatable("select Emp_No,EMP_NAME, EMP_NAME || ' - ' || EMP_NO || ' - ( ' || DESIGNATION || ' ) - ( ' || DEPARTMENT || ' ) - ( ' || Location || ' )' as fullempname from gailinter.ERP_HR_DAT order by EMP_NAME asc");

                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                DropDownList ddl_Plant_Code = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Plant_Code");
                                DropDownList ddl_Currency_type = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Currency_type");
                                DropDownList ddl_forward_Employee = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_forward_Employee");
                                TextBox txt_Reason_Delay = (TextBox)grd_Bill_Entry.Rows[i].FindControl("txt_Reason_Delay");
                                TextBox txt_Remarks = (TextBox)grd_Bill_Entry.Rows[i].FindControl("txt_Remarks");
                                HiddenField hd_Central_Dak_No = (HiddenField)grd_Bill_Entry.Rows[i].FindControl("hd_Central_Dak_No");
                                DropDownList ddl_PO_Number = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_PO_Number");


                                BindDropDownList(ddl_Plant_Code, dtplantcode, "fullplantname", "PLANT_CODE");
                                BindDropDownList(ddl_Currency_type, dtcurrencytype, "CURRENCYCODE", "CURRENCYCODE");
                                ddl_Currency_type.SelectedValue = "INR";
                                BindDropDownList(ddl_forward_Employee, dt_Employee, "fullempname", "Emp_No");






                                if (dtplantcode.Rows.Count > 0)
                                {
                                    

                                    foreach (DataRow row2 in dtplantcode.Rows)
                                    {
                                        if (dt.Rows[i]["PLANT_CODE"] + "" == row2["PLANT_CODE"].ToString())
                                        {
                                            ddl_Plant_Code.SelectedValue = dt.Rows[i]["PLANT_CODE"] + "";
                                            ddl_Plant_Code.BackColor = System.Drawing.Color.White;
                                            ddl_Plant_Code.ForeColor = System.Drawing.Color.Black;
                                            break;
                                        }
                                        else
                                        {
                                            ddl_Plant_Code.SelectedValue = "";
                                            ddl_Plant_Code.BackColor = System.Drawing.Color.Red;
                                            ddl_Plant_Code.ForeColor = System.Drawing.Color.White;
                                        }
                                    }




                                }
                                else
                                {
                                    ddl_Plant_Code.SelectedValue = "";
                                    ddl_Plant_Code.BackColor = System.Drawing.Color.Red;
                                    ddl_Plant_Code.ForeColor = System.Drawing.Color.White;
                                }

                                string query = @"select PO_NUMBER, PO_NUMBER || ' ' || '[' || PO_DESCRIPTION || ']'  as fullponame from sap_po_master where plant_code='" + ddl_Plant_Code.SelectedValue + "' order by PO_NUMBER";
                                DataTable dtpurchage_order = bl.getIntoDatatable(query);
                                if (dtpurchage_order.Rows.Count > 0)
                                {
                                    ddl_PO_Number.DataSource = dtpurchage_order;
                                    ddl_PO_Number.DataTextField = "fullponame";
                                    ddl_PO_Number.DataValueField = "PO_NUMBER";
                                    ddl_PO_Number.DataBind();
                                    ddl_PO_Number.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Please select", ""));


                                    foreach (DataRow row2 in dtpurchage_order.Rows)
                                    {
                                        if (dt.Rows[i]["Purchase_Order_Number"] + "" == row2["PO_NUMBER"].ToString())
                                        {
                                            ddl_PO_Number.SelectedValue = dt.Rows[i]["Purchase_Order_Number"] + "";
                                            ddl_PO_Number.BackColor = System.Drawing.Color.White;
                                            ddl_PO_Number.ForeColor = System.Drawing.Color.Black;
                                            break;
                                        }
                                        else
                                        {
                                            ddl_PO_Number.SelectedValue = "";
                                            ddl_PO_Number.BackColor = System.Drawing.Color.Red;
                                            ddl_PO_Number.ForeColor = System.Drawing.Color.White;
                                        }
                                    }


                                }
                                else
                                {
                                    ddl_PO_Number.DataSource = null;

                                    ddl_PO_Number.DataBind();
                                    ddl_PO_Number.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Please select", ""));
                                }



                               
                                if (dtcurrencytype.Rows.Count > 0)
                                {
                                    

                                    foreach (DataRow row2 in dtcurrencytype.Rows)
                                    {
                                        if (dt.Rows[i]["Currency_Type"] + "" == row2["CURRENCYCODE"].ToString())
                                        {
                                            ddl_Currency_type.SelectedValue = dt.Rows[i]["Currency_Type"] + "";
                                            ddl_Currency_type.BackColor = System.Drawing.Color.White;
                                            ddl_Currency_type.ForeColor = System.Drawing.Color.Black;
                                            break;
                                        }
                                        else
                                        {
                                            ddl_Currency_type.SelectedValue = "";
                                            ddl_Currency_type.BackColor = System.Drawing.Color.Red;
                                            ddl_Currency_type.ForeColor = System.Drawing.Color.White;
                                        }
                                    }


                                }
                                else
                                {
                                    ddl_Currency_type.SelectedValue = "";
                                    ddl_Currency_type.BackColor = System.Drawing.Color.Red;
                                    ddl_Currency_type.ForeColor = System.Drawing.Color.White;
                                }

                               
                                if (dt_Employee.Rows.Count > 0)
                                {
                                   

                                    foreach (DataRow row2 in dt_Employee.Rows)
                                    {
                                        string dt_forwarded = dt.Rows[i]["Forwarded_to"] + "";
                                        if (Convert.ToString(dt_forwarded).Length == 3)
                                            dt_forwarded = "00000" + Convert.ToString(dt_forwarded);
                                        else if (Convert.ToString(dt_forwarded).Length == 4)
                                            dt_forwarded = "0000" + Convert.ToString(dt_forwarded);
                                        else if (Convert.ToString(dt_forwarded).Length == 5)
                                            dt_forwarded = "000" + Convert.ToString(dt_forwarded);

                                        else if (Convert.ToString(dt_forwarded).Length == 6)
                                            dt_forwarded = "00" + Convert.ToString(dt_forwarded);

                                        else if (Convert.ToString(dt_forwarded).Length == 7)
                                            dt_forwarded = "0" + Convert.ToString(dt_forwarded);
                                        else if (Convert.ToString(dt_forwarded).Length == 8)
                                            dt_forwarded = Convert.ToString(dt_forwarded);


                                        string data_forwarded = row2["Emp_No"].ToString();
                                        if (Convert.ToString(data_forwarded).Length == 3)
                                            data_forwarded = "00000" + Convert.ToString(data_forwarded);
                                        else if (Convert.ToString(data_forwarded).Length == 4)
                                            data_forwarded = "0000" + Convert.ToString(data_forwarded);
                                        else if (Convert.ToString(data_forwarded).Length == 5)
                                            data_forwarded = "000" + Convert.ToString(data_forwarded);

                                        else if (Convert.ToString(data_forwarded).Length == 6)
                                            data_forwarded = "00" + Convert.ToString(data_forwarded);

                                        else if (Convert.ToString(data_forwarded).Length == 7)
                                            data_forwarded = "0" + Convert.ToString(data_forwarded);
                                        else if (Convert.ToString(data_forwarded).Length == 8)
                                            data_forwarded = Convert.ToString(data_forwarded);



                                        if (dt_forwarded == data_forwarded)
                                        {
                                            ddl_forward_Employee.SelectedValue = dt_forwarded;
                                            grd_Bill_Entry.Rows[i].Cells[11].BackColor = System.Drawing.Color.White;
                                            grd_Bill_Entry.Rows[i].Cells[11].ForeColor = System.Drawing.Color.Black;
                                            break;
                                        }
                                        else
                                        {
                                            ddl_forward_Employee.SelectedValue = "";
                                            grd_Bill_Entry.Rows[i].Cells[11].BackColor = System.Drawing.Color.Red;
                                            grd_Bill_Entry.Rows[i].Cells[11].ForeColor = System.Drawing.Color.White;
                                        }
                                    }


                                }
                                else
                                {
                                    ddl_forward_Employee.SelectedValue = "";
                                    ddl_forward_Employee.BackColor = System.Drawing.Color.Red;
                                    ddl_forward_Employee.ForeColor = System.Drawing.Color.White;
                                }

                                txt_Reason_Delay.Text = dt.Rows[i]["Reason_Delay"] + "";
                                txt_Remarks.Text = dt.Rows[i]["Remarks"] + "";

                                Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "apply9_onchange_grid2('" + txt_Reason_Delay.ClientID + "');apply9_onchange_grid1('" + txt_Remarks.ClientID + "');", true);
                               

                               
                            }




                        }
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "customScript", "<script>alert('Please upload only .xls or .xlsx or .xlsm files');</script>", false);
                    }
                }
            }
            catch(Exception ex)
            {
                clsExceptionLog.WriteToErrorLog(ex.Message, ex.StackTrace, "Error");
            }


           
        }




        protected void btnreceive_Click(object sender, EventArgs e)
        {
            try
            {
                int checkitem = 0;
                if (grd_Bill_Entry.Rows.Count > 0)
                {
                    for (int i = 0; i < grd_Bill_Entry.Rows.Count; i++)
                    {
                        Label txt_Vendor_Code = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Vendor_Code");
                        Label txt_Bill_No = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Bill_No");
                        Label txt_Bill_Date = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Bill_Date");
                        Label txt_Bill_Amount = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Bill_Amount");
                        Label txt_Date_receipt = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Date_receipt");
                        Label txt_Receipt_no = (Label)grd_Bill_Entry.Rows[i].FindControl("txt_Receipt_no");
                        CheckBox chkid_data = (CheckBox)grd_Bill_Entry.Rows[i].FindControl("chkid_data");
                        HiddenField hd_Central_Dak_No = (HiddenField)grd_Bill_Entry.Rows[i].FindControl("hd_Central_Dak_No");

                        DropDownList ddl_Plant_Code = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Plant_Code");
                        DropDownList ddl_PO_Number = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_PO_Number");
                        DropDownList ddl_Currency_type = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_Currency_type");
                        DropDownList ddl_forward_Employee = (DropDownList)grd_Bill_Entry.Rows[i].FindControl("ddl_forward_Employee");

                        TextBox txt_Reason_Delay = (TextBox)grd_Bill_Entry.Rows[i].FindControl("txt_Reason_Delay");
                        TextBox txt_Remarks = (TextBox)grd_Bill_Entry.Rows[i].FindControl("txt_Remarks");

                        if (txt_Vendor_Code.Text.Length < 10)
                        {
                            txt_Vendor_Code.Text = "0" + txt_Vendor_Code.Text;
                        }


                        if (chkid_data.Checked == true)
                        {
                            checkitem = checkitem + 1;

                            if (ddl_Plant_Code.SelectedValue == "")
                            {
                                ddl_Plant_Code.BackColor = System.Drawing.Color.Red;
                                ddl_Plant_Code.ForeColor = System.Drawing.Color.White;
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Please select Plant Code.', 'Error');apply9_onchange_grid2('" + txt_Reason_Delay.ClientID + "');apply9_onchange_grid1('" + txt_Remarks.ClientID + "');", true);
                                return;
                            }
                            else
                            {
                                ddl_Plant_Code.BackColor = System.Drawing.Color.White;
                                ddl_Plant_Code.ForeColor = System.Drawing.Color.Black;
                            }
                            if (ddl_PO_Number.SelectedValue == "")
                            {
                                ddl_PO_Number.BackColor = System.Drawing.Color.Red;
                                ddl_PO_Number.ForeColor = System.Drawing.Color.White;
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Please select Purchase Order Number.', 'Error');apply9_onchange_grid2('" + txt_Reason_Delay.ClientID + "');apply9_onchange_grid1('" + txt_Remarks.ClientID + "');", true);
                                return;
                            }
                            else
                            {
                                ddl_PO_Number.BackColor = System.Drawing.Color.White;
                                ddl_PO_Number.ForeColor = System.Drawing.Color.Black;
                            }
                            if (ddl_Currency_type.SelectedValue == "")
                            {
                                ddl_Currency_type.BackColor = System.Drawing.Color.Red;
                                ddl_Currency_type.ForeColor = System.Drawing.Color.White;
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Please select Currency Type.', 'Error');apply9_onchange_grid2('" + txt_Reason_Delay.ClientID + "');apply9_onchange_grid1('" + txt_Remarks.ClientID + "');", true);
                                return;
                            }
                            else
                            {
                                ddl_Currency_type.BackColor = System.Drawing.Color.White;
                                ddl_Currency_type.ForeColor = System.Drawing.Color.Black;
                            }

                            if (ddl_forward_Employee.SelectedValue == "")
                            {
                                ddl_forward_Employee.BackColor = System.Drawing.Color.Red;
                                ddl_forward_Employee.ForeColor = System.Drawing.Color.White;
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Please select Forwarded by.', 'Error');apply9_onchange_grid2('" + txt_Reason_Delay.ClientID + "');apply9_onchange_grid1('" + txt_Remarks.ClientID + "');", true);
                                return;
                            }
                            else
                            {
                                ddl_forward_Employee.BackColor = System.Drawing.Color.White;
                                ddl_forward_Employee.ForeColor = System.Drawing.Color.Black;
                            }


                            DataTable dtcheck = bl.getIntoDatatable(@"select count(*) as data from sap_bws_hdr where VENDOR_CODE='" + txt_Vendor_Code.Text + "' and INVOICE_NO='" + txt_Bill_No.Text + "' and INVOICE_DATE=to_date('" + txt_Bill_Date.Text + "','dd/mm/yyyy')  and STATUS in ('C','O')");
                            if (dtcheck.Rows.Count > 0)
                            {
                                if (Convert.ToInt32(dtcheck.Rows[0]["data"] + "") > 0)
                                {
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Bill is already entered.', 'Error');apply9_onchange_grid2('" + txt_Reason_Delay.ClientID + "');apply9_onchange_grid1('" + txt_Remarks.ClientID + "');", true);
                                    return;
                                }

                            }

                            DataTable dtcheck1 = bl.getIntoDatatable(@"select m.BILL_NO, to_char(m.BILL_DATE, 'DD/MM/YYYY'), m.BILL_AMOUNT, h.RECEIPT_NO, m.EMP_NO, h.vendor_code from sap_multiple_bill m, sap_bws_hdr h where h.receipt_no=m.receipt_no and h.VENDOR_CODE='" + txt_Vendor_Code.Text + "' and m.BILL_NO='" + txt_Bill_No.Text + "' and  to_date(m.BILL_DATE,'dd/MM/yyyy')=to_date('" + txt_Bill_Date.Text + "','dd/MM/yyyy') and h.status<>'R' union select m.BILL_NO, to_char(m.BILL_DATE, 'DD/MM/YYYY'),  m.BILL_AMOUNT, null, m.EMP_NO, null from sap_multiple_bill m where receipt_no is null and m.BILL_NO='" + txt_Bill_No.Text + "' and  to_date(m.BILL_DATE,'dd/MM/yyyy')=to_date('" + txt_Bill_Date.Text + "','dd/MM/yyyy') order by 4, 5");
                            if (dtcheck1.Rows.Count > 0)
                            {
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Bill is already entered.', 'Error');apply9_onchange_grid2('" + txt_Reason_Delay.ClientID + "');apply9_onchange_grid1('" + txt_Remarks.ClientID + "');", true);
                                return;
                            }
                            string AC_YEAR = "";
                            DataTable dttime = bl.getIntoDatatable(@"select to_char(sysdate,'MM') as datamonth,to_char(sysdate,'YYYY') as datacurrent,to_char(sysdate,'DD/MM/YYYY'), trunc(sysdate)-to_date('" + txt_Bill_Date.Text + "', 'DD/MM/rrrr HH24:MI:SS') as invoicedatedays  from dual");
                            if (dttime.Rows.Count > 0)
                            {
                                if ((Convert.ToInt32(dttime.Rows[0]["invoicedatedays"] + "") > 15) )
                                {
                                    if(txt_Reason_Delay.Text.Length <= 20)
                                    {
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('The Reason for Delay must be entered (Min 20 characters) for bill having bill date older than 15 days.', 'Error');apply9_onchange_grid2('" + txt_Reason_Delay.ClientID + "');apply9_onchange_grid1('" + txt_Remarks.ClientID + "');", true);
                                        return;
                                    }
                                   
                                    //return;
                                }
                                if (Convert.ToInt32(dttime.Rows[0]["invoicedatedays"] + "") < 0)
                                {
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Invoice date should not be future date', 'Error');apply9_onchange_grid2('" + txt_Reason_Delay.ClientID + "');apply9_onchange_grid1('" + txt_Remarks.ClientID + "');", true);
                                    return;
                                }

                                if (Convert.ToInt32(dttime.Rows[0]["invoicedatedays"] + "") > 1000)
                                {
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Invoice date should not be older then 1000 Days', 'Error');apply9_onchange_grid2('" + txt_Reason_Delay.ClientID + "');apply9_onchange_grid1('" + txt_Remarks.ClientID + "');", true);
                                    return;
                                }



                                if (Convert.ToInt32(dttime.Rows[0]["datamonth"] + "") < 4)
                                {
                                    string curryear = (Convert.ToInt32(dttime.Rows[0]["datacurrent"] + "") - 1).ToString();
                                    string nextyear = dttime.Rows[0]["datacurrent"] + "";

                                    AC_YEAR = curryear + nextyear;
                                }
                                else
                                {

                                    string curryear = dttime.Rows[0]["datacurrent"] + "";
                                    string nextyear = (Convert.ToInt32(dttime.Rows[0]["datacurrent"] + "") + 1).ToString();

                                    AC_YEAR = curryear + nextyear;
                                }
                            }
                            string for_receipt_no = "";
                            for_receipt_no = ddl_Plant_Code.SelectedValue + AC_YEAR + Session["Emp_id"] + "";

                            string max_receipt_no = "1";
                            string new_receipt_no = "";

                            DataTable dtreceiptno = bl.getIntoDatatable("select max(to_number(substr(RECEIPT_NO,21,5))) as maxreceiptno  from  sap_bws_hdr where substr(RECEIPT_NO,0,20)='" + for_receipt_no + "' group by substr(RECEIPT_NO,0,20)");
                            if (dtreceiptno.Rows.Count > 0)
                            {
                                max_receipt_no = (Convert.ToInt32(dtreceiptno.Rows[0]["maxreceiptno"] + "") + 1).ToString();
                            }
                            int totallength = 5 - max_receipt_no.Length;

                            for (int k = 1; k < totallength; k++)
                            {
                                new_receipt_no = "0" + new_receipt_no;
                            }
                            new_receipt_no = new_receipt_no + max_receipt_no;
                            string RECEIPT_NO = for_receipt_no + new_receipt_no;

                            string designation = "";
                            string department = "";
                            DataTable dtnext = bl.getIntoDatatable(@"select EMP_NO, EMP_NAME, DESIGNATION, DEPARTMENT from sap_employee_master where round(EMP_NO)=round('" + Session["Emp_id"] + "" + "')");
                            if (dtnext.Rows.Count > 0)
                            {
                                designation = dtnext.Rows[0]["DESIGNATION"] + "";
                                department = dtnext.Rows[0]["DEPARTMENT"] + "";
                            }

                            string TRANS_DATE = "";
                            DataTable dttimeforward = bl.getIntoDatatable("select  to_char(sysdate,'DD/MM/YYYY') TRANS_DATE, to_char(sysdate,'DD/MM/YYYY-hh24:mi:ss') maildate  from dual");
                            if (dttimeforward.Rows.Count > 0)
                            {
                                TRANS_DATE = dttimeforward.Rows[0]["TRANS_DATE"] + "";

                            }


                            string query1 = @"insert into sap_bws_hdr (PLANT_CODE,  PO_NUMBER, VENDOR_CODE, RECEIPT_NO, INVOICE_NO, INVOICE_DATE, INVOICE_AMOUNT, DATE_OF_ENTRY, STATUS, REMARKS, DELAY_REASION,CENTRAL_DAK_NO,CURRENCYCODE) values ( '" + ddl_Plant_Code.SelectedValue + "', '"+ddl_PO_Number.SelectedValue+"', '" + txt_Vendor_Code.Text + "', '" + RECEIPT_NO + "', '" + txt_Bill_No.Text + "',  to_date('" + txt_Bill_Date.Text + "','DD/MM/YYYY HH24:MI:SS') , '" + txt_Bill_Amount.Text + "', to_date('" + txt_Date_receipt.Text + "','DD/MM/YYYY HH24:MI:SS'), 'O', '" + txt_Remarks.Text.Replace("'", "") + "', '" + txt_Reason_Delay.Text.Replace("'", "") + "' ,'" + txt_Receipt_no.Text + "','" + ddl_Currency_type.SelectedValue + "')";
                            bl.ExecuteNQuery(query1);

                            string query = @"insert into sap_bws_flow (SERIAL_NO, RECEIPT_NO, TRANSACTION, EMP_NO, TRANS_DATE, REASON, DESIGNATION, DEPARTMENT) values ('1', '" + RECEIPT_NO + "', 'G', '" + Session["Emp_id"] + "" + "', to_date('" + TRANS_DATE + "','DD/MM/YYYY'), '" + txt_Remarks.Text.Replace("'", "") + "', '" + designation + "', '" + department + "')";
                            bl.ExecuteNQuery(query);

                            int max_serial_no = 2;
                            DataTable dtreceive = bl.getIntoDatatable(@"select max(serial_no) as max_serial_no  from  sap_bws_flow where RECEIPT_NO='" + RECEIPT_NO + "'  and TRANSACTION='F' group by RECEIPT_NO");
                            if (dtreceive.Rows.Count > 0)
                            {
                                max_serial_no = (Convert.ToInt32(dtreceive.Rows[0]["max_serial_no"] + "") + 1);
                            }

                            string flowdataquery = @"insert into sap_bws_flow (SERIAL_NO, RECEIPT_NO, TRANSACTION, EMP_NO, TRANS_DATE, REASON, DESIGNATION, DEPARTMENT) values ('" + max_serial_no + "', '" + RECEIPT_NO + "', 'G', '" + Session["Emp_id"] + "" + "', to_date('" + TRANS_DATE + "','DD/MM/YYYY'), '" + txt_Reason_Delay.Text.Replace("'", "") + "', '" + designation + "', '" + department + "')";
                            bl.ExecuteNQuery(flowdataquery);


                            int max_serial_no_Forward = 1;
                            DataTable dtforwarded = bl.getIntoDatatable(@"select max(serial_no) as  serial_no1  from  sap_bws_flow where RECEIPT_NO='" + RECEIPT_NO + "'  and TRANSACTION='G' group by RECEIPT_NO");
                            if (dtforwarded.Rows.Count > 0)
                            {
                                max_serial_no_Forward = (Convert.ToInt32(dtforwarded.Rows[0]["serial_no1"] + "") + 1);
                            }
                            string designation_Forward = "";
                            string department_Forward = "";
                            DataTable dtnext_Forward = bl.getIntoDatatable(@"select EMP_NO, EMP_NAME, DESIGNATION, DEPARTMENT from sap_employee_master where round(EMP_NO)=round('" + ddl_forward_Employee.SelectedValue + "" + "')");
                            if (dtnext_Forward.Rows.Count > 0)
                            {
                                designation_Forward = dtnext_Forward.Rows[0]["DESIGNATION"] + "";
                                department_Forward = dtnext_Forward.Rows[0]["DEPARTMENT"] + "";
                            }


                            string sqlinsertflow = "insert into sap_bws_flow (SERIAL_NO, RECEIPT_NO, TRANSACTION, EMP_NO, TRANS_DATE, REASON, DESIGNATION, DEPARTMENT) values ('" + max_serial_no_Forward + "', '" + RECEIPT_NO + "', 'F', '" + ddl_forward_Employee.SelectedValue + "', to_date('" + TRANS_DATE + "','DD/MM/YYYY'), '" + txt_Reason_Delay.Text.Replace("'", "") + "', '" + designation_Forward + "', '" + department_Forward + "')";
                            bl.ExecuteNQuery(sqlinsertflow);
                        }





                    }

                    if(checkitem==0)
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage('Please select atleast one row.', 'Error');", true);
                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "clearControls", "ShowMessage_Submit('Bill received and Forwarded Successfully.', 'Success');", true);
                    }

                    
                }
            }
            catch (Exception ex)
            {

            }
        }

        protected void btnnew_Click(object sender, EventArgs e)
        {
            Response.Redirect("Bill_Entry_With_PO.aspx");
        }

        protected void grd_Bill_Entry_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void ddl_Plant_Code_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddl.NamingContainer;

            DropDownList ddl_PO_Number = (DropDownList)row.FindControl("ddl_PO_Number");

            string query = @"select PO_NUMBER,  PO_NUMBER || ' ' || '[' || PO_DESCRIPTION || ']'  as fullponame from sap_po_master where plant_code='" + ddl.SelectedValue + "' order by PO_NUMBER";
            DataTable dt = bl.getIntoDatatable(query);
            if (dt.Rows.Count > 0)
            {
                ddl_PO_Number.DataSource = dt;
                ddl_PO_Number.DataTextField = "fullponame";
                ddl_PO_Number.DataValueField = "PO_NUMBER";
                ddl_PO_Number.DataBind();
                ddl_PO_Number.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Please select", ""));
            }
            else
            {
                ddl_PO_Number.DataSource = null;

                ddl_PO_Number.DataBind();
                ddl_PO_Number.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Please select", ""));
            }

        }

        //protected void ddl_Plant_Code_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DropDownList ddl = (DropDownList)sender;
        //    GridViewRow row = (GridViewRow)ddl.NamingContainer;
        //    DropDownList ddl_PO_Number = (DropDownList)row.FindControl("ddl_PO_Number");
        //    Dictionary<string, DataTable> plantPOCache = (Dictionary<string, DataTable>)Session["PlantPOCache"];
        //    if (plantPOCache == null)
        //    {
        //        plantPOCache = new Dictionary<string, DataTable>();
        //        Session["PlantPOCache"] = plantPOCache;
        //    }
        //    string plantCode = ddl.SelectedValue;
        //    if (!plantPOCache.ContainsKey(plantCode))
        //    {
        //        string query = @"select PO_NUMBER, PO_NUMBER || ' ' || '[' || PO_DESCRIPTION || ']' as fullponame 
        //                 from sap_po_master 
        //                 where plant_code = '"" + ddl.SelectedValue + ""' 
        //                 order by PO_NUMBER";

        //        // Use parameterized query to prevent SQL Injection
        //        DataTable dt = bl.getIntoDatatable(query);

        //        // Cache the result for future use
        //        plantPOCache[plantCode] = dt;
        //    }

        //    DataTable cachedData = plantPOCache[plantCode];

        //    if (cachedData.Rows.Count > 0)
        //    {
        //        ddl_PO_Number.DataSource = cachedData;
        //        ddl_PO_Number.DataTextField = "fullponame";
        //        ddl_PO_Number.DataValueField = "PO_NUMBER";
        //        ddl_PO_Number.DataBind();
        //        ddl_PO_Number.Items.Insert(0, new ListItem("Please select", ""));
        //    }
        //    else
        //    {
        //        ddl_PO_Number.DataSource = null;
        //        ddl_PO_Number.DataBind();
        //        ddl_PO_Number.Items.Insert(0, new ListItem("Please select", ""));
        //    }
        //}

    }
}