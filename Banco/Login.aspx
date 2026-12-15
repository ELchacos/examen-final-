<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Banco.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>ExamenUH - Iniciar sesión</title>
    <link href="https://fonts.googleapis.com/css?family=Lato:300,400,700&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="css/style.css">
</head>
<body class="img js-fullheight" style="background-image: url(images/bg.jpg);">

<section class="ftco-section">
    <div class="container">
        <div class="row justify-content-center">
            <div class="col-md-6 text-center mb-5">
                <h2 class="heading-section">ExamenUH</h2>
            </div>
        </div>
        <div class="row justify-content-center">
            <div class="col-md-6 col-lg-4">
                <div class="login-wrap p-0">
                    <h3 class="mb-4 text-center">Iniciar sesión</h3>
                    <form id="form1" runat="server" class="signin-form">
                        <div class="form-group">
                            <asp:TextBox runat="server" ID="txtusuario" CssClass="form-control" TextMode="Email" placeholder="Correo"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <asp:TextBox runat="server" ID="txtcontrasena" CssClass="form-control" placeholder="Clave" TextMode="Password"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <asp:Button runat="server" ID="btnIngresar" Text="Ingresar" CssClass="form-control btn btn-primary submit px-3" OnClick="btnIngresar_Click" />
                        </div>
                        <div class="form-group text-center">
                            <asp:Label runat="server" ID="lblMensaje" Text="" style="color: #ffb3b3; font-weight: bold;"></asp:Label>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
</section>

<script src="js/jquery.min.js"></script>
<script src="js/popper.js"></script>
<script src="js/bootstrap.min.js"></script>
<script src="js/main.js"></script>

</body>
</html>
