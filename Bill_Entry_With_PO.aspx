<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" enableEventValidation="false" CodeBehind="Bill_Entry_With_PO.aspx.cs" Inherits="BWS.Bill_Entry_With_PO" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .bigtext{
            text-align: justify;font-size: 12pt;color: #000040;font-family: 'verdana';
            /*//font: 13px/16px Arial, Helvetica, sans-serif;*/
        }
        .suheading{
            text-align: center;
    font-size: 10pt;
    color: #000040;
    font-family: 'verdana';
        }
        .headerclass
		{
		width:120px;
		}
		.headerclass1
		{
		width:80px;
		}
		.headerclass2
		{
		width:70px;
		}
		.headerclass3
		{
		width:100px;
		}
	.alert {
		position:relative;
	padding:.75rem 1.25rem;
		margin-bottom:1rem;
		border:1px solid transparent;
	border-radius:.25rem
	}
	.alert-heading {
		color:inherit
	}
	.alert-link {
		font-weight:700
	}
	.alert-dismissible {
		padding-right:4rem
	}
	.alert-dismissible .close {
		position:absolute;
		top:0;
		right:0;
	padding:.75rem 1.25rem;
		color:inherit
	}
	.alert-primary {
		color:#004085;
		background-color:#cce5ff;
		border-color:#b8daff
	}
	.alert-primary hr {
		border-top-color:#9fcdff
	}
	.alert-primary .alert-link {
		color:#002752
	}
	.alert-secondary {
		color:#383d41;
		background-color:#e2e3e5;
		border-color:#d6d8db
	}
	.alert-secondary hr {
		border-top-color:#c8cbcf
	}
	.alert-secondary .alert-link {
		color:#202326
	}
	.alert-success {
		color:#155724;
		background-color:#d4edda;
		border-color:#c3e6cb
	}
	.alert-success hr {
		border-top-color:#b1dfbb
	}
	.alert-success .alert-link {
		color:#0b2e13
	}
	.alert-info {
		color:#0c5460;
		background-color:#d1ecf1;
		border-color:#bee5eb
	}
	.alert-info hr {
		border-top-color:#abdde5
	}
	.alert-info .alert-link {
		color:#062c33
	}
	.alert-warning {
		color:#856404;
		background-color:#fff3cd;
		border-color:#ffeeba
	}
	.alert-warning hr {
		border-top-color:#ffe8a1
	}
	.alert-warning .alert-link {
		color:#533f03
	}
	.alert-danger {
		color:#721c24;
		background-color:#f8d7da;
		border-color:#f5c6cb
	}
	.alert-danger hr {
		border-top-color:#f1b0b7
	}
	.alert-danger .alert-link {
		color:#491217
	}
	.alert-light {
		color:#818182;
		background-color:#fefefe;
		border-color:#fdfdfe
	}
	.alert-light hr {
		border-top-color:#ececf6
	}
	.alert-light .alert-link {
		color:#686868
	}
	.alert-dark {
		color:#1b1e21;
		background-color:#d6d8d9;
		border-color:#c6c8ca
	}
	.alert-dark hr {
		border-top-color:#b9bbbe
	}
	.alert-dark .alert-link {
		color:#040505
	}
    .cen-tab{
			    margin: 0 auto;
    width: 500px !important;
    display: block;
    border: none !important;
		}
		
	.upper-tab{
		overflow: auto; 
		height: 500px; 
	}

	.tableFixHead tbody th { 
		position: sticky;
		top: 0;
		background: #265a88; 
		z-index: 999;
	}

    .tableFixHead tbody td:first-child { 
		position: sticky;
		top: 0;
		background: #265a88; 
		z-index: 999;
	}
    .tableFixHead th:first-child {
    position: sticky;
    left: 0px;
    background: #265a88;
    color: #fff;
	z-index:9999;
}
    .tableFixHead td:first-child {
    position: sticky;
    left: 0px;
    background: #265a88;
    color: #fff;
	z-index:9999;
}

    </style>

	 <link href="css/Select2.min.css" rel="stylesheet" />
<script src="js/select2.min.js"></script>
    <script type="text/javascript">
        //pipelines 
        $(document).ready(function () {
           
            $('.select2-dropdown').select2({
                width: '473px' // Set your desired width
            });
        });

    </script>
	<link rel="stylesheet" href="font-awesome-4.5.0/css/font-awesome.min.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

	 <div class="table-dg">
		  <div >
		   <table cellpadding="0" cellspacing="0" class="table table-striped table-bordered">
                      <thead id="divHeader" runat="server">
                    <tr>
                        <td colspan="12" style="text-align: center; background: #265a88; border: 0;">

                            <h3 style="color: #fff;"><b>Bill with PO </b></h3>
                        </td>
                        
                    </tr>
                </thead>
              </table>
			    <div id="div_data_Upload" runat="server" class="row form-group">
                    <div class="col-md-12 col-sm-12 submit_cancel">
						<table cellpadding="0" cellspacing="0" class="table table-striped table-bordered">
                      <thead id="Thead1" runat="server">
                    <tr>
						<td colspan="3">
							<label>Choose File</label>
						</td>
						<td colspan="3">
							<asp:FileUpload ID="file_upload_Non_PO" runat="server" />
						</td>
						<td colspan="2">
							<asp:Button ID="btn_upload" runat="server" Text="Upload File" CssClass="btn-primary" OnClick="btn_upload_Click" />
						</td>
                        <td colspan="2">
							<asp:LinkButton ID="btn_download_format" runat="server" Text="Download Format"   CssClass="btn-primary" ToolTip="Download Format" OnClick="btn_download_format_Click" ></asp:LinkButton>     
                    
                            
                        </td>
                        <td colspan="2">
							<asp:LinkButton ID="btnExcel" runat="server" Text="Export to Excel"   CssClass="login100-form-btn" ToolTip="Export to Excel" OnClick="btnExcel_Click" ><i class="fa fa-file-excel-o" style="margin-top: 12px;font-size:25px;color:green"></i></asp:LinkButton>     
                            
                        </td>
                    </tr>
                </thead>
              </table>
						
                   <asp:HiddenField ID="hfIsPostBack" runat="server" />     
                         
                     </div>
                </div>
              <div id="show_messgae_error" runat="server" style="text-align: center;margin-top: 100px;">

                  <h3 style="color:red">All Records has been forwarded to BWS system.</h3>

              </div>


		 <div class="table-responsive" style="margin-top:15px; margin-bottom: 40px;">
                  <div class="upper-tab">
                <asp:GridView ID="grd_Bill_Entry" runat="server" CssClass="table table-bordered table-striped tableFixHead" HeaderStyle-BackColor="#265a88" HeaderStyle-ForeColor="#eaebf1" AutoGenerateColumns="false" OnRowCommand="grd_Bill_Entry_RowCommand" >
                    <Columns>
                        <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate>
                                    <asp:Label ID="lblsno" runat="server" Text= '<%#Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        <asp:TemplateField HeaderText="Bill No.">
                                <ItemTemplate>
                                   <asp:Label ID="txt_Bill_No" runat="server"  Text='<%# Eval("INVOICE_NO") %>'></asp:Label>
                                    <asp:HiddenField ID="hd_Central_Dak_No" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                         <asp:TemplateField HeaderText="Bill Date">
                                <ItemTemplate>
                                   <asp:Label ID="txt_Bill_Date" runat="server" CssClass="headerclass" Text='<%# Eval("INVOICE_DATE1") %>' ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        <asp:TemplateField HeaderText="Date of Receipt">
                                <ItemTemplate>
                                   <asp:Label ID="txt_Date_receipt" runat="server" CssClass="headerclass1" Text='<%# Eval("DATE_OF_ENTRY1") %>'  ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Vendor Code">
                                <ItemTemplate>
                                   <asp:Label ID="txt_Vendor_Code" runat="server" CssClass="headerclass1" Text='<%# Eval("VENDOR_CODE") %>'></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Vendor Name">
                                <ItemTemplate>
                                    
                                   <asp:Label ID="txt_Vendor_Name" runat="server" CssClass="headerclass3" Text='<%# Eval("vendorname") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Bill Amount">
                                <ItemTemplate>
                                   <asp:Label ID="txt_Bill_Amount" runat="server" CssClass="headerclass3" Text='<%# Eval("INVOICE_AMOUNT") %>'></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Central Receipt Number">
                                <ItemTemplate>
                                   <asp:Label ID="txt_Receipt_no" runat="server" CssClass="headerclass3" Text='<%# Eval("CENTRAL_DAK_NO") %>'></asp:Label>
                                   
                                </ItemTemplate>
                        </asp:TemplateField>
						<asp:TemplateField HeaderText="Plant Code*">
                                <ItemTemplate>
                                   <asp:DropDownList ID="ddl_Plant_Code" runat="server" CssClass="headerclass3 category-dropdown ddlCategory"></asp:DropDownList>
                                   
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Purchase Order Number*">
                                <ItemTemplate>
                                   <asp:DropDownList ID="ddl_PO_Number" runat="server" CssClass="headerclass3 ddlSubCategory"   ></asp:DropDownList>
                                   
                                </ItemTemplate>
                        </asp:TemplateField>
                       <asp:TemplateField HeaderText="Currency Type*">
                                <ItemTemplate>
                                   <asp:DropDownList ID="ddl_Currency_type" runat="server" CssClass="headerclass3 currency-dropdown" ></asp:DropDownList>
									
                                   
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Forward to Employee CPF*">
                                <ItemTemplate>
                                   <asp:DropDownList ID="ddl_forward_Employee" runat="server" CssClass="select2-dropdown employee-dropdown" ></asp:DropDownList>
                                   
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate>
                                   <asp:TextBox ID="txt_Remarks" runat="server" CssClass="headerclass3" TextMode="MultiLine" onkeypress="return IsAlphaNumericALLtextbox2(event,this.id);" onkeyup="apply9_onchange_grid1(this.id)"  ></asp:TextBox>
                                   <div style="font-size: 13px; color: #d1caca; text-align: end;">(Characters Left: <span id="spanCount42" runat="server" style="color: red;">300</span>/<span id="spanCount52" runat="server" style="color: green;">300</span>)</div>
                                </ItemTemplate>
                        </asp:TemplateField>
						<asp:TemplateField HeaderText="Reason for Delay">
                                <ItemTemplate>
                                   <asp:TextBox ID="txt_Reason_Delay" runat="server" CssClass="headerclass3" TextMode="MultiLine" onkeypress="return IsAlphaNumericALLtextbox1(event,this.id);" onkeyup="apply9_onchange_grid2(this.id)"   ></asp:TextBox>
                                   <div style="font-size: 13px; color: #d1caca; text-align: end;">(Characters Left: <span id="spanCount31" runat="server" style="color: red;">100</span>/<span id="spanCount32" runat="server" style="color: green;">100</span>)</div>
                                </ItemTemplate>
                        </asp:TemplateField>
						 
						<asp:TemplateField HeaderText="Selection Box">
								<HeaderTemplate>
									<asp:CheckBox ID="chkSelectAll" runat="server" Text="Selection Box" onclick="SelectAll(this);" />
								</HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkid_data" runat="server" />
                                    
                                </ItemTemplate>
                            </asp:TemplateField>
                    </Columns>
                 </asp:GridView>
                      
                  
                  
                      </div>
             </div>

			  <div style="text-align:center;">
				  <asp:Button ID="btnreceive" runat="server" Text="Receive and Forward" CssClass="btn-primary" OnClick="btnreceive_Click" />
				  
			  </div>


			  </div>
	</div>
     <div class="modal fade" id="myModal2" role="dialog">
				<div class="modal-dialog"> 
				  
				  <!-- Modal content-->
				  <div   id="divmodel2"  >
					
					<div class="modal-body" style="height: 90px;display:inline-flex;">
					  <asp:Label ID="showmessage2" runat="server"></asp:Label>
					</div>
					<div>
					  <button type="button" class="btn" data-dismiss="modal" style="margin-left: 90%;height: 30px;width: 10%;background: #2196F3;color:white;">OK</button>
					</div>
				  </div>
				</div>
			  </div>
    <div class="modal fade" id="myModal3" role="dialog">
				<div class="modal-dialog"> 
				  
				  <!-- Modal content-->
				  <div   id="divmodel3"  >
					
					<div class="modal-body" style="height: 90px;display:inline-flex;">
					  <asp:Label ID="showmessage3" runat="server"></asp:Label>
					</div>
					<div>
                        <asp:Button ID="btnnew" runat="server" Text="OK" style="margin-left: 90%;height: 30px;width: 10%;background: #2196F3;color:white;" OnClick="btnnew_Click" />
					  
					</div>
				  </div>
				</div>
			  </div>
    <script src="js/Main_bootstrap.min.js"></script>
	<script type="text/javascript">
        function SelectAll(chkAll) {
            // Get the GridView
            var grid = document.getElementById('<%= grd_Bill_Entry.ClientID %>');
            var inputs = grid.getElementsByTagName("input");

            for (var i = 0; i < inputs.length; i++) {
                if (inputs[i].type == "checkbox" && inputs[i] != chkAll) {
                    inputs[i].checked = chkAll.checked;
                }
            }
        }
        function apply9_onchange_grid2(fileUpload) {

            debugger;
            const myArray = fileUpload.split("_");
            let word = myArray[7];
            let word1 = myArray[5];
            //ContentPlaceHolder1_grdvigteam_display_txt_details_Para_subject_0

            var gridfileid = fileUpload;

            var spanCount3 = document.getElementById('ContentPlaceHolder1_grd_Bill_Entry_spanCount31_' + word),
                apply9 = document.getElementById(gridfileid).value;

            if (apply9.length > 100) {

                //alert('sting length exceed max length allowed (2000 characters) system will remove the string after 2000 characters automatically.');
                ShowMessage("*Reason for Delay length exceeds max length allowed (100 characters). The string after 100 characters will be removed automatically.", "Error");

                apply9 = apply9.substr(0, 100);
                document.getElementById(gridfileid).value = apply9;
                // document.getElementById("ContentPlaceHolder1_txtRemarks").value = "";
                document.getElementById(gridfileid).focus();
                return false;
            }

            spanCount3.innerHTML = 100 - apply9.length;

            //var str = document.getElementById(thisref.id).value


        }


        function apply9_onchange_grid1(fileUpload) {

            debugger;
            const myArray = fileUpload.split("_");
            let word = myArray[6];
            let word1 = myArray[4];
            //ContentPlaceHolder1_grdvigteam_display_txt_details_Para_subject_0

            var gridfileid = fileUpload;

            var spanCount3 = document.getElementById('ContentPlaceHolder1_grd_Bill_Entry_spanCount42_' + word),
                apply9 = document.getElementById(gridfileid).value;

            if (apply9.length > 300) {

                //alert('sting length exceed max length allowed (2000 characters) system will remove the string after 2000 characters automatically.');
                ShowMessage("*Remarks length exceeds max length allowed (300 characters). The string after 300 characters will be removed automatically.", "Error");

                apply9 = apply9.substr(0, 300);
                document.getElementById(gridfileid).value = apply9;
                // document.getElementById("ContentPlaceHolder1_txtRemarks").value = "";
                document.getElementById(gridfileid).focus();
                return false;
            }

            spanCount3.innerHTML = 300 - apply9.length;

            //var str = document.getElementById(thisref.id).value


        }


        var specialKeys = new Array();
        specialKeys.push(8); //Backspace
        specialKeys.push(9); //Tab
        specialKeys.push(46); //Delete
        specialKeys.push(36); //Home
        specialKeys.push(35); //End
        specialKeys.push(37); //Left
        specialKeys.push(39); //Right

        function IsAlphaNumericALLtextbox2(e, id) {
            var keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
            var ret = ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) || (keyCode == 32) || (keyCode == 38) || (keyCode == 63) || (keyCode == 46) || (keyCode == 44) || (keyCode >= 48 && keyCode <= 57) || (keyCode == 34) || (keyCode == 40) || (keyCode == 41) || (keyCode == 45) || (keyCode == 47));
            if (ret == false) {

                ShowMessage("*Special Characters not allowed.", "Error");

                document.getElementById(id).value = "";
                document.getElementById(id).focus();
                return false;
            }
        }

        function IsAlphaNumericALLtextbox1(e, id) {
            var keyCode = e.keyCode == 0 ? e.charCode : e.keyCode;
            var ret = ((keyCode >= 65 && keyCode <= 90) || (keyCode >= 97 && keyCode <= 122) || (keyCode == 32) || (keyCode == 38) || (keyCode == 63) || (keyCode == 46) || (keyCode == 44) || (keyCode >= 48 && keyCode <= 57) || (keyCode == 34) || (keyCode == 40) || (keyCode == 41) || (keyCode == 45) || (keyCode == 47));
            if (ret == false) {

                ShowMessage("*Special Characters not allowed.", "Error");
                document.getElementById(id).value = "";
                document.getElementById(id).focus();
                return false;
            }
        }
        function checkdata() {
            window.Location.href = "Bill_Entry_Without_PO.aspx";
        }

        function ShowMessage_Submit(message, messagetype) {


            document.getElementById("ContentPlaceHolder1_showmessage3").innerHTML = message;
            $('#myModal3').modal({ backdrop: "static" })
            $('#myModal3').modal()                      // initialized with defaults
            $('#myModal3').modal({ keyboard: false })   // initialized with no keyboard

            $('#myModal3').modal('show')

            var cssclass;
            var color;
            var background;
            var border;
            switch (messagetype) {
                case 'Success':
                    cssclass = 'alert-success'
                    color = '#155724'
                    background = '#d4edda'
                    border = '#c3e6cb'
                    break;
                case 'Error':
                    cssclass = 'alert-danger'
                    color = '#721c24'
                    background = '#f8d7da'
                    border = '#f5c6cb'

                    break;
                case 'Warning':
                    cssclass = 'alert-warning'
                    color = '#856404'
                    background = '#fff3cd'
                    border = '#ffeeba'
                    break;
                default:
                    cssclass = 'alert-info'
                    color = '#0c5460'
                    background = '#d1ecf1'
                    border = '#bee5eb'
            }
            var element, name, arr;
            element = document.getElementById("divmodel3");

            name = "modal-content";
            arr = element.className.split(" ");
            if (arr.indexOf(name) == -1) {
                element.className += name + " " + cssclass;
                element.style.color += color;
                element.style.backgroundColor += background;
                element.style.borderColor += border;
            }
            //document.getElementById(docid).value = "";
            //document.getElementById(docid).focus();
        }



        function ShowMessage(message, messagetype) {


            document.getElementById("ContentPlaceHolder1_showmessage2").innerHTML = message;
            $('#myModal2').modal({ backdrop: "static" })
            $('#myModal2').modal()                      // initialized with defaults
            $('#myModal2').modal({ keyboard: false })   // initialized with no keyboard

            $('#myModal2').modal('show')

            var cssclass;
            var color;
            var background;
            var border;
            switch (messagetype) {
                case 'Success':
                    cssclass = 'alert-success'
                    color = '#155724'
                    background = '#d4edda'
                    border = '#c3e6cb'
                    break;
                case 'Error':
                    cssclass = 'alert-danger'
                    color = '#721c24'
                    background = '#f8d7da'
                    border = '#f5c6cb'

                    break;
                case 'Warning':
                    cssclass = 'alert-warning'
                    color = '#856404'
                    background = '#fff3cd'
                    border = '#ffeeba'
                    break;
                default:
                    cssclass = 'alert-info'
                    color = '#0c5460'
                    background = '#d1ecf1'
                    border = '#bee5eb'
            }
            var element, name, arr;
            element = document.getElementById("divmodel2");

            name = "modal-content";
            arr = element.className.split(" ");
            if (arr.indexOf(name) == -1) {
                element.className += name + " " + cssclass;
                element.style.color += color;
                element.style.backgroundColor += background;
                element.style.borderColor += border;
            }
            //document.getElementById(docid).value = "";
            //document.getElementById(docid).focus();
        }
        $(document).ready(function () {
            gridannexure1();
            gridannexure2();

        });
        function gridannexure1() {
            var grid = document.getElementById("<%= grd_Bill_Entry.ClientID %>");

            if (grid.rows.length > 0) {

                <% int rowindex = 0;%>

                for (var i = 0; i < grid.rows.length - 1; i++)
                {
                    var textboxid = document.getElementById('ContentPlaceHolder1_grd_Bill_Entry_txt_Reason_Delay_' + i);
                    var datatext = textboxid.value;
                    var spanCount3 = document.getElementById('ContentPlaceHolder1_grd_Bill_Entry_spanCount31_' + i);
                    spanCount3.innerHTML = 100 - datatext.length;
                }
                <%  rowindex = rowindex + 1;%>

            }
        }
        function gridannexure2()
        {
            var grid = document.getElementById("<%= grd_Bill_Entry.ClientID %>");

            if (grid.rows.length > 0) {

                <% int rowindex1 = 0;%>

                for (var i = 0; i < grid.rows.length - 1; i++)
                {
                    var textboxid = document.getElementById('ContentPlaceHolder1_grd_Bill_Entry_txt_Remarks_' + i);
                    var datatext = textboxid.value;
                    var spanCount3 = document.getElementById('ContentPlaceHolder1_grd_Bill_Entry_spanCount42_' + i);
                    spanCount3.innerHTML = 300 - datatext.length;
                }
                <%  rowindex1 = rowindex1 + 1;%>

            }
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function ()
        {
            alert(document.getElementById("ContentPlaceHolder1_hfIsPostBack").value);

            if (document.getElementById("ContentPlaceHolder1_hfIsPostBack").value == 'false') {
                bindplantcode();
            //bindcurrencytype();
            }
            

            
        });

        function bindplantcode()
        {
            $('.ddlCategory').on('change', function () {
                var selectedPlantCode = $(this).val();
                var $row = $(this).closest('tr');
                var $poDropdown = $row.find('.ddlSubCategory');

                $.ajax({
                    type: "GET",
                    url: "Handler1.ashx",
                    data: { categoryId: selectedPlantCode },
                    dataType: "json", // Expected response type
                    success: function (response) {
                        $poDropdown.empty().append($('<option>', {
                            value: "",
                            text: "--Select PO--"
                        }));
                        $.each(response, function (i, item) {
                            $poDropdown.append($('<option>', {
                                value: item.Value,
                                text: item.Text
                            }));
                        });
                    },
                    error: function (xhr, status, error) {
                        console.error("Error loading PO Numbers:", error);
                        alert("Failed to load PO Numbers for the selected plant.");
                    }
                });
            });

            // Initial load of categories, currency types, and employees
            $.ajax({
                url: "Handler1.ashx",
                type: "GET",
                dataType: "json",
                success: function (data) {
                    // Populate Plant dropdowns
                    $(".category-dropdown").each(function () {
                        var ddl = $(this);
                        ddl.empty().append($("<option>").val("").text("--Select Plant--"));
                        $.each(data.Categories, function (i, item) {
                            ddl.append($("<option>").val(item.PLANT_CODE).text(item.fullplantname));
                        });
                    });

                    // Populate Currency dropdowns
                    $(".currency-dropdown").each(function () {
                        var ddl = $(this);
                        ddl.empty().append($("<option>").val("").text("--Select Currency--"));
                        $.each(data.CurrencyTypes, function (i, item) {
                            ddl.append($("<option>").val(item.CURRENCYCODE).text(item.CURRENCYCODE));
                        });
                    });

                    // Populate Employee dropdowns
                    $(".employee-dropdown").each(function () {
                        var ddl = $(this);
                        ddl.empty().append($("<option>").val("").text("--Select Employee--"));
                        $.each(data.Employees, function (i, item) {
                            ddl.append($("<option>").val(item.EMP_NO).text(item.fullempname));
                        });
                    });
                },
                error: function (xhr, status, error) {
                    console.error("Error loading initial data:", error);
                    alert("Failed to load initial dropdown data.");
                }
            });
        }
        function bindpurchageorder() {
            
        }

    </script>
</asp:Content>