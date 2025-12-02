<%@ Page Title="" Language="C#" MasterPageFile="~/Medical.Master" AutoEventWireup="true" CodeBehind="MedicalDashboard.aspx.cs" Inherits="Clinic_mang_System.MedicalDashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
	<link rel="stylesheet" href="asset1/css/font-awesome.min.css"/>
<!-- Sandstone Bootstrap CSS -->
<link rel="stylesheet" href="asset1/css/bootstrap.min.css"/>
<!-- Bootstrap Datatables -->
<link rel="stylesheet" href="asset1/css/dataTables.bootstrap.min.css"/>
<!-- Bootstrap social button library -->
<link rel="stylesheet" href="asset1/css/bootstrap-social.css"/>
<!-- Bootstrap select -->
<link rel="stylesheet" href="asset1/css/bootstrap-select.css"/>
<!-- Bootstrap file input -->
<link rel="stylesheet" href="asset1/css/fileinput.min.css"/>
<!-- Awesome Bootstrap checkbox -->
<link rel="stylesheet" href="asset1/css/awesome-bootstrap-checkbox.css"/>
<!-- Admin Stye -->
<link rel="stylesheet" href="asset1/css/style.css"/>
	<style>
		.text-uppercase{
			color: white;
		}
		</style>
</asp:Content>
    
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<div class="card-body">
<img src="assets/img/backgrounds/3.jpg" width="1050px" height="700"/>
        
    </div>--%>
	<div class="card-body">
        <div class="row">
								 
					<div class="col-md-12">
						<div class="row">
							<div class="col-md-3">
								<div class="panel panel-default">
									<div class="panel-body bk-primary text-light">
										<div class="stat-panel text-center">

											<div class="stat-panel-number h1 "><asp:Label ID="Label1" runat="server" ForeColor="White"></asp:Label></div>
											<div class="stat-panel-title text-uppercase">Total Suppliers</div>
										</div>
									</div>
									<a href="#" class="block-anchor panel-footer text-center">Full Detail</a>
								</div>
							</div>
							<div class="col-md-3">
								<div class="panel panel-default">
									<div class="panel-body bk-success text-light">
										<div class="stat-panel text-center">
										

											<div class="stat-panel-number h1 "><asp:Label ID="Label2" runat="server" ForeColor="White"></asp:Label></div>
											<div class="stat-panel-title text-uppercase">Medicine Stock</div>
										</div>
									</div>
									<a href="#" class="block-anchor panel-footer text-center">Full Detail</a>
								</div>
							</div>

							<div class="col-md-3">
				<div class="panel panel-default">
								<div class="panel-body bk-primary text-light">
									<div class="stat-panel text-center">

										<div class="stat-panel-number h1 "><asp:Label ID="Label3" runat="server" ForeColor="White"></asp:Label></div>
										<div class="stat-panel-title text-uppercase">Expired Stock</div>
									</div>
								</div>
								<a href="#" class="block-anchor panel-footer text-center">Full Detail</a>
				             </div>
                           </div>

							<div class="col-md-3">
				         <div class="panel panel-default">
								<div class="panel-body bk-primary text-light">
									<div class="stat-panel text-center">

										<div class="stat-panel-number h1 "><asp:Label ID="Label4" runat="server" ForeColor="White"></asp:Label></div>
										<div class="stat-panel-title text-uppercase">Total Income</div>
									</div>
								</div>
								<a href="#" class="block-anchor panel-footer text-center">Full Detail</a>
				                  </div>
                           </div>

		                   </div>
						</div>
					</div>
	
</div>
</asp:Content>

